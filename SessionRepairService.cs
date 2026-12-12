using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ZstdSharp;

namespace WpfShell
{
    /// <summary>A workspace that owns one or more DSH sessions.</summary>
    public class SessionWorkspaceInfo
    {
        public string Id;
        public string Name;
        public string Path;
        public int SessionCount;
        public long Bytes;

        public string Display
        {
            get
            {
                string name = string.IsNullOrEmpty(Name) ? Id : Name;
                return name + "  (" + SessionCount.ToString(CultureInfo.InvariantCulture) + ")";
            }
        }

        public override string ToString() { return Display; }
    }

    /// <summary>A single stored conversation. Reusable by any session-aware feature.</summary>
    public class SessionConversationInfo
    {
        public string Id;
        public string WorkspaceId;
        public string WorkspaceName;
        public string Path;
        public string LogPath;
        public long Bytes;
        public DateTime Modified;
        public int EventCount;
        public int FrameCount;
        public string Title;

        public string ShortId
        {
            get
            {
                string id = Id ?? "";
                if (id.StartsWith("session-", StringComparison.Ordinal)) id = id.Substring(8);
                return id.Length > 8 ? id.Substring(0, 8) : id;
            }
        }

        public string TitleDisplay
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Title)) return Title;
                return "未命名会话 · " + ShortId;
            }
        }

        public string MetaDisplay
        {
            get
            {
                return Modified.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                       "  ·  " + FormatBytes(Bytes) + "  ·  " + ShortId;
            }
        }

        public string Display
        {
            get { return TitleDisplay + "  ·  " + MetaDisplay; }
        }

        public override string ToString() { return Display; }

        private static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return bytes.ToString(CultureInfo.InvariantCulture) + " B";
            if (bytes < 1024 * 1024) return (bytes / 1024.0).ToString("0.0", CultureInfo.InvariantCulture) + " KB";
            return (bytes / (1024.0 * 1024.0)).ToString("0.0", CultureInfo.InvariantCulture) + " MB";
        }
    }

    /// <summary>Read-only list of workspaces and sessions under a DSH home.</summary>
    public class SessionCatalog
    {
        private readonly string dshHome;

        public SessionCatalog(string dshHome)
        {
            this.dshHome = string.IsNullOrEmpty(dshHome)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".dsh")
                : dshHome;
        }

        public string DshHome { get { return dshHome; } }
        public string SessionsRoot { get { return Path.Combine(dshHome, "sessions"); } }

        public List<SessionWorkspaceInfo> ListWorkspaces()
        {
            List<SessionWorkspaceInfo> result = new List<SessionWorkspaceInfo>();
            if (!Directory.Exists(SessionsRoot)) return result;

            foreach (string dir in Directory.GetDirectories(SessionsRoot))
            {
                List<SessionConversationInfo> sessions = ListSessions(Path.GetFileName(dir), false);
                if (sessions.Count == 0) continue;
                SessionWorkspaceInfo workspace = new SessionWorkspaceInfo
                {
                    Id = Path.GetFileName(dir),
                    Name = DecodeWorkspaceName(Path.GetFileName(dir)),
                    Path = dir,
                    SessionCount = sessions.Count,
                    Bytes = sessions.Sum(s => s.Bytes)
                };
                result.Add(workspace);
            }
            result.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
            return result;
        }

        public List<SessionConversationInfo> ListSessions(string workspaceId, bool withTitles = false)
        {
            List<SessionConversationInfo> result = new List<SessionConversationInfo>();
            string workspacePath = Path.Combine(SessionsRoot, workspaceId);
            if (!Directory.Exists(workspacePath)) return result;

            foreach (string dir in Directory.GetDirectories(workspacePath))
            {
                string log = Path.Combine(dir, "session.v4.jsonl.zstd");
                if (!File.Exists(log)) continue;
                FileInfo info = new FileInfo(log);
                result.Add(new SessionConversationInfo
                {
                    Id = Path.GetFileName(dir),
                    WorkspaceId = workspaceId,
                    WorkspaceName = DecodeWorkspaceName(workspaceId),
                    Path = dir,
                    LogPath = log,
                    Bytes = info.Length,
                    Modified = info.LastWriteTime
                });
            }
            if (withTitles)
            {
                foreach (SessionConversationInfo session in result)
                    session.Title = SessionRepairService.ReadTitle(session.LogPath);
            }
            result.Sort((a, b) => b.Modified.CompareTo(a.Modified));
            return result;
        }

        public string DecodeWorkspaceName(string folderName)
        {
            if (string.IsNullOrEmpty(folderName)) return "";
            string raw = folderName;
            if (raw.StartsWith("--", StringComparison.Ordinal)) raw = raw.Substring(2);
            if (raw.EndsWith("--", StringComparison.Ordinal)) raw = raw.Substring(0, raw.Length - 2);

            StringBuilder text = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                if (raw[i] == '~' && i + 4 < raw.Length &&
                    Uri.IsHexDigit(raw[i + 1]) && Uri.IsHexDigit(raw[i + 2]) &&
                    Uri.IsHexDigit(raw[i + 3]) && Uri.IsHexDigit(raw[i + 4]))
                {
                    int code = int.Parse(raw.Substring(i + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    text.Append((char)code);
                    i += 4;
                }
                else if (raw[i] == '-')
                {
                    text.Append('\\');
                }
                else
                {
                    text.Append(raw[i]);
                }
            }

            string decoded = text.ToString();
            if (decoded.Length > 1 && char.IsLetter(decoded[0]) && decoded[1] == '\\')
            {
                decoded = decoded.Substring(0, 1) + ":" + decoded.Substring(1);
            }
            return decoded;
        }
    }

    /// <summary>One malformed event found by a scan.</summary>
    public class SessionIssue
    {
        public int Index;
        public int Seq;
        public string Type;
        public int Turn;
        public int Step;
        public string Reason;
    }

    /// <summary>Read-only result of scanning one conversation log.</summary>
    public class SessionScanResult
    {
        public string Path;
        public int Frames;
        public int Events;
        public int DeveloperMessages;
        public bool CanRepair;
        public string Error;
        public List<SessionIssue> Issues = new List<SessionIssue>();
        public bool HasIssues { get { return Issues.Count > 0; } }
    }

    /// <summary>Result of a repair attempt. The original is left untouched on failure.</summary>
    public class SessionRepairResult
    {
        public bool Success;
        public string BackupPath;
        public int Repaired;
        public int Events;
        public string Error;
    }

    /// <summary>
    /// Repairs only the turn/step ordering of developer messages. It does not
    /// rewrite user, assistant or tool content, and it never deletes events.
    /// </summary>
    public static class SessionRepairService
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = false
        };

        public static SessionScanResult Scan(string logPath)
        {
            SessionScanResult result = new SessionScanResult { Path = logPath };
            try
            {
                SessionLogData log = Load(logPath);
                result.Frames = log.Frames;
                result.Events = log.Events.Count;
                result.DeveloperMessages = log.Events.Count(e => IsDeveloperMessage(e));
                result.Issues = FindIssues(log.Events);
                result.CanRepair = result.Issues.Count > 0 && result.Issues.All(i => i.Reason != "no open step and no following step/start");
            }
            catch (Exception error)
            {
                result.Error = error.Message;
                result.CanRepair = false;
            }
            return result;
        }

        /// <summary>Reads the DSH title, preferring a user rename, then the first real prompt.</summary>
        public static string ReadTitle(string logPath)
        {
            try
            {
                // Renames are appended near the end of the log. Read the tail first so a
                // custom title is found without decompressing a long session end-to-end.
                const int TailBytes = 4 * 1024 * 1024;
                string userTitle = null;
                string lastTitle = null;
                foreach (byte[] frame in SplitFrames(SliceFromFirstFrame(ReadTail(logPath, TailBytes))))
                {
                    string text;
                    try
                    {
                        using (Decompressor decompressor = new Decompressor())
                            text = Encoding.UTF8.GetString(decompressor.Unwrap(frame).ToArray());
                    }
                    catch { continue; }

                    foreach (string line in text.Replace("\r\n", "\n").Split('\n'))
                    {
                        if (line.Length == 0) continue;
                        JsonObject evt;
                        try { evt = JsonNode.Parse(line) as JsonObject; }
                        catch { continue; }
                        if (evt == null || GetType(evt) != "session/title") continue;

                        JsonObject data = evt["data"] as JsonObject;
                        string title = data == null ? null : ReadString(data, "title");
                        if (string.IsNullOrWhiteSpace(title)) continue;
                        title = CleanTitle(title);
                        if (title == null) continue;
                        lastTitle = title;
                        JsonObject source = data["source"] as JsonObject;
                        if (source != null && ReadString(source, "kind") == "user")
                            userTitle = title;
                    }
                }

                if (userTitle != null) return userTitle;
                if (lastTitle != null) return lastTitle;

                const int PrefixBytes = 1024 * 1024;
                foreach (byte[] frame in SplitFrames(ReadHead(logPath, PrefixBytes)))
                {
                    string text;
                    try
                    {
                        using (Decompressor decompressor = new Decompressor())
                            text = Encoding.UTF8.GetString(decompressor.Unwrap(frame).ToArray());
                    }
                    catch { break; }

                    foreach (string line in text.Replace("\r\n", "\n").Split('\n'))
                    {
                        if (line.Length == 0) continue;
                        JsonObject evt;
                        try { evt = JsonNode.Parse(line) as JsonObject; }
                        catch { continue; }
                        if (evt == null || GetType(evt) != "user/message") continue;

                        JsonObject data = evt["data"] as JsonObject;
                        JsonObject source = data == null ? null : data["source"] as JsonObject;
                        string kind = source == null ? "" : ReadString(source, "kind");
                        if (kind != "user") continue;

                        string title = ExtractText(data);
                        if (string.IsNullOrWhiteSpace(title)) continue;
                        if (title.StartsWith("<", StringComparison.Ordinal)) continue;
                        return CleanTitle(title);
                    }
                }
            }
            catch { }
            return null;
        }

        private static string CleanTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return null;
            title = Regex.Replace(title, "\\s+", " ").Trim();
            if (title.Length == 0) return null;
            if (title.Length > 80) title = title.Substring(0, 80) + "…";
            return title;
        }

        private static byte[] SliceFromFirstFrame(byte[] raw)
        {
            if (raw == null || raw.Length < 4) return raw ?? Array.Empty<byte>();
            for (int i = 0; i + 4 <= raw.Length; i++)
            {
                if (raw[i] == 0x28 && raw[i + 1] == 0xB5 && raw[i + 2] == 0x2F && raw[i + 3] == 0xFD)
                {
                    if (i == 0) return raw;
                    byte[] sliced = new byte[raw.Length - i];
                    Buffer.BlockCopy(raw, i, sliced, 0, sliced.Length);
                    return sliced;
                }
            }
            return raw;
        }

        private static byte[] ReadTail(string path, int count)
        {
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                int length = (int)Math.Min(count, stream.Length);
                stream.Seek(-length, SeekOrigin.End);
                return ReadBytes(stream, length);
            }
        }

        private static byte[] ReadHead(string path, int count)
        {
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                int length = (int)Math.Min(count, stream.Length);
                return ReadBytes(stream, length);
            }
        }

        private static byte[] ReadBytes(FileStream stream, int length)
        {
            byte[] raw = new byte[length];
            int read = 0;
            while (read < length)
            {
                int count = stream.Read(raw, read, length - read);
                if (count <= 0) break;
                read += count;
            }
            if (read < length) Array.Resize(ref raw, read);
            return raw;
        }

        private static string ExtractText(JsonObject data)
        {
            if (data == null) return null;
            JsonArray content = data["content"] as JsonArray;
            if (content != null)
            {
                foreach (JsonNode block in content)
                {
                    JsonObject item = block as JsonObject;
                    if (item == null) continue;
                    string type = ReadString(item, "type");
                    if (type == "text")
                    {
                        string value = ReadString(item, "text");
                        if (!string.IsNullOrWhiteSpace(value)) return value;
                    }
                }
            }
            return ReadString(data, "text");
        }

        private static string ReadString(JsonObject obj, string name)
        {
            JsonValue value = obj == null ? null : obj[name] as JsonValue;
            if (value == null) return "";
            try { return value.GetValue<string>(); }
            catch { return ""; }
        }

        public static SessionRepairResult Repair(string logPath, bool createBackup = true)
        {
            SessionRepairResult result = new SessionRepairResult { Success = false };
            string temporary = null;
            try
            {
                SessionLogData log = Load(logPath);
                List<SessionIssue> issues = FindIssues(log.Events);
                if (issues.Count == 0)
                {
                    result.Success = true;
                    result.Events = log.Events.Count;
                    result.Repaired = 0;
                    return result;
                }

                List<JsonObject> repaired = Reorder(log.Events);
                Renumber(repaired);

                temporary = Path.Combine(Path.GetDirectoryName(logPath) ?? ".", ".session-repair-" + Guid.NewGuid().ToString("N") + ".tmp");
                WriteFrames(temporary, repaired);

                SessionScanResult verification = Scan(temporary);
                if (verification.Error != null || verification.HasIssues)
                {
                    throw new InvalidDataException("修复后的日志没有通过复验：" +
                        (verification.Error ?? (verification.Issues.Count + " 个问题仍然存在")));
                }

                if (createBackup)
                {
                    string backup = logPath + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
                    File.Copy(logPath, backup, true);
                    result.BackupPath = backup;
                }

                File.Move(temporary, logPath, true);
                temporary = null;
                result.Success = true;
                result.Repaired = issues.Count;
                result.Events = repaired.Count;
            }
            catch (Exception error)
            {
                result.Error = error.Message;
            }
            finally
            {
                if (temporary != null && File.Exists(temporary))
                {
                    try { File.Delete(temporary); } catch { }
                }
            }
            return result;
        }

        private sealed class SessionLogData
        {
            public int Frames;
            public List<JsonObject> Events;
        }

        private static SessionLogData Load(string path)
        {
            byte[] raw = File.ReadAllBytes(path);
            List<byte[]> frames = SplitFrames(raw);
            StringBuilder text = new StringBuilder();

            using (Decompressor decompressor = new Decompressor())
            {
                for (int i = 0; i < frames.Count; i++)
                {
                    byte[] frame;
                    try { frame = decompressor.Unwrap(frames[i]).ToArray(); }
                    catch (Exception error)
                    {
                        throw new InvalidDataException("第 " + (i + 1) + " 个 zstd 帧无法解压：" + error.Message);
                    }
                    text.Append(Encoding.UTF8.GetString(frame));
                }
            }

            string[] lines = text.ToString().Replace("\r\n", "\n").Split('\n');
            List<JsonObject> events = new List<JsonObject>();
            foreach (string line in lines)
            {
                if (line.Length == 0) continue;
                JsonNode node;
                try { node = JsonNode.Parse(line); }
                catch (Exception error) { throw new InvalidDataException("JSONL 行无法解析：" + error.Message); }
                JsonObject obj = node as JsonObject;
                if (obj == null) throw new InvalidDataException("JSONL 行不是 JSON 对象。");
                events.Add(obj);
            }

            return new SessionLogData { Frames = frames.Count, Events = events };
        }

        private static List<byte[]> SplitFrames(byte[] raw)
        {
            const byte zstdMagic0 = 0x28;
            const byte zstdMagic1 = 0xB5;
            const byte zstdMagic2 = 0x2F;
            const byte zstdMagic3 = 0xFD;
            List<int> starts = new List<int>();
            for (int i = 0; i + 4 <= raw.Length; i++)
            {
                if (raw[i] == zstdMagic0 && raw[i + 1] == zstdMagic1 &&
                    raw[i + 2] == zstdMagic2 && raw[i + 3] == zstdMagic3)
                    starts.Add(i);
            }
            if (starts.Count == 0 || starts[0] != 0)
                throw new InvalidDataException("不是有效的 zstd 帧序列。");

            List<byte[]> frames = new List<byte[]>(starts.Count);
            for (int i = 0; i < starts.Count; i++)
            {
                int end = i + 1 < starts.Count ? starts[i + 1] : raw.Length;
                byte[] frame = new byte[end - starts[i]];
                Buffer.BlockCopy(raw, starts[i], frame, 0, frame.Length);
                frames.Add(frame);
            }
            return frames;
        }

        private static List<SessionIssue> FindIssues(List<JsonObject> events)
        {
            List<SessionIssue> issues = new List<SessionIssue>();
            int openTurn = 0;
            int openStep = 0;
            int lastSeq = int.MinValue;

            for (int i = 0; i < events.Count; i++)
            {
                JsonObject evt = events[i];
                int seq = ReadInt(evt, "seq");
                if (seq <= lastSeq)
                {
                    issues.Add(new SessionIssue
                    {
                        Index = i,
                        Seq = seq,
                        Type = "seq",
                        Turn = openTurn,
                        Step = openStep,
                        Reason = "seq 不是单调递增（上一条 " + lastSeq + "）"
                    });
                }
                else
                {
                    lastSeq = seq;
                }

                if (IsDeveloperMessage(evt))
                {
                    JsonObject data = evt["data"] as JsonObject;
                    int turn = data == null ? -1 : ReadInt(data, "turn");
                    int step = data == null ? -1 : ReadInt(data, "step");
                    if (data == null || turn != openTurn || step != openStep || openTurn == 0 || openStep == 0)
                    {
                        int nextStep = FindNextStepStart(events, i + 1);
                        string reason = data == null
                            ? "developer/message 没有 data 对象"
                            : (openStep > 0
                                ? "developer/message 的 turn/step 是 " + turn + "/" + step + "，当前打开的是 " + openTurn + "/" + openStep
                                : (nextStep >= 0 ? "developer/message 落在 step 之外" : "no open step and no following step/start"));
                        issues.Add(new SessionIssue
                        {
                            Index = i,
                            Seq = seq,
                            Type = "developer/message",
                            Turn = turn,
                            Step = step,
                            Reason = reason
                        });
                    }
                }

                UpdateState(evt, ref openTurn, ref openStep);
            }
            return issues;
        }

        private static List<JsonObject> Reorder(List<JsonObject> events)
        {
            List<JsonObject> result = new List<JsonObject>(events.Count);
            Dictionary<int, List<JsonObject>> pending = new Dictionary<int, List<JsonObject>>();
            int openTurn = 0;
            int openStep = 0;

            for (int i = 0; i < events.Count; i++)
            {
                JsonObject evt = events[i];
                bool moved = false;

                if (IsDeveloperMessage(evt))
                {
                    JsonObject data = evt["data"] as JsonObject;
                    int turn = data == null ? -1 : ReadInt(data, "turn");
                    int step = data == null ? -1 : ReadInt(data, "step");
                    if (data == null || turn != openTurn || step != openStep || openTurn == 0 || openStep == 0)
                    {
                        if (data == null)
                            throw new InvalidDataException("developer/message 没有 data 对象，无法安全修复。");

                        if (openTurn > 0 && openStep > 0)
                        {
                            data["turn"] = openTurn;
                            data["step"] = openStep;
                        }
                        else
                        {
                            int nextStep = FindNextStepStart(events, i + 1);
                            if (nextStep < 0)
                                throw new InvalidDataException("developer/message 后面没有 step/start，无法安全修复。");
                            JsonObject nextData = events[nextStep]["data"] as JsonObject;
                            if (nextData == null)
                                throw new InvalidDataException("后续 step/start 没有 data 对象，无法安全修复。");
                            data["turn"] = ReadInt(nextData, "turn");
                            data["step"] = ReadInt(nextData, "step");
                            List<JsonObject> list;
                            if (!pending.TryGetValue(nextStep, out list))
                            {
                                list = new List<JsonObject>();
                                pending[nextStep] = list;
                            }
                            list.Add(evt);
                            moved = true;
                        }
                    }
                }

                if (!moved) result.Add(evt);

                if (GetType(evt) == "step/start")
                {
                    List<JsonObject> movedEvents;
                    if (pending.TryGetValue(i, out movedEvents))
                    {
                        result.AddRange(movedEvents);
                        pending.Remove(i);
                    }
                }

                UpdateState(evt, ref openTurn, ref openStep);
            }

            if (pending.Count > 0)
                throw new InvalidDataException("仍有 developer/message 无法放置。");
            return result;
        }

        private static int FindNextStepStart(List<JsonObject> events, int start)
        {
            for (int i = start; i < events.Count; i++)
            {
                if (GetType(events[i]) == "step/start") return i;
            }
            return -1;
        }

        private static void Renumber(List<JsonObject> events)
        {
            for (int i = 0; i < events.Count; i++)
            {
                events[i]["seq"] = i + 1;
            }
            foreach (JsonObject evt in events)
            {
                if (GetType(evt) == "session-log-deepseek/delivery-accepted")
                {
                    JsonObject data = evt["data"] as JsonObject;
                    if (data != null) data["throughSeq"] = events.Count;
                }
            }
        }

        private static void WriteFrames(string path, List<JsonObject> events)
        {
            using (FileStream stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (Compressor compressor = new Compressor(3))
            {
                foreach (JsonObject evt in events)
                {
                    string line = evt.ToJsonString(JsonOptions) + "\n";
                    byte[] frame = compressor.Wrap(Encoding.UTF8.GetBytes(line)).ToArray();
                    stream.Write(frame, 0, frame.Length);
                }
            }
        }

        private static void UpdateState(JsonObject evt, ref int openTurn, ref int openStep)
        {
            string type = GetType(evt);
            JsonObject data = evt["data"] as JsonObject;
            if (type == "turn/start")
            {
                openTurn = data == null ? 0 : ReadInt(data, "turn");
                openStep = 0;
            }
            else if (type == "step/start")
            {
                if (data != null)
                {
                    int turn = ReadInt(data, "turn");
                    if (turn > 0) openTurn = turn;
                    openStep = ReadInt(data, "step");
                }
            }
            else if (type == "step/end")
            {
                if (data != null && ReadInt(data, "turn") == openTurn && ReadInt(data, "step") == openStep)
                    openStep = 0;
            }
            else if (type == "turn/end")
            {
                openTurn = 0;
                openStep = 0;
            }
        }

        private static bool IsDeveloperMessage(JsonObject evt)
        {
            return GetType(evt) == "developer/message";
        }

        private static string GetType(JsonObject evt)
        {
            JsonValue value = evt["type"] as JsonValue;
            return value == null ? "" : value.ToString();
        }

        private static int ReadInt(JsonObject obj, string name)
        {
            if (obj == null) return -1;
            JsonValue value = obj[name] as JsonValue;
            int number;
            if (value != null && value.TryGetValue(out number)) return number;
            return -1;
        }
    }
}
