using System;

namespace AvaloniaApplication1.Services
{
    /// <summary>
    /// Minimal application logger for diagnostics that must survive WinExe execution.
    /// </summary>
    public interface IApplicationLogger
    {
        void Information(string source, string message);
        void Warning(string source, string message, Exception? exception = null);
        void Error(string source, string message, Exception? exception = null);
    }
}
