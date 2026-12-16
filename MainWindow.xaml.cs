using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Interop;
using DshExternalTools;

namespace WpfShell
{
    public partial class MainWindow : Window
    {
        private MainForm controller;
        private string activeId = "home";

        public MainWindow()
        {
            InitializeComponent();
            MainForm.SuppressStartupDialogs = true;
            controller = new MainForm();
            ApplyWallpaper();
            SetupWallpaperMenu();
            SourceInitialized += MainWindow_SourceInitialized;

            Loaded += delegate
            {
                FitContent();
                string start = "home";
                foreach (string arg in Environment.GetCommandLineArgs())
                    if (arg.StartsWith("--page=", StringComparison.OrdinalIgnoreCase)) start = arg.Substring(7);
                if (string.IsNullOrEmpty(start) || start == "home") { SetActive("home"); RefreshHome(); }
                else OpenModule(start);
                StartBridgePill();
                try { AttachDropTarget("Loaded"); } catch (Exception error) { DropLog("Loaded attach exception: " + error); }
            };
            SizeChanged += delegate { FitContent(); };
        }

        private void FitContent()
        {
            double width = Math.Max(720, ActualWidth - 220 - 48);
            HomeView.Width = width;
            ModuleView.Width = width;
            if (StatsGrid != null) StatsGrid.Width = width;
            if (ToolsGrid != null) ToolsGrid.Width = width;
        }

        private string S(string key)
        {
            object value = TryFindResource(key);
            return value == null ? key : value.ToString();
        }

        private void RefreshHome()
        {
            try
            {
                controller.RefreshState();
                ProfileSnapshot snapshot = controller.Snapshot;
                if (snapshot == null)
                {
                    StatDshValue.Text = "—";
                    StatBackupValue.Text = "—";
                    StatSafetyValue.Text = "—";
                    return;
                }

                StatDshValue.Text = L.IsEnglish ? snapshot.DshProcessCount.ToString() : snapshot.DshProcessCount + " 个";
                StatBackupValue.Text = L.IsEnglish ? snapshot.BackupCount.ToString() : snapshot.BackupCount + " 份";
                StatSafetyValue.Text = snapshot.SafeMode ? S("StatSafeOn") : S("StatNormal");
                FooterProfile.Text = "profile: " + (controller.Store == null ? "—" : controller.Store.ProfileDir);
                FooterDsh.Text = "DSH: " + (DshEnvironment.InstalledVersion ?? "—");
            }
            catch
            {
                StatDshValue.Text = "—";
                StatBackupValue.Text = "—";
                StatSafetyValue.Text = "—";
            }
        }

        private void ForceWrite_Changed(object sender, RoutedEventArgs e)
        {
            controller.SetForceWrite(ForceWriteCheck.IsChecked == true);
        }

        private void SetActive(string id)
        {
            activeId = id;
            foreach (Button button in FindVisualChildren<Button>(this))
            {
                if (button.Style != FindResource("NavButtonStyle")) continue;
                bool active = id != null && id.Equals(button.Tag as string);
                button.Background = active
                    ? new SolidColorBrush(Color.FromRgb(234, 240, 255))
                    : Brushes.Transparent;
                foreach (TextBlock text in FindVisualChildren<TextBlock>(button))
                {
                    text.Foreground = active
                        ? new SolidColorBrush(Color.FromRgb(37, 99, 235))
                        : new SolidColorBrush(Color.FromRgb(17, 24, 39));
                    text.FontWeight = active ? FontWeights.SemiBold : FontWeights.Normal;
                }
            }
        }

        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) yield break;
            for (int index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, index);
                T typed = child as T;
                if (typed != null) yield return typed;
                foreach (T nested in FindVisualChildren<T>(child)) yield return nested;
            }
        }

        private void ShowHome()
        {
            PageHost.Content = null;
            ModuleView.Visibility = Visibility.Collapsed;
            HomeView.Visibility = Visibility.Visible;
            controller.ShowHome();
            SetActive("home");
            RefreshHome();
        }

        private void OpenModule(string id)
        {
            try
            {
                string title;
                string description;
                PageHost.Content = PageFactory.Create(id, controller, delegate { OpenModule(id); }, out title, out description);
                ModuleTitle.Text = title;
                ModuleDescription.Text = description;
                HomeView.Visibility = Visibility.Collapsed;
                ModuleView.Visibility = Visibility.Visible;
                SetActive(id);
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.ToString(), "Module failed to load", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            string id = button == null ? "home" : button.Tag as string;
            if (string.IsNullOrEmpty(id) || id == "home") ShowHome();
            else OpenModule(id);
        }

        private void Module_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            string id = button == null ? string.Empty : button.Tag as string;
            if (!string.IsNullOrEmpty(id)) OpenModule(id);
        }

        private void Link_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            }
            catch { }
            e.Handled = true;
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            ShowHome();
        }

        private string CurrentProfile()
        {
            return (controller.Store == null || string.IsNullOrEmpty(controller.Store.ProfileDir))
                ? BridgeInstaller.DefaultProfile : controller.Store.ProfileDir;
        }

        private DispatcherTimer bridgeTimer;

        private SettingsWindow settingsWindow;

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            if (settingsWindow == null || !settingsWindow.IsLoaded)
            {
                settingsWindow = new SettingsWindow(
                    delegate { ReloadForLanguage(); },
                    delegate { OpenModule("about"); });
                settingsWindow.Closed += delegate { settingsWindow = null; };
                settingsWindow.Show();
            }
            else
            {
                settingsWindow.Activate();
            }
        }

        private void StartBridgePill()
        {
            if (bridgeTimer != null) return;
            bridgeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            bridgeTimer.Tick += async delegate { await RefreshBridgePill(); };
            bridgeTimer.Start();
            _ = RefreshBridgePill();
        }

        private async Task RefreshBridgePill()
        {
            try
            {
                BridgeState state = await BridgeProbe.CheckAsync(CurrentProfile());
                if (state == BridgeState.Running)
                {
                    BridgeDot.Fill = new SolidColorBrush(Color.FromRgb(34, 197, 94));
                    BridgePill.Background = new SolidColorBrush(Color.FromRgb(230, 244, 234));
                    BridgePill.BorderBrush = new SolidColorBrush(Color.FromRgb(191, 227, 203));
                    BridgePillText.Foreground = new SolidColorBrush(Color.FromRgb(22, 101, 52));
                    BridgePillText.Text = "桥接插件：运行中";
                }
                else if (state == BridgeState.Stopped)
                {
                    BridgeDot.Fill = new SolidColorBrush(Color.FromRgb(239, 68, 68));
                    BridgePill.Background = new SolidColorBrush(Color.FromRgb(254, 226, 226));
                    BridgePill.BorderBrush = new SolidColorBrush(Color.FromRgb(254, 202, 202));
                    BridgePillText.Foreground = new SolidColorBrush(Color.FromRgb(153, 27, 27));
                    BridgePillText.Text = "桥接插件：未运行";
                }
                else
                {
                    BridgeDot.Fill = new SolidColorBrush(Color.FromRgb(156, 163, 175));
                    BridgePill.Background = new SolidColorBrush(Color.FromRgb(243, 244, 246));
                    BridgePill.BorderBrush = new SolidColorBrush(Color.FromRgb(209, 213, 219));
                    BridgePillText.Foreground = new SolidColorBrush(Color.FromRgb(55, 65, 81));
                    BridgePillText.Text = "桥接插件：未安装";
                }
                BridgeHint.Visibility = state == BridgeState.NotInstalled ? Visibility.Visible : Visibility.Collapsed;
            }
            catch { }
        }

        private void ReloadForLanguage()
        {
            string current = activeId;
            PageHost.Content = null;
            controller = new MainForm();
            FitContent();
            if (string.IsNullOrEmpty(current) || current == "home")
            {
                HomeView.Visibility = Visibility.Visible;
                ModuleView.Visibility = Visibility.Collapsed;
                SetActive("home");
                RefreshHome();
            }
            else
            {
                OpenModule(current);
            }
        }

        // ---- wallpaper easter egg: drop an image on the home page ---------------------

        private static readonly string[] WallpaperExtensions = { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff" };

        private static string WallpaperDirectory
        {
            get { return BridgeClient.StateDirectory; }
        }

        private static string FindWallpaperFile()
        {
            try
            {
                foreach (string ext in WallpaperExtensions)
                {
                    string path = System.IO.Path.Combine(WallpaperDirectory, "wallpaper" + ext);
                    if (System.IO.File.Exists(path)) return path;
                }
            }
            catch { }
            return null;
        }

        private void ApplyWallpaper()
        {
            try
            {
                string path = FindWallpaperFile();
                if (path == null)
                {
                    WallpaperImage.Source = null;
                    WallpaperImage.Visibility = Visibility.Collapsed;
                    WallpaperVeil.Visibility = Visibility.Collapsed;
                    return;
                }
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(path);
                bitmap.EndInit();
                bitmap.Freeze();
                WallpaperImage.Source = bitmap;
                WallpaperImage.Visibility = Visibility.Visible;
                WallpaperVeil.Visibility = Visibility.Visible;
            }
            catch
            {
                WallpaperImage.Source = null;
                WallpaperImage.Visibility = Visibility.Collapsed;
                WallpaperVeil.Visibility = Visibility.Collapsed;
            }
        }

        private void SetupWallpaperMenu()
        {
            MenuItem removeWallpaper = new MenuItem { Header = "移除壁纸" };
            removeWallpaper.Click += delegate
            {
                try
                {
                    foreach (string old in System.IO.Directory.GetFiles(WallpaperDirectory, "wallpaper.*")) System.IO.File.Delete(old);
                }
                catch { }
                ApplyWallpaper();
            };
            MenuItem chooseWallpaper = new MenuItem { Header = "选择壁纸图片…" };
            chooseWallpaper.Click += delegate
            {
                Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "选择壁纸图片",
                    Filter = "图片|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|所有文件|*.*"
                };
                if (dialog.ShowDialog(this) == true) ApplyWallpaperFile(dialog.FileName);
            };
            ContextMenu menu = new ContextMenu();
            menu.Items.Add(chooseWallpaper);
            menu.Items.Add(removeWallpaper);
            menu.Items.Add(new MenuItem { Header = "也可以把图片拖到主页设为壁纸", IsEnabled = false });
            menu.Opened += delegate { removeWallpaper.IsEnabled = FindWallpaperFile() != null; };
            HomeView.ContextMenu = menu;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern void DragAcceptFiles(IntPtr hWnd, bool fAccept);
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint DragQueryFile(IntPtr hDrop, uint iFile, StringBuilder lpszFile, uint cch);
        [DllImport("shell32.dll")]
        private static extern void DragFinish(IntPtr hDrop);
        [DllImport("user32.dll")]
        private static extern bool ChangeWindowMessageFilterEx(IntPtr hwnd, uint msg, uint action, IntPtr pChangeFilterStruct);
        [DllImport("user32.dll")]
        private static extern bool ChangeWindowMessageFilter(uint msg, uint flags);

        private const uint WM_DROPFILES = 0x0233;
        private const uint WM_COPYDATA_MSG = 0x004A;
        private const uint WM_COPYGLOBALDATA_MSG = 0x0049;
        private const uint MSGFLT_ALLOW = 1;
        private bool dropHookAdded;

        private static void DropLog(string line)
        {
            try
            {
                System.IO.Directory.CreateDirectory(BridgeClient.StateDirectory);
                System.IO.File.AppendAllText(System.IO.Path.Combine(BridgeClient.StateDirectory, "drop.log"),
                    DateTime.Now.ToString("HH:mm:ss") + " " + line + "\n");
            }
            catch { }
        }

        /// <summary>
        /// The EXE runs elevated (highestAvailable), so OLE drag-drop from a non-elevated Explorer is
        /// blocked by UIPI. Accept the shell's WM_DROPFILES instead and allow that message through.
        /// </summary>
        private void MainWindow_SourceInitialized(object sender, EventArgs e)
        {
            try
            {
                AttachDropTarget("SourceInitialized");
            }
            catch (Exception error) { DropLog("SourceInitialized exception: " + error); }
        }

        private void AttachDropTarget(string where)
        {
            IntPtr handle = new WindowInteropHelper(this).Handle;
            DragAcceptFiles(handle, true);
            bool a = ChangeWindowMessageFilterEx(handle, WM_DROPFILES, MSGFLT_ALLOW, IntPtr.Zero);
            bool b = ChangeWindowMessageFilterEx(handle, WM_COPYDATA_MSG, MSGFLT_ALLOW, IntPtr.Zero);
            bool c = ChangeWindowMessageFilterEx(handle, WM_COPYGLOBALDATA_MSG, MSGFLT_ALLOW, IntPtr.Zero);
            bool d = ChangeWindowMessageFilter(WM_DROPFILES, MSGFLT_ALLOW);
            bool e2 = ChangeWindowMessageFilter(WM_COPYDATA_MSG, MSGFLT_ALLOW);
            bool f = ChangeWindowMessageFilter(WM_COPYGLOBALDATA_MSG, MSGFLT_ALLOW);
            if (!dropHookAdded)
            {
                HwndSource source = HwndSource.FromHwnd(handle);
                if (source != null) { source.AddHook(WndProc); dropHookAdded = true; }
            }
            DropLog("attach(" + where + ") hwnd=0x" + handle.ToInt64().ToString("X") + " ex=[" + a + "," + b + "," + c + "] old=[" + d + "," + e2 + "," + f + "]");
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == (int)WM_DROPFILES)
            {
                handled = true;
                try
                {
                    IntPtr hDrop = wParam;
                    uint count = DragQueryFile(hDrop, 0xFFFFFFFF, null, 0);
                    DropLog("WM_DROPFILES count=" + count);
                    for (uint i = 0; i < count; i++)
                    {
                        uint length = DragQueryFile(hDrop, i, null, 0);
                        if (length == 0) continue;
                        StringBuilder builder = new StringBuilder((int)length + 2);
                        DragQueryFile(hDrop, i, builder, (uint)builder.Capacity);
                        string file = builder.ToString();
                        DropLog("  dropped: " + file);
                        string ext = System.IO.Path.GetExtension(file).ToLowerInvariant();
                        if (Array.IndexOf(WallpaperExtensions, ext) >= 0)
                        {
                            ApplyWallpaperFile(file);
                            break;
                        }
                    }
                    DragFinish(hDrop);
                }
                catch (Exception error) { DropLog("WM_DROPFILES exception: " + error); }
            }
            return IntPtr.Zero;
        }

        private void ApplyWallpaperFile(string file)
        {
            try
            {
                string ext = System.IO.Path.GetExtension(file).ToLowerInvariant();
                System.IO.Directory.CreateDirectory(WallpaperDirectory);
                foreach (string old in System.IO.Directory.GetFiles(WallpaperDirectory, "wallpaper.*")) System.IO.File.Delete(old);
                System.IO.File.Copy(file, System.IO.Path.Combine(WallpaperDirectory, "wallpaper" + ext), true);
                ApplyWallpaper();
                ToastWindow.ShowToast("壁纸已更换", "拖入图片可更换；在主页右键可移除壁纸。", null);
            }
            catch (Exception error)
            {
                MessageBox.Show(this, "壁纸设置失败：" + error.Message, "DSH 工具箱", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
