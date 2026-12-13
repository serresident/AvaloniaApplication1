using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Popups;
using AvaloniaApplication1.ViewModels.Windows.Connections;
using AvaloniaApplication1.ViewModels.Windows.Tags;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Avalonia.Threading;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Models.Config;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.ViewModels.Windows.Common
{
    public partial class MainViewModel : ViewModelBase, IDisposable, IChildWindowService
    {
        #region Constants
        private const int LegacyCellSizeLarge  = 160;
        private const int LegacyCellSizeSmall  = 20;
        private const int DefaultMimicCellSize = 10;
        #endregion

        private readonly IConfigurationService _configurationService;
        private readonly IDataCoreService _dataCoreService;
        private readonly ISimulationService _simulationService;
        private readonly IDialogService _dialogService;
        private readonly IWidgetFactory _widgetFactory;
        private readonly IHmiClipboardService? _hmiClipboardService;
        private readonly IThemeService? _themeService;
        private readonly IApplicationLogger? _logger;
        private HmiConfiguration? _currentConfig;

        public IProjectContextService ProjectContext { get; }
        public IThemeService? ThemeService => _themeService;

        [ObservableProperty]
        private string _themeToggleGlyph = "🌙";

        [ObservableProperty]
        private string _currentProjectName = "config.json";

        [ObservableProperty]
        private string _windowTitle = "Avalonia HMI Dashboard - [config.json]";

        [ObservableProperty]
        private DashboardViewModel? _dashboard;

        [ObservableProperty]
        private bool _isMimicActive;

        [ObservableProperty]
        private double _windowWidth = 1400;

        [ObservableProperty]
        private double _windowHeight = 900;

        [ObservableProperty]
        private string? _toastMessage;

        [ObservableProperty]
        private bool _isToastVisible;

        private DispatcherTimer? _toastTimer;

        public void ShowToast(string message)
        {
            Dispatcher.UIThread.Post(() =>
            {
                ToastMessage = message;
                IsToastVisible = true;

                _toastTimer?.Stop();
                _toastTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(4)
                };
                _toastTimer.Tick += (s, e) =>
                {
                    IsToastVisible = false;
                    _toastTimer.Stop();
                };
                _toastTimer.Start();
            });
        }

        [ObservableProperty]
        private string _currentTimeText = DateTime.Now.ToString("HH:mm:ss");

        [ObservableProperty]
        private string _currentDateText = DateTime.Now.ToString("dd.MM.yyyy");

        [ObservableProperty]
        private string _connectionStatusText = "Проверка связи";

        [ObservableProperty]
        private string _activeAlarmsText = default(AlarmSummary).Text;

        private readonly IAlarmNotificationService? _alarms;

        [ObservableProperty]
        private bool _hasActiveAlarms = false;

        private DispatcherTimer? _clockTimer;
        private DashboardViewModel? _mainDashboard;
        private DashboardViewModel? _mimicDashboard;

        public ObservableCollection<ChildWindowViewModel> ActiveChildWindows { get; } = new();

        public MainViewModel(
            IConfigurationService configurationService, 
            IDataCoreService dataCoreService, 
            ISimulationService simulationService,
            IProjectContextService projectContext,
            IDialogService dialogService,
            IWidgetFactory widgetFactory,
            IHmiClipboardService? hmiClipboardService = null,
            IThemeService? themeService = null,
            IApplicationLogger? logger = null,
            IAlarmNotificationService? alarms = null, ProjectRecovery? recovery = null, ProjectCatalog? catalog = null, UserSession? user = null, ModelClient? modelClient = null)
        {
            _configurationService = configurationService;
            _dataCoreService = dataCoreService;
            _simulationService = simulationService;
            _dialogService = dialogService;
            _widgetFactory = widgetFactory;
            _hmiClipboardService = hmiClipboardService;
            _themeService = themeService;
            _logger = logger;
            _alarms = alarms;
            _recovery = recovery;
            _catalog = catalog;
            _modelClient = modelClient;
            _user=user;
            if (user!=null) OperatorName=user.User;
            ProjectContext = projectContext;

            if (_themeService != null)
            {
                _themeService.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(IThemeService.ThemeToggleGlyph) || e.PropertyName == nameof(IThemeService.CurrentTheme))
                    {
                        ThemeToggleGlyph = _themeService.ThemeToggleGlyph;
                    }
                };
                ThemeToggleGlyph = _themeService.ThemeToggleGlyph;
            }

            if (_widgetFactory is WidgetFactory factory)
            {
                factory.ChildWindowService = this;
                factory.DialogService = _dialogService;
            }
            
            if (_dialogService is AvaloniaApplication1.Services.DialogService ds)
            {
                ds.ChildWindowService = this;
            }

            // Start 1-second system clock timer for informative header & title bar
            _clockTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _clockTimer.Tick += (s, e) =>
            {
                CurrentTimeText = DateTime.Now.ToString("HH:mm:ss");
                CurrentDateText = DateTime.Now.ToString("dd.MM.yyyy");
                CheckChanges();
                CheckDraft();
                UpdateConnectionStatus();
                UpdateWindowTitle();
            };
            _clockTimer.Start();

            // Load configuration
            LoadConfigAsync().FireAndForget(_logger, context: "MainViewModel.ctor");
        }

        private void UpdateConnectionStatus()
        {
            var summary = _alarms?.GetSummary(IsSimulationRunning, _currentConfig?.Connections?.Count ?? 0,
                _dataCoreService.TotalDriverCount, _dataCoreService.ConnectedDriverCount) ?? default;
            ActiveAlarmsText = summary.Text;
            HasActiveAlarms = summary.Count > 0;
            RefreshRuntime();
            if (IsSimulationRunning)
            {
                ConnectionStatusText = "🟡 Симуляция";
                return;
            }

            var totalDrivers = _dataCoreService.TotalDriverCount;
            var connectedDrivers = _dataCoreService.ConnectedDriverCount;
            var configuredCount = _currentConfig?.Connections?.Count ?? 0;

            if (configuredCount == 0 && totalDrivers == 0)
            {
                ConnectionStatusText = "⚪ Нет связей";
            }
            else if (totalDrivers > 0 && connectedDrivers == totalDrivers)
            {
                ConnectionStatusText = $"🟢 Онлайн ({connectedDrivers})";
            }
            else if (connectedDrivers > 0)
            {
                ConnectionStatusText = $"🟠 Частично ({connectedDrivers}/{totalDrivers})";
            }
            else
            {
                var denom = totalDrivers > 0 ? totalDrivers : configuredCount;
                ConnectionStatusText = $"🔴 Офлайн (0/{denom})";
            }
        }

        public void UpdateWindowTitle()
        {
            var modeText = ProjectContext.IsDesignMode ? "✏️ Наладка" : "🔒 Исполнение";
            var simText = IsSimulationRunning ? "🟡 Симуляция" : ConnectionStatusText;
            WindowTitle = $"[{ProjectCaption}] — HMI SCADA | {simText} | {modeText} | {CurrentTimeText}";
        }

        private CalculatorViewModel? _cachedCalculatorVm;

        [RelayCommand]
        public void OpenCalculator()
        {
            var existing = System.Linq.Enumerable.FirstOrDefault(ActiveChildWindows, cw => cw.Content is CalculatorViewModel);
            if (existing != null)
            {
                existing.BringToFront();
                if (existing.IsMinimized) existing.IsMinimized = false;
                return;
            }

            // Переиспользуем экземпляр для сохранения журналов и состояния памяти в течение сеанса
            _cachedCalculatorVm ??= new CalculatorViewModel(_hmiClipboardService);
            var calcVm = _cachedCalculatorVm;

            bool anyHistoryOpen = (calcVm.SelectedTabIndex == 0 && calcVm.IsHistoryOpen) ||
                                  (calcVm.SelectedTabIndex == 1 && calcVm.IsTechHistoryOpen);

            var child = OpenChildWindow("🧮 Технологический калькулятор", calcVm);
            if (child != null)
            {
                child.Width = anyHistoryOpen ? 560 : 360;
                child.Height = 520;
                child.X = 80;
                child.Y = 60;

                calcVm.CloseAction = () => child.CloseCommand.Execute(null);
                calcVm.OnToggleHistory = (isOpen) =>
                {
                    child.Width = isOpen ? 560 : 360;
                };
            }
        }

        [RelayCommand]
        private async Task ToggleDesignModeAsync()
        {
            if (!Permit("ToggleDesignModeAsync")) return;
            try
            {
                if (!ProjectContext.IsDesignMode)
                {
                    var reqPassword = _currentConfig?.Security?.RequirePasswordForDesignMode ?? false;
                    if (reqPassword)
                    {
                        var expected = !string.IsNullOrEmpty(_currentConfig?.Security?.DesignModePassword) 
                            ? _currentConfig.Security.DesignModePassword 
                            : "1234";

                        var isSuccess = await _dialogService.PromptPasswordAsync(expected, "Вход в режим редактирования");
                        if (!isSuccess)
                        {
                            ShowToast("Вход отменен или неверный пароль.");
                            return;
                        }
                    }

                    ProjectContext.IsDesignMode = true;
                    ShowToast("Режим редактирования.");
                }
                else
                {
                    if (_currentConfig != null && Array.Exists(ProjectCheck.Run(_currentConfig), issue => issue.Error))
                    {
                        CheckProject();
                        return;
                    }
                    CheckVisible = false;
                    ProjectContext.IsDesignMode = false;
                    ShowToast("Режим исполнения.");
                }
            }
            finally
            {
                UpdateWindowTitle();
                ToggleDesignModeCommand.NotifyCanExecuteChanged();
            }
        }

        [RelayCommand]
        public void ToggleTheme()
        {
            _themeService?.ToggleTheme();
            if (_themeService != null)
            {
                ThemeToggleGlyph = _themeService.ThemeToggleGlyph;
                if (_currentConfig != null)
                {
                    _currentConfig.Theme = _themeService.CurrentTheme;
                    if (_currentConfig.Project != null)
                    {
                        _currentConfig.Project.Theme = _themeService.CurrentTheme;
                    }
                }
            }
        }

        [RelayCommand]
        private async Task OpenSettingsAsync()
        {
            if (!Permit("OpenSettingsAsync",UserRole.Administrator)) return;
            if (_currentConfig == null) return;
            await _dialogService.ShowSettingsAsync(_currentConfig, _configurationService);
            SetDensity(_currentConfig.Project.InterfaceDensity);
            OnPropertyChanged(nameof(CurrentProjectName));
            OnPropertyChanged(nameof(WindowTitle));
        }

        [ObservableProperty]
        private bool _isSimulationRunning = false;

        [RelayCommand]
        private async Task LoadDemoProjectAsync()
        {
            if (!Permit("LoadDemoProjectAsync")) return;
            var demoPath = Path.Combine(AppContext.BaseDirectory, "config_scada_demo.json");
            if (!File.Exists(demoPath))
            {
                ShowToast("Файл config_scada_demo.json не найден");
                return;
            }

            if (!await CanLeaveProjectAsync()) return;
            if (IsSimulationRunning) await ToggleSimulationAsync();
            try { await LoadCoreAsync(demoPath); }
            catch (Exception ex)
            {
                ShowToast($"Ошибка загрузки проекта: {ex.Message}");
                return;
            }

            await _simulationService.StartSimulationAsync();
            IsSimulationRunning = true;
            UpdateConnectionStatus();
            UpdateWindowTitle();
            ShowToast("Запущен SCADA Демо-стенд с симуляцией");
        }

        [RelayCommand]
        private async Task ToggleSimulationAsync()
        {
            if (!Permit("ToggleSimulationAsync")) return;
            if (IsSimulationRunning)
            {
                await _simulationService.StopSimulationAsync();
                IsSimulationRunning = false;
            }
            else
            {
                await _simulationService.StartSimulationAsync();
                IsSimulationRunning = true;
            }
        }

        [RelayCommand]
        private void ResetSimulation()
        {
            if (!Permit("ResetSimulation")) return;
            _simulationService.ResetSimulation();
        }

        [RelayCommand]
        private void ShowDashboard()
        {
            IsMimicActive = false;
            Dashboard = _mainDashboard;
        }

        [RelayCommand]
        private void ShowMimic()
        {
            if (!Permit("ShowMimic",UserRole.Operator,_user?.Rights.Mimic!=false)) return;
            IsMimicActive = true;
            Dashboard = _mimicDashboard;
        }

        [RelayCommand]
        private async Task OpenProjectAsync()
        {
            if (!Permit("OpenProjectAsync")) return;
            var filePath = await _dialogService.ShowOpenProjectDialogAsync();
            if (string.IsNullOrWhiteSpace(filePath) || !await CanLeaveProjectAsync()) return;

            try
            {
                if (IsSimulationRunning)
                {
                    await ToggleSimulationAsync();
                }

                await LoadCoreAsync(filePath);
                ShowToast($"Загружен проект: {Path.GetFileName(filePath)}");
            }
            catch (Exception ex)
            {
                ShowToast($"Ошибка загрузки проекта: {ex.Message}");
            }
        }

        [RelayCommand]
        private Task SaveConfigAsync() => SaveProjectAsync(false);

        [RelayCommand]
        private Task SaveConfigAsAsync() => SaveProjectAsync(true);

        [RelayCommand]
        private async Task OpenConnectionManagerAsync()
        {
            if (!Permit("OpenConnectionManagerAsync",UserRole.Administrator)) return;
            if (_currentConfig == null) return;
            await _dialogService.ShowConnectionManagerAsync(_currentConfig);
        }

        [RelayCommand]
        private async Task OpenTagManagerAsync()
        {
            if (!Permit("OpenTagManagerAsync")) return;
            if (_currentConfig == null) return;
            var before = Snapshot();
            await _dialogService.ShowTagManagerAsync(_currentConfig);
            if (!before.AsSpan().SequenceEqual(Snapshot()))
            {
                _mainDashboard?.RestoreSnapshot(_mainDashboard.CreateSnapshot());
                _mimicDashboard?.RestoreSnapshot(_mimicDashboard.CreateSnapshot());
            }
        }

        public ChildWindowViewModel? OpenChildWindow(string title, object content)
        {
            if (content == null) return null;
            if (content is DashboardConfig && !Permit("Дочерний экран",UserRole.Operator,_user?.Rights.ChildScreens!=false)) return null;
            _logger?.Information("MainViewModel", $"OpenChildWindow: title={title}, hasConfig={_currentConfig != null}, content={content.GetType().Name}");
            if (_currentConfig == null) return null;

            object windowContent = content;
            if (content is DashboardConfig config)
            {
                windowContent = new DashboardViewModel(
                    config, 
                    _dataCoreService, 
                    ProjectContext,
                    _currentConfig,
                    _dialogService,
                    _widgetFactory);
            }

            var childWindow = new ChildWindowViewModel(title, windowContent);
            
            var originalClose = childWindow.CloseAction;
            childWindow.CloseAction = () =>
            {
                ActiveChildWindows.Remove(childWindow);
                childWindow.Dispose();
                originalClose?.Invoke();
            };

            childWindow.BringToFrontAction = () =>
            {
                int max = 0;
                foreach (var w in ActiveChildWindows)
                {
                    if (w.ZIndex > max) max = w.ZIndex;
                }
                childWindow.ZIndex = max + 1;
                if (childWindow.IsMinimized) childWindow.IsMinimized = false;
            };

            // Stagger coordinates slightly
            int count = ActiveChildWindows.Count;
            childWindow.X = 40 + (count % 8) * 35;
            childWindow.Y = 40 + (count % 8) * 35;

            int maxZ = 0;
            foreach (var w in ActiveChildWindows)
            {
                if (w.ZIndex > maxZ)
                {
                    maxZ = w.ZIndex;
                }
            }
            childWindow.ZIndex = maxZ + 1;

            ActiveChildWindows.Add(childWindow);
            return childWindow;
        }

        private int _loadVersion = 0;

        public async Task LoadConfigAsync(string? filePath = null)
        {
            if ((filePath==null || Permit("Открытие проекта")) && await CanLeaveProjectAsync()) await LoadCoreAsync(filePath);
        }

        private async Task LoadCoreAsync(string? filePath)
        {
            int version = Interlocked.Increment(ref _loadVersion);

            var loadedConfig = await _configurationService.LoadConfigurationAsync(filePath);
            if (version != _loadVersion) return;
            var restored = await OfferRecoveryAsync(_configurationService.CurrentFilePath);
            if (restored != null) loadedConfig = restored;
            if (version != _loadVersion) return;
            await _dataCoreService.StopAsync();

            if (version != _loadVersion)
            {
                return;
            }

            _mainDashboard?.Dispose();
            _mimicDashboard?.Dispose();
            foreach (var cw in ActiveChildWindows)
                cw.Dispose();
            ActiveChildWindows.Clear();

            if (_alarms != null) await _alarms.OpenProjectAsync(_configurationService.CurrentFilePath);
            if (version != _loadVersion) return;
            ConnectionStatusText = "Проверка связи";
            ActiveAlarmsText = default(AlarmSummary).Text;
            HasActiveAlarms = false;
            _currentConfig = loadedConfig;
            if (_currentConfig == null) return;

            if (_themeService != null)
            {
                var targetTheme = !string.IsNullOrEmpty(_currentConfig.Theme)
                    ? _currentConfig.Theme
                    : (!string.IsNullOrEmpty(_currentConfig.Project?.Theme) ? _currentConfig.Project.Theme : "Dark");
                _themeService.SetTheme(targetTheme);
                ThemeToggleGlyph = _themeService.ThemeToggleGlyph;
            }

            CurrentProjectName = Path.GetFileName(_configurationService.CurrentFilePath);
            await RememberProjectAsync();
            WindowTitle = $"Avalonia HMI Dashboard - [{ProjectCaption}]";

            if (_currentConfig.Mimic == null)
            {
                _currentConfig.Mimic = new DashboardConfig();
            }

            if (_currentConfig.Mimic.CellSize == LegacyCellSizeLarge || _currentConfig.Mimic.CellSize == 0 || _currentConfig.Mimic.CellSize == LegacyCellSizeSmall)
            {
                _currentConfig.Mimic.CellSize = DefaultMimicCellSize;
            }

            _mainDashboard = new DashboardViewModel(
                _currentConfig.Dashboard, 
                _dataCoreService, 
                ProjectContext,
                _currentConfig,
                _dialogService,
                _widgetFactory);

            _mimicDashboard = new DashboardViewModel(
                _currentConfig.Mimic, 
                _dataCoreService, 
                ProjectContext,
                _currentConfig,
                _dialogService,
                _widgetFactory);

            var project = _currentConfig.Project ?? new ProjectConfig();
            SetDensity(project.IsCompactMode ? "Compact" : project.InterfaceDensity);
            WindowWidth = project.WindowWidth > 0 ? project.WindowWidth : 1400;
            WindowHeight = project.WindowHeight > 0 ? project.WindowHeight : 900;
            IsMimicActive = _user?.Rights.Mimic!=false && string.Equals(project.StartupView, "Mimic", StringComparison.OrdinalIgnoreCase);

            // Start background polling for Modbus/MQTT drivers
            _dataCoreService.StartAsync().FireAndForget(_logger, context: "MainViewModel.LoadConfig");

            Dashboard = IsMimicActive ? _mimicDashboard : _mainDashboard;
            MarkSaved(Snapshot());
            _draftExists = false;
        }

        public void Dispose()
        {
            SendModelCommand.Cancel();
            _toastTimer?.Stop();
            _clockTimer?.Stop();
            _mainDashboard?.Dispose();
            _mimicDashboard?.Dispose();
            foreach (var cw in ActiveChildWindows)
                cw.Dispose();
            ActiveChildWindows.Clear();
            GC.SuppressFinalize(this);
        }
    }
}