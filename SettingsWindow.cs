using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfShell
{
    /// <summary>Toolbox-side settings for the HUD: notifications, opacity, font size, click-through.</summary>
    public class SettingsWindow : Window
    {
        private bool loading = true;
        private readonly CheckBox notifyBox;
        private readonly CheckBox throughBox;
        private readonly Slider opacitySlider;
        private readonly TextBlock opacityValue;
        private readonly Slider fontSlider;
        private readonly TextBlock fontValue;

        public SettingsWindow()
        {
            Title = "DSH 工具箱 · 设置";
            Width = 520;
            Height = 640;
            MinWidth = 420;
            MinHeight = 400;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ShowInTaskbar = false;
            Background = new SolidColorBrush(Color.FromRgb(245, 246, 248));
            FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI");

            HudPrefs prefs = HudPrefs.Load();

            StackPanel root = new StackPanel { Margin = new Thickness(22, 18, 22, 18) };
            root.Children.Add(new TextBlock
            {
                Text = "设置",
                FontSize = 20,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(17, 24, 39))
            });
            root.Children.Add(new TextBlock
            {
                Text = "悬浮窗 HUD 的偏好设置；修改后立即生效，保存在本机。",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                Margin = new Thickness(0, 4, 0, 16)
            });

            notifyBox = new CheckBox
            {
                Content = "通知：等待授权 / 任务完成时提醒（悬浮窗确认条 + 托盘气泡）",
                IsChecked = prefs.Notify,
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 16)
            };
            notifyBox.Checked += delegate { SaveFlag(); };
            notifyBox.Unchecked += delegate { SaveFlag(); };
            root.Children.Add(notifyBox);

            root.Children.Add(Label("悬浮窗内容详细度"));
            ComboBox detailBox = new ComboBox
            {
                Height = 30,
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 14),
                VerticalContentAlignment = VerticalAlignment.Center
            };
            detailBox.Items.Add("简洁 — 只看对话（你 / AI）");
            detailBox.Items.Add("标准 — 加思考与工具名");
            detailBox.Items.Add("详细 — 加工具参数与结果");
            detailBox.SelectedIndex = Math.Max(0, Math.Min(2, prefs.Detail));
            detailBox.SelectionChanged += delegate
            {
                if (loading) return;
                HudPrefs p = HudPrefs.Load();
                p.Detail = detailBox.SelectedIndex;
                p.Save();
            };
            root.Children.Add(detailBox);

            root.Children.Add(Label("悬浮窗外观"));
            FrameworkElement MakeColorRow(string caption, string current, string[] names, string[] hexes, Action<string> apply)
            {
                StackPanel panel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
                panel.Children.Add(new TextBlock
                {
                    Text = caption,
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.FromRgb(55, 65, 81)),
                    Margin = new Thickness(0, 0, 0, 3)
                });
                StackPanel row = new StackPanel { Orientation = Orientation.Horizontal };
                ComboBox presets = new ComboBox { Width = 176, Height = 26, FontSize = 11, VerticalContentAlignment = VerticalAlignment.Center };
                for (int i = 0; i < hexes.Length; i++) presets.Items.Add((i < names.Length ? names[i] + "  " : "") + hexes[i]);
                int index = Array.FindIndex(hexes, delegate (string h) { return string.Equals(h, current, StringComparison.OrdinalIgnoreCase); });
                if (index >= 0) presets.SelectedIndex = index;
                TextBox hexBox = new TextBox { Width = 96, Height = 26, FontSize = 11, Margin = new Thickness(8, 0, 0, 0), Text = current };
                presets.SelectionChanged += delegate
                {
                    if (loading || presets.SelectedIndex < 0) return;
                    hexBox.Text = hexes[presets.SelectedIndex];
                };
                hexBox.TextChanged += delegate
                {
                    if (loading) return;
                    string normalized = HudColors.Normalize(hexBox.Text);
                    if (normalized != null) apply(normalized);
                };
                row.Children.Add(presets);
                row.Children.Add(hexBox);
                panel.Children.Add(row);
                return panel;
            }

            root.Children.Add(MakeColorRow("字体颜色（下拉预设，或直接输入 #RRGGBB）", prefs.TextColor,
                new string[] { "浅灰", "白色", "浅蓝", "浅绿", "浅黄", "粉色", "橙色", "紫色" },
                new string[] { "#E5E7EB", "#FFFFFF", "#BFDBFE", "#BBF7D0", "#FDE68A", "#FBCFE8", "#FDBA74", "#C4B5FD" },
                delegate (string hex) { HudPrefs p = HudPrefs.Load(); p.TextColor = hex; p.Save(); }));
            root.Children.Add(MakeColorRow("背景颜色（下拉预设，或直接输入 #RRGGBB）", prefs.BackgroundColor,
                new string[] { "深蓝", "黑色", "深紫", "深绿", "深灰", "深棕", "藏青", "暗紫" },
                new string[] { "#111827", "#000000", "#1E1B4B", "#052E16", "#1F2937", "#3B2A20", "#0F172A", "#3B0764" },
                delegate (string hex) { HudPrefs p = HudPrefs.Load(); p.BackgroundColor = hex; p.Save(); }));

            CheckBox transparentBox = new CheckBox
            {
                Content = "透明背景（不显示底色，只显示文字）",
                IsChecked = prefs.TransparentBackground,
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 12)
            };
            transparentBox.Checked += delegate
            {
                if (loading) return;
                HudPrefs p = HudPrefs.Load();
                p.TransparentBackground = transparentBox.IsChecked == true;
                p.Save();
            };
            transparentBox.Unchecked += delegate
            {
                if (loading) return;
                HudPrefs p = HudPrefs.Load();
                p.TransparentBackground = transparentBox.IsChecked == true;
                p.Save();
            };
            root.Children.Add(transparentBox);

            root.Children.Add(Label("文字深浅（相对背景，100% 为原色）"));
            Grid depthRow = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            depthRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            depthRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Slider depthSlider = new Slider { Minimum = 20, Maximum = 100, Value = Math.Max(20, Math.Min(100, prefs.TextDepth)), VerticalAlignment = VerticalAlignment.Center };
            TextBlock depthValue = new TextBlock { Width = 42, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.FromRgb(55, 65, 81)), FontSize = 11 };
            depthSlider.ValueChanged += delegate
            {
                depthValue.Text = Math.Round(depthSlider.Value) + "%";
                if (loading) return;
                HudPrefs p = HudPrefs.Load();
                p.TextDepth = (int)Math.Round(depthSlider.Value);
                p.Save();
            };
            depthRow.Children.Add(depthSlider);
            Grid.SetColumn(depthValue, 1);
            depthRow.Children.Add(depthValue);
            root.Children.Add(depthRow);
            depthValue.Text = Math.Round(depthSlider.Value) + "%";

            root.Children.Add(Label("悬浮窗透明度"));
            Grid opacityRow = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            opacityRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            opacityRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            opacitySlider = new Slider { Minimum = 30, Maximum = 100, Value = Math.Max(30, Math.Min(100, prefs.Opacity * 100)), VerticalAlignment = VerticalAlignment.Center };
            opacityValue = new TextBlock { Width = 42, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.FromRgb(55, 65, 81)), FontSize = 11 };
            opacitySlider.ValueChanged += delegate { opacityValue.Text = Math.Round(opacitySlider.Value) + "%"; SaveOpacity(); };
            opacityRow.Children.Add(opacitySlider);
            Grid.SetColumn(opacityValue, 1);
            opacityRow.Children.Add(opacityValue);
            root.Children.Add(opacityRow);
            opacityValue.Text = Math.Round(opacitySlider.Value) + "%";

            root.Children.Add(Label("悬浮窗字号"));
            Grid fontRow = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            fontRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            fontRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            fontSlider = new Slider { Minimum = 10, Maximum = 20, Value = Math.Max(10, Math.Min(20, prefs.FontSize)), IsSnapToTickEnabled = true, TickFrequency = 1, VerticalAlignment = VerticalAlignment.Center };
            fontValue = new TextBlock { Width = 42, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Foreground = new SolidColorBrush(Color.FromRgb(55, 65, 81)), FontSize = 11 };
            fontSlider.ValueChanged += delegate { fontValue.Text = Math.Round(fontSlider.Value) + " px"; SaveFont(); };
            fontRow.Children.Add(fontSlider);
            Grid.SetColumn(fontValue, 1);
            fontRow.Children.Add(fontValue);
            root.Children.Add(fontRow);
            fontValue.Text = Math.Round(fontSlider.Value) + " px";

            throughBox = new CheckBox
            {
                Content = "悬浮窗点击穿透（只看不挡鼠标；用「显示/隐藏」快捷键恢复）",
                IsChecked = prefs.ClickThrough,
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 8)
            };
            throughBox.Checked += delegate { SaveThrough(); };
            throughBox.Unchecked += delegate { SaveThrough(); };
            root.Children.Add(throughBox);

            root.Children.Add(new TextBlock
            {
                Text = "悬浮窗大小：直接拖动窗口边缘调整，位置和大小会自动记住。",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 16)
            });

            root.Children.Add(Label("悬浮窗快捷键"));
            root.Children.Add(new TextBlock
            {
                Text = "全局生效；改完立即应用。若与其它程序冲突会注册失败。",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 8)
            });
            foreach (HotkeyInfo info in HudHotkeys.All)
            {
                HotkeySpec spec = HudHotkeys.Resolve(prefs, info);
                Grid row = new Grid { Margin = new Thickness(0, 0, 0, 5) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(92) });
                row.Children.Add(new TextBlock
                {
                    Text = info.Label,
                    FontSize = 11,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = new SolidColorBrush(Color.FromRgb(31, 41, 55))
                });
                ComboBox modBox = new ComboBox
                {
                    Height = 26,
                    FontSize = 11,
                    Margin = new Thickness(4, 0, 4, 0),
                    VerticalContentAlignment = VerticalAlignment.Center
                };
                foreach (var option in HudHotkeys.ModifierOptions) modBox.Items.Add(option.text);
                int modIndex = 0;
                for (int i = 0; i < HudHotkeys.ModifierOptions.Length; i++)
                    if (HudHotkeys.ModifierOptions[i].mods == spec.Mods) { modIndex = i; break; }
                modBox.SelectedIndex = modIndex;
                ComboBox keyBox = new ComboBox
                {
                    Height = 26,
                    FontSize = 11,
                    VerticalContentAlignment = VerticalAlignment.Center
                };
                foreach (int code in HudHotkeys.KeyCodes) keyBox.Items.Add(HudHotkeys.KeyName(code));
                int keyIndex = Array.IndexOf(HudHotkeys.KeyCodes, spec.Key);
                keyBox.SelectedIndex = keyIndex >= 0 ? keyIndex : 0;
                Grid.SetColumn(modBox, 1);
                row.Children.Add(modBox);
                Grid.SetColumn(keyBox, 2);
                row.Children.Add(keyBox);
                modBox.SelectionChanged += delegate { SaveHotkey(info, modBox, keyBox); };
                keyBox.SelectionChanged += delegate { SaveHotkey(info, modBox, keyBox); };
                root.Children.Add(row);
            }

            Content = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = root
            };
            loading = false;
        }

        private void SaveHotkey(HotkeyInfo info, ComboBox modBox, ComboBox keyBox)
        {
            if (loading) return;
            int modIndex = modBox.SelectedIndex;
            int keyIndex = keyBox.SelectedIndex;
            if (modIndex < 0 || keyIndex < 0 || keyIndex >= HudHotkeys.KeyCodes.Length) return;
            HudPrefs prefs = HudPrefs.Load();
            HudHotkeys.Set(prefs, info.Id, HudHotkeys.ModifierOptions[modIndex].mods, HudHotkeys.KeyCodes[keyIndex]);
            prefs.Save();
        }

        private static TextBlock Label(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(31, 41, 55)),
                Margin = new Thickness(0, 0, 0, 4)
            };
        }

        private void SaveFlag()
        {
            if (loading) return;
            HudPrefs prefs = HudPrefs.Load();
            prefs.Notify = notifyBox.IsChecked == true;
            prefs.Save();
        }

        private void SaveOpacity()
        {
            if (loading) return;
            HudPrefs prefs = HudPrefs.Load();
            prefs.Opacity = opacitySlider.Value / 100.0;
            prefs.Save();
        }

        private void SaveFont()
        {
            if (loading) return;
            HudPrefs prefs = HudPrefs.Load();
            prefs.FontSize = Math.Round(fontSlider.Value);
            prefs.Save();
        }

        private void SaveThrough()
        {
            if (loading) return;
            HudPrefs prefs = HudPrefs.Load();
            prefs.ClickThrough = throughBox.IsChecked == true;
            prefs.Save();
        }
    }
}
