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
                case "plugin": title = "插件控制"; description = "查看所有插件，禁用可疑项。"; return PluginPage(controller, refresh);
                case "safety": title = "安全模式"; description = "只保留核心 bundle，快速定位启动问题。"; return SafetyPage(controller, refresh);
                case "backup": title = "备份恢复"; description = "恢复 package.json，恢复前自动备份。"; return BackupPage(controller, refresh);
                case "web": title = "Web 端 DSH"; description = "启动独立 web profile，用浏览器打开。"; return WebPage(controller, refresh);
                case "diagnose": title = "一键诊断"; description = "检查配置、依赖、日志和进程。"; return DiagnosePage(controller, refresh);
                case "log": title = "日志分析"; description = "查看日志，自动分析常见错误。"; return LogPage(controller, refresh);
                case "repair": title = "修复工具"; description = "修依赖、打开目录、切换 profile。"; return RepairPage(controller, refresh);
                case "install": title = "重装 DSH"; description = "打开安装包覆盖安装，不自动卸载。"; return ReinstallPage(controller, refresh);
                case "about": title = "关于"; description = "便携版说明、路径与许可。"; return AboutPage();
                default: title = "外部工具"; description = ""; return new StackPanel();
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

        private static FrameworkElement PluginPage(MainForm controller, Action refresh)
        {
            StackPanel page = Page();
            controller.RefreshState();
            ProfileSnapshot snapshot = controller.Snapshot;

            StackPanel toolbar = new StackPanel { Orientation = Orientation.Horizontal };
            TextBox filter = new TextBox { Width = 260, Height = 30, Margin = new Thickness(0, 0, 8, 0), VerticalContentAlignment = VerticalAlignment.Center };
            toolbar.Children.Add(filter);
            toolbar.Children.Add(Btn(T("刷新", "Refresh"), delegate { refresh(); }));
            page.Children.Add(toolbar);

            StackPanel rows = new StackPanel();
            if (snapshot == null || snapshot.Bundles == null)
            {
                rows.Children.Add(Hint(T("没有找到 profile。", "No profile found.")));
            }
            else
            {
                foreach (BundleInfo bundle in snapshot.Bundles)
                {
                    Border row = new Border { BorderBrush = Line, BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(0, 8, 0, 8), Background = Brushes.White };
                    Grid grid = new Grid();
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(72) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition());
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });

                    TextBlock status = new TextBlock { Text = bundle.Enabled ? T("启用", "Enabled") : T("禁用", "Disabled"), Foreground = bundle.Enabled ? Success : Muted, VerticalAlignment = VerticalAlignment.Center };
                    TextBlock name = new TextBlock { Text = bundle.Name, FontWeight = FontWeights.SemiBold, Foreground = Ink, VerticalAlignment = VerticalAlignment.Center };
                    TextBlock version = new TextBlock { Text = bundle.Version ?? "", Foreground = Muted, VerticalAlignment = VerticalAlignment.Center };
                    StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal };
                    bool captured = bundle.Enabled;
                    actions.Children.Add(Btn(captured ? T("禁用", "Disable") : T("启用", "Enable"), delegate
                    {
                        try
                        {
                            if (!controller.AllowWrite()) return;
                            controller.SetBundle(bundle.Name, !captured);
                            refresh();
                        }
                        catch (Exception error) { MessageBox.Show(error.Message); }
                    }));
                    actions.Children.Add(Btn(T("详情", "Details"), delegate
                    {
                        MessageBox.Show(
                            (L.IsEnglish ? "Plugin: " : "插件：") + bundle.Name + "\n" +
                            (L.IsEnglish ? "Version: " : "版本：") + (bundle.Version ?? "-") + "\n" +
                            (L.IsEnglish ? "Status: " : "状态：") + (bundle.Enabled ? T("启用", "enabled") : T("禁用", "disabled")),
                            T("插件详情", "Plugin details"));
                    }));
                    grid.Children.Add(status); Grid.SetColumn(status, 0);
                    grid.Children.Add(name); Grid.SetColumn(name, 1);
                    grid.Children.Add(version); Grid.SetColumn(version, 2);
                    grid.Children.Add(actions); Grid.SetColumn(actions, 3);
                    row.Child = grid;
                    rows.Children.Add(row);
                }
            }
            filter.TextChanged += delegate
            {
                string term = filter.Text.Trim();
                foreach (UIElement child in rows.Children)
                {
                    Border border = child as Border;
                    if (border == null) continue;
                    bool visible = string.IsNullOrEmpty(term) || (border.Child as Grid) == null;
                    if (!visible)
                    {
                        Grid g = (Grid)border.Child;
                        foreach (UIElement item in g.Children)
                        {
                            TextBlock block = item as TextBlock;
                            if (block != null && block.Text.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) visible = true;
                        }
                    }
                    border.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
                }
            };
            page.Children.Add(Card(rows));
            return new ScrollViewer { Content = page, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        }

        private static FrameworkElement SafetyPage(MainForm controller, Action refresh)
        {
            StackPanel page = Page();
            StackPanel safe = new StackPanel();
            safe.Children.Add(Heading(T("安全模式", "Safe mode")));
            safe.Children.Add(Hint(T("只保留 dsh-base / dsh-web-app，其余 bundle 临时移出启动列表；写入前自动备份。", "Keep only dsh-base / dsh-web-app; other bundles are removed from the start list after a backup.")));
            safe.Children.Add(Btn(T("进入安全模式", "Enter safe mode"), delegate { try { controller.ToggleSafeMode(false); refresh(); } catch (Exception e) { MessageBox.Show(e.Message); } }, true));
            safe.Children.Add(Btn(T("安全模式并启动", "Enter and start"), delegate { try { controller.ToggleSafeMode(true); refresh(); } catch (Exception e) { MessageBox.Show(e.Message); } }));
            page.Children.Add(Card(safe));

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
            StackPanel toolbar = new StackPanel { Orientation = Orientation.Horizontal };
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
            ComboBox files = new ComboBox { Height = 30, Margin = new Thickness(0, 0, 8, 8), MinWidth = 420 };
            TextBox content = new TextBox { IsReadOnly = true, AcceptsReturn = true, FontFamily = new FontFamily("Consolas"), FontSize = 11, Height = 380, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = Brushes.White, BorderBrush = Line };
            TextBox findings = new TextBox { IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 120, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Background = Brushes.White, BorderBrush = Line };
            List<string> paths = ManifestStore.FindLogFiles(controller.Store == null ? null : controller.Store.ProfileDir) ?? new List<string>();
            foreach (string path in paths) files.Items.Add(path);
            if (files.Items.Count > 0) files.SelectedIndex = 0;
            files.SelectionChanged += delegate
            {
                if (files.SelectedItem == null) return;
                try { content.Text = File.ReadAllText((string)files.SelectedItem); }
                catch (Exception error) { content.Text = error.Message; }
            };
            StackPanel toolbar = new StackPanel { Orientation = Orientation.Horizontal };
            toolbar.Children.Add(files);
            toolbar.Children.Add(Btn(T("刷新", "Refresh"), delegate { refresh(); }));
            toolbar.Children.Add(Btn(T("分析", "Analyze"), delegate
            {
                List<LogFinding> results = LogAnalyzer.Analyze(paths);
                StringBuilder builder = new StringBuilder();
                foreach (LogFinding finding in results)
                    builder.AppendLine("[" + finding.Severity + "] " + finding.Title + " ×" + finding.Count + "\n  " + finding.Suggestion);
                findings.Text = builder.Length == 0 ? T("没有匹配到常见错误。", "No common errors matched.") : builder.ToString();
            }, true));
            toolbar.Children.Add(Btn(T("打开日志目录", "Open log folder"), delegate { controller.OpenLogFolder(files.SelectedItem as string); }));
            page.Children.Add(toolbar);
            page.Children.Add(Card(content));
            page.Children.Add(Heading(T("分析", "Analysis"), 13));
            page.Children.Add(Card(findings));
            if (files.Items.Count > 0) files.SelectionChanged += delegate { };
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
            StackPanel card = new StackPanel();
            card.Children.Add(Heading(T("打开安装包覆盖安装", "Open installer to reinstall")));
            card.Children.Add(Hint(T("不会自动卸载；安装器可能要求管理员权限。", "Nothing is uninstalled automatically; the installer may require administrator rights.")));
            card.Children.Add(new TextBlock { Text = T("自动查找: ", "Auto-detect: ") + (DshEnvironment.FindInstaller() ?? T("未找到", "not found")), Foreground = Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) });
            card.Children.Add(Btn(T("选择并打开安装包", "Select and open installer"), delegate
            {
                Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog { Filter = "Installer (*.exe)|*.exe|All files (*.*)|*.*", CheckFileExists = true };
                if (dialog.ShowDialog() == true) { try { Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true }); } catch (Exception error) { MessageBox.Show(error.Message); } }
            }, true));
            page.Children.Add(Card(card));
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
