using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using DshExternalTools;

namespace WpfShell
{
    /// <summary>Toolbox settings window: notification switch, language and the About entry.</summary>
    public class SettingsWindow : Window
    {
        private bool loading = true;
        private readonly CheckBox notifyBox;
        private readonly ComboBox languageBox;

        public SettingsWindow(Action onLanguageChanged = null, Action onAbout = null)
        {
            Title = "DSH 工具箱 · 设置";
            Width = 480;
            Height = 420;
            ResizeMode = ResizeMode.NoResize;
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
                Text = "修改后立即生效，保存在本机。悬浮窗的外观、快捷键在总览「悬浮窗 HUD」里设置。",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 4, 0, 16)
            });

            root.Children.Add(Label("通知"));
            notifyBox = new CheckBox
            {
                Content = "通知：等待授权 / 任务完成时提醒（弹出确认条 / Toast 通知）",
                IsChecked = prefs.Notify,
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 4)
            };
            notifyBox.Checked += delegate { SaveFlag(); };
            notifyBox.Unchecked += delegate { SaveFlag(); };
            root.Children.Add(notifyBox);
            root.Children.Add(new TextBlock
            {
                Text = "关闭后桥接插件不再接管授权请求，DSH 桌面弹窗照常出现，也不弹任务完成 Toast。",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 16)
            });

            root.Children.Add(Label("语言"));
            languageBox = new ComboBox
            {
                Height = 30,
                Width = 200,
                HorizontalAlignment = HorizontalAlignment.Left,
                FontSize = 12,
                VerticalContentAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 16)
            };
            languageBox.Items.Add("跟随系统");
            languageBox.Items.Add("中文");
            languageBox.Items.Add("English");
            languageBox.SelectedIndex = L.Mode == L.LanguageMode.Chinese ? 1 : (L.Mode == L.LanguageMode.English ? 2 : 0);
            languageBox.SelectionChanged += delegate
            {
                if (loading) return;
                L.LanguageMode mode = languageBox.SelectedIndex == 1 ? L.LanguageMode.Chinese
                    : (languageBox.SelectedIndex == 2 ? L.LanguageMode.English : L.LanguageMode.System);
                L.SetMode(mode);
                App.ApplyLanguageDictionary();
                if (onLanguageChanged != null) onLanguageChanged();
            };
            root.Children.Add(languageBox);

            root.Children.Add(Label("关于"));
            StackPanel aboutRow = new StackPanel { Orientation = Orientation.Horizontal };
            Button aboutButton = new Button
            {
                Content = "关于 DSH 工具箱…",
                Height = 30,
                MinWidth = 120,
                Padding = new Thickness(14, 0, 14, 0),
                FontSize = 12,
                Cursor = Cursors.Hand
            };
            aboutButton.Click += delegate
            {
                Close();
                if (onAbout != null) onAbout();
            };
            aboutRow.Children.Add(aboutButton);
            aboutRow.Children.Add(new TextBlock
            {
                Text = "版本 " + DshExternalTools.Program.DisplayVersion,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0, 0, 0)
            });
            root.Children.Add(aboutRow);

            Content = root;
            loading = false;
        }

        private static TextBlock Label(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(31, 41, 55)),
                Margin = new Thickness(0, 0, 0, 5)
            };
        }

        private void SaveFlag()
        {
            if (loading) return;
            HudPrefs prefs = HudPrefs.Load();
            prefs.Notify = notifyBox.IsChecked == true;
            prefs.Save();
        }
    }
}
