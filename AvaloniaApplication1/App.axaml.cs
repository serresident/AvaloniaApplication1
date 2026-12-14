using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.Services.Protocols;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Windows.Common;
using AvaloniaApplication1.Views.Windows.Common;

namespace AvaloniaApplication1
{
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;
        private bool _shutdownStarted;
        private bool _shutdownCompleted;

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
            _serviceProvider.GetRequiredService<IApplicationLogger>().Information("App", "Service provider initialized.");

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var mainVm = _serviceProvider.GetRequiredService<MainViewModel>();
                desktop.MainWindow = new MainWindow
                {
                    DataContext = mainVm
                };
                desktop.ShutdownRequested += OnDesktopShutdownRequested;
                _serviceProvider.GetRequiredService<IApplicationLogger>().Information("App", "Main window initialized.");
            }

#if DEBUG
            try
            {
                var debugBridge = _serviceProvider.GetService<AvaloniaApplication1.Services.Debug.IScadaDebugBridge>();
                debugBridge?.StartAsync().FireAndForget(_serviceProvider.GetService<IApplicationLogger>(), context: "ScadaDebugBridge.Start");
            }
            catch (Exception ex)
            {
                _serviceProvider.GetService<IApplicationLogger>()?.Error("ScadaDebugBridge", "Initialization failed.", ex);
            }
#endif

            base.OnFrameworkInitializationCompleted();
        }

        private async void OnDesktopShutdownRequested(object? sender, ShutdownRequestedEventArgs e)
        {
            if (_shutdownCompleted) return;

            e.Cancel = true;
            if (_shutdownStarted) return;
            _shutdownStarted = true;
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: MainWindow owner }
                && !await owner.ApproveCloseAsync())
            {
                _shutdownStarted = false;
                return;
            }
            var logger = _serviceProvider?.GetService<IApplicationLogger>();
            logger?.Information("App", "Shutdown started.");

            try
            {
                await ShutdownServicesAsync();
            }
            catch (Exception ex)
            {
                if (logger != null) logger.Error("App", "Shutdown failed.", ex);
                else System.Diagnostics.Debug.WriteLine($"[App] Shutdown failed: {ex}");
            }
            finally
            {
                logger?.Information("App", "Services disposed; completing shutdown.");
                _shutdownCompleted = true;
                if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                {
                    desktop.Shutdown();
                }
            }
        }

        private async System.Threading.Tasks.Task ShutdownServicesAsync()
        {
            if (_serviceProvider == null) return;
            var provider = _serviceProvider;

            try
            {
#if DEBUG
                var debugBridge = provider.GetService<AvaloniaApplication1.Services.Debug.IScadaDebugBridge>();
                if (debugBridge != null) await debugBridge.StopAsync();
#endif

                await provider.GetRequiredService<ISimulationService>().StopSimulationAsync();
                await provider.GetRequiredService<IDataCoreService>().StopAsync();
            }
            finally
            {
                await provider.DisposeAsync();
                _serviceProvider = null;
            }
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Services
            services.AddSingleton<IApplicationLogger, FileApplicationLogger>();
            services.AddSingleton<IThemeService, ThemeService>();
            services.AddSingleton<IProjectContextService, ProjectContextService>();
            services.AddSingleton(new ProjectRecovery(System.IO.Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
                "AvaloniaApplication1", "Recovery")));
            services.AddSingleton(new UserSession(System.Environment.UserName,
                System.IO.Path.Combine(System.AppContext.BaseDirectory,"users.json"),
                System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
                    "AvaloniaApplication1","audit.jsonl")));
            services.AddSingleton(new ProjectCatalog(System.IO.Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "AvaloniaApplication1")));
            services.AddSingleton<IConfigurationService, ConfigurationService>();
            
            // Factory for protocol drivers
            services.AddSingleton<IProtocolDriverFactory>(sp => 
            {
                var factory = new AvaloniaApplication1.Services.Protocols.ProtocolDriverFactory();
                var logger = sp.GetService<IApplicationLogger>();
                // Register our known drivers
                factory.RegisterDriver("MQTT", (config, tags) => new AvaloniaApplication1.Services.Protocols.MqttProtocolDriver(config, tags.Where(t => t.Address != null).Select(t => t.Address!).Distinct(), logger));
                factory.RegisterDriver("ModbusTCP", (config, tags) => new AvaloniaApplication1.Services.Protocols.ModbusProtocolDriver(config, tags, logger));
                factory.RegisterDriver("ModbusRTUOverTCP", (config, tags) => new AvaloniaApplication1.Services.Protocols.ModbusProtocolDriver(config, tags, logger));
                return factory;
            });

            services.AddSingleton<ITagManagerService, TagManagerService>();
            services.AddSingleton<DataCoreService>();
            services.AddSingleton<IDataCoreService>(sp => sp.GetRequiredService<DataCoreService>());
            
            services.AddSingleton<SimulationService>();
            services.AddSingleton<ISimulationService>(sp => sp.GetRequiredService<SimulationService>());
            
            services.AddSingleton(sp => new AlarmHistoryStore(System.IO.Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
                "AvaloniaApplication1", "Alarms"), sp.GetService<IApplicationLogger>()));
            services.AddSingleton<AlarmNotificationService>();
            services.AddSingleton<IAlarmNotificationService>(sp => sp.GetRequiredService<AlarmNotificationService>());
            
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IHmiClipboardService, HmiClipboardService>();
            // Each dashboard owns an independent snapshot provider and undo/redo stack.
            services.AddTransient<AvaloniaApplication1.Services.History.IHistoryService, AvaloniaApplication1.Services.History.HistoryService>();

            // ViewModels
            services.AddSingleton<IWidgetFactory, WidgetFactory>();
            services.AddSingleton<ModelClient>();
            services.AddSingleton<MainViewModel>();

#if DEBUG
            services.AddSingleton<AvaloniaApplication1.Services.Debug.IScadaDebugBridge, AvaloniaApplication1.Services.Debug.ScadaDebugBridge>();
#endif
        }
    }
}
