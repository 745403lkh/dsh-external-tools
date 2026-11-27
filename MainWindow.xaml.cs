using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DshExternalTools;
using DshExternalTools.Modules;

namespace WpfShell
{
    public partial class MainWindow : Window
    {
        private MainForm controller;
        private readonly Dictionary<string, ToolModule> modules = new Dictionary<string, ToolModule>();
        private string activeId = "home";

        public MainWindow()
        {
            InitializeComponent();

            MainForm.SuppressStartupDialogs = true;
            controller = new MainForm();
            BuildModuleMap();

            UpdateLanguageButton();

            Loaded += delegate
            {
                FitContent();
                SetActive("home");
                RefreshHome();
            };
            SizeChanged += delegate { FitContent(); };
        }

        private void FitContent()
        {
            double width = Math.Max(720, ActualWidth - 220 - 48);
            HomeView.Width = width;
            ModuleView.Width = width;
            if (AboutView != null) AboutView.Width = width;
            if (StatsGrid != null) StatsGrid.Width = width;
            if (ToolsGrid != null) ToolsGrid.Width = width;
        }

        private void BuildModuleMap()
        {
            modules.Clear();
            modules["plugin"] = new PluginModule();
            modules["safety"] = new SafetyModule();
            modules["backup"] = new BackupModule();
            modules["web"] = new WebModule();
            modules["diagnose"] = new DiagnoseModule();
            modules["log"] = new LogModule();
            modules["repair"] = new RepairModule();
            modules["install"] = new ReinstallModule();
            modules["about"] = new AboutModule();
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
            }
            catch
            {
                StatDshValue.Text = "—";
                StatBackupValue.Text = "—";
                StatSafetyValue.Text = "—";
            }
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
            ModuleHost.Child = null;
            ModuleView.Visibility = Visibility.Collapsed;
            AboutView.Visibility = Visibility.Collapsed;
            HomeView.Visibility = Visibility.Visible;
            controller.ShowHome();
            SetActive("home");
            RefreshHome();
        }

        private void OpenModule(string id)
        {
            ToolModule module;
            if (!modules.TryGetValue(id, out module)) return;

            try
            {
                ModuleHost.Child = null;
                controller.ShowModule(module);

                FieldInfo field = typeof(MainForm).GetField("moduleContent", BindingFlags.Instance | BindingFlags.NonPublic);
                System.Windows.Forms.Panel content = field == null ? null : field.GetValue(controller) as System.Windows.Forms.Panel;
                if (content == null || content.Controls.Count == 0)
                {
                    MessageBox.Show(this, "Module returned no view.", "DSH External Tools", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                System.Windows.Forms.Control view = content.Controls[0];
                content.Controls.Remove(view);
                view.Dock = System.Windows.Forms.DockStyle.Fill;
                ModuleHost.Child = view;

                ModuleTitle.Text = L.T(module.Title);
                ModuleDescription.Text = L.T(module.Description);
                HomeView.Visibility = Visibility.Collapsed;
                AboutView.Visibility = Visibility.Collapsed;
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

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            ShowHome();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            OpenModule("about");
        }

        private void ShowAbout()
        {
            ModuleHost.Child = null;
            ModuleView.Visibility = Visibility.Collapsed;
            HomeView.Visibility = Visibility.Collapsed;
            AboutView.Visibility = Visibility.Visible;
            controller.ShowHome();
            SetActive("about");
        }

        private void Link_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e.Uri.AbsoluteUri)
                {
                    UseShellExecute = true
                });
            }
            catch
            {
            }
            e.Handled = true;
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
            ModuleHost.Child = null;
            controller = new MainForm();
            BuildModuleMap();

            if (string.IsNullOrEmpty(current) || current == "home")
            {
                HomeView.Visibility = Visibility.Visible;
                ModuleView.Visibility = Visibility.Collapsed;
                AboutView.Visibility = Visibility.Collapsed;
                SetActive("home");
                RefreshHome();
            }
            else if (current == "about")
            {
                OpenModule("about");
            }
            else
            {
                OpenModule(current);
            }
        }
    }
}
