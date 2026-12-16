using System;
using System.IO;
using System.Windows;
using CommunityToolkit.WinUI.Notifications;

namespace WpfShell
{
    /// <summary>
    /// Windows native toast notifications (WinRT) with the toolbox's own icon.
    /// Uses CommunityToolkit's ToastNotificationManagerCompat so an unpackaged desktop app works.
    /// </summary>
    public static class NativeNotifications
    {
        private static bool initialized;

        public static void Initialize()
        {
            if (initialized) return;
            initialized = true;
            try
            {
                ToastNotificationManagerCompat.OnActivated += delegate (ToastNotificationActivatedEventArgsCompat args)
                {
                    try { HudLauncher.FocusDsh(); } catch { }
                };
            }
            catch { }
        }

        private static string IconPath()
        {
            try
            {
                string dir = BridgeClient.StateDirectory;
                Directory.CreateDirectory(dir);
                string path = Path.Combine(dir, "toast-icon.png");
                if (!File.Exists(path))
                {
                    System.Windows.Resources.StreamResourceInfo info = Application.GetResourceStream(new Uri("app-256.png", UriKind.Relative));
                    if (info != null && info.Stream != null)
                    {
                        using (Stream input = info.Stream)
                        using (FileStream output = File.Create(path))
                        {
                            input.CopyTo(output);
                        }
                    }
                }
                return File.Exists(path) ? path : null;
            }
            catch { return null; }
        }

        /// <summary>Shows a native Windows toast: title, message and the app icon on the left.</summary>
        public static void Show(string title, string message)
        {
            try
            {
                Initialize();
                ToastContentBuilder builder = new ToastContentBuilder();
                builder.AddText(title);
                if (!string.IsNullOrEmpty(message)) builder.AddText(message);
                string icon = IconPath();
                if (!string.IsNullOrEmpty(icon))
                {
                    try { builder.AddAppLogoOverride(new Uri(icon), ToastGenericAppLogoCrop.Circle); } catch { }
                }
                builder.Show();
            }
            catch { }
        }
    }
}
