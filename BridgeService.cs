using System;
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
        private static string activeSessionId;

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
                if (ev.Type == "assistant-delta")
                {
                    if (!string.IsNullOrEmpty(ev.SessionId)) activeSessionId = ev.SessionId;
                    return;
                }
                bool notify = HudPrefs.Load().Notify;
                if (ev.Type == "turn-end")
                {
                    string reason = string.IsNullOrEmpty(ev.Reason) ? "completed" : ev.Reason;
                    if (reason == "completed" && notify &&
                        (string.IsNullOrEmpty(activeSessionId) || ev.SessionId == activeSessionId))
                        NativeNotifications.Show("任务完成", "DSH 已处理完这一轮，点击回到 DSH。");
                }
                else if (ev.Type == "approval")
                {
                    if (!notify) return;
                    pendingApprovalId = ev.ApprovalId;
                    NativeNotifications.ShowApproval(ev.ApprovalId, ev.ToolName, ev.Reason, ev.ExpiresAt);
                    NativeNotifications.Log("app: approval toast " + ev.ApprovalId + " tool=" + ev.ToolName);
                }
                else if (ev.Type == "approval-ended")
                {
                    NativeNotifications.DismissApproval(ev.ApprovalId);
                    if (pendingApprovalId == ev.ApprovalId) pendingApprovalId = null;
                }
            }
            catch (Exception error) { NativeNotifications.Log("app: HandleEvent error " + error.Message); }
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
