using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace WpfShell
{
    public enum BackupMode
    {
        Config,
        Standard,
        Full,
        Hamster,
        Custom
    }

    public class WorkspaceEntry
    {
        public string Path;
        public string Title;
        public bool Selected;
    }

    public class BackupOptions
    {
        public BackupMode Mode = BackupMode.Standard;
        public bool IncludeConfig = true;
        public bool IncludeSettings = true;
        public bool IncludeSessions = true;
        public bool IncludeAttachments = true;
        public bool IncludePluginData = true;
        public bool IncludeWorkspaceIndex = true;
        public bool IncludeLinkedSources;
        public bool IncludeWorkspaces;
        public bool IncludeNodeModules;
        public bool IncludeBrowserEngine;
        public bool IncludeRuntime;
        public bool IncludeCache;
        public bool IncludeLogs;
        public List<string> Workspaces = new List<string>();
        public List<string> ExcludeGlobs = new List<string>();
        public string CredentialPassword;
    }

    public class BackupItem
    {
        public string Id;
        public string Name;
        public string Category;
        public string Kind;
        public string SourcePath;
        public string TargetRoot;
        public string RelativeTarget;
        public long Bytes;
        public int FileCount;
        public int SkippedCount;
        public bool Included = true;
        public string Note;
    }

    public class BackupManifest
    {
        public int SchemaVersion = 1;
        public string CreatedAt;
        public string AppVersion;
        public string DshVersion;
        public string Mode;
        public string ProfileDir;
        public string DshHome;
        public string BackupFolder;
        public long TotalBytes;
        public int FileCount;
        public List<BackupItem> Items = new List<BackupItem>();
        public List<string> Warnings = new List<string>();
        public string Notes;
    }

    public class BackupProgress
    {
        public string Phase;
        public string Current;
        public long BytesDone;
        public long BytesTotal;
        public int FilesDone;
        public int FilesTotal;
    }

    public class BackupPlan
    {
        public BackupOptions Options;
        public List<BackupItem> Items = new List<BackupItem>();
        public List<string> Warnings = new List<string>();
        public long TotalBytes;
        public int FileCount;
    }

    public class BackupResult
    {
        public string Path;
        public BackupManifest Manifest;
        public List<string> Warnings = new List<string>();
    }

    public class RestoreResult
    {
        public int Files;
        public List<string> Warnings = new List<string>();
        public string SafetyPath;
    }

    public class FullBackupService
    {
        private static readonly string[] WorkspaceSkip = { ".git", "node_modules", "dist", "build", ".next", "target", ".venv", "venv", "__pycache__" };
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            IncludeFields = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly string profileDir;
        private readonly string dshHome;
        private readonly string backupRoot;

        public static string DefaultBackupRoot
        {
            get
            {
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return Path.Combine(local, "dsh-external-tools", "full-backups");
            }
        }

        /// <summary>Electron userData directory that carries the desktop shell's own settings.</summary>
        private static string DesktopAppDir
        {
            get
            {
                string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                return Path.Combine(roaming, "@deepseek-ai", "dsh-desktop");
            }
        }

        public FullBackupService(string profileDir, string dshHome, string backupRoot = null)
        {
            this.profileDir = Path.GetFullPath(profileDir);
            this.dshHome = Path.GetFullPath(dshHome);
            this.backupRoot = string.IsNullOrEmpty(backupRoot) ? DefaultBackupRoot : Path.GetFullPath(backupRoot);
        }

        public static string DetectDshHome(string profileDir)
        {
            DirectoryInfo profile = new DirectoryInfo(Path.GetFullPath(profileDir));
            if (profile.Parent != null && profile.Parent.Parent != null) return profile.Parent.Parent.FullName;
            return profile.Parent == null ? profile.FullName : profile.Parent.FullName;
        }

        public string BackupRoot
        {
            get { return backupRoot; }
        }

        public static List<WorkspaceEntry> ReadWorkspaces(string profileDir)
        {
            List<WorkspaceEntry> result = new List<WorkspaceEntry>();
            string dshHome = DetectDshHome(profileDir);
            string path = Path.Combine(dshHome, "storages", "workspace.json");
            if (!File.Exists(path)) return result;
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path, Encoding.UTF8)))
                {
                    JsonElement tables;
                    if (!doc.RootElement.TryGetProperty("tables", out tables)) return result;
                    JsonElement workspaces;
                    if (!tables.TryGetProperty("workspaces", out workspaces)) return result;
                    foreach (JsonProperty property in workspaces.EnumerateObject())
                    {
                        JsonElement value = property.Value;
                        if (value.ValueKind != JsonValueKind.Object) continue;
                        JsonElement pathValue;
                        JsonElement titleValue;
                        string root = value.TryGetProperty("path", out pathValue) ? pathValue.GetString() : null;
                        if (string.IsNullOrEmpty(root)) continue;
                        string title = value.TryGetProperty("title", out titleValue) ? titleValue.GetString() : Path.GetFileName(root);
                        result.Add(new WorkspaceEntry { Path = root, Title = string.IsNullOrEmpty(title) ? Path.GetFileName(root) : title, Selected = true });
                    }
                }
            }
            catch { }
            return result;
        }

        public static List<BackupManifest> ListBackups(string profileDir, string backupRoot = null)
        {
            List<BackupManifest> result = new List<BackupManifest>();
            string root = string.IsNullOrEmpty(backupRoot) ? DefaultBackupRoot : backupRoot;
            if (!Directory.Exists(root)) return result;
            foreach (string dir in Directory.GetDirectories(root))
            {
                string manifest = Path.Combine(dir, "manifest.json");
                if (!File.Exists(manifest)) continue;
                try
                {
                    BackupManifest value = JsonSerializer.Deserialize<BackupManifest>(File.ReadAllText(manifest, Encoding.UTF8), JsonOptions);
                    if (value != null)
                    {
                        if (string.IsNullOrEmpty(value.BackupFolder)) value.BackupFolder = dir;
                        result.Add(value);
                    }
                }
                catch { }
            }
            result.Sort(delegate (BackupManifest a, BackupManifest b) { return string.Compare(b.CreatedAt, a.CreatedAt, StringComparison.Ordinal); });
            return result;
        }

        private void ApplyMode(BackupOptions options)
        {
            if (options.Mode == BackupMode.Config)
            {
                options.IncludeConfig = true;
                options.IncludeSettings = true;
                options.IncludeSessions = false;
                options.IncludeAttachments = false;
                options.IncludePluginData = false;
                options.IncludeWorkspaceIndex = false;
                options.IncludeLinkedSources = false;
                options.IncludeWorkspaces = false;
                options.IncludeNodeModules = false;
                options.IncludeBrowserEngine = false;
                options.IncludeRuntime = false;
                options.IncludeCache = false;
                options.IncludeLogs = false;
            }
            else if (options.Mode == BackupMode.Standard)
            {
                options.IncludeConfig = true;
                options.IncludeSettings = true;
                options.IncludeSessions = true;
                options.IncludeAttachments = true;
                options.IncludePluginData = true;
                options.IncludeWorkspaceIndex = true;
                options.IncludeLinkedSources = false;
                options.IncludeWorkspaces = false;
                options.IncludeNodeModules = false;
                options.IncludeBrowserEngine = false;
                options.IncludeRuntime = false;
                options.IncludeCache = false;
                options.IncludeLogs = false;
            }
            else if (options.Mode == BackupMode.Full || options.Mode == BackupMode.Hamster)
            {
                options.IncludeConfig = true;
                options.IncludeSettings = true;
                options.IncludeSessions = true;
                options.IncludeAttachments = true;
                options.IncludePluginData = true;
                options.IncludeWorkspaceIndex = true;
                options.IncludeLinkedSources = true;
                options.IncludeWorkspaces = true;
                if (options.Mode == BackupMode.Hamster)
                {
                    options.IncludeNodeModules = true;
                    options.IncludeBrowserEngine = true;
                    options.IncludeRuntime = true;
                    options.IncludeCache = true;
                    options.IncludeLogs = true;
                }
            }
        }

        public BackupPlan BuildPlan(BackupOptions options, CancellationToken token, IProgress<BackupProgress> progress = null)
        {
            ApplyMode(options);
            BackupPlan plan = new BackupPlan { Options = options };
            List<WorkspaceEntry> workspaces = ReadWorkspaces(profileDir);
            if (options.IncludeWorkspaces)
            {
                if (options.Workspaces == null || (options.Workspaces.Count == 0 && options.Mode != BackupMode.Custom)) options.Workspaces = workspaces.Select(delegate (WorkspaceEntry w) { return w.Path; }).ToList();
            }

            if (options.IncludeConfig)
            {
                foreach (string name in new[] { "package.json", "pnpm-lock.yaml", "pnpm-workspace.yaml", "cordis.yml", "cordis.patch.yml", "gro.ngilp-hsd-versions.json" })
                {
                    AddFile(plan, "config-" + SafeId(name), name, "config", Path.Combine(profileDir, name), profileDir, name, options, token, progress);
                }
                AddDir(plan, "config-plugin-manager", ".plugin-manager", "config", Path.Combine(profileDir, ".plugin-manager"), profileDir, ".plugin-manager", options, token, progress);
            }

            if (options.IncludeSettings)
            {
                // 0.3.x keeps the runtime settings in settings.json; the YAML files are the
                // 0.2.x layout and its migration source, so both are offered.
                foreach (string name in new[] { "settings.yaml", "settings.json", "settings.yaml.imported" })
                {
                    AddFile(plan, "settings-" + SafeId(name), name, "settings", Path.Combine(dshHome, name), dshHome, name, options, token, progress);
                }
                string desktopDir = Path.Combine(DesktopAppDir, "desktop");
                AddFile(plan, "settings-desktop", "desktop settings.json", "settings",
                    Path.Combine(desktopDir, "settings.json"), desktopDir, "settings.json", options, token, progress);
            }

            if (options.IncludeSessions)
            {
                AddDir(plan, "sessions", "sessions", "sessions", Path.Combine(dshHome, "sessions"), dshHome, "sessions", options, token, progress);
            }
            if (options.IncludeAttachments)
            {
                AddDir(plan, "attachments", "attachments", "attachments", Path.Combine(dshHome, "attachments"), dshHome, "attachments", options, token, progress);
            }
            if (options.IncludePluginData)
            {
                AddDir(plan, "plugin-storages", "storages", "plugin-data", Path.Combine(dshHome, "storages"), dshHome, "storages", options, token, progress);
                foreach (string name in new[] { "ai-search", "ai-analyze", "dsh-ai-article", "dsh-ai-cut", "dsh_wechat", "wechat", "whale-audio", "whale-bubble-imgs", "whale-roles", "office-kit" })
                {
                    AddDir(plan, "plugin-" + SafeId(name), name, "plugin-data", Path.Combine(dshHome, name), dshHome, name, options, token, progress);
                }
            }
            else if (options.IncludeWorkspaceIndex)
            {
                AddFile(plan, "workspace-index", "workspace.json", "workspace-index", Path.Combine(dshHome, "storages", "workspace.json"), dshHome, Path.Combine("storages", "workspace.json"), options, token, progress);
            }

            if (options.IncludeLinkedSources)
            {
                foreach (string source in ReadLinkedSources(plan.Warnings))
                {
                    if (!Directory.Exists(source)) { plan.Warnings.Add("linked source missing: " + source); continue; }
                    AddDir(plan, "linked-" + SafeId(Path.GetFileName(source)), Path.GetFileName(source), "linked-source", source, Path.GetDirectoryName(source), Path.GetFileName(source), options, token, progress, true);
                }
            }

            if (options.IncludeWorkspaces)
            {
                foreach (string path in options.Workspaces)
                {
                    token.ThrowIfCancellationRequested();
                    if (!Directory.Exists(path)) { plan.Warnings.Add("workspace missing: " + path); continue; }
                    AddDir(plan, "workspace-" + SafeId(Path.GetFileName(path)), path, "workspace", path, Path.GetDirectoryName(path), Path.GetFileName(path), options, token, progress, true);
                }
            }

            if (options.IncludeNodeModules)
                AddDir(plan, "node-modules", "node_modules", "advanced", Path.Combine(profileDir, "node_modules"), profileDir, "node_modules", options, token, progress);
            if (options.IncludeBrowserEngine)
                AddDir(plan, "browser-engine", "browser engine", "advanced", Path.Combine(dshHome, "storages", "dsh-ai-browser", "engine"), dshHome, Path.Combine("storages", "dsh-ai-browser", "engine"), options, token, progress);
            if (options.IncludeRuntime)
                AddDir(plan, "runtime", "DSH runtime", "advanced", Path.Combine(dshHome, "dsh-runtimes"), dshHome, "dsh-runtimes", options, token, progress);
            if (options.IncludeCache)
            {
                AddDir(plan, "cache", "cache", "advanced", Path.Combine(dshHome, "cache"), dshHome, "cache", options, token, progress);
                AddDir(plan, "profile-cache", "profile cache", "advanced", Path.Combine(profileDir, "cache"), profileDir, "cache", options, token, progress);
            }
            if (options.IncludeLogs)
            {
                AddDir(plan, "logs", "logs", "advanced", Path.Combine(dshHome, "logs"), dshHome, "logs", options, token, progress);
                AddFile(plan, "log-hub", "hub.log", "advanced", Path.Combine(profileDir, "hub.log"), profileDir, "hub.log", options, token, progress);
                string operations = Path.Combine(DesktopAppDir, "plugin-operations");
                AddFile(plan, "log-plugin-operations", "plugin operations", "advanced",
                    Path.Combine(operations, "operations.jsonl"), operations, "operations.jsonl", options, token, progress);
            }

            plan.Items = plan.Items.Where(delegate (BackupItem i) { return i.Included; }).ToList();
            plan.TotalBytes = plan.Items.Sum(delegate (BackupItem i) { return i.Bytes; });
            plan.FileCount = plan.Items.Sum(delegate (BackupItem i) { return i.FileCount; });
            return plan;
        }

        private List<string> ReadLinkedSources(List<string> warnings)
        {
            List<string> result = new List<string>();
            string path = Path.Combine(profileDir, "package.json");
            if (!File.Exists(path)) return result;
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path, Encoding.UTF8)))
                {
                    JsonElement deps;
                    if (!doc.RootElement.TryGetProperty("dependencies", out deps)) return result;
                    foreach (JsonProperty property in deps.EnumerateObject())
                    {
                        string spec = property.Value.GetString() ?? "";
                        if (!spec.StartsWith("link:", StringComparison.OrdinalIgnoreCase) && !spec.StartsWith("file:", StringComparison.OrdinalIgnoreCase)) continue;
                        string raw = spec.Substring(5);
                        string full = Path.IsPathRooted(raw) ? raw : Path.GetFullPath(Path.Combine(profileDir, raw));
                        if (!result.Contains(full, StringComparer.OrdinalIgnoreCase)) result.Add(full);
                    }
                }
            }
            catch (Exception error) { warnings.Add("dependencies: " + error.Message); }
            return result;
        }

        private void AddFile(BackupPlan plan, string id, string name, string category, string source, string targetRoot, string relativeTarget, BackupOptions options, CancellationToken token, IProgress<BackupProgress> progress)
        {
            if (!File.Exists(source)) return;
            token.ThrowIfCancellationRequested();
            FileInfo file = new FileInfo(source);
            plan.Items.Add(new BackupItem { Id = id, Name = name, Category = category, Kind = "file", SourcePath = source, TargetRoot = targetRoot, RelativeTarget = relativeTarget, Bytes = file.Length, FileCount = 1 });
            if (progress != null) progress.Report(new BackupProgress { Phase = "estimate", Current = name, BytesDone = file.Length, BytesTotal = file.Length, FilesDone = 1, FilesTotal = 1 });
        }

        private void AddDir(BackupPlan plan, string id, string name, string category, string source, string targetRoot, string relativeTarget, BackupOptions options, CancellationToken token, IProgress<BackupProgress> progress, bool allowWorkspaceSkip = false)
        {
            if (!Directory.Exists(source)) return;
            token.ThrowIfCancellationRequested();
            BackupItem item = new BackupItem { Id = id, Name = name, Category = category, Kind = "dir", SourcePath = source, TargetRoot = targetRoot, RelativeTarget = relativeTarget };
            long bytes = 0;
            int files = 0;
            foreach (string file in EnumerateFiles(source, source, options, category, allowWorkspaceSkip, token))
            {
                bytes += new FileInfo(file).Length;
                files++;
                if (files % 200 == 0 && progress != null) progress.Report(new BackupProgress { Phase = "estimate", Current = name, BytesDone = bytes, BytesTotal = bytes, FilesDone = files, FilesTotal = files });
            }
            item.Bytes = bytes;
            item.FileCount = files;
            plan.Items.Add(item);
        }

        private IEnumerable<string> EnumerateFiles(string root, string current, BackupOptions options, string category, bool allowWorkspaceSkip, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            string[] entries;
            try { entries = Directory.GetFileSystemEntries(current); } catch { yield break; }
            foreach (string entry in entries)
            {
                token.ThrowIfCancellationRequested();
                string relative = Path.GetRelativePath(root, entry).Replace('\\', '/');
                if (ShouldSkip(relative, category, options, allowWorkspaceSkip)) continue;
                FileAttributes attributes;
                try { attributes = File.GetAttributes(entry); } catch { continue; }
                if ((attributes & FileAttributes.Directory) != 0)
                {
                    if ((attributes & FileAttributes.ReparsePoint) != 0) continue;
                    foreach (string nested in EnumerateFiles(root, entry, options, category, allowWorkspaceSkip, token)) yield return nested;
                }
                else yield return entry;
            }
        }

        private bool ShouldSkip(string relative, string category, BackupOptions options, bool allowWorkspaceSkip)
        {
            if (string.IsNullOrEmpty(relative)) return false;
            if (category == "plugin-data" && relative.StartsWith("dsh-ai-browser/engine", StringComparison.OrdinalIgnoreCase) && !options.IncludeBrowserEngine) return true;
            if (allowWorkspaceSkip && (category == "workspace" || category == "linked-source") && !options.IncludeNodeModules)
            {
                foreach (string segment in relative.Split('/')) if (WorkspaceSkip.Contains(segment, StringComparer.OrdinalIgnoreCase)) return true;
            }
            foreach (string glob in options.ExcludeGlobs)
            {
                if (GlobMatch(relative, glob)) return true;
            }
            return false;
        }

        private static bool GlobMatch(string path, string pattern)
        {
            if (string.IsNullOrWhiteSpace(pattern)) return false;
            string regex = "^" + System.Text.RegularExpressions.Regex.Escape(pattern.Replace('\\', '/')).Replace("\\*\\*", ".*").Replace("\\*", "[^/]*").Replace("\\?", ".") + "$";
            return System.Text.RegularExpressions.Regex.IsMatch(path, regex, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }

        public BackupResult CreateBackup(BackupOptions options, CancellationToken token, IProgress<BackupProgress> progress)
        {
            BackupPlan plan = BuildPlan(options, token, progress);
            long free = GetFreeSpace(BackupRoot);
            if (free > 0 && plan.TotalBytes + 16L * 1024 * 1024 > free) throw new IOException("备份空间不足。需要 " + plan.TotalBytes + " 字节，可用 " + free + " 字节。");
            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string staging = Path.Combine(BackupRoot, stamp + ".partial");
            string final = Path.Combine(BackupRoot, stamp);
            Directory.CreateDirectory(staging);
            long total = plan.TotalBytes;
            int totalFiles = plan.FileCount;
            long done = 0;
            int doneFiles = 0;
            List<string> warnings = new List<string>(plan.Warnings);
            try
            {
                foreach (BackupItem item in plan.Items)
                {
                    token.ThrowIfCancellationRequested();
                    string itemRoot = Path.Combine(staging, "items", item.Id, "files");
                    Directory.CreateDirectory(itemRoot);
                    if (item.Kind == "file")
                    {
                        string target = Path.Combine(itemRoot, Path.GetFileName(item.SourcePath));
                        File.Copy(item.SourcePath, target, true);
                        done += new FileInfo(item.SourcePath).Length;
                        doneFiles++;
                    }
                    else
                    {
                        CopyDirectory(item.SourcePath, itemRoot, item, options, token, delegate (long bytes)
                        {
                            done += bytes;
                            doneFiles++;
                            if (progress != null) progress.Report(new BackupProgress { Phase = "backup", Current = item.Name, BytesDone = done, BytesTotal = total, FilesDone = doneFiles, FilesTotal = totalFiles });
                        }, warnings);
                    }
                }
                BackupManifest manifest = new BackupManifest
                {
                    CreatedAt = DateTime.Now.ToString("o"),
                    AppVersion = DshExternalTools.Program.DisplayVersion,
                    DshVersion = DshExternalTools.DshEnvironment.InstalledVersion,
                    Mode = options.Mode.ToString(),
                    ProfileDir = profileDir,
                    DshHome = dshHome,
                    TotalBytes = plan.TotalBytes,
                    FileCount = plan.FileCount,
                    BackupFolder = Path.GetFileName(final),
                    Items = plan.Items,
                    Warnings = warnings
                };
                File.WriteAllText(Path.Combine(staging, "manifest.json"), JsonSerializer.Serialize(manifest, JsonOptions), new UTF8Encoding(false));
                Directory.Move(staging, final);
                return new BackupResult { Path = final, Manifest = manifest, Warnings = warnings };
            }
            catch
            {
                try { if (Directory.Exists(staging)) Directory.Delete(staging, true); } catch { }
                throw;
            }
        }

        private void CopyDirectory(string source, string destination, BackupItem item, BackupOptions options, CancellationToken token, Action<long> onFile, List<string> warnings)
        {
            Directory.CreateDirectory(destination);
            foreach (string entry in Directory.GetFileSystemEntries(source))
            {
                token.ThrowIfCancellationRequested();
                string relative = Path.GetRelativePath(item.SourcePath, entry).Replace('\\', '/');
                if (ShouldSkip(relative, item.Category, options, item.Category == "workspace" || item.Category == "linked-source")) continue;
                FileAttributes attributes;
                try { attributes = File.GetAttributes(entry); } catch { continue; }
                string target = Path.Combine(destination, Path.GetFileName(entry));
                if ((attributes & FileAttributes.Directory) != 0)
                {
                    if ((attributes & FileAttributes.ReparsePoint) != 0) { warnings.Add("skipped reparse point: " + entry); continue; }
                    CopyDirectory(entry, target, item, options, token, onFile, warnings);
                }
                else
                {
                    try
                    {
                        File.Copy(entry, target, true);
                        File.SetLastWriteTimeUtc(target, File.GetLastWriteTimeUtc(entry));
                        onFile(new FileInfo(entry).Length);
                    }
                    catch (Exception error) { warnings.Add("skipped " + entry + ": " + error.Message); }
                }
            }
        }

        public static RestoreResult Restore(BackupManifest manifest, string backupPath, CancellationToken token, IProgress<BackupProgress> progress)
        {
            RestoreResult result = new RestoreResult();
            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string safety = Path.Combine(manifest.ProfileDir, ".dsh-external-tools", "restore-safety", stamp);
            Directory.CreateDirectory(safety);
            result.SafetyPath = safety;
            int done = 0;
            foreach (BackupItem item in manifest.Items)
            {
                token.ThrowIfCancellationRequested();
                string source = Path.Combine(backupPath, "items", item.Id, "files");
                string target = Path.Combine(item.TargetRoot, item.RelativeTarget);
                if (!Directory.Exists(source)) { result.Warnings.Add("missing in backup: " + item.Name); continue; }
                try
                {
                    if (item.Kind == "file")
                    {
                        string sourceFile = Path.Combine(source, Path.GetFileName(item.SourcePath));
                        if (File.Exists(sourceFile))
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(target));
                            if (File.Exists(target)) CopySafety(target, safety, item);
                            File.Copy(sourceFile, target, true);
                            done++;
                        }
                    }
                    else
                    {
                        if (Directory.Exists(target)) CopySafetyDir(target, Path.Combine(safety, item.Id), token);
                        Directory.CreateDirectory(target);
                        CopyRestore(source, target, token, delegate { done++; });
                    }
                }
                catch (Exception error) { result.Warnings.Add(item.Name + ": " + error.Message); }
            }
            result.Files = done;
            return result;
        }

        private static void CopySafety(string target, string safety, BackupItem item)
        {
            try
            {
                string path = Path.Combine(safety, item.Id, Path.GetFileName(target));
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.Copy(target, path, true);
            }
            catch { }
        }

        private static void CopySafetyDir(string target, string safety, CancellationToken token)
        {
            try
            {
                foreach (string file in Directory.EnumerateFiles(target, "*", SearchOption.AllDirectories))
                {
                    token.ThrowIfCancellationRequested();
                    string relative = Path.GetRelativePath(target, file);
                    string destination = Path.Combine(safety, relative);
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
                    File.Copy(file, destination, true);
                }
            }
            catch { }
        }

        private static void CopyRestore(string source, string target, CancellationToken token, Action onFile)
        {
            Directory.CreateDirectory(target);
            foreach (string entry in Directory.GetFileSystemEntries(source))
            {
                token.ThrowIfCancellationRequested();
                string destination = Path.Combine(target, Path.GetFileName(entry));
                if ((File.GetAttributes(entry) & FileAttributes.Directory) != 0) CopyRestore(entry, destination, token, onFile);
                else { File.Copy(entry, destination, true); onFile(); }
            }
        }

        private static long GetFreeSpace(string path)
        {
            try
            {
                string root = Path.GetPathRoot(Path.GetFullPath(path));
                return string.IsNullOrEmpty(root) ? 0 : new DriveInfo(root).AvailableFreeSpace;
            }
            catch { return 0; }
        }

        private static string SafeId(string value)
        {
            StringBuilder builder = new StringBuilder();
            foreach (char c in value)
            {
                if (char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == '.') builder.Append(c);
                else builder.Append('_');
            }
            return builder.Length == 0 ? "item" : builder.ToString();
        }
    }
}
