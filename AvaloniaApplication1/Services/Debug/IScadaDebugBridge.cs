#if DEBUG
using System;
using System.Threading.Tasks;

namespace AvaloniaApplication1.Services.Debug
{
    public interface IScadaDebugBridge : IAsyncDisposable
    {
        Task StartAsync(int port = 5110);
        Task StopAsync();
        bool IsRunning { get; }
        int Port { get; }
    }
}
#endif
