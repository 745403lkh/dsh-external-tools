using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfShell
{
    internal static class Theme
    {
        private static string FilePath => Path.Combine(BridgeClient.StateDirectory, "theme.txt");
        private static readonly ResourceDictionary theme = new ResourceDictionary();
        internal static bool Classic { get; private set; }

        internal static void Load()
        {
            bool classic = false;
            try { classic = File.Exists(FilePath) && File.ReadAllText(FilePath).Trim() == "Classic"; }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            Application.Current.Resources.MergedDictionaries.Add(theme);
            Apply(classic);
        }

        internal static void Apply(bool classic)
        {
            var palette = new ResourceDictionary
            {
                Source = new Uri(classic ? "ThemeClassic.xaml" : "ThemeBA.xaml", UriKind.Relative)
            };
            NavigationArt.AddTo(palette, classic);
            palette["BAVisibility"] = classic ? Visibility.Collapsed : Visibility.Visible;
            palette["ClassicVisibility"] = classic ? Visibility.Visible : Visibility.Collapsed;
            if (theme.MergedDictionaries.Count == 0) theme.MergedDictionaries.Add(palette);
            else theme.MergedDictionaries[0] = palette;
            Classic = classic;
        }

        internal static FrameworkElement DialogTitle(string text, string icon)
        {
            var panel = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
            var image = new Image { Width = 29, Height = 29, Margin = new Thickness(0, 0, 9, 0) };
            image.SetResourceReference(Image.SourceProperty, "Icon." + icon);
            image.SetResourceReference(UIElement.VisibilityProperty, "BAVisibility");
            panel.Children.Add(image);
            var title = new TextBlock { Text = text, TextTrimming = TextTrimming.CharacterEllipsis, ToolTip = text, FontSize = 20, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center };
            title.SetResourceReference(TextBlock.ForegroundProperty, "InkBrush");
            panel.Children.Add(title);
            var rule = new Border { Height = 4, Width = 36, Background = new SolidColorBrush(Color.FromRgb(255, 211, 64)),
                HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 3, 0, 0) };
            rule.SetResourceReference(UIElement.VisibilityProperty, "BAVisibility");
            var stack = new StackPanel { Margin = new Thickness(0, 0, 0, 7) };
            stack.Children.Add(panel);
            stack.Children.Add(rule);
            return stack;
        }

        internal static void Save()
        {
            Directory.CreateDirectory(BridgeClient.StateDirectory);
            File.WriteAllText(FilePath, Classic ? "Classic" : "BA");
        }
    }
}
