using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using AvaloniaApplication1.Services;
#if DEBUG
using XamlMcp.Avalonia;
#endif

namespace AvaloniaApplication1
{
    internal class Program
    {
        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args)
        {
            var logger = new FileApplicationLogger();
            logger.Information("Program", "Bootstrap started.");
            try
            {
                var app = BuildAvaloniaApp();
                logger.Information("Program", "AppBuilder configured; starting desktop lifetime.");
                app.StartWithClassicDesktopLifetime(args);
                logger.Information("Program", "Desktop lifetime exited.");
            }
            catch (Exception ex)
            {
                logger.Error("Program", "Unhandled desktop startup failure.", ex);
                throw;
            }
        }

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
#if DEBUG
                .WithDeveloperTools()
                .AttachXamlMcp()
#endif
                .WithInterFont()
                .LogToTrace();
    }
}
