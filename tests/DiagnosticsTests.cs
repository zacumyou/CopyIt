using System;
using System.Diagnostics;
using System.IO;

namespace CopyIt;

internal static class DiagnosticsTests
{
    internal static void Run()
    {
        var frequency = Stopwatch.Frequency;
        var start = 2 * frequency;
        Check(Diagnostics.ShouldLogPreview(false, start), "initial preview is logged");
        var updates = 0;
        for (var frame = 1; frame <= 120; frame++)
        {
            if (Diagnostics.ShouldLogPreview(true, start + frame * frequency / 60))
                updates++;
        }
        Check(updates == 2, "120 updates at 60 Hz are sampled twice");
        Check(Diagnostics.ShouldLogPreview(false, start + 2 * frequency), "new preview logs without waiting");

        // Isolate the file test from the active game's logs.
        var temp = Directory.CreateTempSubdirectory("copyit-logs-test-");
        string logPath = null;
        try
        {
            Diagnostics.Start(temp.FullName);
            logPath = Diagnostics.PathName;
            Diagnostics.Event("preview.begin", "first");
            Diagnostics.Event("placement.created", "placed");
            Diagnostics.Stop();
            var log = File.ReadAllText(logPath);
            Check(log.Contains(" | preview.begin | first") && log.Contains(" | placement.created | placed"),
                "preview and placement events are saved");

            Diagnostics.Start(logPath); // An existing file cannot be a log directory.
            Diagnostics.Event("preview.begin");
            Diagnostics.Failure("test.failure", new IOException("Test failure"));
            Diagnostics.Stop();
            Check(Diagnostics.PathName == null, "failed log open leaves diagnostics inert");
        }

        finally
        {
            Diagnostics.Stop();
            if (logPath != null)
                File.Delete(logPath);
            temp.Delete();
        }

        Console.WriteLine("PASS: preview sampling, file logging, and failed log directory isolation.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
