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
        private HudWindow hudWindow;

        public SettingsWindow()
        {
            Title = "DSH 工具箱 · 设置";
            Width = 460;
            Height = 360;
            MinWidth = 420;
            MinHeight = 340;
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
                Content = "悬浮窗点击穿透（只看不挡鼠标；热键 Ctrl+Alt+H 可恢复）",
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

            StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            Button open = new Button { Content = "打开悬浮窗", Width = 96, Height = 30, Margin = new Thickness(0, 0, 8, 0) };
            Button close = new Button { Content = "关闭", Width = 80, Height = 30, IsDefault = true };
            open.Click += delegate
            {
                if (hudWindow == null || !hudWindow.IsLoaded)
                {
                    hudWindow = new HudWindow();
                    hudWindow.Closed += delegate { hudWindow = null; };
                }
                hudWindow.Show();
                hudWindow.Activate();
            };
            close.Click += delegate { Close(); };
            buttons.Children.Add(open);
            buttons.Children.Add(close);
            root.Children.Add(buttons);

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
