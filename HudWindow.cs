using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using DshExternalTools;

namespace WpfShell
{
    /// <summary>
    /// Semi-transparent always-on-top HUD that mirrors the current DSH
    /// conversation and carries a one-line prompt box. Text comes from the
    /// bridge plugin; the same bridge sends the line back into DSH.
    /// </summary>
    public class HudWindow : Window
    {
        [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr hWnd, int index);
        [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr hWnd, int index, int value);
        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int command);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x20;
        private const int HotkeyId = 0x4A31;
        private const uint MOD_ALT = 0x1;
        private const uint MOD_CONTROL = 0x2;
        private const uint VK_H = 0x48;

        private readonly BridgeClient bridge = new BridgeClient();
        private readonly SolidColorBrush shellBrush = new SolidColorBrush(Color.FromArgb(224, 17, 24, 39));
        private readonly TextBlock statusText;
        private readonly TextBlock conversationText;
        private readonly ScrollViewer scroll;
        private readonly TextBox inputBox;
        private readonly ComboBox sessionBox;
        private readonly Button notifyButton;
        private readonly List<Entry> entries = new List<Entry>();
        private System.Windows.Forms.NotifyIcon tray;
        private ApprovalPopup approvalPopup;
        private string currentSessionId;
        private bool clickThrough;
        private bool notifyEnabled = true;
        private bool manualSession;
        private bool suppressSessionChange;
        private double opacity = 0.88;
        private double fontSize = 12;
        private IntPtr hwnd;
        private bool hotkeyRegistered;

        private sealed class Entry
        {
            public string Role;
            public string Text = "";
            public bool Done;
        }

        private sealed class HudSettings
        {
            public double? Left { get; set; }
            public double? Top { get; set; }
            public double Width { get; set; }
            public double Height { get; set; }
            public double Opacity { get; set; }
            public double FontSize { get; set; }
            public bool ClickThrough { get; set; }
            public bool? Notify { get; set; }
        }

        private sealed class HudSessionItem
        {
            public string Id;
            public string Title;
            public string LogPath;
            public DateTime Modified;

            public string Display
            {
                get
                {
                    string title = string.IsNullOrWhiteSpace(Title) ? "未命名会话" : Title;
                    if (title.Length > 26) title = title.Substring(0, 26) + "…";
                    return title + "  ·  " + Modified.ToString("MM-dd HH:mm");
                }
            }

            public override string ToString() { return Display; }
        }

        private static string SettingsFile
        {
            get { return Path.Combine(BridgeClient.StateDirectory, "hud.json"); }
        }

        public HudWindow()
        {
            Title = "DSH 工具箱 · 悬浮窗";
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Width = 520;
            Height = 250;
            MinWidth = 360;
            MinHeight = 150;
            FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI");
            TryRestoreSettings();

            Grid grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid header = new Grid { Margin = new Thickness(0, 0, 0, 4), Background = Brushes.Transparent };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.MouseLeftButtonDown += delegate { try { DragMove(); } catch { } };
            StackPanel heading = new StackPanel { Orientation = Orientation.Horizontal };
            heading.Children.Add(new TextBlock
            {
                Text = "DSH 工具箱 · 悬浮窗",
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold,
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center
            });
            statusText = new TextBlock
            {
                Text = "连接中…",
                Foreground = new SolidColorBrush(Color.FromRgb(147, 197, 253)),
                FontSize = 11,
                Margin = new Thickness(10, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            heading.Children.Add(statusText);
            header.Children.Add(heading);

            StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal };
            notifyButton = SmallButton("通知：开", delegate { ToggleNotify(); });
            buttons.Children.Add(notifyButton);
            Button through = SmallButton("穿透", delegate { SetClickThrough(!clickThrough); });
            Button close = SmallButton("隐藏", delegate { Hide(); });
            buttons.Children.Add(through);
            buttons.Children.Add(close);
            Grid.SetColumn(buttons, 1);
            header.Children.Add(buttons);
            grid.Children.Add(header);

            sessionBox = new ComboBox
            {
                Margin = new Thickness(0, 0, 0, 6),
                Height = 26,
                FontSize = 11,
                Padding = new Thickness(6, 2, 6, 2),
                // Default WPF ComboBox paints its box light, so the text must be dark.
                Foreground = new SolidColorBrush(Color.FromRgb(17, 24, 39)),
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(209, 213, 219)),
                BorderThickness = new Thickness(1)
            };
            Style sessionItemStyle = new Style(typeof(ComboBoxItem));
            sessionItemStyle.Setters.Add(new Setter(Control.ForegroundProperty, new SolidColorBrush(Color.FromRgb(17, 24, 39))));
            sessionItemStyle.Setters.Add(new Setter(Control.BackgroundProperty, Brushes.White));
            sessionItemStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(6, 3, 6, 3)));
            sessionBox.ItemContainerStyle = sessionItemStyle;
            sessionBox.SelectionChanged += SessionChanged;
            Grid.SetRow(sessionBox, 1);
            grid.Children.Add(sessionBox);

            scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Padding = new Thickness(0, 0, 4, 0)
            };
            conversationText = new TextBlock
            {
                Foreground = new SolidColorBrush(Color.FromRgb(229, 231, 235)),
                TextWrapping = TextWrapping.Wrap,
                FontSize = fontSize,
                LineHeight = fontSize * 1.45,
                Text = "等待 DSH 输出…"
            };
            scroll.Content = conversationText;
            Grid.SetRow(scroll, 2);
            grid.Children.Add(scroll);

            inputBox = new TextBox
            {
                Margin = new Thickness(0, 8, 0, 0),
                Background = new SolidColorBrush(Color.FromArgb(36, 255, 255, 255)),
                Foreground = Brushes.White,
                CaretBrush = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromArgb(70, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(8, 5, 8, 5),
                FontSize = fontSize,
                AcceptsReturn = false
            };
            inputBox.KeyDown += InputKeyDown;
            Grid.SetRow(inputBox, 3);
            grid.Children.Add(inputBox);

            TextBlock hint = new TextBlock
            {
                Text = "Enter 发送到 DSH 当前会话 · Ctrl+Alt+H 显示/隐藏 · 托盘可切换穿透",
                Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
                FontSize = 10,
                Margin = new Thickness(0, 4, 0, 0)
            };
            Grid.SetRow(hint, 4);
            grid.Children.Add(hint);

            Border shell = new Border
            {
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(12, 8, 12, 10),
                Background = shellBrush,
                BorderBrush = new SolidColorBrush(Color.FromArgb(70, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Child = grid
            };
            Content = shell;
            ApplyOpacity();

            LoadSessions();
            UpdateNotifyButton();

            bridge.EventReceived += OnBridgeEventThread;
            bridge.ConnectionChanged += delegate { Dispatcher.BeginInvoke(new Action(UpdateStatus)); };
            bridge.Start();

            SetupTray();
            SourceInitialized += OnSourceReady;
            Closed += delegate { teardown(); };
            MouseRightButtonUp += delegate { ToggleClickThrough(); };
        }

        private static Button SmallButton(string text, Action click)
        {
            Button button = new Button
            {
                Content = text,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(191, 219, 254)),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(6, 2, 6, 2),
                Cursor = Cursors.Hand
            };
            button.Click += delegate { click(); };
            return button;
        }

        private void ApplyOpacity()
        {
            Color c = Color.FromRgb(17, 24, 39);
            shellBrush.Color = Color.FromArgb((byte)Math.Max(60, Math.Min(255, opacity * 255)), c.R, c.G, c.B);
            conversationText.FontSize = fontSize;
            conversationText.LineHeight = fontSize * 1.45;
            inputBox.FontSize = fontSize;
        }

        private static string LatestSessionId()
        {
            try
            {
                LoginSafe();
                SessionCatalog catalog = new SessionCatalog(DshExternalTools.DshEnvironment.HomeDir);
                string best = null;
                DateTime bestTime = DateTime.MinValue;
                foreach (SessionWorkspaceInfo workspace in catalog.ListWorkspaces())
                {
                    foreach (SessionConversationInfo session in catalog.ListSessions(workspace.Id, false))
                    {
                        if (session.Modified > bestTime)
                        {
                            bestTime = session.Modified;
                            best = session.Id;
                        }
                    }
                }
                return best;
            }
            catch
            {
                return null;
            }
        }

        private static void LoginSafe()
        {
        }

        private void SetupTray()
        {
            tray = new System.Windows.Forms.NotifyIcon();
            tray.Icon = System.Drawing.SystemIcons.Application;
            tray.Text = "DSH 工具箱 · 悬浮窗";
            tray.Visible = true;
            System.Windows.Forms.ContextMenuStrip menu = new System.Windows.Forms.ContextMenuStrip();
            menu.Items.Add("显示 / 隐藏悬浮窗 (Ctrl+Alt+H)", null, delegate { ToggleShow(); });
            menu.Items.Add("切换点击穿透", null, delegate { ToggleClickThrough(); });
            menu.Items.Add("退出悬浮窗", null, delegate { tray.Visible = false; Close(); });
            tray.ContextMenuStrip = menu;
            tray.DoubleClick += delegate { ToggleShow(); };
            tray.BalloonTipClicked += delegate { FocusDsh(); };
        }

        private void OnSourceReady(object sender, EventArgs e)
        {
            hwnd = new WindowInteropHelper(this).Handle;
            HwndSource source = HwndSource.FromHwnd(hwnd);
            if (source != null) source.AddHook(WndProc);
            hotkeyRegistered = RegisterHotKey(hwnd, HotkeyId, MOD_CONTROL | MOD_ALT, VK_H);
            if (clickThrough) ApplyClickThrough();
        }

        private IntPtr WndProc(IntPtr hwndValue, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 0x0312 && wParam.ToInt32() == HotkeyId)
            {
                if (clickThrough)
                {
                    SetClickThrough(false);
                    Show();
                    Activate();
                }
                else
                {
                    ToggleShow();
                }
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void ToggleShow()
        {
            if (IsVisible) Hide(); else { Show(); Activate(); }
        }

        private void ToggleClickThrough()
        {
            SetClickThrough(!clickThrough);
            try { tray.ShowBalloonTip(1500, "DSH 工具箱", clickThrough ? "点击穿透：开（Ctrl+Alt+H 恢复）" : "点击穿透：关", System.Windows.Forms.ToolTipIcon.None); } catch { }
            if (IsVisible == false && clickThrough) Show();
        }

        private void SetClickThrough(bool value)
        {
            clickThrough = value;
            ApplyClickThrough();
            SaveSettings();
        }

        private void ApplyClickThrough()
        {
            if (hwnd == IntPtr.Zero) return;
            int style = GetWindowLong(hwnd, GWL_EXSTYLE);
            style = clickThrough ? (style | WS_EX_TRANSPARENT) : (style & ~WS_EX_TRANSPARENT);
            SetWindowLong(hwnd, GWL_EXSTYLE, style);
        }

        private void InputKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                SendCurrent();
            }
        }

        private async void SendCurrent()
        {
            string text = (inputBox.Text ?? "").Trim();
            if (text.Length == 0) return;
            if (string.IsNullOrEmpty(currentSessionId))
            {
                statusText.Text = "没有可用会话（先在 DSH 里打开一个会话）";
                return;
            }
            inputBox.Text = "";
            AddEntry("你", text, true);
            string error = await bridge.SendAsync(currentSessionId, text);
            if (error != null) statusText.Text = "发送失败：" + error;
        }

        private void OnBridgeEventThread(BridgeEvent ev)
        {
            Dispatcher.BeginInvoke(new Action(delegate { OnBridgeEvent(ev); }));
        }

        private void OnBridgeEvent(BridgeEvent ev)
        {
            try
            {
                if (ev.Type == "assistant-delta")
                {
                    if (string.IsNullOrEmpty(currentSessionId)) currentSessionId = ev.SessionId;
                    if (!manualSession && !string.IsNullOrEmpty(ev.SessionId) && ev.SessionId != currentSessionId)
                    {
                        currentSessionId = ev.SessionId;
                        SelectSessionSilently(ev.SessionId);
                        entries.Clear();
                    }
                    if (ev.SessionId != currentSessionId) return;
                    Entry last = entries.Count > 0 ? entries[entries.Count - 1] : null;
                    if (last == null || last.Role != "AI" || last.Done)
                    {
                        last = new Entry { Role = "AI" };
                        entries.Add(last);
                    }
                    last.Text += ev.Text ?? "";
                    TrimEntries();
                    Render();
                }
                else if (ev.Type == "turn-end")
                {
                    if (ev.SessionId == currentSessionId && entries.Count > 0) entries[entries.Count - 1].Done = true;
                    if (notifyEnabled)
                    {
                        try { tray.ShowBalloonTip(4000, "DSH 工具箱", "任务完成", System.Windows.Forms.ToolTipIcon.Info); } catch { }
                    }
                    statusText.Text = "任务完成 · " + bridge.StatusNote;
                }
                else if (ev.Type == "approval")
                {
                    if (notifyEnabled) ShowApprovalPopup(ev);
                }
                else if (ev.Type == "approval-ended")
                {
                    if (approvalPopup != null && approvalPopup.ApprovalId == ev.ApprovalId)
                    {
                        ApprovalPopup popup = approvalPopup;
                        approvalPopup = null;
                        try { popup.Close(); } catch { }
                    }
                    statusText.Text = ev.Outcome == "delegated" ? "已交回 DSH 窗口确认" : bridge.StatusNote;
                }
                else if (ev.Type == "bridge-error")
                {
                    statusText.Text = "桥接插件错误：" + (ev.Error ?? "");
                }
            }
            catch { }
        }

        private void ShowApprovalPopup(BridgeEvent ev)
        {
            try { if (approvalPopup != null) approvalPopup.Close(); } catch { }
            approvalPopup = new ApprovalPopup(ev, delegate (string id, string outcome) { ReturnApproval(id, outcome); });
            approvalPopup.Closed += delegate { if (approvalPopup != null && approvalPopup.ApprovalId == ev.ApprovalId) approvalPopup = null; };
            approvalPopup.Show();
        }

        private async void ReturnApproval(string id, string outcome)
        {
            string error = await bridge.RespondApprovalAsync(id, outcome);
            if (error != null) statusText.Text = "授权回传失败：" + error;
        }

        private void AddEntry(string role, string text, bool done)
        {
            entries.Add(new Entry { Role = role, Text = text, Done = done });
            TrimEntries();
            Render();
        }

        private void TrimEntries()
        {
            const int keep = 8;
            while (entries.Count > keep) entries.RemoveAt(0);
        }

        private void Render()
        {
            StringBuilder builder = new StringBuilder();
            int start = Math.Max(0, entries.Count - 6);
            for (int i = start; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                string text = entry.Text ?? "";
                if (text.Length > 700) text = "…" + text.Substring(text.Length - 700);
                if (builder.Length > 0) builder.Append("\n\n");
                builder.Append(entry.Role == "AI" ? "AI： " : "你： ");
                builder.Append(text.TrimEnd());
            }
            conversationText.Text = builder.Length == 0 ? "等待 DSH 输出…" : builder.ToString();
            scroll.ScrollToEnd();
        }

        private void UpdateStatus()
        {
            statusText.Text = bridge.StatusNote;
            statusText.Foreground = bridge.Connected
                ? new SolidColorBrush(Color.FromRgb(134, 239, 172))
                : new SolidColorBrush(Color.FromRgb(252, 165, 165));
            if (bridge.Connected)
            {
                try { var sync = bridge.SetNotificationsAsync(notifyEnabled); } catch { }
            }
        }

        private void LoadSessions()
        {
            try
            {
                SessionCatalog catalog = new SessionCatalog(DshExternalTools.DshEnvironment.HomeDir);
                List<HudSessionItem> items = new List<HudSessionItem>();
                foreach (SessionWorkspaceInfo workspace in catalog.ListWorkspaces())
                {
                    foreach (SessionConversationInfo session in catalog.ListSessions(workspace.Id, true))
                    {
                        items.Add(new HudSessionItem
                        {
                            Id = session.Id,
                            Title = session.Title,
                            LogPath = session.LogPath,
                            Modified = session.Modified
                        });
                    }
                }
                items.Sort(delegate (HudSessionItem a, HudSessionItem b) { return b.Modified.CompareTo(a.Modified); });
                if (items.Count > 20) items = items.GetRange(0, 20);
                suppressSessionChange = true;
                sessionBox.ItemsSource = items;
                sessionBox.DisplayMemberPath = "Display";
                if (currentSessionId == null && items.Count > 0) currentSessionId = items[0].Id;
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].Id == currentSessionId) { sessionBox.SelectedIndex = i; break; }
                }
                suppressSessionChange = false;
                HudSessionItem selected = sessionBox.SelectedItem as HudSessionItem;
                if (selected != null) ShowSession(selected.LogPath);
            }
            catch { }
        }

        private void SelectSessionSilently(string sessionId)
        {
            System.Collections.IEnumerable list = sessionBox.ItemsSource as System.Collections.IEnumerable;
            if (list == null) return;
            int index = 0;
            foreach (object item in list)
            {
                HudSessionItem hud = item as HudSessionItem;
                if (hud != null && hud.Id == sessionId)
                {
                    suppressSessionChange = true;
                    sessionBox.SelectedIndex = index;
                    suppressSessionChange = false;
                    return;
                }
                index++;
            }
        }

        private void SessionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (suppressSessionChange) return;
            HudSessionItem item = sessionBox.SelectedItem as HudSessionItem;
            if (item == null) return;
            manualSession = true;
            currentSessionId = item.Id;
            ShowSession(item.LogPath);
        }

        private void ShowSession(string logPath)
        {
            entries.Clear();
            if (!string.IsNullOrEmpty(logPath))
            {
                foreach (SessionMessage message in SessionRepairService.ReadRecentMessages(logPath, 8))
                {
                    entries.Add(new Entry
                    {
                        Role = message.Role == "AI" ? "AI" : "你",
                        Text = message.Text ?? "",
                        Done = true
                    });
                }
            }
            TrimEntries();
            Render();
        }

        private void UpdateNotifyButton()
        {
            if (notifyButton != null) notifyButton.Content = notifyEnabled ? "通知：开" : "通知：关";
        }

        private async void ToggleNotify()
        {
            notifyEnabled = !notifyEnabled;
            UpdateNotifyButton();
            SaveSettings();
            string error = await bridge.SetNotificationsAsync(notifyEnabled);
            if (error != null) statusText.Text = "通知开关未送达桥接插件：" + error;
        }

        private static void FocusDsh()
        {
            try
            {
                foreach (System.Diagnostics.Process process in System.Diagnostics.Process.GetProcessesByName("DeepSeek Harness"))
                {
                    if (process.MainWindowHandle == IntPtr.Zero) continue;
                    ShowWindow(process.MainWindowHandle, 9);
                    SetForegroundWindow(process.MainWindowHandle);
                    break;
                }
            }
            catch { }
        }

        private void TryRestoreSettings()
        {
            try
            {
                if (!File.Exists(SettingsFile)) return;
                HudSettings settings = JsonSerializer.Deserialize<HudSettings>(File.ReadAllText(SettingsFile, Encoding.UTF8));
                if (settings == null) return;
                if (settings.Width >= MinWidth) Width = settings.Width;
                if (settings.Height >= MinHeight) Height = settings.Height;
                if (settings.Left.HasValue && settings.Top.HasValue)
                {
                    double left = settings.Left.Value;
                    double top = settings.Top.Value;
                    if (left > SystemParameters.VirtualScreenLeft - Width && left < SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth)
                    {
                        Left = left;
                        Top = top;
                        WindowStartupLocation = WindowStartupLocation.Manual;
                    }
                }
                if (settings.Opacity >= 0.3 && settings.Opacity <= 1) opacity = settings.Opacity;
                if (settings.FontSize >= 10 && settings.FontSize <= 20) fontSize = settings.FontSize;
                clickThrough = settings.ClickThrough;
                if (settings.Notify.HasValue) notifyEnabled = settings.Notify.Value;
            }
            catch { }
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(BridgeClient.StateDirectory);
                HudSettings settings = new HudSettings
                {
                    Left = Left,
                    Top = Top,
                    Width = Width,
                    Height = Height,
                    Opacity = opacity,
                    FontSize = fontSize,
                    ClickThrough = clickThrough,
                    Notify = notifyEnabled
                };
                File.WriteAllText(SettingsFile, JsonSerializer.Serialize(settings), Encoding.UTF8);
            }
            catch { }
        }

        private void teardown()
        {
            SaveSettings();
            try { if (hotkeyRegistered && hwnd != IntPtr.Zero) UnregisterHotKey(hwnd, HotkeyId); } catch { }
            try { if (tray != null) { tray.Visible = false; tray.Dispose(); } } catch { }
            try { if (approvalPopup != null) approvalPopup.Close(); } catch { }
            try { bridge.Dispose(); } catch { }
        }
    }

    /// <summary>Small always-on-top confirmation card for approval/request.</summary>
    public class ApprovalPopup : Window
    {
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private readonly TextBlock countdown = new TextBlock();
        private readonly long expiresAt;
        public string ApprovalId { get; private set; }

        public ApprovalPopup(BridgeEvent ev, Action<string, string> respond)
        {
            ApprovalId = ev.ApprovalId ?? "";
            expiresAt = ev.ExpiresAt;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            SizeToContent = SizeToContent.Height;
            Width = 420;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = SystemParameters.WorkArea.Right - 440;
            Top = SystemParameters.WorkArea.Bottom - 190;
            FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI");

            StackPanel body = new StackPanel();
            body.Children.Add(new TextBlock
            {
                Text = "需要授权",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White
            });
            body.Children.Add(new TextBlock
            {
                Text = string.IsNullOrEmpty(ev.ToolName) ? "操作" : ev.ToolName,
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(191, 219, 254)),
                Margin = new Thickness(0, 4, 0, 2)
            });
            string reason = ev.Reason ?? "";
            if (reason.Length > 400) reason = reason.Substring(0, 400) + "…";
            body.Children.Add(new TextBlock
            {
                Text = string.IsNullOrEmpty(reason) ? "（无描述）" : reason,
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(229, 231, 235)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 6)
            });

            StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 4) };
            buttons.Children.Add(ActionButton("允许", Color.FromRgb(22, 101, 52), delegate { respond(ApprovalId, "allowed-once"); Close(); }));
            buttons.Children.Add(ActionButton("拒绝", Color.FromRgb(153, 27, 27), delegate { respond(ApprovalId, "rejected"); Close(); }));
            buttons.Children.Add(ActionButton("打开 DSH", Color.FromRgb(51, 65, 85), delegate { BringDsh(); }));
            body.Children.Add(buttons);

            countdown.Text = "";
            countdown.FontSize = 11;
            countdown.Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184));
            body.Children.Add(countdown);

            Border shell = new Border
            {
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 12, 14, 12),
                Background = new SolidColorBrush(Color.FromArgb(246, 17, 24, 39)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(96, 165, 250)),
                BorderThickness = new Thickness(1),
                Child = body
            };
            Content = shell;

            timer.Interval = TimeSpan.FromMilliseconds(250);
            timer.Tick += delegate { UpdateCountdown(); };
            timer.Start();
            Closed += delegate { timer.Stop(); };
            UpdateCountdown();
        }

        private static Button ActionButton(string text, Color background, Action click)
        {
            Button button = new Button
            {
                Content = text,
                Margin = new Thickness(0, 0, 8, 0),
                Padding = new Thickness(12, 4, 12, 4),
                Background = new SolidColorBrush(background),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                FontSize = 12
            };
            button.Click += delegate { click(); };
            return button;
        }

        private void UpdateCountdown()
        {
            if (expiresAt <= 0) { countdown.Text = ""; return; }
            double remain = (expiresAt - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 1000.0;
            if (remain > 0) countdown.Text = Math.Ceiling(remain).ToString(CultureInfo.InvariantCulture) + " 秒内未处理将交回 DSH 窗口";
            else countdown.Text = "已交回 DSH 窗口，请在 DSH 中确认";
        }

        private static void BringDsh()
        {
            try
            {
                foreach (System.Diagnostics.Process process in System.Diagnostics.Process.GetProcessesByName("DeepSeek Harness"))
                {
                    if (process.MainWindowHandle == IntPtr.Zero) continue;
                    ShowWindow(process.MainWindowHandle, 9);
                    SetForegroundWindow(process.MainWindowHandle);
                    break;
                }
            }
            catch { }
        }

        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hWnd, int command);
    }
}
