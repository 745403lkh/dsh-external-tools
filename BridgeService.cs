using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace WpfShell
{
    /// <summary>
    /// App-wide bridge connection: polls the bridge plugin whenever the toolbox process runs
    /// (main window open or hidden in the tray, HUD open or closed).
    /// Also owns the notification dispatch (completion / approval toasts).
    /// </summary>
    public static class BridgeService
    {
        private static BridgeClient client;
        private static bool started;
        private static string pendingApprovalId;

        public static BridgeClient Client
        {
            get { if (client == null) client = new BridgeClient(); return client; }
        }

        public static void EnsureStarted()
        {
            if (started) return;
            started = true;
            try
            {
                client = Client;
                client.EventReceived += OnEventThread;
                client.ConnectionChanged += OnConnectionChanged;
                HudPrefs.Saved += OnPrefsSaved;
                NativeNotifications.ApprovalChoice += OnApprovalChoice;
                client.Start();
            }
            catch (Exception error) { NativeNotifications.Log("app: EnsureStarted error " + error.Message); }
        }

        private static void OnConnectionChanged()
        {
            try
            {
                if (Client.Connected) { var sync = Client.SetNotificationsAsync(HudPrefs.Load().Notify); }
            }
            catch { }
        }

        private static void OnPrefsSaved()
        {
            try { var sync = Client.SetNotificationsAsync(HudPrefs.Load().Notify); } catch { }
        }

        private static void OnEventThread(BridgeEvent ev)
        {
            try
            {
                Application app = Application.Current;
                if (app == null) { HandleEvent(ev); return; }
                app.Dispatcher.BeginInvoke(new Action(delegate { HandleEvent(ev); }));
            }
            catch { }
        }

        private static void HandleEvent(BridgeEvent ev)
        {
            try
            {
                if (ev.Type == "assistant-delta") return;
                bool notify = HudPrefs.Load().Notify;
                if (ev.Type == "turn-end")
                {
                    string reason = string.IsNullOrEmpty(ev.Reason) ? "completed" : ev.Reason;
                    // Any conversation in DSH: every completed turn notifies, not only the one streaming into the HUD.
                    if (reason == "completed" && notify)
                    {
                        string sessionId = ev.SessionId;
                        Task.Run(delegate
                        {
                            string name = ResolveSessionName(sessionId);
                            RunOnUi(delegate
                            {
                                NativeNotifications.Show(string.IsNullOrEmpty(name) ? "任务完成" : "任务完成 · " + name,
                                    "DSH 已处理完这一轮，点击回到 DSH。");
                            });
                        });
                    }
                }
                else if (ev.Type == "approval")
                {
                    if (!notify) return;
                    pendingApprovalId = ev.ApprovalId;
                    string sessionId = ev.SessionId;
                    BridgeEvent captured = ev;
                    NativeNotifications.Log("app: approval toast " + ev.ApprovalId + " tool=" + ev.ToolName + " session=" + (sessionId ?? ""));
                    Task.Run(delegate
                    {
                        string name = ResolveSessionName(sessionId);
                        RunOnUi(delegate
                        {
                            if (pendingApprovalId != captured.ApprovalId) return;
                            NativeNotifications.ShowApproval(captured.ApprovalId, captured.ToolName, captured.Reason, captured.ExpiresAt, name);
                        });
                    });
                }
                else if (ev.Type == "approval-ended")
                {
                    NativeNotifications.DismissApproval(ev.ApprovalId);
                    if (pendingApprovalId == ev.ApprovalId) pendingApprovalId = null;
                }
            }
            catch (Exception error) { NativeNotifications.Log("app: HandleEvent error " + error.Message); }
        }

        private static void RunOnUi(Action action)
        {
            try
            {
                Application app = Application.Current;
                if (app != null && !app.Dispatcher.CheckAccess()) app.Dispatcher.BeginInvoke(action);
                else action();
            }
            catch { }
        }

        /// <summary>
        /// Resolves the conversation title from the session log (same naming rules as the HUD session list):
        /// sessions root, any workspace folder, session folder named by the id, session.v4.jsonl.zstd.
        /// </summary>
        private static string ResolveSessionName(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId)) return null;
            try
            {
                string root = Path.Combine(DshExternalTools.DshEnvironment.HomeDir, "sessions");
                if (!Directory.Exists(root)) return null;
                string bare = sessionId.StartsWith("session-", StringComparison.Ordinal) ? sessionId.Substring(8) : sessionId;
                string[] names = new string[] { sessionId, "session-" + bare, bare };
                foreach (string workspace in Directory.GetDirectories(root))
                {
                    foreach (string name in names)
                    {
                        string log = Path.Combine(workspace, name, "session.v4.jsonl.zstd");
                        if (!File.Exists(log)) continue;
                        string title = SessionRepairService.ReadTitle(log);
                        if (!string.IsNullOrWhiteSpace(title)) return title.Trim();
                    }
                }
            }
            catch { }
            return null;
        }

        private static void OnApprovalChoice(string id, string outcome)
        {
            NativeNotifications.Log("app: ApprovalChoice " + id + " outcome=" + outcome);
            if (string.IsNullOrEmpty(id)) return;
            if (pendingApprovalId != null && id != pendingApprovalId) return;
            try
            {
                var task = Client.RespondApprovalAsync(id, outcome);
                task.ContinueWith(t =>
                {
                    try { NativeNotifications.Log("app: approval response -> " + (t.IsFaulted ? "fault" : (t.Result ?? "ok"))); } catch { }
                });
            }
            catch (Exception error) { NativeNotifications.Log("app: approval response error " + error.Message); }
        }
    }
}
