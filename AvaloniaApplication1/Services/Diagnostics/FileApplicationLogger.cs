using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace AvaloniaApplication1.Services
{
    /// <summary>
    /// Thread-safe daily file logger. Logging failures are isolated from HMI operation.
    /// </summary>
    public sealed class FileApplicationLogger : IApplicationLogger
    {
        private static readonly object Sync = new();
        private readonly string _logDirectory;

        public FileApplicationLogger(string? logDirectory = null)
        {
            _logDirectory = logDirectory
                ?? Environment.GetEnvironmentVariable("AVANHMI_LOG_DIRECTORY")
                ?? Path.Combine(Directory.GetCurrentDirectory(), "artifacts", "logs");
        }

        public string LogDirectory => _logDirectory;

        public void Information(string source, string message) => Write("INFO", source, message, null);

        public void Warning(string source, string message, Exception? exception = null) =>
            Write("WARN", source, message, exception);

        public void Error(string source, string message, Exception? exception = null) =>
            Write("ERROR", source, message, exception);

        private void Write(string level, string source, string message, Exception? exception)
        {
            lock (Sync)
            {
                try
                {
                    Directory.CreateDirectory(_logDirectory);
                    string path = Path.Combine(_logDirectory, $"hmi-{DateTime.Now:yyyyMMdd}.log");
                    var line = new StringBuilder()
                        .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture))
                        .Append(" [").Append(level).Append("] [").Append(source).Append("] ")
                        .Append(message);
                    if (exception != null) line.AppendLine().Append(exception);
                    File.AppendAllText(path, line.AppendLine().ToString(), Encoding.UTF8);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[FileApplicationLogger] {ex.Message}");
                }
            }
        }
    }
}
