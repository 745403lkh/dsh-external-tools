using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfShell
{
    /// <summary>
    /// The first entry in the repair list: fix developer/message ordering only.
    /// The picker and scanner are separate classes so future repairs can reuse them.
    /// </summary>
    public class SessionRepairWindow : Window
    {
        private static readonly Brush Ink = new SolidColorBrush(Color.FromRgb(17, 24, 39));
        private static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(107, 114, 128));
        private static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(37, 99, 235));
        private static readonly Brush Line = new SolidColorBrush(Color.FromRgb(229, 231, 235));
        private static readonly Brush Danger = new SolidColorBrush(Color.FromRgb(180, 35, 24));

        private readonly WorkspaceSessionPicker picker;
        private readonly TextBlock pathText;
        private readonly TextBlock statusText;
        private readonly ListBox issueList;
        private readonly Button scanButton;
        private readonly Button repairButton;
        private readonly Button folderButton;
        private SessionScanResult currentScan;

        public SessionRepairWindow(string dshHome)
        {
            Title = "会话日志修复";
            Width = 980;
            Height = 650;
            MinWidth = 820;
            MinHeight = 560;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            Background = new SolidColorBrush(Color.FromRgb(245, 246, 248));
            Language = System.Windows.Markup.XmlLanguage.GetLanguage("zh-CN");
            FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI");

            Grid root = new Grid { Margin = new Thickness(18) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel header = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };
            header.Children.Add(new TextBlock { Text = "会话日志修复", FontSize = 22, FontWeight = FontWeights.SemiBold, Foreground = Ink });
            header.Children.Add(new TextBlock
            {
                Text = "检查会话记录里的顺序错位，不改对话内容；修复前自动备份，修复后复验。",
                FontSize = 11,
                Foreground = Muted,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 5, 0, 0)
            });
            root.Children.Add(header);

            Grid body = new Grid();
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(350) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            body.Margin = new Thickness(0, 0, 0, 0);

            Grid left = new Grid();
            left.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            left.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            left.Children.Add(new TextBlock { Text = "工作区 / 会话", FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Ink, Margin = new Thickness(0, 0, 0, 8) });
            picker = new WorkspaceSessionPicker(dshHome);
            picker.SelectionChanged += OnSessionChanged;
            Grid.SetRow(picker, 1);
            left.Children.Add(picker);
            Border leftCard = Card(left);
            Grid.SetColumn(leftCard, 0);
            body.Children.Add(leftCard);

            Grid right = new Grid { Margin = new Thickness(12, 0, 0, 0) };
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            TextBlock heading = new TextBlock { Text = "检查与修复", FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Ink, Margin = new Thickness(0, 0, 0, 8) };
            right.Children.Add(heading);

            pathText = new TextBlock { Text = "先选择一个会话。", FontSize = 11, Foreground = Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10) };
            Grid.SetRow(pathText, 1);
            right.Children.Add(pathText);

            WrapPanel actions = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
            scanButton = Btn("检查这个会话", delegate { _ = ScanAsync(); }, true);
            scanButton.IsEnabled = false;
            repairButton = Btn("修复并备份", delegate { _ = RepairAsync(); }, false);
            repairButton.IsEnabled = false;
            folderButton = Btn("打开会话目录", delegate { OpenFolder(); }, false);
            folderButton.IsEnabled = false;
            actions.Children.Add(scanButton);
            actions.Children.Add(repairButton);
            actions.Children.Add(folderButton);
            Grid.SetRow(actions, 2);
            right.Children.Add(actions);

            statusText = new TextBlock { Text = "", FontSize = 11, Foreground = Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10) };
            Grid.SetRow(statusText, 3);
            right.Children.Add(statusText);

            issueList = new ListBox
            {
                Background = Brushes.White,
                BorderBrush = Line,
                BorderThickness = new Thickness(1),
                FontSize = 11,
                MinHeight = 180
            };
            Grid.SetRow(issueList, 4);
            right.Children.Add(issueList);

            TextBlock note = new TextBlock
            {
                Text = "修复只调整错位消息的位置，并重新编号；原始日志会保留备份。",
                FontSize = 10,
                Foreground = Muted,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 8, 0, 0)
            };
            Grid.SetRow(note, 5);
            right.Children.Add(note);

            Border rightCard = Card(right);
            Grid.SetColumn(rightCard, 1);
            body.Children.Add(rightCard);

            Grid.SetRow(body, 1);
            root.Children.Add(body);
            Content = root;

        }

        private static Border Card(UIElement child)
        {
            return new Border
            {
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(229, 231, 235)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14),
                Child = child
            };
        }

        private static Button Btn(string text, Action click, bool primary)
        {
            Button button = new Button
            {
                Content = text,
                Height = 32,
                MinWidth = 92,
                Padding = new Thickness(12, 0, 12, 0),
                Margin = new Thickness(0, 0, 8, 8),
                HorizontalAlignment = HorizontalAlignment.Left
            };
            if (primary)
            {
                button.Background = Accent;
                button.Foreground = Brushes.White;
                button.BorderBrush = Accent;
            }
            button.Click += delegate { click(); };
            return button;
        }

        private void OnSessionChanged(SessionConversationInfo session)
        {
            currentScan = null;
            issueList.ItemsSource = null;
            statusText.Text = "";
            repairButton.IsEnabled = false;
            scanButton.IsEnabled = session != null;
            if (session == null)
            {
                pathText.Text = "先选择一个会话。";
                folderButton.IsEnabled = false;
                return;
            }
            pathText.Text = session.LogPath + "\n" + session.Display;
            statusText.Text = "尚未扫描。扫描只读取日志，不写入。";
            folderButton.IsEnabled = true;
        }

        private async Task ScanAsync()
        {
            SessionConversationInfo session = picker.SelectedSession;
            if (session == null) return;
            scanButton.IsEnabled = false;
            repairButton.IsEnabled = false;
            statusText.Foreground = Muted;
            statusText.Text = "正在扫描…";
            issueList.ItemsSource = null;
            try
            {
                SessionScanResult result = await Task.Run(() => SessionRepairService.Scan(session.LogPath));
                currentScan = result;
                ApplyScan(result);
            }
            catch (Exception error)
            {
                statusText.Foreground = Danger;
                statusText.Text = "扫描失败：" + error.Message;
            }
            finally
            {
                scanButton.IsEnabled = true;
            }
        }

        private void ApplyScan(SessionScanResult result)
        {
            if (result.Error != null)
            {
                statusText.Foreground = Danger;
                statusText.Text = "扫描失败：" + result.Error;
                issueList.ItemsSource = null;
                repairButton.IsEnabled = false;
                return;
            }

            List<string> lines = new List<string>();
            foreach (SessionIssue issue in result.Issues)
            {
                string prefix = issue.Type == "seq" ? "seq" : "turn/step";
                lines.Add("#" + issue.Seq + "  ·  " + prefix + "  ·  " + issue.Reason);
            }
            issueList.ItemsSource = lines;
            statusText.Foreground = result.HasIssues ? Danger : new SolidColorBrush(Color.FromRgb(22, 128, 60));
            if (!result.HasIssues)
            {
                statusText.Text = "未发现顺序问题。共 " + result.Events + " 个事件，" + result.Frames + " 个 zstd 帧。";
                repairButton.IsEnabled = false;
            }
            else if (!result.CanRepair)
            {
                statusText.Text = "发现 " + result.Issues.Count + " 个问题，但当前版本无法安全自动修复；原始日志未改动。";
                repairButton.IsEnabled = false;
            }
            else
            {
                statusText.Text = "发现 " + result.Issues.Count + " 个顺序问题（共 " + result.Events + " 个事件）。修复前会备份原日志。";
                repairButton.IsEnabled = true;
            }
        }

        private async Task RepairAsync()
        {
            SessionConversationInfo session = picker.SelectedSession;
            if (session == null || currentScan == null || !currentScan.HasIssues || !currentScan.CanRepair) return;
            MessageBoxResult confirm = MessageBox.Show(
                "将修复 " + currentScan.Issues.Count + " 个 developer/message 的 turn/step 顺序，并重新编号 seq。\n\n原日志会备份为 .bak-时间 文件；用户、助手和工具内容不改。继续吗？",
                "确认修复",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            scanButton.IsEnabled = false;
            repairButton.IsEnabled = false;
            statusText.Foreground = Muted;
            statusText.Text = "正在修复并复验…";
            try
            {
                SessionRepairResult result = await Task.Run(() => SessionRepairService.Repair(session.LogPath, true));
                if (!result.Success)
                {
                    statusText.Foreground = Danger;
                    statusText.Text = "修复失败，原日志未替换：" + result.Error;
                    return;
                }

                SessionScanResult after = await Task.Run(() => SessionRepairService.Scan(session.LogPath));
                currentScan = after;
                ApplyScan(after);
                if (result.Repaired == 0)
                {
                    statusText.Text = "没有需要修复的记录。";
                    return;
                }
                statusText.Text = "修复完成：处理 " + result.Repaired + " 个问题，复验通过。备份：" + result.BackupPath;
                MessageBox.Show("修复完成，复验通过。\n\n备份：\n" + result.BackupPath, "会话日志修复", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception error)
            {
                statusText.Foreground = Danger;
                statusText.Text = "修复失败，原日志未替换：" + error.Message;
            }
            finally
            {
                scanButton.IsEnabled = true;
                repairButton.IsEnabled = currentScan != null && currentScan.HasIssues && currentScan.CanRepair;
            }
        }

        private void OpenFolder()
        {
            SessionConversationInfo session = picker.SelectedSession;
            if (session == null) return;
            try { Process.Start(new ProcessStartInfo(session.Path) { UseShellExecute = true }); }
            catch (Exception error) { MessageBox.Show(error.Message); }
        }
    }
}
