using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfShell
{
    /// <summary>Toolbox settings window: the notification switch. HUD appearance lives in 悬浮窗 HUD.</summary>
    public class SettingsWindow : Window
    {
        private bool loading = true;
        private readonly CheckBox notifyBox;

        public SettingsWindow()
        {
            Title = "DSH 工具箱 · 设置";
            Width = 460;
            Height = 240;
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

            notifyBox = new CheckBox
            {
                Content = "通知：等待授权 / 任务完成时提醒（弹出确认条 / Toast 通知）",
                IsChecked = prefs.Notify,
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 8)
            };
            notifyBox.Checked += delegate { SaveFlag(); };
            notifyBox.Unchecked += delegate { SaveFlag(); };
            root.Children.Add(notifyBox);

            root.Children.Add(new TextBlock
            {
                Text = "关闭后桥接插件不再接管授权请求，DSH 桌面弹窗照常出现，也不弹任务完成 Toast。",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                TextWrapping = TextWrapping.Wrap
            });

            Content = root;
            loading = false;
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
