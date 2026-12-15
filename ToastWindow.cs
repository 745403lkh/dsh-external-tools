using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;

namespace WpfShell
{
    /// <summary>Branded always-on-top completion toast (replaces the plain Windows balloon).</summary>
    public class ToastWindow : Window
    {
        private static ToastWindow current;
        private readonly DispatcherTimer timer = new DispatcherTimer();

        public static void ShowToast(string title, string message, Action onClick)
        {
            try { if (current != null) current.Close(); } catch { }
            current = new ToastWindow(title, message, onClick);
            current.Show();
        }

        private ToastWindow(string title, string message, Action onClick)
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ShowActivated = false;
            SizeToContent = SizeToContent.Height;
            Width = 380;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = SystemParameters.WorkArea.Right - 400;
            Top = SystemParameters.WorkArea.Bottom - 130;
            FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI");

            Border accent = new Border
            {
                Width = 4,
                CornerRadius = new CornerRadius(2),
                Background = new SolidColorBrush(Color.FromRgb(34, 197, 94)),
                Margin = new Thickness(0, 4, 10, 4)
            };

            Image icon = new Image
            {
                Width = 34,
                Height = 34,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 2, 10, 0)
            };
            try { icon.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/app-256.png")); } catch { }

            StackPanel texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            texts.Children.Add(new TextBlock
            {
                Text = "DSH 工具箱",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184))
            });
            texts.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 2, 0, 0)
            });
            texts.Children.Add(new TextBlock
            {
                Text = message,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(203, 213, 225)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 0, 0)
            });

            Button close = new Button
            {
                Content = "✕",
                Width = 24,
                Height = 24,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Right,
                Cursor = Cursors.Hand,
                Margin = new Thickness(8, 0, 0, 0)
            };
            close.Click += delegate { Close(); };

            Grid row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(accent);
            Grid.SetColumn(icon, 1);
            row.Children.Add(icon);
            Grid.SetColumn(texts, 2);
            row.Children.Add(texts);
            Grid.SetColumn(close, 3);
            row.Children.Add(close);

            Border shell = new Border
            {
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(12, 10, 8, 10),
                Background = new SolidColorBrush(Color.FromArgb(250, 17, 24, 39)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(70, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Child = row,
                Effect = new DropShadowEffect { BlurRadius = 18, ShadowDepth = 3, Opacity = 0.35, Color = Colors.Black }
            };
            shell.MouseLeftButtonUp += delegate
            {
                try { if (onClick != null) onClick(); } catch { }
                Close();
            };
            Content = shell;

            timer.Interval = TimeSpan.FromSeconds(6);
            timer.Tick += delegate { timer.Stop(); Close(); };
            timer.Start();
            Closed += delegate
            {
                timer.Stop();
                if (ReferenceEquals(current, this)) current = null;
            };
        }
    }
}
