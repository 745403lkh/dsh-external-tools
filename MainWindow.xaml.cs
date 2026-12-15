using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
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
            UpdateLanguageButton();

            Loaded += delegate
            {
                FitContent();
                string start = "home";
                foreach (string arg in Environment.GetCommandLineArgs())
                    if (arg.StartsWith("--page=", StringComparison.OrdinalIgnoreCase)) start = arg.Substring(7);
                if (string.IsNullOrEmpty(start) || start == "home") { SetActive("home"); RefreshHome(); }
                else OpenModule(start);
                StartBridgePill();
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

        private void About_Click(object sender, RoutedEventArgs e)
        {
            OpenModule("about");
        }

        private async void Hud_Click(object sender, RoutedEventArgs e)
        {
            // The HUD only works with the bridge plugin: tell a not-installed user how to get it.
            BridgeState state = await BridgeProbe.CheckAsync(CurrentProfile());
            if (state != BridgeState.Running)
            {
                string body = state == BridgeState.NotInstalled
                    ? "请安装或开启桥接插件。\n\n在插件安装输入 dsh-toolbox-bridge 即可安装桥接插件。\n安装后重启 DSH，并确认插件开关已打开。"
                    : "请安装或开启桥接插件。\n\n桥接插件已安装但没有运行：请确认 DSH 已启动、插件开关已打开，然后重试。";
                MessageBox.Show(this, body, "DSH 工具箱", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            HudWindow.ShowOrActivate();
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
                settingsWindow = new SettingsWindow();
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

        private void UpdateLanguageButton()
        {
            string mode = L.Mode == L.LanguageMode.Chinese
                ? S("LanguageChinese")
                : (L.Mode == L.LanguageMode.English ? S("LanguageEnglish") : S("LanguageSystem"));
            LanguageButton.Content = S("Language") + ": " + mode;
        }

        private void Language_Click(object sender, RoutedEventArgs e)
        {
            if (L.Mode == L.LanguageMode.System) L.SetMode(L.LanguageMode.Chinese);
            else if (L.Mode == L.LanguageMode.Chinese) L.SetMode(L.LanguageMode.English);
            else L.SetMode(L.LanguageMode.System);

            App.ApplyLanguageDictionary();
            ReloadForLanguage();
            UpdateLanguageButton();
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
    }
}
