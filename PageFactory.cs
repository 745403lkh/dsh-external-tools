using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using DshExternalTools;

namespace WpfShell
{
    internal static class PageFactory
    {
        private static readonly Brush Ink = new SolidColorBrush(Color.FromRgb(17, 24, 39));
        private static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(107, 114, 128));
        private static readonly Brush Line = new SolidColorBrush(Color.FromRgb(229, 231, 235));
        private static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(37, 99, 235));
        private static readonly Brush Danger = new SolidColorBrush(Color.FromRgb(180, 35, 24));
        private static readonly Brush Success = new SolidColorBrush(Color.FromRgb(22, 128, 60));

        public static FrameworkElement Create(string id, MainForm controller, Action refresh, out string title, out string description)
        {
            switch (id)
            {
                case "plugin": title = T("插件控制", "Plugin Control"); description = T("查看所有插件，禁用可疑项。", "Inspect all plugins and disable suspicious ones."); return PluginPage(controller, refresh);
                case "safety": title = T("安全模式", "Safe Mode"); description = T("只保留核心 bundle，快速定位启动问题。", "Keep only core bundles to isolate startup problems."); return SafetyPage(controller, refresh);
                case "backup": title = T("备份恢复", "Backup & Restore"); description = T("恢复 package.json，恢复前自动备份。", "Restore package.json with an automatic backup first."); return BackupPage(controller, refresh);
                case "web": title = T("Web 端 DSH", "Web DSH"); description = T("启动独立 web profile，用浏览器打开。", "Start an isolated web profile and open it in a browser."); return WebPage(controller, refresh);
                case "diagnose": title = T("一键诊断", "Quick Diagnosis"); description = T("检查配置、依赖、日志和进程。", "Check configuration, dependencies, logs and processes."); return DiagnosePage(controller, refresh);
                case "log": title = T("日志分析", "Log Analysis"); description = T("查看日志，自动分析常见错误。", "Read logs and detect common errors."); return LogPage(controller, refresh);
                case "repair": title = T("修复工具", "Repair Tools"); description = T("修依赖、打开目录、切换 profile。", "Fix dependencies, open folders and switch profiles."); return RepairPage(controller, refresh);
                case "install": title = T("重装 DSH", "Reinstall DSH"); description = T("打开安装包覆盖安装，不自动卸载。", "Open the installer to reinstall without uninstalling."); return ReinstallPage(controller, refresh);
                case "about": title = T("关于", "About"); description = T("便携版说明、路径与许可。", "Portable notes, paths and licenses."); return AboutPage();
                default: title = T("外部工具", "External Tools"); description = ""; return new StackPanel();
            }
        }

        private static string T(string zh, string en) { return L.IsEnglish ? en : zh; }

        private static TextBlock Heading(string text, double size = 16)
        {
            return new TextBlock { Text = text, FontSize = size, FontWeight = FontWeights.SemiBold, Foreground = Ink, Margin = new Thickness(0, 0, 0, 8) };
        }

        private static TextBlock Hint(string text)
        {
            return new TextBlock { Text = text, FontSize = 11, Foreground = Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10) };
        }

        private static Border Card(UIElement child, double top = 0)
        {
            return new Border
            {
                Background = Brushes.White,
                BorderBrush = Line,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(16),
                Margin = new Thickness(0, top, 0, 10),
                Child = child
            };
        }

        private static Button Btn(string text, Action click, bool primary = false)
        {
            Button button = new Button
            {
                Content = text,
                Height = 32,
                MinWidth = 86,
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

        private static StackPanel Page()
        {
            return new StackPanel { Margin = new Thickness(0) };
        }

        private class PluginRow
        {
            public BundleInfo Bundle;
            public string Status { get { return Bundle.Enabled ? T("启用", "Enabled") : T("禁用", "Disabled"); } }
            public string Name { get { return string.IsNullOrEmpty(Bundle.DisplayName) ? Bundle.Name : Bundle.DisplayName; } }
            public string Version { get { return Bundle.Version ?? ""; } }
            public string Notes { get { return PluginNotes(Bundle); } }
        }

        private static string PluginNotes(BundleInfo bundle)
        {
            List<string> notes = new List<string>();
            if (bundle.Self) notes.Add(T("本工具", "this tool"));
            if (bundle.Protected) notes.Add(T("受保护", "protected"));
            notes.Add(bundle.Official ? T("官方", "official") : T("第三方", "third-party"));
            if (bundle.Builtin) notes.Add(T("内置", "built-in"));
            else if (!bundle.Installed) notes.Add(T("未安装", "not installed"));
            else notes.Add(T("已安装", "installed"));
            return string.Join(" / ", notes.ToArray());
        }

        private static FrameworkElement PluginPage(MainForm controller, Action refresh)
        {
            StackPanel page = Page();
            controller.RefreshState();
            ProfileSnapshot snapshot = controller.Snapshot;
            List<PluginRow> all = new List<PluginRow>();
            if (snapshot != null && snapshot.Bundles != null)
            {
                foreach (BundleInfo bundle in snapshot.Bundles) all.Add(new PluginRow { Bundle = bundle });
            }

            DataGrid grid = null;
            StackPanel top = new StackPanel();
            TextBlock summary = new TextBlock { Text = "", FontSize = 11, Foreground = Muted, Margin = new Thickness(0, 0, 0, 8) };
            WrapPanel actions = new WrapPanel { Orientation = Orientation.Horizontal };
            TextBox filter = new TextBox { Width = 220, Height = 30, Margin = new Thickness(0, 0, 8, 8), VerticalContentAlignment = VerticalAlignment.Center };
            actions.Children.Add(filter);
            actions.Children.Add(Btn(T("刷新", "Refresh"), delegate { refresh(); }));
            actions.Children.Add(Btn(T("启用选中", "Enable selected"), delegate { ToggleRows(controller, grid, true, refresh); }));
            actions.Children.Add(Btn(T("禁用选中", "Disable selected"), delegate { ToggleRows(controller, grid, false, refresh); }));
            actions.Children.Add(Btn(T("详情", "Details"), delegate { ShowSelectedDetails(grid); }));
            actions.Children.Add(Btn(T("打开目录", "Open folder"), delegate { OpenSelectedFolder(grid); }));
            actions.Children.Add(Btn(T("更新插件", "Update"), delegate { UpdateSelected(controller, grid, refresh); }));
            actions.Children.Add(Btn(T("打开 profile", "Open profile"), delegate { if (controller.Store != null) controller.OpenFolder(controller.Store.ProfileDir); }));
            top.Children.Add(actions);
            top.Children.Add(summary);

            grid = new DataGrid
            {
                AutoGenerateColumns = false,
                IsReadOnly = true,
                CanUserAddRows = false,
                SelectionMode = DataGridSelectionMode.Extended,
                SelectionUnit = DataGridSelectionUnit.FullRow,
                HeadersVisibility = DataGridHeadersVisibility.Column,
                GridLinesVisibility = DataGridGridLinesVisibility.Horizontal,
                RowHeight = 28,
                Height = 430,
                Background = Brushes.White,
                BorderBrush = Line,
                BorderThickness = new Thickness(1),
                CanUserResizeRows = false
            };
            grid.Columns.Add(new DataGridTextColumn { Header = T("状态", "Status"), Binding = new System.Windows.Data.Binding("Status"), Width = 72 });
            grid.Columns.Add(new DataGridTextColumn { Header = T("插件", "Plugin"), Binding = new System.Windows.Data.Binding("Name"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            grid.Columns.Add(new DataGridTextColumn { Header = T("版本", "Version"), Binding = new System.Windows.Data.Binding("Version"), Width = 110 });
            grid.Columns.Add(new DataGridTextColumn { Header = T("备注", "Notes"), Binding = new System.Windows.Data.Binding("Notes"), Width = 260 });
            grid.MouseDoubleClick += delegate { if (grid.SelectedItem != null) ToggleRows(controller, grid, !((PluginRow)grid.SelectedItem).Bundle.Enabled, refresh); };
            page.Children.Add(Card(top));
            page.Children.Add(Card(grid));

            Action applyFilter = delegate
            {
                string term = filter.Text.Trim();
                List<PluginRow> visible = new List<PluginRow>();
                foreach (PluginRow row in all)
                {
                    if (term.Length == 0 || row.Name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        row.Bundle.Name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 || row.Notes.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                        visible.Add(row);
                }
                grid.ItemsSource = visible;
                summary.Text = T("显示 " + visible.Count + " 个插件；多选后可用上方按钮批量操作。", "Showing " + visible.Count + " plugins; use the toolbar for batch actions.");
            };
            filter.TextChanged += delegate { applyFilter(); };
            applyFilter();
            return new ScrollViewer { Content = page, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        }

        private static DataGridTextColumn TextColumn(string header, string path, DataGridLength width, string tooltipPath)
        {
            Style style = new Style(typeof(TextBlock));
            style.Setters.Add(new Setter(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis));
            style.Setters.Add(new Setter(ToolTipService.ToolTipProperty, new System.Windows.Data.Binding(tooltipPath)));
            return new DataGridTextColumn
            {
                Header = header,
                Binding = new System.Windows.Data.Binding(path),
                Width = width,
                ElementStyle = style
            };
        }

        private static DataGridTextColumn TextColumn(string header, string path, double width, string tooltipPath)
        {
            return TextColumn(header, path, new DataGridLength(width), tooltipPath);
        }
        private static List<PluginRow> SelectedRows(DataGrid grid)
        {
            List<PluginRow> rows = new List<PluginRow>();
            foreach (object item in grid.SelectedItems) { PluginRow row = item as PluginRow; if (row != null) rows.Add(row); }
            return rows;
        }

        private static void ToggleRows(MainForm controller, DataGrid grid, bool enabled, Action refresh)
        {
            List<PluginRow> rows = SelectedRows(grid);
            if (rows.Count == 0) { MessageBox.Show(T("请先选择插件。", "Select a plugin first.")); return; }
            if (!controller.AllowWrite()) return;
            try
            {
                foreach (PluginRow row in rows)
                {
                    if (row.Bundle.Protected) continue;
                    if (row.Bundle.Self) continue;
                    controller.SetBundle(row.Bundle.Name, enabled);
                }
                refresh();
            }
            catch (Exception error) { MessageBox.Show(error.Message); }
        }

        private static void OpenSelectedFolder(DataGrid grid)
        {
            List<PluginRow> rows = SelectedRows(grid);
            if (rows.Count == 0 || string.IsNullOrEmpty(rows[0].Bundle.PackagePath)) { MessageBox.Show(T("这个插件没有本地包目录。", "No local package folder.")); return; }
            try { Process.Start(new ProcessStartInfo(rows[0].Bundle.PackagePath) { UseShellExecute = true }); } catch (Exception error) { MessageBox.Show(error.Message); }
        }

        private static void ShowSelectedDetails(DataGrid grid)
        {
            List<PluginRow> rows = SelectedRows(grid);
            if (rows.Count == 0) { MessageBox.Show(T("请先选择插件。", "Select a plugin first.")); return; }
            ShowPluginDetails(rows[0].Bundle);
        }

        private static void ShowPluginDetails(BundleInfo bundle)
        {
            Window window = new Window
            {
                Title = T("插件详情", "Plugin details"),
                Width = 760,
                Height = 620,
                Owner = Application.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.FromRgb(243, 244, 246))
            };
            Grid root = new Grid { Margin = new Thickness(16) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition());
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            TextBlock header = Heading(bundle.DisplayName + "  ·  " + bundle.Name, 18);
            Grid.SetRow(header, 0); root.Children.Add(header);
            TextBox text = new TextBox
            {
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Background = Brushes.White,
                BorderBrush = Line,
                Text = BuildPluginDetails(bundle)
            };
            Grid.SetRow(text, 1); root.Children.Add(text);
            StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
            buttons.Children.Add(Btn(T("打开包目录", "Open package folder"), delegate { try { Process.Start(new ProcessStartInfo(bundle.PackagePath) { UseShellExecute = true }); } catch { } }));
            buttons.Children.Add(Btn(T("复制包名", "Copy package name"), delegate { Clipboard.SetText(bundle.Name); }));
            buttons.Children.Add(Btn(T("关闭", "Close"), delegate { window.Close(); }));
            Grid.SetRow(buttons, 2); root.Children.Add(buttons);
            window.Content = root;
            window.ShowDialog();
        }

        private static string BuildPluginDetails(BundleInfo bundle)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine(T("名称      ", "Name      ") + bundle.DisplayName);
            builder.AppendLine(T("包名      ", "Package   ") + bundle.Name);
            builder.AppendLine(T("版本      ", "Version   ") + (string.IsNullOrEmpty(bundle.Version) ? "—" : bundle.Version));
            builder.AppendLine(T("状态      ", "Status    ") + (bundle.Enabled ? T("已启用", "enabled") : T("已禁用", "disabled")));
            builder.AppendLine(T("类型      ", "Kind      ") + PluginNotes(bundle));
            builder.AppendLine(T("安装路径  ", "Path      ") + (string.IsNullOrEmpty(bundle.PackagePath) ? T("未安装或内置", "not installed / built-in") : bundle.PackagePath));
            builder.AppendLine(T("依赖声明  ", "Spec      ") + (string.IsNullOrEmpty(bundle.DependencySpec) ? "—" : bundle.DependencySpec));
            if (!string.IsNullOrEmpty(bundle.Author)) builder.AppendLine(T("作者      ", "Author    ") + bundle.Author);
            if (!string.IsNullOrEmpty(bundle.License)) builder.AppendLine(T("许可      ", "License   ") + bundle.License);
            if (!string.IsNullOrEmpty(bundle.Repository)) builder.AppendLine(T("仓库      ", "Repo      ") + bundle.Repository);
            builder.AppendLine();
            builder.AppendLine(T("说明", "Description"));
            builder.AppendLine(string.IsNullOrEmpty(bundle.Description) ? "—" : bundle.Description);
            string readme = ReadReadme(bundle);
            if (readme.Length > 0) { builder.AppendLine(); builder.AppendLine(T("README 摘要", "README excerpt")); builder.AppendLine(readme); }
            return builder.ToString();
        }

        private static string ReadReadme(BundleInfo bundle)
        {
            if (string.IsNullOrEmpty(bundle.PackagePath)) return "";
            string[] names = { "README.md", "README_ZH.md", "README.zh.md", "readme.md" };
            foreach (string name in names)
            {
                string path = Path.Combine(bundle.PackagePath, name);
                if (!File.Exists(path)) continue;
                try { string value = File.ReadAllText(path, Encoding.UTF8).Trim(); return value.Length > 7000 ? value.Substring(0, 7000) + "\r\n…" : value; } catch { return ""; }
            }
            return "";
        }

        private static void UpdateSelected(MainForm controller, DataGrid grid, Action refresh)
        {
            List<PluginRow> rows = SelectedRows(grid);
            if (rows.Count == 0) { MessageBox.Show(T("请先选择插件。", "Select a plugin first.")); return; }
            BundleInfo selected = rows[0].Bundle;
            if (selected.Self || selected.Builtin || selected.Official) { MessageBox.Show(T("该插件不走 npm 更新。", "This plugin is not updated through npm.")); return; }
            string spec = selected.DependencySpec ?? "";
            if (spec.Length == 0 || spec.StartsWith("link:", StringComparison.OrdinalIgnoreCase) || spec.StartsWith("file:", StringComparison.OrdinalIgnoreCase) || spec.StartsWith("workspace:", StringComparison.OrdinalIgnoreCase))
            { MessageBox.Show(T("这个插件不是 npm registry 安装的，无法更新。", "This plugin was not installed from npm registry.")); return; }
            if (MessageBox.Show(T("更新 " + selected.DisplayName + " 到 npm 最新版？会先备份 package.json。", "Update " + selected.DisplayName + " to latest npm? A backup is made first."), T("更新插件", "Update plugin"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            if (!controller.AllowWrite() || controller.Store == null) return;
            string backup;
            try { backup = controller.Store.BackupManifest(); }
            catch (Exception error) { MessageBox.Show(error.Message); return; }
            try
            {
                string comspec = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe";
                ProcessStartInfo info = new ProcessStartInfo(comspec)
                {
                    Arguments = "/d /s /c npm install " + selected.Name + "@latest --save --no-audit --no-fund --package-lock=false 2>&1",
                    WorkingDirectory = controller.Store.ProfileDir,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    StandardOutputEncoding = Encoding.UTF8
                };
                using (Process process = Process.Start(info))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();
                    controller.RefreshState();
                    string tail = output.Length > 2600 ? output.Substring(output.Length - 2600) : output;
                    MessageBox.Show((process.ExitCode == 0 ? T("更新完成，重启 DSH 后生效。", "Updated; restart DSH.") : T("npm 退出码 ", "npm exit code ") + process.ExitCode) + "\n\n" + T("备份：", "Backup: ") + backup + (tail.Length == 0 ? "" : "\n\n" + tail), T("更新插件", "Update plugin"), MessageBoxButton.OK, process.ExitCode == 0 ? MessageBoxImage.Information : MessageBoxImage.Error);
                }
            }
            catch (Exception error) { MessageBox.Show(error.Message); }
        }
        private static FrameworkElement SafetyPage(MainForm controller, Action refresh)
        {
            bool safe = controller.Snapshot != null && controller.Snapshot.SafeMode;
            StackPanel page = Page();
            StackPanel safeCard = new StackPanel();
            safeCard.Children.Add(Heading(T("安全模式", "Safe mode")));
            safeCard.Children.Add(Hint(T("只保留 dsh-base / dsh-web-app，其余 bundle 临时移出启动列表；写入前自动备份。", "Keep only dsh-base / dsh-web-app; other bundles are removed from the start list after a backup.")));
            safeCard.Children.Add(new TextBlock { Text = safe ? T("安全模式已开启", "Safe mode is on") : T("正常", "Normal"), FontWeight = FontWeights.SemiBold, Foreground = safe ? Danger : Success, Margin = new Thickness(0, 0, 0, 8) });
            safeCard.Children.Add(Btn(safe ? T("退出安全模式", "Exit safe mode") : T("进入安全模式", "Enter safe mode"), delegate { try { controller.ToggleSafeMode(false); refresh(); } catch (Exception e) { MessageBox.Show(e.Message); } }, true));
            safeCard.Children.Add(Btn(safe ? T("退出并启动", "Exit and start") : T("安全模式并启动", "Enter and start"), delegate { try { controller.ToggleSafeMode(true); refresh(); } catch (Exception e) { MessageBox.Show(e.Message); } }));
            page.Children.Add(Card(safeCard));

            StackPanel config = new StackPanel();
            config.Children.Add(Heading(T("配置文件", "Configuration")));
            config.Children.Add(Hint(T("cordis.patch.yml 损坏时，先备份再重置为 []。不会删除 bundle。", "Reset cordis.patch.yml to [] after a backup. Bundles are not deleted.")));
            StackPanel configButtons = new StackPanel { Orientation = Orientation.Horizontal };
            configButtons.Children.Add(Btn(T("重置 cordis.patch.yml", "Reset cordis.patch.yml"), delegate { try { controller.ResetPatch(); refresh(); } catch (Exception e) { MessageBox.Show(e.Message); } }));
            configButtons.Children.Add(Btn(T("打开配置目录", "Open config folder"), delegate { if (controller.Store != null) controller.OpenFolder(controller.Store.ProfileDir); }));
            configButtons.Children.Add(Btn(T("打开日志目录", "Open log folder"), delegate { controller.OpenLogFolder(null); }));
            config.Children.Add(configButtons);
            page.Children.Add(Card(config));

            StackPanel process = new StackPanel();
            process.Children.Add(Heading(T("进程", "Processes")));
            process.Children.Add(Hint(T("DSH 卡死或端口占用时，结束所有 DeepSeek Harness 进程后重开。", "If DSH hangs or the port is in use, end all DeepSeek Harness processes and start again.")));
            StackPanel processButtons = new StackPanel { Orientation = Orientation.Horizontal };
            processButtons.Children.Add(Btn(T("结束 DSH 进程", "End DSH"), delegate { try { controller.KillDsh(); refresh(); } catch (Exception e) { MessageBox.Show(e.Message); } }));
            processButtons.Children.Add(Btn(T("启动 DSH", "Start DSH"), delegate { try { controller.StartDsh(); refresh(); } catch (Exception e) { MessageBox.Show(e.Message); } }));
            process.Children.Add(processButtons);
            page.Children.Add(Card(process));
            return new ScrollViewer { Content = page, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        }
        private static FrameworkElement BackupPage(MainForm controller, Action refresh)
        {
            StackPanel page = Page();
            StackPanel head = new StackPanel();
            head.Children.Add(Heading(T("package.json 备份", "package.json backups")));
            head.Children.Add(Hint(T("恢复前会自动备份当前 package.json。", "The current package.json is backed up before restoring.")));
            page.Children.Add(Card(head));

            StackPanel list = new StackPanel();
            List<BackupInfo> backups = controller.Store == null ? new List<BackupInfo>() : controller.Store.ListBackups();
            if (backups.Count == 0) list.Children.Add(Hint(T("还没有备份。", "No backups yet.")));
            foreach (BackupInfo backup in backups)
            {
                Grid row = new Grid { Margin = new Thickness(0, 4, 0, 4) };
                row.ColumnDefinitions.Add(new ColumnDefinition());
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(160) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
                TextBlock name = new TextBlock { Text = backup.Name, Foreground = Ink, VerticalAlignment = VerticalAlignment.Center };
                TextBlock size = new TextBlock { Text = FormatBytes(backup.Bytes), Foreground = Muted, VerticalAlignment = VerticalAlignment.Center };
                Button restore = Btn(T("恢复", "Restore"), delegate
                {
                    try { controller.RestoreBackup(backup); refresh(); }
                    catch (Exception error) { MessageBox.Show(error.Message); }
                });
                Grid.SetColumn(name, 0); Grid.SetColumn(size, 1); Grid.SetColumn(restore, 2);
                row.Children.Add(name); row.Children.Add(size); row.Children.Add(restore);
                list.Children.Add(row);
            }
            page.Children.Add(Card(list));
            return new ScrollViewer { Content = page, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        }

        private static FrameworkElement DiagnosePage(MainForm controller, Action refresh)
        {
            StackPanel page = Page();
            TextBox report = new TextBox { IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, FontFamily = new FontFamily("Consolas"), FontSize = 12, Height = 460, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = Brushes.White, BorderBrush = Line };
            report.Text = BuildDiagnosis(controller);
            WrapPanel toolbar = new WrapPanel { Orientation = Orientation.Horizontal };
            toolbar.Children.Add(Btn(T("重新诊断", "Run again"), delegate { report.Text = BuildDiagnosis(controller); }, true));
            toolbar.Children.Add(Btn(T("复制报告", "Copy report"), delegate { Clipboard.SetText(report.Text); }));
            toolbar.Children.Add(Btn(T("导出诊断包", "Export"), delegate
            {
                Microsoft.Win32.SaveFileDialog dialog = new Microsoft.Win32.SaveFileDialog { Filter = "Text (*.txt)|*.txt", FileName = "dsh-diagnose.txt" };
                if (dialog.ShowDialog() == true) File.WriteAllText(dialog.FileName, report.Text, new UTF8Encoding(false));
            }));
            page.Children.Add(toolbar);
            page.Children.Add(Card(report));
            return page;
        }

        private static string BuildDiagnosis(MainForm controller)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("DSH 外部工具 " + Program.DisplayVersion);
            builder.AppendLine(T("时间: ", "Time: ") + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            builder.AppendLine("profile: " + (controller.Store == null ? "" : controller.Store.ProfileDir));
            builder.AppendLine("manifest: " + (controller.Store == null ? "" : controller.Store.ManifestPath));
            builder.AppendLine(T("DSH 进程: ", "DSH processes: ") + ManifestStore.DshProcessCount());
            if (controller.Store == null)
            {
                builder.AppendLine(T("还没有找到 profile。请在“修复工具”中选择包含 package.json 的目录。", "No profile found. Select a folder containing package.json in Repair tools."));
                return builder.ToString();
            }
            List<DiagItem> items = controller.Store.Diagnose();
            int errors = 0, warnings = 0;
            builder.AppendLine();
            foreach (DiagItem item in items)
            {
                builder.AppendLine("[" + item.Level + "] " + L.T(item.Title) + ": " + item.Detail);
                if (item.Level == "ERROR") errors++; else if (item.Level == "WARN") warnings++;
            }
            builder.AppendLine();
            builder.AppendLine(T("汇总: ", "Summary: ") + errors + T(" 个错误, ", " errors, ") + warnings + T(" 个警告", " warnings"));
            return builder.ToString();
        }

        private static FrameworkElement LogPage(MainForm controller, Action refresh)
        {
            StackPanel page = Page();
            ComboBox files = new ComboBox { Height = 30, Margin = new Thickness(0, 0, 8, 8), MinWidth = 260, MaxWidth = 420 };
            TextBox content = new TextBox { IsReadOnly = true, AcceptsReturn = true, FontFamily = new FontFamily("Consolas"), FontSize = 11, Height = 360, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, Background = Brushes.White, BorderBrush = Line };
            ListBox findings = new ListBox { Height = 120, Background = Brushes.White, BorderBrush = Line };
            List<LogFinding> results = new List<LogFinding>();
            List<string> paths = ManifestStore.FindLogFiles(controller.Store == null ? null : controller.Store.ProfileDir) ?? new List<string>();
            foreach (string path in paths) files.Items.Add(path);
            if (files.Items.Count > 0) files.SelectedIndex = 0;
            files.SelectionChanged += delegate
            {
                if (files.SelectedItem == null) return;
                try { content.Text = File.ReadAllText((string)files.SelectedItem); }
                catch (Exception error) { content.Text = error.Message; }
            };

            WrapPanel toolbar = new WrapPanel { Orientation = Orientation.Horizontal };
            toolbar.Children.Add(files);
            toolbar.Children.Add(Btn(T("刷新", "Refresh"), delegate { refresh(); }));
            toolbar.Children.Add(Btn(T("分析", "Analyze"), delegate
            {
                results = LogAnalyzer.Analyze(paths);
                List<string> labels = new List<string>();
                foreach (LogFinding finding in results)
                    labels.Add("[" + finding.Severity + "] " + L.T(finding.Title) + " ×" + finding.Count);
                findings.ItemsSource = labels;
                content.Text = labels.Count == 0 ? T("没有匹配到常见错误。", "No common errors matched.") : content.Text;
            }, true));
            toolbar.Children.Add(Btn(T("复制日志", "Copy log"), delegate { if (!string.IsNullOrEmpty(content.Text)) Clipboard.SetText(content.Text); }));
            toolbar.Children.Add(Btn(T("打开日志目录", "Open log folder"), delegate { controller.OpenLogFolder(files.SelectedItem as string); }));
            page.Children.Add(toolbar);
            page.Children.Add(Card(content));
            page.Children.Add(Heading(T("分析", "Analysis"), 13));
            page.Children.Add(Card(findings));
            findings.MouseDoubleClick += delegate
            {
                if (findings.SelectedIndex < 0 || findings.SelectedIndex >= results.Count) return;
                LogFinding finding = results[findings.SelectedIndex];
                MessageBox.Show(L.T(finding.Suggestion) + "\n\n" + T("样本：", "Sample: ") + "\n" + finding.Sample, L.T(finding.Title));
            };
            return new ScrollViewer { Content = page, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        }
        private static FrameworkElement WebPage(MainForm controller, Action refresh)
        {
            DshEnvironment.Refresh();
            StackPanel page = Page();
            StackPanel info = new StackPanel();
            info.Children.Add(Heading(T("Web profile（隔离）", "Web profile (isolated)")));
            info.Children.Add(Hint(T("Web 使用 %DSH_HOME%\\profiles\\web，与 desktop 的插件、设置、会话隔离。", "Web uses %DSH_HOME%\\profiles\\web, isolated from desktop plugins, settings and sessions.")));
            info.Children.Add(new TextBlock { Text = T("当前 DSH: ", "Current DSH: ") + (DshEnvironment.InstalledVersion ?? T("未找到", "not found")), Foreground = Ink, Margin = new Thickness(0, 4, 0, 0) });
            info.Children.Add(new TextBlock { Text = T("CLI: ", "CLI: ") + (DshEnvironment.CliBinPath ?? T("未找到", "not found")), Foreground = Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 8) });
            StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal };
            buttons.Children.Add(Btn(T("启动 Web 端 DSH", "Start Web DSH"), delegate
            {
                try
                {
                    if (!DshEnvironment.WebAvailable) { MessageBox.Show(T("未找到 DSH 可执行文件或 CLI 路径，无法启动 Web 端。", "DSH executable or CLI not found; cannot start Web.")); return; }
                    DshEnvironment.StartWeb();
                }
                catch (Exception error) { MessageBox.Show(error.Message); }
            }, true));
            buttons.Children.Add(Btn(T("复制 cmd 命令", "Copy cmd"), delegate { Clipboard.SetText(DshEnvironment.WebCommandDisplay); }));
            info.Children.Add(buttons);
            page.Children.Add(Card(info));
            return page;
        }

        private static FrameworkElement RepairPage(MainForm controller, Action refresh)
        {
            StackPanel page = Page();
            StackPanel deps = new StackPanel();
            deps.Children.Add(Heading(T("依赖修复", "Dependency repair")));
            deps.Children.Add(Hint(T("插件目录缺失或 node_modules 损坏时，在 profile 目录执行 pnpm install；会打开终端。", "Run pnpm install in the profile folder when plugins or node_modules are broken; a terminal opens.")));
            deps.Children.Add(Btn(T("打开终端修依赖", "Open terminal"), delegate { controller.OpenPnpmTerminal(); }, true));
            page.Children.Add(Card(deps));

            StackPanel dirs = new StackPanel();
            dirs.Children.Add(Heading(T("目录", "Folders")));
            StackPanel dirButtons = new StackPanel { Orientation = Orientation.Horizontal };
            dirButtons.Children.Add(Btn(T("配置目录", "Config"), delegate { if (controller.Store != null) controller.OpenFolder(controller.Store.ProfileDir); }));
            dirButtons.Children.Add(Btn(T("日志目录", "Logs"), delegate { controller.OpenLogFolder(null); }));
            dirButtons.Children.Add(Btn(T("工具目录", "Tools"), delegate { controller.OpenFolder(AppContext.BaseDirectory); }));
            dirButtons.Children.Add(Btn("README", delegate { controller.OpenReadme(); }));
            dirs.Children.Add(dirButtons);
            page.Children.Add(Card(dirs));

            StackPanel profile = new StackPanel();
            profile.Children.Add(Heading("profile"));
            profile.Children.Add(Hint(controller.Store == null ? T("未找到 profile", "No profile found") : controller.Store.ManifestPath));
            profile.Children.Add(Btn(T("选择 profile 目录…", "Select profile folder…"), delegate { controller.ChooseProfile(); refresh(); }));
            page.Children.Add(Card(profile));
            return new ScrollViewer { Content = page, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        }

        private static FrameworkElement ReinstallPage(MainForm controller, Action refresh)
        {
            DshEnvironment.Refresh();
            StackPanel page = Page();
            StackPanel current = new StackPanel();
            current.Children.Add(Heading(T("当前安装", "Current install")));
            current.Children.Add(new TextBlock { Text = T("版本: ", "Version: ") + (DshEnvironment.InstalledVersion ?? T("未找到", "not found")), Foreground = Ink, Margin = new Thickness(0, 2, 0, 0) });
            current.Children.Add(new TextBlock { Text = L.T(DshEnvironment.StateText) + "  ·  " + DshEnvironment.SupportedLabel, Foreground = DshEnvironment.State == DshVersionState.Matched ? Success : Danger, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 4, 0, 0) });
            current.Children.Add(Hint(DshEnvironment.ReinstallAllowed ? T("版本匹配，可以打开安装包覆盖安装。个人 profile 不会被删除。", "Version matches; the installer may be opened. Personal profile is not removed.") : T("当前 DSH 版本不在验证范围内，重装入口已禁用，避免装错版本。", "Current DSH version is outside the verified range; reinstall is disabled to avoid the wrong version.")));
            page.Children.Add(Card(current));

            StackPanel action = new StackPanel();
            action.Children.Add(Heading(T("打开安装包覆盖安装", "Open installer to reinstall")));
            action.Children.Add(Hint(T("不会自动卸载；安装器可能要求管理员权限。", "Nothing is uninstalled automatically; the installer may require administrator rights.")));
            string found = DshEnvironment.FindInstaller();
            action.Children.Add(new TextBlock { Text = T("自动查找: ", "Auto-detect: ") + (found ?? T("未找到", "not found")), Foreground = Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) });
            StackPanel buttons = new StackPanel { Orientation = Orientation.Horizontal };
            Button open = Btn(found == null ? T("选择安装包…", "Select installer…") : T("打开安装包", "Open installer"), delegate
            {
                if (!DshEnvironment.ReinstallAllowed) { MessageBox.Show(T("版本不匹配，重装入口已禁用。", "Version mismatch; reinstall is disabled.")); return; }
                string installer = DshEnvironment.FindInstaller();
                if (string.IsNullOrEmpty(installer))
                {
                    Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog { Filter = "Installer (*.exe)|*.exe|All files (*.*)|*.*", CheckFileExists = true };
                    if (dialog.ShowDialog() != true) return;
                    installer = dialog.FileName;
                }
                if (!DshEnvironment.LooksLikeInstaller(installer)) { MessageBox.Show(T("这个文件看起来不是 DSH 安装包。", "This file does not look like a DSH installer.")); return; }
                if (ManifestStore.DshProcessCount() > 0 && MessageBox.Show(T("DSH 正在运行。安装器通常要求先退出 DSH。仍要打开吗？", "DSH is running. The installer usually requires it to be closed. Open anyway?"), T("DSH 正在运行", "DSH is running"), MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
                try { Process.Start(new ProcessStartInfo(installer) { UseShellExecute = true }); }
                catch (Exception error) { MessageBox.Show(error.Message); }
            }, true);
            open.IsEnabled = DshEnvironment.ReinstallAllowed;
            buttons.Children.Add(open);
            buttons.Children.Add(Btn(T("重新检测版本", "Check version again"), delegate { DshEnvironment.Refresh(); refresh(); }));
            buttons.Children.Add(Btn(T("打开安装目录", "Open install folder"), delegate { try { string exe = ManifestStore.FindDshExecutable(); if (!string.IsNullOrEmpty(exe)) Process.Start(new ProcessStartInfo(Path.GetDirectoryName(exe)) { UseShellExecute = true }); } catch { } }));
            action.Children.Add(buttons);
            page.Children.Add(Card(action));
            return page;
        }
        private static FrameworkElement AboutPage()
        {
            StackPanel page = Page();
            StackPanel hero = new StackPanel();
            hero.Children.Add(Heading("DSH 外部工具 " + Program.DisplayVersion, 22));
            hero.Children.Add(Hint(T("便携版，单个 EXE，点开即用。不加载 DSH / Node / Electron；独立运行，不依赖 DSH 插件。", "Portable, single EXE, ready to run. Does not load DSH / Node / Electron; standalone, no DSH plugin required.")));
            page.Children.Add(Card(hero));

            StackPanel info = new StackPanel();
            info.Children.Add(new TextBlock { Text = "EXE: " + (Environment.ProcessPath ?? ""), Foreground = Muted, TextWrapping = TextWrapping.Wrap, FontSize = 11 });
            info.Children.Add(new TextBlock { Text = "profile: " + (ManifestStore.ResolveProfile(null) ?? T("未找到", "not found")), Foreground = Muted, TextWrapping = TextWrapping.Wrap, FontSize = 11, Margin = new Thickness(0, 4, 0, 0) });
            info.Children.Add(new TextBlock { Text = T("DSH: ", "DSH: ") + (DshEnvironment.InstalledVersion ?? T("未找到", "not found")) + T("（验证 ", " (verified ") + DshEnvironment.SupportedLabel + "）", FontSize = 11, Foreground = Muted, Margin = new Thickness(0, 4, 0, 0) });
            info.Children.Add(new TextBlock { Text = T("受保护插件（不能禁用）:", "Protected plugins (cannot be disabled):"), FontSize = 11, Foreground = Muted, Margin = new Thickness(0, 8, 0, 0) });
            info.Children.Add(new TextBlock { Text = string.Join(", ", ManifestStore.ProtectedNames), FontSize = 11, Foreground = Muted, TextWrapping = TextWrapping.Wrap });
            page.Children.Add(Card(info));

            StackPanel links = new StackPanel();
            links.Children.Add(Heading(T("链接与许可", "Links and licenses"), 13));
            links.Children.Add(Link("项目 / Project", "https://github.com/745403lkh/dsh-external-tools"));
            links.Children.Add(Link("作者 / Author", "https://github.com/745403lkh"));
            links.Children.Add(Link("MIT License", "https://github.com/745403lkh/dsh-external-tools/blob/main/LICENSE"));
            links.Children.Add(Hint(T("本项目以 MIT 许可证开源。界面基于 WPF 与 .NET 构建；WPF 和 .NET 由 Microsoft 以 MIT 许可证提供，本项目与 Microsoft 无隶属或官方背书关系。自包含发布包含 .NET 运行时，请保留 LICENSE-MIT.txt、dotnet-LICENSE.txt 与 dotnet-ThirdPartyNotices.txt。", "This project is MIT-licensed. The shell is built with WPF and .NET; WPF and .NET are provided by Microsoft under MIT. This project is not affiliated with or endorsed by Microsoft. Self-contained builds include the .NET runtime; keep LICENSE-MIT.txt, dotnet-LICENSE.txt and dotnet-ThirdPartyNotices.txt.")));
            page.Children.Add(Card(links));
            return new ScrollViewer { Content = page, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        }

        private static TextBlock Link(string label, string url)
        {
            TextBlock block = new TextBlock { FontSize = 11, Margin = new Thickness(0, 2, 0, 2) };
            Hyperlink link = new Hyperlink(new Run(label + ": " + url)) { NavigateUri = new Uri(url) };
            link.RequestNavigate += delegate { try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { } };
            block.Inlines.Add(link);
            return block;
        }

        private static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return bytes + " B";
            if (bytes < 1024 * 1024) return (bytes / 1024.0).ToString("0.0") + " KB";
            return (bytes / (1024.0 * 1024.0)).ToString("0.0") + " MB";
        }
    }
}
