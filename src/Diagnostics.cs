// UTC event logs rotate by size and are independent of the game's logger.
using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace CopyIt
{
    internal static class Diagnostics
    {
        private static readonly object Gate = new object();
        private const long MaxLogBytes = 8 * 1024 * 1024;
        private static StreamWriter writer;
        private static long lastPreviewLog;
        private static int part;
        private static string directory, session;

        internal static string PathName { get; private set; }

        internal static void Start(string logDirectory = null)
        {
            lock (Gate)
            {
                Close();
                PathName = null;
                directory = logDirectory ?? Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "Low",
                    "Colossal Order", "Cities Skylines II", "Logs", "CopyIt");
                session = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
                part = 0;
                try
                {
                    Directory.CreateDirectory(directory);
                    Open();
                }
                catch (Exception) { Close(); }
            }

            Event("session.start", "Copy It " + typeof(Diagnostics).Assembly.GetName().Version.ToString(3));
        }

        private static void Open()
        {
            var path = Path.Combine(directory, session + "-" + part++ + ".log");
            writer = new StreamWriter(new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite), new UTF8Encoding(false));
            writer.AutoFlush = true;
            PathName = path;
        }

        // Called on the tool thread. Each new preview gets an immediate entry.
        internal static bool ShouldLogPreview(bool updating, long timestamp)
        {
            if (updating && timestamp - lastPreviewLog < Stopwatch.Frequency)
                return false;

            lastPreviewLog = timestamp;
            return true;
        }

        internal static void Event(string action, string details = "")
        {
            lock (Gate)
            {
                if (writer == null)
                    return;

                try
                {
                    if (writer.BaseStream.Length > MaxLogBytes)
                    {
                        Close();
                        Open();
                    }

                    var text = L10n.ForLog(details).Replace("\r", "\\r").Replace("\n", "\\n");
                    writer.WriteLine($"{DateTime.UtcNow:O} | {action} | {text}");
                }
                catch (Exception) { Close(); }
            }
        }

        internal static void Failure(string action, Exception error) => Event(action, error.ToString());

        internal static void Stop()
        {
            Event("session.end");
            lock (Gate) { Close(); }
        }

        private static void Close()
        {
            var stream = writer;
            writer = null;
            try { stream?.Dispose(); }
            catch (Exception) { }
        }
    }
}
