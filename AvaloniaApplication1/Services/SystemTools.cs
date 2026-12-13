using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AvaloniaApplication1.Services;

internal sealed class SystemTools : IDisposable
{
    private Process? _browser;
    private Process? _monitor;
    public string Platform => OperatingSystem.IsWindows() ? "Windows" :
        OperatingSystem.IsMacOS() ? "macOS" : OperatingSystem.IsLinux() ? "Linux" : "Неизвестная ОС";

    public void OpenBrowser()
    {
        if (_browser is { HasExited: false }) return;
        var executable = OperatingSystem.IsWindows()
            ? Find(WindowsBrowser("Google/Chrome/Application/chrome.exe").Concat(
                WindowsBrowser("Microsoft/Edge/Application/msedge.exe")).ToArray())
            : OperatingSystem.IsMacOS()
                ? Find("/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
                    "/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge")
                : OperatingSystem.IsLinux() ? Find("/usr/bin/google-chrome", "/usr/bin/chromium", "/usr/bin/chromium-browser") : null;
        var profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AvaloniaApplication1", "SystemBrowser", Environment.ProcessId.ToString());
        var browser = Start(executable, "--user-data-dir=" + profile, "--no-first-run", "about:blank");
        _browser?.Dispose();
        _browser = browser;
    }

    private static System.Collections.Generic.IEnumerable<string> WindowsBrowser(string relative) =>
        new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86,
            Environment.SpecialFolder.LocalApplicationData }
            .Select(folder => Environment.GetFolderPath(folder))
            .Where(path => !string.IsNullOrEmpty(path))
            .Select(path => Path.Combine(path, relative));

    public void OpenMonitor()
    {
        if (_monitor is { HasExited: false }) return;
        var monitor = Start(OperatingSystem.IsWindows() ? Find(Path.Combine(Environment.SystemDirectory,"Taskmgr.exe"))
            : OperatingSystem.IsMacOS() ? Find("/System/Applications/Utilities/Activity Monitor.app/Contents/MacOS/Activity Monitor")
            : OperatingSystem.IsLinux() ? Find("/usr/bin/gnome-system-monitor", "/usr/bin/ksysguard",
                "/usr/bin/plasma-systemmonitor", "/usr/bin/xfce4-taskmanager", "/usr/bin/mate-system-monitor") : null);
        _monitor?.Dispose();
        _monitor = monitor;
    }

    public Task CloseBrowserAsync() => CloseAsync(_browser);
    public Task CloseMonitorAsync() => CloseAsync(_monitor);

    private static async Task CloseAsync(Process? process)
    {
        if (process == null || process.HasExited) return;
        if (OperatingSystem.IsWindows())
        {
            if (!process.CloseMainWindow() && !process.HasExited)
                throw new InvalidOperationException("Окно процесса недоступно. Закройте его вручную.");
            return;
        }

        using var signal = Start(Find("/bin/kill", "/usr/bin/kill"), "-TERM", process.Id.ToString());
        await signal.WaitForExitAsync();
        if (signal.ExitCode != 0 && !process.HasExited)
            throw new InvalidOperationException("Не удалось закрыть процесс.");
    }

    public async Task RebootAsync()
    {
        using var request = OperatingSystem.IsWindows()
            ? Start(Find(Path.Combine(Environment.SystemDirectory,"shutdown.exe")), "/r", "/t", "0")
            : OperatingSystem.IsLinux() ? Start(Find("/usr/bin/systemctl", "/bin/systemctl"), "reboot")
            : OperatingSystem.IsMacOS() ? Start(Find("/usr/bin/osascript"), "-e", "tell application \"System Events\" to restart")
            : throw new PlatformNotSupportedException("Перезагрузка для этой ОС недоступна.");
        await request.WaitForExitAsync();
        if (request.ExitCode != 0)
            throw new InvalidOperationException($"ОС отклонила перезагрузку (код {request.ExitCode}).");
    }

    private static string? Find(params string[] candidates) => candidates.FirstOrDefault(File.Exists);

    private static Process Start(string? path, params string[] args)
    {
        if (path == null) throw new InvalidOperationException("Поддерживаемая программа не найдена на этой ОС.");
        var info = new ProcessStartInfo(path) { UseShellExecute = false, CreateNoWindow = true };
        foreach (var arg in args) info.ArgumentList.Add(arg);
        return Process.Start(info) ?? throw new InvalidOperationException("Не удалось запустить программу.");
    }

    public void Dispose()
    {
        _browser?.Dispose();
        _monitor?.Dispose();
    }
}
