using System;
using System.IO;
using System.Windows.Forms;

namespace UltraRegV3
{
    internal static class RuntimeLogger
    {
        public static string SanitizeLegacyMessage(string message) => message ?? "";
    }

    internal static class Program
    {
        public static bool OfflineMode;
        private static readonly object _lock = new object();
        private static readonly string _logPath =
            Path.Combine(AppContext.BaseDirectory, "runtime.log");

        public static void RuntimeLog(string level, string area, string op, string msg, Exception ex = null)
        {
            try
            {
                lock (_lock)
                    File.AppendAllText(_logPath,
                        $"{DateTime.Now:HH:mm:ss.fff} [{level}] {area}/{op}: {msg}{(ex != null ? " | " + ex : "")}{Environment.NewLine}");
            }
            catch { }
        }

        public static void StartupLog(string msg, Exception ex = null) =>
            RuntimeLog("INFO", "Startup", "Init", msg, ex);

        public static void ReportStartupFailure(string stage, Exception ex)
        {
            RuntimeLog("ERROR", "Startup", stage, "Startup failed", ex);
            MessageBox.Show(ex.ToString(), "UltraReg", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        [STAThread]
        static void Main(string[] args)
        {
            OfflineMode = Array.Exists(args, a => a == "--offline");
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}