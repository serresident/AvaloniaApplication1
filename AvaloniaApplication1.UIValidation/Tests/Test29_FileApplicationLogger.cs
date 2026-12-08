using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Windows.Common;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void RunTest29(MainViewModel mainVm, IServiceProvider sp)
    {
        Console.WriteLine("[UIValidation] Testing file application logging (Test 29)...");
        string logDirectory = Path.Combine(
            Directory.GetCurrentDirectory(), "artifacts", "logs", $"validation-{Guid.NewGuid():N}");

        try
        {
            var logger = new FileApplicationLogger(logDirectory);
            logger.Information("UIValidation", "information-entry");
            logger.Warning("UIValidation", "warning-entry");
            logger.Error("UIValidation", "error-entry", new InvalidOperationException("validation-exception"));

            Parallel.For(0, 20, i => logger.Information("UIValidation", $"parallel-entry-{i}"));

            string[] logFiles = Directory.GetFiles(logDirectory, "hmi-*.log");
            if (logFiles.Length != 1) throw new Exception("FileApplicationLogger did not create exactly one daily log file.");
            string[] lines = File.ReadAllLines(logFiles[0]);
            string contents = string.Join(Environment.NewLine, lines);

            if (lines.Count(line => line.Contains("[UIValidation]", StringComparison.Ordinal)) != 23 ||
                !contents.Contains("[INFO] [UIValidation] information-entry", StringComparison.Ordinal) ||
                !contents.Contains("[WARN] [UIValidation] warning-entry", StringComparison.Ordinal) ||
                !contents.Contains("[ERROR] [UIValidation] error-entry", StringComparison.Ordinal) ||
                !contents.Contains("validation-exception", StringComparison.Ordinal) ||
                !Enumerable.Range(0, 20).All(i => contents.Contains($"parallel-entry-{i}", StringComparison.Ordinal)))
            {
                throw new Exception("FileApplicationLogger did not persist all log levels and concurrent entries.");
            }
        }
        finally
        {
            if (Directory.Exists(logDirectory)) Directory.Delete(logDirectory, recursive: true);
        }
    }
}
