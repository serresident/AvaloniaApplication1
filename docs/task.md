# Tasks: Code Review Fixes Integration & GitHub Delivery (08.12.2026)

- [x] Сохранить исправления код-ревью в коммите `60ed1a9`
- [x] Интегрировать восемь коммитов `origin/main` до `387d1c4`, разрешить все конфликты и сохранить новые SCADA-функции
- [x] Подтвердить Debug-сборку без ошибок и предупреждений, `UIValidation` — **36/36 PASSED**
- [x] Подтвердить Release-сборку без ошибок и предупреждений, `UIValidation` — **35/35 PASSED**
- [x] Выполнить headless-рендер `MimicView`, визуальную проверку и живой запуск со штатным закрытием приложения
- [x] Завершить интеграцию merge-коммитом `9d7f878ece9ff0fddb0294d3be96ece87483d854`
- [x] Отправить итоговый `main` в GitHub и подтвердить синхронизацию с `origin/main`

# Tasks: Production Pump Vertical Slice, 3-Theme System & TagPicker Integration (Сессия 52)

- [x] Добавить сканирование вторичных тегов `PumpConfig` (`ModeSource`, `FeedbackSource`, `SetpointSource`, `FrequencyFeedbackSource`, `CurrentFeedbackSource`, `StatusWordSource`) в `DataCoreService.ExtractAllTags` и тест в `UIValidation`
- [x] Добавить кнопки выбора тегов `TagPicker` для вторичных полей насоса (`FeedbackSource`, `SetpointSource`, `FrequencyFeedbackSource`, `CurrentFeedbackSource`, `StatusWordSource`) в `WidgetEditorWindow.axaml` и `WidgetEditorViewModel.cs`
- [x] Провести визуальную проверку (`render_ui.ps1`) для `PumpFaceplateView`, `WidgetEditorPumpVfd` и `MimicViewIndustrialGray` в теме `IndustrialGray`, исправить контраст чекбоксов и ширину `BitIndex` в `WidgetEditorWindow.axaml`
- [x] Подтвердить сборку `AvaloniaApplication1.sln` (0 ошибок, 0 предупреждений) и прохождение `UIValidation` (32/32)

# Tasks: Full SCADA Demo Stand & Closed-Loop Simulation (Сессия 55)

- [x] Создать `AvaloniaApplication1/config_scada_demo.json` с полным набором контролов во всех режимах (Дашборд: `RealTimeTrend`, `ValueDisplay`, `PilotLight`, `Slider`, `SetValue`, `CommandButton` в 4 режимах + `ToggleSwitch`, `ContainerButton`; Мнемосхема: `Tank` Cylindrical/Rectangular, `LevelSensor` Radar/Hydrostatic, `Pump` DiscreteWithFeedback & CombinedVfd с 6-битным `StatusWord`, `Valve` CutOff/Regulating, `Reactor` с мешалкой и рубашкой, `HeatExchanger`, `Pipe`)
- [x] Реализовать замкнутую физическую модель `demo/*` в `MockProtocolDriver` (перекачка, рампа частоты ПЧ, ток, битовый `StatusWord`, нагрев/охлаждение реактора) и обратную связь команд из `_dataCore.TagUpdates` в `SimulationService`
- [x] Добавить 1-клик кнопку `🧪 Демо` (`LoadDemoProjectCommand`) в `MainWindow.axaml` / `MainViewModel.cs`
- [x] Добавить Тест 35 в `UIValidation` и подтвердить прохождение **35/35** тестов (0 ошибок, 0 предупреждений)

# Tasks: Production TankControl & LevelSensorControl (Сессия 54)

- [x] Расширить `TankConfig` (`AlarmHigh`, `AlarmLow`, `ShowAlarmMarkers`, `VesselStyle`: `Cylindrical`/`Rectangular`)
- [x] Доработать `TankControl` (маркеры Hi/Lo, подсветка аварий и Offline, кэширование кисти `FillColor`, цилиндрический/прямоугольный стиль, бейдж `[!]`) и `TankWidgetViewModel` (ISA-101 `DisplayColor`, `IsHighAlarm`/`IsLowAlarm`/`IsOffline`)
- [x] Перевести `LevelSensorControl` на `ScadaControlBase` (3 темы с ISA-101, кэширование `FormattedText`, тип `Hydrostatic`, `IsOffline`, бейдж `[!]`) и обновить `LevelSensorWidgetViewModel`
- [x] Обновить `DashboardView.axaml` (обвязка `WidgetChrome` для `LevelSensorWidgetViewModel`), `WidgetFactory.cs`, `WidgetEditorWindow` / `WidgetEditorViewModel` (`ShowTankSettings`, `ShowLevelSensorSettings`)
- [x] Добавить Тест 34 в `UIValidation` и подтвердить прохождение **34/34** тестов (0 ошибок, 0 предупреждений)

# Tasks: Production ReactorControl, ReactorWidgetViewModel & ReactorFaceplate (Сессия 53)

- [x] Расширить `ReactorConfig` (`AgitatorFeedbackSource`, `TempSetpointSource`, `ModeSource`, `MinTemp`, `MaxTemp`, `HighTempAlarm`, `HighLevelAlarm`, `LowLevelAlarm`)
- [x] Перевести `ReactorControl` на `ScadaControlBase` (3 темы, подавление 30 FPS анимации в `IndustrialGray`, нормализация уровня `MinValue..MaxValue`, бейджи `[M]` и `[!]`, кэш перьев)
- [x] Обновить `ReactorWidgetViewModel` (подписка через `SnapshotUpdates`, `EquipmentOperationalState`, контроль рассогласования мешалки `Transit`/`Fault`, блокировки в `Auto`, вызов `ReactorFaceplateViewModel`)
- [x] Создать `ReactorFaceplateView` и `ReactorFaceplateViewModel : IDisposable` (режим Ручной/Авто, управление мешалкой, телеметрия уровня/температуры, уставка температуры со встроенной 4-колоночной клавиатурой)
- [x] Обновить `DashboardView.axaml` (обвязка `WidgetChrome`), `DataCoreService.ExtractAllTags` и `WidgetEditorWindow` / `WidgetEditorViewModel` (панель настроек реактора с `TagPicker`)
- [x] Добавить Тест 33 в `UIValidation` и подтвердить прохождение **33/33** тестов (0 ошибок, 0 предупреждений)

# Tasks: Controls Extraction, 3-Theme System (ISA-101 IndustrialGray) & Pump Production Slice (Сессия 52)

- [x] Вынести все оставшиеся контролы из `DashboardView.axaml` в `AvaloniaApplication1.Controls` с разделением на `Indication/` и `Actuation/` (+ `Primitives/ScadaControlBase.cs`)
- [x] Вынести общую обвязку виджетов в `WidgetChrome` (`Views/Canvas/Overlays/WidgetChrome.axaml`)
- [x] Реализовать систему из 3 тем (`Dark`, `Light`, `IndustrialGray` ISA-101) в `IThemeService`, `ThemeService.cs` и `App.axaml` (с подавлением фоновых анимаций `HmiSuppressSteadyAnimations`)
- [x] Проработать вертикальный срез Насоса до продакшн-качества:
  - [x] Расширить `PumpConfig` (`PumpControlMode`: `Discrete`, `DiscreteWithFeedback`, `CombinedVfd`, вторичные источники и `StatusWordMap`)
  - [x] Реализовать векторный `PumpControl` с поддержкой ISA-101 и ПЧ-индикации
  - [x] Реализовать `PumpWidgetViewModel` (Manual/Auto, контроль обратной связи, декодирование битовой маски `StatusWord`, блокировки в Auto)
  - [x] Реализовать `PumpFaceplateView` / `PumpFaceplateViewModel : IDisposable` со встроенной цифровой клавиатурой и таблицей `StatusWord`
  - [x] Обновить `WidgetEditorWindow` / `WidgetEditorViewModel` (выбор режима насоса, `TagPicker` для всех вторичных тегов, редактор битовой таблицы `StatusWord`)
  - [x] Добавить сканирование вторичных тегов `PumpConfig` в `DataCoreService.ExtractAllTags`
- [x] Добавить тесты 30, 31, 32 в `AvaloniaApplication1.UIValidation` и подтвердить прохождение **32/32** тестов с 0 ошибок и 0 предупреждений

# Tasks: Phase 1 — Core Integrity, Protocol Fixes & Memory Leak Elimination (Сессия 51)

- [x] Синхронизировать шину данных Rx (`Subject.Synchronize` в `DataCoreService`, `TagManagerService`, `ModbusProtocolDriver`, `MqttProtocolDriver`)
- [x] Устранить обход калибровки `ScaleA/B` и оверрайдов: `TagManagerService` — единый источник правды для `GetCurrentValue()`, убрана двойная подписка в `WidgetViewModelBase`
- [x] Реализовать `ITagManagerService.Clear()` и сброс состояния при `DataCoreService.StopAsync()`
- [x] Добавить сканирование `RealTimeTrendConfig.Pens[*].Source` в `ExtractAllTags`
- [x] Убрать слепую оптимистичную запись в `DataCoreService.WriteCommand` при активном драйвере (с уведомлением об ошибке через `IAlarmNotificationService`)
- [x] Добавить `TagWatchdogMode` (`Cyclic` vs `OnChange`) для защиты MQTT-тегов от ложного `Stale`
- [x] Убрать `Retain = true` на запись команд в `MqttProtocolDriver`, добавить `IsConnected` и `EmitCommFailure` при разрыве
- [x] Добавить `SlaveId` в `ConnectionConfig` и `ModbusProtocolDriver`, изолировать `SlaveException` при записи
- [x] Отображать реальный статус подключенных драйверов в `MainViewModel.UpdateConnectionStatus()`
- [x] Устранить утечки памяти: `: IDisposable` у `ValveControlPopupViewModel`, остановка таймера `ReactorControl`, отписка `INotifyCollectionChanged` и кэш пера в `TrendLineControl`, `ShutdownRequested` в `App.axaml.cs`
- [x] Оптимизировать `HistoryService` через `HistoryStep.CachedJson` (исключение повторной сериализации текущего снапшота)
- [x] Добавить Тест 28 в `UIValidation` и подтвердить прохождение 28/28 тестов

# Tasks: Industrial SCADA/HMI Deep Audit & Evolution Planning (Сессия 50)

- [x] Провести аудит текущего решения на основе имеющихся серверов, интерфейсов, артефактов и тестов (27/27 UIValidation)
- [x] Провести сопоставление с индустриальными эквивалентами (Siemens WinCC, Inductive Automation Ignition, InTouch, zenon, DeltaV)
- [x] Провести анализ архитектурных уязвимостей (EGM Hostile Design Critic):
  - [x] Идентификация гонок потоков в `Subject<T>` и обхода `TagManager` в VM оборудования
  - [x] Анализ рисков оптимистичных записей и хардкода `SlaveId`
  - [x] Поиск утечек памяти (`ReactorControl` timer, `ValveControlPopupViewModel` without `IDisposable`)
- [x] Разрешить фундаментальные противоречия методами ТРИЗ (EGM Inventive Catalyst):
  - [x] Высокочастотный сбор (10-50 мс) vs 60 FPS UI рендер (Lock-free mailbox + единый dirty-пульс)
  - [x] Локальный Historian vs износ диска и задержки I/O (Swinging Door Trending + SQLite WAL)
  - [x] Свобода CAD-редактирования vs 21 CFR Part 11 / безопасность (Draft vs Signed Runtime + Command Gateway)
  - [x] Информационная насыщенность vs когнитивная перегрузка (ISA-101 Grayscale-first + Faceplates)
- [x] Разработать глубокий план анализа и дорожную карту реализации (Фазы 1-3)
- [x] Зафиксировать проектный артефакт в `docs/designs/industrial_scada_audit_and_evolution_plan.md` и обновить `SITEMAP.md`

# Tasks: HMI Dashboard SCADA Mimic Refinements (Сессия 4)

- [x] Реализовать предотвращение дублирования MDI-окон (закрытие при повторном клике):
  - [x] Изменить сигнатуру `OpenChildWindow` in `MainViewModel.cs`, чтобы возвращать созданное окно
  - [x] Реализовать отслеживание и закрытие открытого окна во `ValveWidgetViewModel.cs`
  - [x] Реализовать аналогичную логику в `PumpWidgetViewModel.cs`
- [x] Доработать контрол трубы `PipeControl.cs` для адаптивного масштабирования толщины и фланцев от `CellSize`
- [x] Изменить шаг сетки мнемосхемы на `10x10`:
  - [x] Пересчитать (умножить на 2) координаты виджетов и точек труб в `ConfigurationService.cs`
  - [x] Установить дефолтный `CellSize` для мнемосхемы равным `10` в `MainViewModel.cs`
- [x] Проверить сборку проекта и протестировать UX-поведение окон и труб

# Tasks: Valve Control Rework & Mimic Alignment (Сессия 5)

- [x] Создать единый кастомный контрол `ValveControl.cs` с поддержкой:
  - [x] Отрисовки запорных (CutOff) и регулирующих (Regulating) клапанов
  - [x] Динамического масштабирования под размер ячеек
  - [x] Вращения на 90 градусов для вертикальной ориентации (`IsVertical`)
  - [x] Нескольких типов приводов (`Solenoid` с буквами S/P, `Diaphragm`, `Manual`, `None`)
  - [x] Использования динамических цветов `ActiveColor` и `InactiveColor` из настроек
- [x] Удалить устаревший файл `RegulatingValveControl.cs`
- [x] Расширить свойства модели `WidgetConfig` (`IsVertical`, `ActuatorType`) в `HmiConfiguration.cs`
- [x] Добавить свойства во вьюмодели `ValveWidgetViewModel.cs` и `WidgetEditorViewModel.cs`
- [x] Встроить новые поля (выбор привода и галочку вертикальности) в форму `WidgetEditorWindow.axaml`
- [x] Заменить визуальное отображение в `DashboardView.axaml` на новый `ValveControl`
- [x] Обновить дефолтную конфигурацию в `ConfigurationService.cs` и очистить старые кэши `config.json`
- [x] Убедиться, что проект успешно собирается и работает

# Tasks: UX Polish, Context Menus & Bounds Constraints (Сессия 6 — Текущая)

- [x] Внедрить плавное панорамирование холста (Spacebar + ЛКМ) с физической инерцией и затуханием скорости:
  - [x] Добавить скролл-таймер и физику Lerp/Decelerate в `DashboardView.axaml.cs`
  - [x] Настроить смену курсора на указатель руки/перемещения
- [x] Исправить проблему с множественным открытием контекстных меню труб:
  - [x] Создать трекер открытого меню `_activeMenu` в `PipeControl.cs`
  - [x] Вызывать автозакрытие старых меню при клике по фону или открытии нового
- [x] Ограничить перемещение внутренних окон MDI:
  - [x] Запретить утаскивание заголовка окон под верхнее меню в `MainWindow.axaml.cs`
  - [x] Ограничить ресайз окон рамками родительского холста
- [x] Оптимизировать зону ресайза виджетов:
  - [x] Уменьшить область захвата ресайза с 60x60 до 20x20 пикселей в `DashboardPanel.cs`
  - [x] Настроить отображение курсора ресайза только при наведении на правый нижний угол
- [x] Проверить финальную сборку проекта

# Tasks: Pipe Rubber-banding & Dynamic Port Snapping (Сессия 7 — Выполнено)

- [x] Разработать геометрический механизм прилипания труб к фланцам задвижек и насосов:
  - [x] Определить точные координаты портов задвижек/насосов в зависимости от `IsVertical` и размеров виджетов в `DashboardPanel.cs`
  - [x] Добавить структуру связи `ConnectedPipePoint` и список `_connectedPipePoints` в `DashboardPanel.cs`
  - [x] Внедрить сканирование присоединенных труб при старте перемещения в `OnPointerPressed`
  - [x] Обновлять координаты вершин труб при перемещении виджетов на новое место в `OnPointerReleased`
  - [x] Обеспечить вызов `NormalizePointsAndSize()` во вьюмодели трубы для автоматической перестройки размеров и сохранения в `config.json`
- [x] Проверить компиляцию и выполнить верификацию работы «резиновой связи»

# Tasks: Architectural Refactoring — Attached Properties, Direct Properties & Coercion (Сессия 8 — Выполнено)

- [x] Декаплировать координаты разметки в `DashboardPanel.cs` и `DashboardView.axaml` с помощью Attached Properties:
  - [x] Объявить `Col`, `Row`, `SizeX`, `SizeY` как присоединенные свойства в `DashboardPanel.cs`
  - [x] Перевести расчеты `MeasureOverride`/`ArrangeOverride` и обработчики драга на их использование
  - [x] Удалить устаревшие подписки `SubscribeVm` на VM у виджетов
  - [x] Настроить двухстороннюю привязку свойств разметки в стиле контейнеров `ContentPresenter` в `DashboardView.axaml`
- [x] Перевести высокочастотную телеметрию на `DirectProperty`:
  - [x] Свойства `Setpoint` и `Feedback` в `ValveControl.cs`
  - [x] Свойство `IsFilled` в `PipeControl.cs`
  - [x] Свойство `Values` в `TrendLineControl.cs`
- [x] Реализовать защиту данных на этапе коэрсии (Coercion) в свойствах:
  - [x] `CellWidth` и `CellHeight` в `DashboardPanel` (ограничение `[10.0, 500.0]`)
  - [x] `Thickness` в `ValveControl` и `PipeControl` (ограничение `[2.0, 50.0]`)
  - [x] `MinY` и `MaxY` в `TrendLineControl` (ограничение `[-10000.0, 10000.0]`)
  - [x] Уставки и обратная связь в сеттерах Direct-свойств `ValveControl` (ограничение `[0.0, 100.0]`)
- [x] Удалить временное логирование в `debug_log.txt` из `DashboardPanel.cs`
- [x] Верифицировать успешную компиляцию проекта с новыми изменениями

# Tasks: Visual Flange Snapping for Valves and Pumps (Сессия 9 — Выполнено)

- [x] Выравнивание прилипания труб к визуальным фланцам задвижек и насосов:
  - [x] Реализовать метод `GetVisualPortsInGrid` в `DashboardPanel.cs`
  - [x] Обновить обработчик `OnPointerPressed` для привязки труб по визуальным портам
  - [x] Обновить обработчик `OnPointerMoved` для прилипания конца трубы при перетаскивании к визуальным портам
  - [x] Обновить обработчик `OnPointerReleased` для перемещения подключенных труб по дельте координат
  - [x] Обновить `GetSnappedPosition` для выравнивания позиционирования виджета по визуальным портам
  - [x] Проверить сборку проекта и выполнить верификацию

# Tasks: Dedicated Pipe Vertex Editing Mode (Сессия 10 — Выполнено)

- [x] Внедрить выделенный режим редактирования вершин для труб:
  - [x] Добавить свойство `IsEditingVertices` и команду `ToggleEditingVertices` в `PipeWidgetViewModel.cs`
  - [x] Добавить StyledProperty `IsEditingVertices` в `PipeControl.cs` и ограничить показ маркеров
  - [x] Обновить сброс режима при смене выбранного элемента в `DashboardPanel.cs`
  - [x] Ограничить перетаскивание вершин и открытие вертексных/сегментных меню в `DashboardPanel.cs`
  - [x] Добавить привязку `IsEditingVertices` и кнопки включения/выключения режима в контекстное меню в `DashboardView.axaml`
  - [x] Проверить сборку проекта и выполнить верификацию

# Tasks: Code Review Fixes & MDI Lifecycle (Сессия 12 — Выполнено)

- [x] Культуронезависимый парсинг чисел и строк (IFormatProvider & NumberStyles):
  - [x] `TagValueConverter.cs`: обновить `ToBool` и `ToDouble` на `CultureInfo.InvariantCulture` и `OrdinalIgnoreCase`
  - [x] `MqttProtocolDriver.cs`: культуронезависимый парсинг вещественного payload и безопасное сравнение булевых строк
  - [x] `ModbusProtocolDriver.cs`: заменить прямой `double.Parse` на `TagValueConverter.ToDouble` для предотвращения `FormatException`
  - [x] `MockProtocolDriver.cs`: парсинг `ZAS_Setpoint_Power` через `CultureInfo.InvariantCulture`
  - [x] `TrendLineControl.cs`: парсинг элементов коллекции точек с `NumberStyles.Float` и `CultureInfo.InvariantCulture`
  - [x] `PumpWidgetViewModel.cs`: унификация разбора значения через `TagValueConverter.ToBool`
  - [x] `SetValueViewModel.cs`, `TankWidgetViewModel.cs`, `RealTimeTrendViewModel.cs`, `ValveControlPopupViewModel.cs`: передача `CultureInfo.InvariantCulture` и `NumberStyles.Float`
- [x] Устранение утечки памяти и подписок MDI-окон (Lifecycle & Disposables):
  - [x] `ChildWindowViewModel.cs`: реализовать интерфейс `IDisposable`, утилизировать `Content as IDisposable` и очистить `CloseAction`
  - [x] `MainViewModel.cs`: вызывать `childWindow.Dispose()` в обработчике закрытия окна `CloseAction`
  - [x] `MainViewModel.cs`: утилизировать все активные окна в `Dispose()`
- [x] Проверить сборку проекта и устранить предупреждения
# Tasks: Code Review Stage 2 — Compiler Warnings, Render Allocations & DashboardPanel Decomposition (Сессия 13 — Выполнено)

- [x] Устранение предупреждений компилятора (CS8602, CS8604, NU1603):
  - [x] `DialogService.cs`: устранить разыменование вероятной пустой ссылки через локальную переменную `targetWindow`
  - [x] `MainViewModel.cs`: устранить передачу `content` (CS8604) через валидацию и локальную переменную `windowContent`
  - [x] `AvaloniaApplication1.csproj`: обновить `MQTTnet` до `4.3.6.1152`
- [x] Оптимизация аллокаций в Render (Custom Controls Zero-Allocation):
  - [x] `TrendLineControl.cs`: статическое кэширование перьев/кистей (`GridPen`, `DefaultLinePen`, `DefaultAreaBrush`) и переиспользование списков `_valList`, `_points`
  - [x] `ValveControl.cs`: статическое кэширование перьев и кистей (`ValveBorderPen`, `BoxOutlinePen`, `CenterTrianglePen`, `RedAlarmBorderPen`, `BlackAlarmPen`, `FlangeBrush`, `FlangePen`, `FeedbackBarBgBrush`, `FeedbackBarBgPen`)
- [x] Изоляция Code-Behind (Раздел 7.3 Кодекса):
  - [x] `DashboardViewModel.cs`: добавить метод `AdjustZoom(delta)` с инкапсулированным `Math.Clamp`
  - [x] `DashboardView.axaml.cs`: вызывать `viewModel.AdjustZoom(delta)` вместо прямой мутации состояния из UI-события
- [x] Декомпозиция God Object `DashboardPanel.cs` (Разделы 1.1, 2.1 Кодекса):
  - [x] Создать вспомогательный класс `Views/DashboardPanelHelpers/VisualPortHelper.cs`
  - [x] Вынести рекурсивные методы обхода визуального дерева и геометрический расчет портов прилипания («резиновых связей»)
  - [x] Разгрузить `DashboardPanel.cs` почти на 300 строк кода
- [x] Проверить сборку проекта и прогнать тесты

# Tasks: Code Review & Quality Audit (Сессия 14 — Текущая)

- [x] Провести комплексный повторный аудит кодовой базы по 14 разделам Кодекса разработки:
  - [x] Оценка архитектуры (Clean Architecture, SOLID, SRP, OCP, DIP)
  - [x] Аудит управления памятью и жизненного цикла ресурсов (IDisposable, Rx.NET subscriptions)
  - [x] Анализ рендеринга и профилирование аллокаций (Zero-Allocation в Render)
  - [x] Проверка асинхронности, потокобезопасности и отсутствия блокировок
  - [x] Проверка локалезависимости и кроссплатформенности
  - [x] Аудит логирования и обработки исключений
- [x] Сформировать детальный аналитический отчет с оценками и динамикой улучшений

# Tasks: SCADA Mimic Evolution & MQTT Fix (Сессия 15 — Выполнено)

- [x] Исправление культуронезависимости в `MqttProtocolDriver.WriteAsync`:
  - [x] Форматирование уставки через `IFormattable` / `CultureInfo.InvariantCulture`
- [x] Создание алгоритма автотрассировки труб `PipeAutoRouter.cs`:
  - [x] Ортогональный A* Manhattan маршрутизатор с штрафом за изгибы (90° bends) и обходом препятствий
  - [x] Удаление коллинеарных промежуточных точек `SimplifyCollinearPoints`
  - [x] Команда `AutoRoutePipeCommand` в `DashboardViewModel`
  - [x] Кнопка в контекстном меню трубы в `DashboardView.axaml`
- [x] Разработка новых промышленных аппаратов SCADA:
  - [x] **Теплообменник (`HeatExchanger`)**:
    - [x] `HeatExchangerConfig` в `HmiConfiguration.cs` и десериализатор в `WidgetJsonConverter.cs`
    - [x] `HeatExchangerControl.cs` с кожухотрубным/пластинчатым рендерингом и фланцами
    - [x] `HeatExchangerWidgetViewModel.cs` с поддержкой первичного и вторичного контуров
  - [x] **Реактор с мешалкой (`Reactor`)**:
    - [x] `ReactorConfig` в `HmiConfiguration.cs`
    - [x] `ReactorControl.cs` с рубашкой обогрева/охлаждения и анимированным импеллером (~30 FPS)
    - [x] `ReactorWidgetViewModel.cs` с командами управления мешалкой
  - [x] **Датчик уровня (`LevelSensor`)**:
    - [x] `LevelSensorConfig` в `HmiConfiguration.cs`
    - [x] `LevelSensorControl.cs` со стандартом ISA 5.1 (символ LT), волноводом и аварийными зонами
    - [x] `LevelSensorWidgetViewModel.cs` с отслеживанием уставок Hi/Lo
- [x] Поддержка портов прилипания и «резиновых связей» в `VisualPortHelper.cs` и `DashboardPanel.cs`
- [x] Интеграция в фабрику `WidgetFactory.cs`, редактор `WidgetEditorViewModel.cs` и разметку `DashboardView.axaml`
- [x] Обновление демонстрационной мнемосхемы в `config.json`
- [x] Успешная сборка (0 ошибок, 0 предупреждений) и запуск приложения

# Tasks: Fix Hit-Testing, Selection & ContextMenu Deletion (Сессия 16 — Выполнено)

- [x] Устранение багов хит-тестинга и ложного удаления предыдущих объектов:
  - [x] Внедрить точный визуальный хит-тестинг через `e.Source` и восхождение по дереву предков до прямого потомка `DashboardPanel`
  - [x] Реализовать обратный обход `Children` (Reverse Z-Order) для fallback-проверки вместо прямого (0 -> N)
  - [x] Исключить использование прямоугольного хит-бокса для труб `Pipe`: проверять попадание только по фактическим сегментам (`IsPointNearSegment`)
  - [x] Использовать координаты напрямую из ViewModel (`vm.Col`, `vm.Row`, `vm.SizeX`, `vm.SizeY`) в `DashboardPanel`, исключив рассинхрон с attached properties
  - [x] Принудительно синхронизировать свойства `ColProperty`, `RowProperty`, `SizeXProperty`, `SizeYProperty` на `_dragChild` при завершении перетаскивания и ресайза
  - [x] Использовать прямое считывание `vm` координат в `MeasureOverride` и `ArrangeOverride`
- [x] Коррекция позиционирования и параметров контекстного меню:
  - [x] Настроить открытие меню точно под курсором мыши (`menu.Placement = PlacementMode.Pointer`)
  - [x] Явно передавать `menu.DataContext = clickedVm` для гарантии верного параметра в `RemoveWidgetCommand`
  - [x] Добавить защитный fallback `widget ??= Widgets.FirstOrDefault(w => w.IsSelected);` в `RemoveWidget` и `DuplicateWidget` в `DashboardViewModel`
  - [x] Добавить удаление выбранного виджета по нажатию клавиши `Delete` на клавиатуре в `OnKeyDown`
- [x] Сборка решения (`0 ошибок, 0 предупреждений CS`) и запуск приложения

# Tasks: Build Lock Diagnostics & Verification (Сессия 17 — Завершено)

- [x] Диагностика причин сбоя сборки проекта:
  - [x] Зафиксирована блокировка файла `AvaloniaApplication1.dll` процессами ОС Windows при работающем приложении в фоне
  - [x] Завершены активные задачи и освобождены дескрипторы исполняемых файлов
  - [x] Выполнена чистая сборка решения в конфигурации `Release` (0 ошибок, 0 предупреждений)
  - [x] Выполнена чистая сборка решения в конфигурации `Debug` (0 ошибок, 0 предупреждений)
  - [x] Зафиксирован результат сборки и обновлен журнал разработки

# Tasks: Fix Selection, Tunnel Handling & Native ContextMenu Deletion (Сессия 18 — Завершено)

- [x] Устранение дефекта перехвата кликов дочерними контролами (Buttons, Switches):
  - [x] Внедрить перехватчик `AddHandler(PointerPressedEvent, OnPreviewPointerPressed, RoutingStrategies.Tunnel)` в `DashboardPanel`
  - [x] Исключить срабатывание команд кнопок внутри виджетов (открытие попапов задвижек/насосов) в режиме редактирования
  - [x] Обеспечить выбор и начало перетаскивания любого виджета с первого клика мыши
- [x] Кардинальное решение проблемы контекстного меню и удаления виджетов:
  - [x] Удалить 15 дублированных и подверженных ошибкам блоков `<Border.ContextMenu>` из `DashboardView.axaml`
  - [x] Реализовать единый программный генератор контекстного меню `ShowWidgetContextMenu` в `DashboardPanel.cs`
  - [x] Привязать действия меню («Удалить», «Дублировать», «Свойства», «Z-порядок») напрямую к целевому `targetVm` без XAML-рефлексии
  - [x] Корректно сбрасывать `SelectedVm = null` и `widget.IsSelected = false` при удалении виджета
  - [x] Автоматически закрывать контекстные меню при смене режима редактирования
- [x] Проверить сборку Debug/Release (0 ошибок, 0 предупреждений)

# Tasks: Avalonia 11+ Standards Audit, Headless UI Runner & Protocol Integration (Сессия 19 — Завершено)

- [x] Этап 1. Поиск и сбор ранее реализованных инструкций:
  - [x] Проведен аудит `AGENTS.md`, `GEMINI.md`, `docs/agent.md`, `.agents/rules/agent.md`, `docs/preprompt.md`
  - [x] Зафиксированы все уникальные особенности архитектуры SCADA мнемосхемы, технологических аппаратов, реактивного ядра DataCoreService и протоколов
- [x] Этап 2. Сопоставление с новыми стандартами разработки Avalonia 11+:
  - [x] Интеграция стандартов .NET 8 / C# 12 / Avalonia 11+ (12.0.4) и MVVM на базе `CommunityToolkit.Mvvm`
  - [x] Строгий запрет синтаксиса WPF (`DependencyProperty.Register`, `<Style.Triggers>`)
  - [x] Фиксация StyledProperty/DirectProperty и селекторов псевдоклассов `^:pointerover`, `^:pressed`, `^:disabled`
  - [x] Обязательные Compiled Bindings (`x:DataType`, `x:CompileBindings="True"`, решение AVLNxxxx типизацией)
  - [x] Многопоточность и нулевые аллокации в `Render(DrawingContext)` с вызовом `AffectsRender`
- [x] Этап 3. Инкрементальное обновление и сохранение:
  - [x] Сформирован объединенный кодекс правил в `.antigravity/rules.md`
  - [x] Продублирован кодекс в корневой `AGENT_RULES.md`
  - [x] Актуализированы `AGENTS.md`, `GEMINI.md`, `docs/agent.md` и `.agents/rules/agent.md`
  - [x] Создан корневой `.editorconfig` для стандартов C# и XAML
  - [x] Развернут headless UI-раннер `AvaloniaApplication1.UIValidation` с устранением сетевых блокировок
  - [x] Созданы скрипты `scripts/render_ui.sh`, `scripts/render_ui.ps1`, `scripts/check-build.sh`, `scripts/check-build.ps1`
- [x] Этап 4. Проверка и верификация:
  - [x] Выполнен тестовый рендер `MainWindow` и `DashboardView` (3-4 сек)
  - [x] Сгенерированы артефакты `artifacts/ui_preview.png` и `artifacts/ui_tree.json`
  - [x] Выполнена чистая сборка `dotnet build AvaloniaApplication1.sln` (0 ошибок, 0 предупреждений)

# Tasks: Pipe-Valve Fast Docking & Flush Flange Geometry (Сессия 20 — Завершено)

- [x] Разработка математической модели плотной стыковки (Вариант 2 — встык без зазоров и нахлестов):
  - [x] В `PipeControl.cs` скорректировать метод `DrawFlangePlate`: внешняя грань фланца строго по точке порта $P$, толщина уходит назад по вектору трубы
  - [x] Сместить цилиндры 3D трубы (`seg0Start`, `segLastEnd`) на `flangeThickness` назад, исключив врезание трубы во фланец
  - [x] Отключить по умолчанию двойные фланцы на клапане в `ValveControl.cs` (`ShowFlangesProperty = false`)
- [x] Точный расчет координат портов задвижек:
  - [x] В `VisualPortHelper.cs` учесть шкалу обратной связи `availableH = isRegulating && showFeedbackBar ? h - 18 : h`
  - [x] Центрировать порты по основанию треугольников задвижки с учетом поворота (`IsVertical`)
- [x] Магнитные порты с визуальным snap-индикатором и автофланцем:
  - [x] Увеличить радиус примагничивания в `DashboardPanel.cs` до 25 px
  - [x] Добавить свойства `ActiveSnapTarget` и флаг `_isSnappedToEquipmentPort`
  - [x] Реализовать отрисовку неоново-зеленого кольца примагничивания в `SelectionOverlay.cs`
  - [x] Автоматически устанавливать `StartFitting = "Flange"` / `EndFitting = "Flange"` в `OnPointerReleased` при стыковке
- [x] Универсальный парсинг координат точек труб:
  - [x] Поддержка как пробелов, так и точек с запятой в `PipeControl.cs` и `PipeWidgetViewModel.cs`
- [x] Визуальная верификация и Headless UI тест:
  - [x] Добавить поддержку рендера мнемосхемы `MimicView` в `AvaloniaApplication1.UIValidation`
  - [x] Сгенерировать скриншот `artifacts/ui_preview.png` и проверить геометрию стыка клапана `YV1`
  - [x] Проверить сборку `check-build.ps1` (0 ошибок, 0 предупреждений)

# Tasks: Valve-Pipe Alignment & Zero-Gap Docking Fix (Сессия 21 — Завершено)

- [x] Диагностика и локализация смещения трубы относительно клапана:
  - [x] Обнаружено смещение графики `ValveControl` из-за сжатия в `DockPanel` нижней панелью заголовка/значения
  - [x] Замена `DockPanel` на полноразмерный `Grid` в `DashboardView.axaml`, центрирующий бабочку клапана ровно по координатной сетке ячейки
  - [x] Вынос подписи и текущего значения клапана в нижний оверлей без деформации графического тела
- [x] Устранение полуячеечного сдвига (Half-cell Grid Offset) для портов прилипания:
  - [x] В `VisualPortHelper.cs` скорректированы fallback-координаты и порты аппаратов (`-0.5` ячейки) в соответствии с правилом центрирования `PipeControl` ($X_{pixel} = gp \cdot S + S/2$)
  - [x] В `config.json` и `AvaloniaApplication1/config.json` скорректированы координаты `Линия R101 -> YV1` (`Row: 29.5, Col: 18.5`) и `Линия YV1 -> E102` (`Row: 23.5, Col: 35.5`)
- [x] Визуальная верификация и сборка:
  - [x] Рендеринг `scripts/render_ui.ps1 MimicView` и Vision-анализ срезов `artifacts/valve_zoom2.png`
  - [x] Подтверждена математически идеальная стыковка фланцев труб вплотную к основаниям треугольников клапана (зазор 0 px, нахлест 0 px, соосность 100%)
  - [x] Проверка сборки `scripts/check-build.ps1` (0 ошибок, 0 предупреждений)

# Tasks: Reverse Port Snapping (Widget to Pipe Endpoint) (Сессия 22 — Завершено)

- [x] Разработка математической модели обратного примагничивания портов:
  - [x] Расчет локальных смещений портов виджета $relX_1, relY_1, relX_2, relY_2$ относительно его угла `Col, Row`
  - [x] Сканирование крайних вершин труб на панели ($P_{pipe} \in \{start, end\}$) с исключением уже присоединенных труб
  - [x] Вычисление расстояния в пикселях от портов перемещаемого виджета до вершин труб с радиусом захвата 25 px
- [x] Интеграция в интерактивный цикл перетаскивания `DashboardPanel.cs`:
  - [x] В `GetSnappedPosition` внедрен расчет оптимального прилипания порта клапана/насоса/аппарата к вершине трубы
  - [x] Индикация точки прилипания в реальном времени через `ActiveSnapTarget` и неоновое кольцо `SelectionOverlay`
  - [x] В `OnPointerReleased` автоматическая установка фланца трубы (`StartFitting = "Flange"` / `EndFitting = "Flange"`) при обратной стыковке
- [x] Верификация:
  - [x] Сборка `scripts/check-build.ps1`: 0 ошибок, 0 предупреждений
  - [x] Headless-рендеринг `scripts/render_ui.ps1 MimicView` успешен



# Tasks: PLC Project 511-05 Integration & HMI Configuration (РЎРµСЃСЃРёСЏ 23 вЂ” Р—Р°РІРµСЂС€РµРЅРѕ)

- [x] РђСѓРґРёС‚ СЂРµРїРѕР·РёС‚РѕСЂРёСЏ РџР›Рљ `511-05` (https://github.com/serresident/511-05.git):
  - [x] РђРЅР°Р»РёР· С‚РёРїРѕРІ РґР°РЅРЅС‹С… IEC 61131-3: `Coils.dut.st`, `Inputs.dut.st`, `HoldingRegs.dut.st`, `InputRegs.dut.st`
  - [x] РђРЅР°Р»РёР· Р»РѕРіРёРєРё СѓРїСЂР°РІР»РµРЅРёСЏ: `PLC_PRG.prg.st`, `PRG_Apparatus511.prg.st`, `PRG_Apparatus511_CascadeDrain.prg.st`, `PRG_Apparatus511_Heating.prg.st`, `PRG_Valves.prg.st`
  - [x] РђРЅР°Р»РёР· РїР°СЂР°РјРµС‚СЂРѕРІ Modbus TCP Slave (`PLC_PRG_MBS_TCP_SLAVE`, СЃРјРµС‰РµРЅРёСЏ СЂРµРіРёСЃС‚СЂРѕРІ, РїРѕСЂСЏРґРѕРє Р±Р°Р№С‚ `CDAB`)
- [x] Р Р°Р·СЂР°Р±РѕС‚РєР° РїРѕР»РЅРѕР№ РєР°СЂС‚С‹ Modbus-СЂРµРіРёСЃС‚СЂРѕРІ РґР»СЏ РІРµРґРµРЅРёСЏ С‚РµС…РЅРѕР»РѕРіРёС‡РµСЃРєРѕРіРѕ РїСЂРѕС†РµСЃСЃР°:
  - [x] Coils `00001`вЂ“`00013`: Р СѓС‡РЅРѕР№/РђРІС‚Рѕ СЂРµР¶РёРј РґРёР°Р·Рѕ, СЃРѕРґС‹, РїР°СЂР°, РІРѕРґС‹; РїСѓСЃРє РґРѕР·РёСЂРѕРІР°РЅРёСЏ РІРѕРґС‹, РїСѓСЃРє РЅР°РіСЂРµРІР°, РїСѓСЃРє/РїР°СѓР·Р° СЃРѕС‡РµС‚Р°РЅРёСЏ, СѓРґРµСЂР¶Р°РЅРёРµ С‚РµРјРїРµСЂР°С‚СѓСЂС‹
  - [x] Discrete Inputs `10500`вЂ“`10502`: РЎС‚Р°С‚СѓСЃ СЃРѕР»РµРЅРѕРёРґР° Рё РєРѕРЅС†РµРІРёРєРѕРІ РѕС‚СЃРµС‡РЅРѕРіРѕ РєСЂР°РЅР° РІРѕРґС‹
  - [x] Input Registers `30009`вЂ“`30045`: РћР±СЂР°С‚РЅР°СЏ СЃРІСЏР·СЊ РїРѕР»РѕР¶РµРЅРёСЏ СЂРµРіСѓР»РёСЂСѓСЋС‰РёС… РєР»Р°РїР°РЅРѕРІ РґРёР°Р·Рѕ, СЃРѕРґС‹, РїР°СЂР°; pH СЃСЂРµРґС‹, С‚РµРјРїРµСЂР°С‚СѓСЂР° СЂРµР°РєС‚РѕСЂР°, РІРµСЃС‹ WE-1/WE-2, РјРіРЅРѕРІРµРЅРЅС‹Рµ Рё СЃСѓРјРјР°СЂРЅС‹Рµ СЂР°СЃС…РѕРґС‹ (Р­Р›Р•РњР•Р -Р Р­Рњ), РѕСЃС‚Р°С‚РѕРє РІСЂРµРјРµРЅРё СЃР»РёРІР°, РєРѕРґ СЌС‚Р°РїР°
  - [x] Holding Registers `40101`вЂ“`40157`: Р СѓС‡РЅС‹Рµ СѓСЃС‚Р°РІРєРё РєР»Р°РїР°РЅРѕРІ, С‚РµС…РЅРѕР»РѕРіРёС‡РµСЃРєРёРµ СѓСЃС‚Р°РІРєРё С‚РµРјРїРµСЂР°С‚СѓСЂС‹, РґРѕР·С‹ РІРѕРґС‹, СЂР°СЃС…РѕРґР° РґРёР°Р·Рѕ, РїР°СЂР°РјРµС‚СЂС‹ СЂРµРіСѓР»СЏС‚РѕСЂРѕРІ
- [x] РџСЂРѕРµРєС‚РёСЂРѕРІР°РЅРёРµ Рё РіРµРЅРµСЂР°С†РёСЏ РєРѕРЅС„РёРіСѓСЂР°С†РёРё HMI (`config.json` Рё `default_config.json`):
  - [x] Р РµР·РµСЂРІРЅРѕРµ РєРѕРїРёСЂРѕРІР°РЅРёРµ РїСЂРµРґС‹РґСѓС‰РµР№ РєРѕРЅС„РёРіСѓСЂР°С†РёРё РІ `config.gpa_backup.json`
  - [x] РЎРѕР·РґР°РЅРёРµ РїРѕРґРєР»СЋС‡РµРЅРёСЏ `plc_511` (ModbusTCP, 502, `CDAB`, РёРЅС‚РµСЂРІР°Р» 200 РјСЃ)
  - [x] Р Р°Р·СЂР°Р±РѕС‚РєР° P&ID РјРЅРµРјРѕСЃС…РµРјС‹ Mimic: Р РµР°РєС‚РѕСЂ 511, 4 С‚СЂСѓР±РѕРїСЂРѕРІРѕРґРЅС‹Рµ Р»РёРЅРёРё СЃ С„Р»Р°РЅС†Р°РјРё, 4 РєР»Р°РїР°РЅР° (YV1, FCV1, FCV2, TCV1), СЂР°СЃС…РѕРґРѕРјРµСЂС‹, РґР°С‚С‡РёРєРё, РєРЅРѕРїРєРё РїСѓСЃРєР°/РїР°СѓР·С‹ РѕРїРµСЂР°С†РёР№
  - [x] Р Р°Р·СЂР°Р±РѕС‚РєР° РѕРїРµСЂР°С‚РѕСЂСЃРєРѕРіРѕ Dashboard: 4 С‚СЂРµРЅРґР° СЂРµР°Р»СЊРЅРѕРіРѕ РІСЂРµРјРµРЅРё (РўРµРјРїРµСЂР°С‚СѓСЂР°, pH, СЂР°СЃС…РѕРґС‹), РёРЅР¶РµРЅРµСЂРЅС‹Рµ РїР°РЅРµР»Рё СѓСЃС‚Р°РІРѕРє
- [x] Р’РµСЂРёС„РёРєР°С†РёСЏ:
  - [x] РЎР±РѕСЂРєР° РїСЂРѕРµРєС‚Р° `scripts/check-build.ps1`: 0 РѕС€РёР±РѕРє, 0 РїСЂРµРґСѓРїСЂРµР¶РґРµРЅРёР№
  - [x] Headless-СЂРµРЅРґРµСЂРёРЅРі `scripts/render_ui.ps1 MimicView` Рё `DashboardView`
  - [x] РџСЂРѕРІРµСЂРєР° РѕС‚СЃСѓС‚СЃС‚РІРёСЏ РЅР°Р»РѕР¶РµРЅРёР№, РёРґРµР°Р»СЊРЅРѕР№ СЃС‚С‹РєРѕРІРєРё С‚СЂСѓР± Рё С‡РёС‚Р°РµРјРѕСЃС‚Рё РјРµС‚РѕРє

# Tasks: Widget Copy/Paste Context Menu & Valve Port Invariance (Сессия 24 — Завершено)

- [x] Устранение сбоя магнитности портов трубы и клапана при смене типа клапана (`CutOff` / `Regulating`):
  - [x] Фиксация центра графического тела бабочки клапана строго в $(w/2, h/2)$ в `ValveControl.cs` независимо от наличия шкалы обратной связи
  - [x] Выравнивание расчета портов в `VisualPortHelper.GetVisualPortsInGrid` с центром $(w/2, h/2)$ и полным `flowSize = isFlowVertical ? h : w`
  - [x] Вынос отрисовки шкалы обратной связи к нижней границе виджета без вертикального смещения бабочки клапана и его штуцеров
  - [x] Сохранение `_connectedPipePoints` и целостности резиновых связей при переключении типа клапана
- [x] Реализация универсального сервиса буфера обмена виджетов:
  - [x] Создан `Services/WidgetClipboard.cs` с полиморфной JSON-сериализацией и глубоким клонированием любых типов виджетов
- [x] Копирование и вставка виджетов через контекстное меню и горячие клавиши:
  - [x] В `DashboardViewModel.cs` добавлены `CopyWidgetCommand`, `PasteWidgetCommand`, `PasteWidgetAt(col, row)` и `AddWidgetFromConfig`
  - [x] В контекстное меню виджета `ShowWidgetContextMenu` добавлены пункты «Копировать» и «Вставить»
  - [x] В `DashboardPanel.cs` реализовано контекстное меню пустого пространства канвы `ShowCanvasContextMenu` с пунктом «Вставить» по координатам клика
  - [x] В `DashboardPanel.OnKeyDown` добавлена поддержка горячих клавиш `Ctrl+C` (копирование) и `Ctrl+V` (вставка)
- [x] Поддержка контейнера `ContainerButton`:
  - [x] В `ContainerButtonViewModel.cs` снята блокировка открытия в режиме редактирования (`IsDesignMode`)
  - [x] Реализована команда `PasteWidgetIntoContainerCommand` / метод `PasteWidgetIntoContainer()` для добавления в `TypedConfig.Children` и динамического обновления открытого дочернего окна контейнера
  - [x] В контекстное меню `ContainerButton` добавлены пункты «Открыть контейнер» и «Вставить внутрь контейнера»
  - [x] В `WidgetEditorViewModel.cs` обеспечено сохранение дочерних виджетов `Children` при редактировании свойств контейнера
- [x] Верификация:
  - [x] 5 автоматических проверок в `AvaloniaApplication1.UIValidation/Program.cs`:
    - Копирование/вставка простых виджетов
    - Копирование/вставка контейнеров с вложенными детьми
    - Вставка внутрь `ContainerButton`
    - 100% совпадение портов клапана между CutOff и Regulating (погрешность < 0.001)
    - Вставка на канву по заданным координатам `(col, row)`
  - [x] Сборка `scripts/check-build.ps1`: 0 ошибок, 0 предупреждений
  - [x] Рендеринг `scripts/render_ui.ps1 MimicView` и `DashboardView` успешно пройден

# Tasks: Canvas Context Menu, Add Element & Grid/Scale Properties (Сессия 25 — Завершено)

- [x] Надежный вызов контекстного меню рабочей области в режиме редактирования (Design Mode):
  - [x] Снятие мертвых зон: обработчик `OnBubblePointerPressed` в `DashboardView.axaml.cs` для перехвата правого клика по пустым полям и отступам
  - [x] Расширение минимальной области `MeasureOverride` в `DashboardPanel.cs` в режиме редактирования (50x40 ячеек)
  - [x] Публичный метод `ShowCanvasContextMenu(Point clickPoint)` в `DashboardPanel.cs`
- [x] Добавление элементов через контекстное меню канвы:
  - [x] Пункт «➕ Добавить элемент...» с вызовом диалога `ShowWidgetEditorAsync` и предзаполненными координатами `(col, row)`
  - [x] Подменю «⚡ Быстро добавить» для мгновенной вставки любого аппарата в 1 клик (Задвижка, Насос, Труба, Бак, Теплообменник, Реактор, Датчик уровня, Контейнер, Значение, Уставка, Тренд, Кнопка, Лампа, Ползунок)
  - [x] Методы `AddWidgetAtAsync(col, row)` и `AddQuickWidgetAt(type, col, row)` в `DashboardViewModel.cs`
- [x] Диалог настройки свойств рабочей области («Свойства»):
  - [x] Создание диалога `Views/DashboardPropertiesWindow.axaml` и вьюмодели `ViewModels/DashboardPropertiesViewModel.cs`
  - [x] Настройка размера ячейки сетки (Cell Size): пресеты (10, 20, 40, 80, 160 px) и точный `NumericUpDown` (10–500 px)
  - [x] Настройка масштаба (Zoom Scale): пресеты (50%, 75%, 100%, 125%, 150%, 200%), бегунок `Slider` и `NumericUpDown` (20%–300%)
  - [x] Кнопка «🔄 По умолчанию» (40 px / 100%), «Отмена» и «Применить»
  - [x] Реактивное обновление `CellWidth`, `CellHeight`, `ZoomScale` в `DashboardViewModel.cs`
  - [x] Обработчики смены размера сетки в `DashboardPanel.cs` с динамической перерисовкой `_gridOverlay`
- [x] Полная поддержка для окон контейнеров `ContainerButton`:
  - [x] Свойства `CellSize` и `ZoomScale` в `ContainerButtonConfig` (`HmiConfiguration.cs`)
  - [x] Синхронизация масштаба и сетки между внутренним `DashboardViewModel` и `ContainerButtonConfig` в `ContainerButtonViewModel.cs`
  - [x] Настройки сетки и масштаба контейнера в форме `WidgetEditorWindow.axaml` (`ShowContainerSettings`)
- [x] Верификация и тестирование:
  - [x] 8 автоматических тестов в `AvaloniaApplication1.UIValidation/Program.cs`:
    - Копирование/вставка простых и вложенных виджетов
    - Вставка внутрь ContainerButton и инвариантность портов клапанов
    - Тестирование пресетов и сброса `DashboardPropertiesViewModel`
    - Тестирование `UpdateGridAndScale`, реактивности и событий `OnGridOrScaleChanged`
    - Быстрое добавление элементов `AddQuickWidgetAt` точно по координатам ячейки
    - Наследование и двухсторонняя синхронизация `CellSize`/`ZoomScale` окна-контейнера `ContainerButton`
  - [x] Сборка `scripts/check-build.ps1`: 0 ошибок, 0 предупреждений
  - [x] Рендеринг `scripts/render_ui.ps1 MimicView` и `DashboardView` успешно пройден, артефакты сформированы

# Tasks: Widget Instant Deletion & Overlays Decoupling (Сессия 26 — Завершено)

- [x] Устранение дефекта «фантомного» удаления виджетов (зависание элементов на канве без переключения вкладок):
  - [x] Анализ жизненного цикла `ItemsControl.ItemsPanel` (`DashboardPanel.Children`) и локализация дефекта: служебные оверлеи `_gridOverlay` и `_selectionOverlay` вставлялись напрямую в `Children` (`Insert(0, _gridOverlay)` и `Add(_selectionOverlay)`), сбивая 1:1 соответствие между `Widgets` и `Children` и приводя к удалению оверлея вместо виджета
  - [x] Архитектурная изоляция оверлеев: вынос `GridOverlay` и `SelectionOverlay` из `DashboardPanel.Children` в трехуровневый `<Grid>` в `DashboardView.axaml` (`GridOverlay` снизу, `ItemsControl` по центру, `SelectionOverlay` сверху)
  - [x] Рефакторинг `DashboardPanel.cs`: полное удаление манипуляций с `Children`, удаление `EnsureOverlaysState()`, обеспечение чистоты коллекции `Children` (только контейнеры виджетов)
  - [x] Рефакторинг `GridOverlay.cs` и `SelectionOverlay.cs`: поддержка автономного конструктора без параметров, автоматический поиск родителя `DashboardView`/`DashboardPanel` и явный метод связывания `LinkOverlays()`
  - [x] Связывание в `DashboardView.axaml.cs`: вызов `panel.LinkOverlays(DashboardGridOverlay, DashboardSelectionOverlay)`
  - [x] Исправление порядка выполнения команды удаления в `DashboardPanel.cs`: фиксация удаляемого экземпляра в локальной переменной, вызов `RemoveWidgetCommand.Execute(toRemove)` до сброса `SelectedVm = null`
- [x] Автоматическое тестирование:
  - [x] Добавлен тест №9 в `AvaloniaApplication1.UIValidation/Program.cs`: создание 3 виджетов, поочередное удаление с проверкой мгновенного уменьшения `DashboardPanel.Children.Count` (с 3 до 2, 1, 0) без переключения вкладок
- [x] Верификация:
  - [x] Все 9 тестов `AvaloniaApplication1.UIValidation` пройдены успешно (100%)
  - [x] `scripts/check-build.ps1`: 0 ошибок, 0 предупреждений
  - [x] `scripts/render_ui.ps1 DashboardView`: успешный рендер, артефакты `ui_preview.png` и `ui_tree.json` сгенерированы

# Tasks: Dynamic Pipe Selection Frame & Child Container Synchronization (Сессия 27 — Завершено)

- [x] Устранение десинхронизации трубы и рамки выделения при модификации вершин:
  - [x] Локализована коренная причина (RCA): локальные значения `SetCol/SetRow` на `ContentPresenter` переопределяли Style binding, а отсутствие подписки `DashboardPanel` на `vm.PropertyChanged` приводило к тому, что контейнер оставался на старых координатах после `NormalizePointsAndSize()`, сдвигая трубу относительно канвы
  - [x] Внедрена реактивная синхронизация в `DashboardPanel.cs`: централизованные методы `SubscribeChildVm`, `UnsubscribeChildVm`, `FindChildForVm` и обработчик `OnWidgetVmPropertyChanged` для немедленной актуализации `SetCol`, `SetRow`, `SetSizeX`, `SetSizeY` на `ContentPresenter` при любых изменениях VM
  - [x] Реализована динамическая перерисовка рамки выделения в `SelectionOverlay.cs`: расчет габаритов рамки для `PipeWidgetViewModel` напрямую по реальным координатам `pipeVm.GetAbsoluteGridPoints()`
  - [x] Добавлена инвалидация рамки выделения `_selectionOverlay?.InvalidateVisual()` на каждый тик перемещения вершины в `OnPointerMoved` и при отпускании в `OnPointerReleased`
  - [x] Добавлен метод `NotifyPanelAfterPointsChanged()` в `PipeControl.cs` для контекстных действий добавления/удаления вершин
  - [x] Заблокирован ложный захват ресайза за правый нижний угол трубы в режиме редактирования вершин `IsEditingVertices`
- [x] Автоматическое тестирование:
  - [x] Добавлен тест №10 в `AvaloniaApplication1.UIValidation/Program.cs`: создание трубы (10, 10), добавление вершины со смещением (-3, -2), автоматическая нормализация в (7, 8) и мгновенная синхронизация `GetCol`/`GetRow` контейнера в панели без переключения экранов
  - [x] Добавлена регистрация `IChildWindowService` в DI `Program.cs`
- [x] Верификация:
  - [x] Все 10 автоматических тестов `AvaloniaApplication1.UIValidation` пройдены успешно (100% PASS)
  - [x] Сборка `scripts/check-build.ps1`: **0 ошибок, 0 предупреждений**
  - [x] Рендеринг `scripts/render_ui.ps1 MimicView` и `DashboardView`: успешный рендер, артефакты `ui_preview.png` и `ui_tree.json` сгенерированы и проверены через Vision Inspection
# Tasks: ColorPickerBox + FormatEditorBox Integration (Сессия 28 — Завершено)

- [x] Создан ColorPickerBox UserControl (Views/Controls/ColorPickerBox.axaml + .cs):
  - [x] 36 цветовых ячеек (6x6 UniformGrid) с палитрой HMI/SCADA
  - [x] RGB-слайдеры с NumericUpDown для точного ввода каждого канала (0-255)
  - [x] Спектральный слайдер Hue (0-360 градусов) с радужным LinearGradientBrush
  - [x] Hex TextBox для прямого ввода цвета с двунаправленной синхронизацией
  - [x] SelectedColorHex StyledProperty (TwoWay) — точка интеграции с VM
  - [x] HSV/RGB математика без внешних зависимостей; флаг isInternalUpdate для предотвращения петли
- [x] Создан FormatEditorBox UserControl (Views/Controls/FormatEditorBox.axaml + .cs):
  - [x] MenuFlyout с 11 категориями (~50 пресетов): Температура, Давление, Расход, Уровень, Масса, Химия, Электрика, Обороты, Объем, Время, Числа
  - [x] 5 кнопок быстрой точности: 0 / .0 / .00 / .000 / Авто (F0/F1/F2/F3/{0})
  - [x] Умная замена точности через Regex с сохранением единицы измерения
  - [x] Format StyledProperty (TwoWay) — точка интеграции с VM
- [x] Интегрированы оба контрола в WidgetEditorWindow.axaml:
  - [x] Добавлен xmlns:controls для namespace Controls
  - [x] Format -> FormatEditorBox (раздел Value Display Settings)
  - [x] ValueColor -> ColorPickerBox (Value Display Settings)
  - [x] TrueColor / FalseColor -> ColorPickerBox (PilotLight Settings)
  - [x] ActiveColor / InactiveColor -> ColorPickerBox (Mimic Color Settings)
- [x] Верификация:
  - [x] Сборка: 0 ошибок, 0 предупреждений
  - [x] Все 10 тестов UIValidation PASS
  - [x] Коммит 34e8ea7, запушен в origin/main

# Tasks: Project Management in Design Mode (Сессия 29 — Выполнено)

- [x] Расширение сервиса конфигурации `IConfigurationService`:
  - [x] Добавить свойство `CurrentFilePath`
  - [x] Поддержка произвольных путей в `LoadConfigurationAsync` и `SaveConfigurationAsync`
- [x] Интеграция системных диалогов открытия/сохранения в `IDialogService` и `DialogService`:
  - [x] Метод `ShowOpenProjectDialogAsync()` через `StorageProvider.OpenFilePickerAsync`
  - [x] Метод `ShowSaveProjectAsDialogAsync()` через `StorageProvider.SaveFilePickerAsync`
  - [x] Фильтрация по типам файлов `*.json` («Файлы проекта HMI»)
- [x] Реализация проектных команд и свойств в `MainViewModel`:
  - [x] Свойства `CurrentProjectName` и `WindowTitle`
  - [x] Команда `OpenProjectCommand` с корректной остановкой/перезапуском рантайма `DataCoreService` и утилизацией дашбордов
  - [x] Команда `SaveConfigAsCommand`
  - [x] Обновление `SaveConfigCommand` с выводом Toast-уведомления
- [x] Размещение элементов управления в `MainWindow.axaml`:
  - [x] Бейдж активного файла проекта `📁 <имя>`
  - [x] Кнопки `📂 Загрузить...`, `💾 Сохранить`, `💾 Сохранить как...`
  - [x] Горячие клавиши `Ctrl+O`, `Ctrl+S`, `Ctrl+Shift+S`
  - [x] Привязка заголовка окна к `WindowTitle`
- [x] Устранение всех предупреждений компилятора CS8602 и CS8604
- [x] Проверка успешной сборки проекта

# Tasks: MMA Tank Farm HMI Configuration & RealLab Debian 9 Deployment (Сессия 30 — Выполнено)

- [x] Анализ проектной документации парка хранения ММА (4 емкости 500 м³):
  - [x] Изучение чертежей P&ID, спецификаций заказчика `СП-21-Монтаж 4-х емкостей ММА 500 м3` и параметров панели RealLab NLcon-LXD12-IP65 (лист 10)
  - [x] Анализ C++ исходников ПЛК Wiren Board 8 (`IR.hpp`, `HR.hpp`, `CL.hpp`, `IN.hpp`) и 100% маппинг карты адресов Modbus TCP (`30001`–`30065`, `40001`–`40029`, `00001`–`00019`, `10001`–`10031`)
- [x] Проектирование и создание HMI-конфигурации `config_mma_park.json`:
  - [x] Настройка подключения к ПЛК Wiren Board 8 (Modbus TCP `10.10.10.234:502`, порядок байт `CDAB`, unit 1, опрос 200 мс) и MQTT брокеру (`10.10.10.234:1883`)
  - [x] Адаптация геометрии мнемосхемы Mimic под экран панели 12.1" 1024x768 (емкости поз. 22–25, насосы 502в,г,д, краны отсечные LV 22..25, сливные V 22..25, расходомеры FT 1-1, FT 2-1)
  - [x] Создание операторского дашборда (уровни емкостей, тренды расхода, азотная подушка, дозирование налива, аварии ПАЗ)
  - [x] Размещение файла в `AvaloniaApplication1/config_mma_park.json` и в папке проекта `C:\Users\adm\Desktop\Парк хранения ММА4 емкости\`
- [x] Разработка руководства по развертыванию под панель RealLab (Debian 9 Stretch):
  - [x] Анализ аппаратной части (Broadcom BCM2837B0, Cortex-A53 @ 1.2 ГГц) и ограничений glibc 2.24 в Debian 9
  - [x] Документирование трех путей сборки/миграции (.NET 8 self-contained под Debian 11/12, таргетинг .NET 6.0 под Debian 9, запуск с изолированным glibc 2.28+)
  - [x] Инструкции по настройке LinuxFB / X11 и автозапуску через systemd в `docs/reallab_panel_guide.md`
  - [x] Создание сборочных скриптов `scripts/build_reallab_panel.ps1` и `scripts/build_reallab_panel.sh`
- [x] Автоматическое тестирование и верификация:
  - [x] Добавлен тест №11 в `AvaloniaApplication1.UIValidation/Program.cs`: валидация JSON-структуры `config_mma_park.json`, проверка параметров связи и создание ViewModel виджетов в памяти
  - [x] Успешное прохождение всех 11 автоматических тестов UIValidation (100% PASS)
  - [x] Сборка решения: 0 ошибок, 0 предупреждений

# Tasks: Top Bar Visibility, Viewport Overflow Fix & Debug Auto-Design Mode (Сессия 31 — Выполнено)

- [x] Анализ проблемы отображения кнопки «Загрузить...» и панели управления проектами:
  - [x] Диагностика через Avalon MCP (`lint_ui`, `inspect_ui`): обнаружено скрытие кнопки `📂 Загрузить...` и бейджа проекта `📁 CurrentProjectName` в режиме Runtime (`IsDesignMode == false` по умолчанию на старте)
  - [x] Локализация `VIEWPORT_OVERFLOW` и `ZERO_BOUNDS`: правая панель шириной >970 px вытесняла левую навигацию за пределы экрана при разрешениях <1500 px
- [x] Оптимизация верхней панели и адаптивная верстка в `MainWindow.axaml`:
  - [x] Установка базовых габаритов окна (`Width="1400" Height="900" MinWidth="1024" MinHeight="600" WindowStartupLocation="CenterScreen"`)
  - [x] Снятие ограничения `IsDesignMode`: кнопка `📂 Загрузить...` и бейдж активного проекта `📁 CurrentProjectName` теперь отображаются **всегда**
  - [x] Рефакторинг `Grid ColumnDefinitions="Auto,*,Auto"` с компактными отступами и иконками, исключающими выпадение за пределы экрана на 1024x768 и 1280x800
- [x] Автоматический вход в режим редактирования при отладке:
  - [x] В `ProjectContextService.cs` добавлена директива `#if DEBUG` с `_isDesignMode = true` по умолчанию при запуске под Debug / AnyCPU
- [x] Верификация:
  - [x] Проверка разметки через Avalon MCP: 0 ошибок, 0 предупреждений на 1024 и 1280
  - [x] Headless UI-рендеринг `MainWindow` подтвердил идеальное визуальное отображение `artifacts/ui_preview.png`
  - [x] Чистая сборка Debug и Release: 0 ошибок, 0 предупреждений

# Tasks: RealLab Panel (1024x768) Mimic Calibration & Layout Optimization (Сессия 32 — Выполнено)

- [x] Полная калибровка геометрии мнемосхемы Mimic парка хранения ММА под разрешение 1024x768 (1024x724 чистый вьюпорт):
  - [x] Пересчет всех координат элементов по сетке `CellSize = 10` в диапазоне `X: 0..98` (980 px) и `Y: 0..66` (660 px)
  - [x] Устранение наложения расходомеров FT1-1 на магистраль приема ММА (разнос по строкам `Row: 1` и `Row: 6`)
  - [x] Устранение наложения температурных датчиков `Т 22..25` на сливные клапаны `V 22..25` (смещение индикаторов вправо на `Col: 12, 28, 44, 60`)
  - [x] Разнос и выравнивание насосов 502в,г,д (`Row: 48`), датчиков давления (`Row: 56`) и кнопок «Пуск»/«Стоп» (`Row: 61`, ширина 60 px) с гарантированным зазором над нижним краем экрана
  - [x] Смещение блока налива автоцистерн и датчиков азота влево (`Col: 70..97`), исключающее обрезку по правому краю экрана
- [x] Устранение гонок асинхронной загрузки в `MainViewModel.cs`:
  - [x] Внедрение счетчика версий `_loadVersion` для исключения перезаписи активного проекта фоновыми загрузками
  - [x] Открытие публичного метода `LoadConfigAsync(string? filePath = null)`
- [x] Синхронизация файлов конфигурации:
  - [x] Обновление `AvaloniaApplication1/config_mma_park.json` в воркспейсе
  - [x] Копирование в `C:\Users\adm\Desktop\Парк хранения ММА4 емкости\config_mma_park.json`
  - [x] Копирование в проект Visual Studio `C:\Users\adm\projects\AvaloniaApplication1\AvaloniaApplication1\config_mma_park.json`
- [x] Тестирование и визуальная верификация:
  - [x] Настройка тестового раннера `AvaloniaApplication1.UIValidation` на рендеринг при разрешении 1024x768
  - [x] Прохождение всех 11 автоматических тестов UIValidation (100% PASS)
  - [x] Визуальная инспекция скриншота `artifacts/ui_preview.png`: идеальное расположение всех 4 емкостей, насосов, клапанов и трубопроводов
  - [x] Сборка решения: 0 ошибок, 0 предупреждений

# Tasks: Dual Limit Switch Valve Feedback (SQH/SQL) & 4-State Fault Logic (Сессия 33 — Выполнено)

- [x] Модель конфигурации и архитектура данных:
  - [x] Добавить свойство `ClosedFeedbackSource` в `ValveConfig.cs`
  - [x] Поддержать `ClosedFeedbackConnectionId` и `ClosedFeedbackAddress` в `WidgetEditorViewModel.cs` и `WidgetEditorWindow.axaml`
  - [x] Внедрить 4-позиционную дискретную логику в `ValveWidgetViewModel.cs`:
    - [x] `SQH=1, SQL=0` $\rightarrow$ Открыт (`#00E676`)
    - [x] `SQH=0, SQL=1` $\rightarrow$ Закрыт (`#D50000`)
    - [x] `SQH=0, SQL=0` $\rightarrow$ В пути / транзит (`#FFB300`)
    - [x] `SQH=1, SQL=1` $\rightarrow$ Авария концевиков / недостоверность (`#FF1744`, автоматическая активация тревоги)
  - [x] Реализовать контроль рассогласования команды управления и концевиков
  - [x] Перевести обработку тегов на безопасный маршалинг `Dispatcher.UIThread.Post(...)`
- [x] Визуализация и элементы управления:
  - [x] Добавить свойства `IsMoving` и `IsSensorFault` в `ValveControl.cs` с регистрацией в `AffectsRender`
  - [x] Отрисовка янтарного цвета `#FFB300` при ходе клапана и аварийного `#FF1744` при конфликте датчиков
  - [x] Добавить привязки в `DashboardView.axaml`
  - [x] Расширить окно попапа управления `ValveControlPopupView.axaml` и `ValveControlPopupViewModel.cs` визуальными LED-индикаторами концевиков SQH и SQL
- [x] Интеграция с ПЛК Wiren Board 8:
  - [x] Внести реальные дискретные входы (DI 10016-10025) для LV 22..25 и отсечного крана налива в `config_mma_park.json`
  - [x] Синхронизировать файл конфигурации в `C:\Users\adm\Desktop\Парк хранения ММА4 емкости\` и Visual Studio
- [x] Тестирование и верификация:
  - [x] Разработать тест №12 в `AvaloniaApplication1.UIValidation/Program.cs` для верификации всех 4 состояний и попапа
  - [x] Успешный прогон всех 12 тестов UIValidation (12/12 PASS, 100%)
  - [x] Headless-рендеринг `MimicView` и `ValveControlPopupView`
  - [x] Сборка решения: 0 ошибок, 0 предупреждений

# Tasks: 511 ContainerButtons, Settings Window, Password Protection & Runtime UI (Сессия 34 — Выполнено)

- [x] Реорганизация функций 511 аппарата:
  - [x] Упаковка 8 SetValue виджетов в 2 `ContainerButton` («🎛️ Уставки дозирования и нагрева», «⚙️ Параметры ПИД и pH»)
  - [x] Синхронизация `config.json` и `Assets/default_config.json`
- [x] Режим запуска приложения:
  - [x] Установка дефолтного запуска в режиме Runtime (`IsDesignMode = false`) в `ProjectContextService.cs`
- [x] Защита режима редактирования паролем:
  - [x] Добавление `SecurityConfig` (`RequirePasswordForDesignMode`, `DesignModePassword`) в `HmiConfiguration.cs`
  - [x] Создание `PasswordPromptViewModel.cs` и `PasswordPromptWindow.axaml` с виртуальным PIN-падом
  - [x] Запрос пароля при переключении `ToggleDesignModeCommand` в `MainViewModel.cs`
- [x] Окно настроек (`SettingsWindow`):
  - [x] Разработка `SettingsViewModel.cs` и `SettingsWindow.axaml` с 4 вкладками (Проект, Мнемосхема, Безопасность, Связь)
  - [x] Интеграция команд вызова `OpenSettingsCommand` (`Ctrl+,`)
- [x] Очистка панели управления в Runtime:
  - [x] Скрытие вкладок дашборда, кнопок загрузки/сохранения и симуляции в режиме исполнения
  - [x] Отображение только бейджа `📁 {CurrentProjectName}` и кнопки входа в режим редактирования
- [x] Тестирование и верификация:
  - [x] Разработан автоматический тест №13 в `AvaloniaApplication1.UIValidation`
  - [x] Успешное выполнение всех 13 тестов (13/13 PASS, 100%)
  - [x] Headless-рендеринг `MainWindow`, `SettingsWindow`, `PasswordPromptWindow`
  - [x] Чистая сборка: 0 ошибок, 0 предупреждений

# Tasks: Fix Design Mode Button Freeze, App Icon & Live Header Status (Сессия 35 — Выполнено)

- [x] Исправление бага блокировки кнопки Design Mode:
  - [x] Обработка `window.Closed` и `childWindow.CloseAction` в `DialogService.cs` с гарантированным завершением задачи `TrySetResult(false)`
  - [x] Оборачивание `ToggleDesignModeAsync` в блок `try-finally` с гарантированным вызовом `ToggleDesignModeCommand.NotifyCanExecuteChanged()`
- [x] Фирменная иконка приложения HMI SCADA:
  - [x] Генерация иконки `Assets/app_icon.png` (256x256) через SkiaSharp
  - [x] Привязка иконки к `MainWindow.axaml` (`Icon="/Assets/app_icon.png"`)
- [x] Панель оперативной телеметрии в шапке окна:
  - [x] Посекундный таймер в `MainViewModel.cs` для обновления живого времени (`HH:mm:ss`) и даты (`dd.MM.yyyy`)
  - [x] Бейджи статуса связи с ПЛК (`🟢 Онлайн` / `🟡 Симуляция`) и аварий (`🔔 0 Аварий`)
  - [x] Информативный заголовок окна OS `[Проект] — HMI SCADA | Онлайн | Runtime | 12:00:00`
- [x] Верификация и тесты:
  - [x] Успешное выполнение всех 13 тестов UIValidation (13/13 PASS, 100%)
  - [x] Визуальная инспекция скриншота `artifacts/ui_preview.png`
  # Tasks: Responsive Typography, Russian Localized UI, MDI Calculator & Driver Connection Health (Сессия 36 — Выполнено)

- [x] Адаптивная типографика и устранение срезания/наездов текста:
  - [x] Расширение `WidgetConfig` свойствами: `FontSize`, `AutoScaleText`, `ShowTitle`, `ShowBorder`, `LabelPosition`, `CompactMode`
  - [x] Расширение `CommandButtonConfig`, `ValueDisplayConfig`, `ValveConfig`, `TankConfig`, `PumpConfig`, `ProjectConfig` (`IsCompactMode`)
  - [x] Внедрение класса кнопок `.hmi-compact` с минимальными внутренними отступами (`Padding="2,1"`)
  - [x] Оборачивание текстовых меток виджетов в `Viewbox Stretch="Uniform"` для гарантированного автоматического вписывания
  - [x] Устранение жесткого выноса подписей клапанов (`Margin="0,0,0,-24"`) с переходом на структурированный `Grid RowDefinitions="*,Auto"`
- [x] Русскоязычный интерфейс и контекстные подсказки:
  - [x] Полная русификация всех надписей, кнопок и форм (`WidgetEditorWindow`, `SettingsWindow`, `MainWindow`)
  - [x] Добавление подробных подсказок `ToolTip.Tip` для оператора (горячие клавиши, назначение элементов)
  - [x] Актуализация раздела помощи: создана вкладка «❓ Справка» в `SettingsWindow` с перечнем горячих клавиш и регламентом работы
- [x] Инженерно-технологический калькулятор (MDI):
  - [x] Разработка `CalculatorViewModel.cs` и `CalculatorView.axaml` (базовые расчеты $+,-,\times,\div,\sqrt{},\pm,\text{C},\leftarrow$ + расчет массы жидкости $m=V\times\rho$ и конвертер давлений бар/МПа/кПа/кгс/см²)
  - [x] Кнопка вызова `🧮` в шапке окна и горячая клавиша `F10` с автофокусом/BringToFront
- [x] Перенос симулятора в настройки:
  - [x] Удаление кнопок симуляции из шапки `MainWindow.axaml`
  - [x] Размещение управления симулятором во вкладке «🎮 Симуляция» в `SettingsWindow.axaml`
- [x] Динамический статус связи:
  - [x] Отслеживание активных подключений в `MainViewModel.cs` (`🟢 Онлайн ({count})` / `⚪ Нет связей` / `🟡 Симуляция`)
  - [x] Кликабельный бейдж связи в шапке для быстрого вызова менеджера подключений
- [x] Тестирование и верификация:
  - [x] Разработан автоматический тест №14 в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Успешное выполнение всех 14 тестов (14/14 PASS, 100%)
  - [x] Headless-рендеринг `MainWindow` и `SettingsWindow` в `artifacts/ui_preview.png`
  # Tasks: Calculator Polish — Memory, History Journal, Keyboard Input & HMI Clipboard (Сессия 37 — Выполнено)

- [x] Изолированный HMI-буфер обмена C# без обращения к системному буферу ОС (Linux Debian ARM Kiosk ready):
  - [x] Создан интерфейс `IHmiClipboardService` и синглтон-сервис `HmiClipboardService`
  - [x] Регистрация в DI `App.axaml.cs` и внедрение в `MainViewModel`, `CalculatorViewModel`, `NumpadViewModel`, `DialogService`
- [x] Функции памяти в инженерном калькуляторе (`MC`, `MR`, `M+`, `M-`, `MS`):
  - [x] Реализована логика ячейки памяти `MemoryValue`, индикатор `[M]` на дисплее
  - [x] Размещен компактный ряд кнопок памяти в `CalculatorView.axaml`
- [x] Журнал расчетов (История операций):
  - [x] Структура `CalculationHistoryItem` с фиксацией времени, выражения и результата
  - [x] Боковая выдвижная панель `📜 Журнал` с динамическим расширением MDI-окна (360 -> 560 px) через `OnToggleHistory`
  - [x] Выбор исторического значения в дисплей по клику и кнопка быстрой очистки `🗑️`
- [x] Полноценный ввод с клавиатуры:
  - [x] Клавиатурный обработчик `OnKeyDown` в `CalculatorView.axaml.cs`: цифры 0-9, операции `+,-,*,/`, Enter (`=`), Backspace (`⌫`), Escape (закрытие окна), `Ctrl+C` (копировать в HMI-буфер), `Ctrl+V` (вставить из HMI-буфера)
  - [x] В `NumpadView.axaml.cs`: добавлена обработка горячей клавиши `Ctrl+V`
- [x] Интеграция с задатчиками уставок (`SetValue` / `Numpad`):
  - [x] Кнопка `📋 В уставку` на панели калькулятора и в блоках технологических расчетов (масса, давление)
  - [x] В `NumpadView.axaml` добавлена компактная кнопка `📥 Вставить из калькулятора: {значение}`
- [x] Тестирование и верификация:
  - [x] Разработан автоматический тест №15 в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Успешное прохождение всех 15 тестов (15/15 PASS, 100%)
  - [x] Headless-рендеринг `CalculatorView`, `NumpadView`, `MainWindow` в `artifacts/ui_preview.png`
  - [x] Чистая сборка: 0 ошибок, 0 предупреждений

# Tasks: Calculator History Session Persistence, Explicit Calculation Buttons & Separate Tech Journal (Сессия 38 — Выполнено)

- [x] Сохранение истории расчетов между открытиями/закрытиями калькулятора:
  - [x] Внедрение кэширования `_cachedCalculatorVm` в `MainViewModel.cs` для сохранения журналов расчетов, регистров памяти и введенных параметров в течение всей сессии
  - [x] Корректное повторное связывание `CloseAction` и `OnToggleHistory` при повторном открытии MDI-окна
- [x] Кнопки явного расчета и запись в журнал:
  - [x] Добавление команд `CalculateTechMassCommand` и `CalculatePressureCommand` в `CalculatorViewModel.cs`
  - [x] Запись выражений и результатов в технологический журнал при клике на кнопки «⚡ Рассчитать»
- [x] Отдельный технологический журнал расчетов:
  - [x] Создание независимой коллекции `TechHistoryLog` для вкладки «📐 Тех. расчеты»
  - [x] Боковая выдвижная панель `📜 Тех. журнал` с динамическим расширением окна MDI (360 -> 560 px)
  - [x] Возможность быстрой очистки журнала `🗑️` и копирования результата в буфер HMI по клику
  - [x] Оптимизация компоновки: кнопки «⚡ Рассчитать» на всю ширину блока, устранение срезания текста и таймстампов
- [x] Тестирование и верификация:
  - [x] Расширен автоматический тест №15 в `AvaloniaApplication1.UIValidation/Program.cs` с проверкой сохранения сессии и `TechHistoryLog`
  - [x] Успешное выполнение всех 15 тестов (15/15 PASS, 100%)
  - [x] Headless-рендеринг `TechCalculatorView` и `MainWindow`
  - [x] Чистая сборка: 0 ошибок, 0 предупреждений

# Tasks: Multiselect, Rubber-Band Selection & Group Move in Design Mode (Сессия 39 — Выполнено)

- [x] Режим мультивыбора и резиновой рамки выделения (Rubber-band selection box):
  - [x] Реализована протяжка резиновой рамки выделения мышью по свободному пространству мнемосхемы (`_isBoxSelecting`, `SelectionBoxRect`) в `DashboardPanel.cs`
  - [x] Точечный мультивыбор виджетов с зажатым `Ctrl` / `Shift`
  - [x] Кнопка-тумблер `ToggleButton` «🗂️ Мультивыбор» на плавающей панели инструментов мнемосхемы в режиме редактирования (`IsMultiSelectMode`)
  - [x] Оптимизация `SelectionOverlay.cs` с кэшированием всех `Pen` и `SolidColorBrush` в статических неизменяемых полях (нулевые аллокации в `Render()`)
  - [x] Отрисовка контуров и маркеров для всех выделенных элементов группы и пунктирной рамки выделения
- [x] Групповое перемещение и операции с группой:
  - [x] Совместный драг всех выделенных виджетов (`_dragOriginalPositions`) с сохранением относительного расстояния
  - [x] Синхронное перемещение вершин трубопроводов, входящих в группу (`_dragOriginalPipePoints`)
  - [x] Автоматический rubber-banding внешних трубопроводов, подключенных к перемещаемому оборудованию
  - [x] Защита от выхода за границы холста (`Col >= 0`, `Row >= 0`) для всех элементов группы
  - [x] Групповое удаление по клавише `Delete` и команде `RemoveSelectedWidgetsCommand`
- [x] Инспектор группы:
  - [x] Плавающая карточка «Выделено объектов: N» (`HasMultiSelection`) со сводкой типов, кнопками «🗑️ Удалить группу» и «✖ Снять»
- [x] Тестирование и верификация:
  - [x] Разработан автоматический тест №16 в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Успешное выполнение всех 16 тестов (16/16 PASS, 100%)
  - [x] Headless-рендеринг `DashboardView` в `artifacts/ui_preview.png`
  - [x] Чистая сборка: 0 ошибок, 0 предупреждений

# Tasks: CAD/SCADA Selection System, Alignment, Nudge, Group & Duplicate (Сессия 40 — Выполнено)

- [x] Отраслевая двунаправленная рамка выделения (AutoCAD / TIA Portal standard):
  - [x] Слева направо: Window Selection (синяя полупрозрачная рамка, сплошная линия), выделение строго только полностью попавших объектов
  - [x] Справа налево: Crossing Selection (зеленая рамка, пунктирная линия), выделение всех касающихся и пересеченных объектов
  - [x] CAD-обработка трубопроводов (Pipe): при Window selection труба выделяется только если ВСЕ точки и сегменты внутри; при Crossing selection — если рамка пересекает хотя бы одну линию трубы
- [x] Визуализация группы и Group Bounding Box:
  - [x] Отрисовка единого внешнего контейнера группы с 8 маркерами манипуляций (4 угла + 4 середины сторон)
  - [x] Мягкая ненавязчивая подсветка входящих в группу виджетов без визуального загромождения
  - [x] Нулевые аллокации в `SelectionOverlay.Render()` (кэшированные статические кисти и перья)
- [x] Инструменты выравнивания и распределения в тулбаре мнемосхемы:
  - [x] Выравнивание: по левому краю (`AlignLeft`), по правому краю (`AlignRight`), по центру гор. (`AlignCenterHorizontal`), по верхнему краю (`AlignTop`), по нижнему краю (`AlignBottom`), по центру верт. (`AlignCenterVertical`)
  - [x] Равномерное распределение: `DistributeHorizontally` и `DistributeVertically`
- [x] Клавиатурное позиционирование стрелками (Nudge):
  - [x] Стрелки клавиатуры смещают все выделенные виджеты группы на 1 клетку сетки
  - [x] Стрелки с зажатым `Shift` смещают группу на 5 клеток сетки
  - [x] Контроль границ холста (`Col >= 0`, `Row >= 0`)
- [x] Логическая постоянная мета-группировка SCADA (Group / Ungroup):
  - [x] Свойство `GroupId` в `WidgetConfig` и `WidgetViewModelBase`
  - [x] Команды `GroupSelectedWidgetsCommand` и `UngroupSelectedWidgetsCommand`
  - [x] Клик по любому объекту группы выделяет группу целиком
- [x] Групповое дублирование:
  - [x] Горячая клавиша `Ctrl+D` и кнопка `📋 Копия` дублируют группу со смещением на +2, +2 клетки
- [x] Тестирование и верификация:
  - [x] Разработан комплексный автоматический тест №17 в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Успешное выполнение всех 17 тестов (17/17 PASS, 100%)
  - [x] Headless-рендеринг `DashboardView` и `MainWindow` в `artifacts/ui_preview.png`
  - [x] Чистая сборка: 0 ошибок, 0 предупреждений

# Tasks: Live Drag, Smart Alignment Guides, Coordinate Badge & Header Grip (Сессия 41 — Выполнено)

- [x] Интерактивное перемещение в реальном времени (Live Drag):
  - [x] Замена маленького эскиза сетки `GridOverlay` на прямое перемещение виджетов в `DashboardPanel.cs`
  - [x] Синхронное резиновое смещение присоединенных трубопроводов на лету при перемещении
  - [x] Синхронное смещение группы выделенных виджетов и внутренних труб
  - [x] Безопасный откат позиций в `OnPointerCaptureLost`
- [x] Умные динамические направляющие выравнивания (Smart Alignment Guides):
  - [x] Вычисление совпадений границ (Left, Center, Right) и горизонталей (Top, Middle, Bottom) с соседними элементами
  - [x] Отрисовка динамических пурпурных линий (`SmartGuideLine`) в `SelectionOverlay` (Zero-Allocation в `Render()`)
- [x] Индикатор координат перемещения (Drag Coordinate Badge):
  - [x] Бейдж `(X, Y)` рядом с курсором при перемещении элементов
- [x] Удобные зоны захвата (Header Grip + Border Frame):
  - [x] Убран темный непрозрачный оверлей (`Background="{x:Null}"`), кнопки виджетов доступны для кликов
  - [x] Добавлена верхняя плашка-ручка с иконкой `⋮⋮` (`Header Grip`) для быстрого и четкого перетаскивания
- [x] Автоматическое тестирование и рендеринг:
  - [x] Комплексный тест №18 в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] 18/18 тестов пройдено успешно (100% PASS)
  - [x] Headless-рендер `DashboardView` и валидация UI в `artifacts/ui_preview.png`

# Tasks: Unified Adaptive Bottom Toolbar (Сессия 42 — Выполнено)

- [x] Консолидация нижней панели инструментов мнемосхемы (`DashboardView.axaml`):
  - [x] Полная ликвидация отдельной центральной плавающей карточки мультивыбора (`HorizontalAlignment="Center" VerticalAlignment="Bottom"`)
  - [x] Объединение постоянных элементов масштаба и контекстных инструментов работы с выделением в единый цельный `Border`
  - [x] Использование адаптивного `WrapPanel` с `Orientation="Horizontal"` для предотвращения коллизий и переноса строк при сжатии
- [x] Контекстная адаптивность:
  - [x] Компактный вид панели (~400 px) при отсутствии выделения (`HasMultiSelection = false`)
  - [x] Отображение индикатора «Выделено: N [типы виджетов]», кнопок выравнивания, распределения, группировки и действий строго при наличии выделения (`HasMultiSelection = true`)
- [x] Сохранение полного набора команд:
  - [x] Выравнивание: `AlignLeft`, `AlignCenterHorizontal`, `AlignRight`, `AlignTop`, `AlignCenterVertical`, `AlignBottom`
  - [x] Распределение: `DistributeHorizontally`, `DistributeVertically`
  - [x] Группировка: `GroupSelectedWidgets`, `UngroupSelectedWidgets`
  - [x] Операции: `DuplicateSelectedWidgets`, `RemoveSelectedWidgets`, `ClearSelection`
- [x] Верификация и тестирование:
  - [x] Сборка: `dotnet build AvaloniaApplication1/AvaloniaApplication1.csproj` (0 ошибок, 0 предупреждений)
  - [x] Автоматизированные тесты: `AvaloniaApplication1.UIValidation` (18/18 PASS)
  - [x] Headless-рендер: `scripts/render_ui.ps1 DashboardView` (чистый скриншот без перекрытий)

# Tasks: Rapid SCADA v6 TagManager, Modbus Hardening & Watchdog /boost (Сессия 43 — Выполнено)

- [x] Промышленный доменный слой (Domain Layer):
  - [x] Создан enum `TagQuality` (Good, Bad, CommFailure, Timeout, Stale, OutOfRange, Overridden, Uninitialized)
  - [x] Создан `readonly record struct TagSnapshot` с нулевыми аллокациями и меткой времени
  - [x] Создан класс `TagDefinition` с параметрами deadband, периода устаревания и типизацией
  - [x] Обновлен `TagData` для обратной совместимости с поддержкой `TagQuality`
- [x] Движок тегов (Tag Engine / ITagManagerService):
  - [x] Разработан `TagManagerService` с потокобезопасными индексами (`ConcurrentDictionary`)
  - [x] Внедрен централизованный сторожевой таймер (Stale Watchdog, цикл 500 мс) с автоматическим переводом зависших тегов в `Stale` и `Timeout`
  - [x] Поддержка операторского ручного переопределения (Force/Override) с защитой от перезаписи телеметрией и снятия фиксации (Clear Override)
  - [x] Прозрачный фолбэк с автосинтезом виртуальных тегов для неизвестных адресов
- [x] Упрочнение сетевого драйвера Modbus (ScadaComm / DrvModbus):
  - [x] Устранен критический дефект повторного создания `TcpClient` на каждую операцию записи
  - [x] Внедрен единый постоянный сокет на подключение с приоритетной очередью команд записи `Channel<ModbusWriteRequest>`
  - [x] Реализована алгоритмическая группировка смежных регистров (`MaxGap <= 5`) в единые bulk-кадры
  - [x] Реализовано PDU-дробление пакетов при превышении лимита 120 регистров (`<= 120`)
  - [x] Поддержка функций FC1 (Coils), FC2 (Discrete Inputs), FC3 (Holding Registers), FC4 (Input Registers)
- [x] Однократная миграция конфигурации (Schema v1 -> v2):
  - [x] Реализован `ConfigMigrationService` с автоматическим созданием резервной копии `config.v1.backup.json`
  - [x] Рекурсивное извлечение адресов из дашбордов, мнемосхем и контейнеров в централизованную таблицу `Tags`
  - [x] Привязка виджетов к тегам через `TagId`
- [x] Человеко-машинный интерфейс (High-Performance HMI / ISA-101):
  - [x] Добавлена индикация качества в `WidgetViewModelBase` (`QualityOpacity = 0.55`, `QualityGlyph`, `QualityToolTip`)
  - [x] Визуальные глифы: `[M]` для Overridden, `⏳` для Stale/Timeout, `⚠️` для CommFailure
  - [x] Вывод перечеркивания (`---`) в `ValueDisplay` при ошибках связи
  - [x] Контекстное меню виджетов для ручного переопределения и снятия фиксации
  - [x] Браузер тегов в диалоге свойств виджета `WidgetEditorWindow`
- [x] Тестирование и верификация:
  - [x] Разработан автоматический тест №19 в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Успешное выполнение всех 19 тестов (19/19 PASS, 100%)
  - [x] Headless-рендеринг `DashboardView` и `MainWindow`
  - [x] Чистая сборка: 0 ошибок, 0 предупреждений









# Tasks: Review Hardening & Safety Overrides (Сессия 44)

- [x] Диалог подтверждения безопасности оператора:
  - [x] Создан `ConfirmPromptViewModel.cs` и окно `ConfirmPromptWindow.axaml` в промышленной теме
  - [x] Добавлен `ShowConfirmAsync` в `IDialogService.cs` и `DialogService.cs`
  - [x] Внедрен обязательный запрос подтверждения в `CommandButtonViewModel.cs` при деградировавшей связи (`IsStale || HasCommError`)
  - [x] Добавлен запрос подтверждения перед ручным переопределением тега в `WidgetViewModelBase.cs`
- [x] Сохранение физической телеметрии и Deadband:
  - [x] Реализован словарь `_lastTelemetry` в `TagManagerService.cs` для сохранения реальных физических данных в режиме `[M]`
  - [x] Метод `ClearOverride` корректно восстанавливает последнее физическое измерение и качество датчика
  - [x] Реализована фильтрация зоны нечувствительности `Deadband` с поддержанием актуальности таймстампа для сторожевого таймера
  - [x] Защита от скачков системных часов назад (NTP / leap second) в `CheckStaleTags`
- [x] Упрочнение Modbus:
  - [x] Исправлен парсинг 1-4-значных адресов в `ParseModbusAddress` и `GetModbusOffset`
  - [x] Поддержка 64-битного типа `Double` при чтении и записи
  - [x] Перевод `PublishBlockRegisters` на `ReadOnlySpan<ushort>` с нулевыми аллокациями
  - [x] Изоляция `SlaveException` без сброса постоянного TCP-сокета
- [x] Синхронизация и HMI:
  - [x] Ликвидация дублирующих событий в `DataCoreService._unifiedTagStream`
  - [x] Расширение `ExtractAllTags` на `config.Tags`, `BridgeRules` и вторичные источники виджетов
  - [x] Вывод `---` в `SetValueViewModel.cs` при ошибках связи
  - [x] Угловые бейджи глифов `[M]`, `⏳`, `⚠️` в `Slider` и `SetValue` в `DashboardView.axaml`
- [x] Тестирование:
  - [x] Расширен тест №19 в `UIValidation/Program.cs` подтестами 19.9, 19.10, 19.11
  - [x] 19/19 PASS, 0 предупреждений, 0 ошибок сборки
  - [x] Успешная генерация артефактов headless-рендеринга

# Tasks: Visual Tag Manager Subsystem, Tag Picker & Signal Table Import/Export (Сессия 45 — Выполнено)

- [x] Полнофункциональное окно Менеджера тегов (`TagManagerWindow.axaml` & `TagManagerViewModel.cs`):
  - [x] Таблица тегов с 12 промышленными колонками: `TagId`, `Наименование`, `Подключение`, `Адрес`, `Тип данных`, `Ед. изм.`, `Масштаб` ($Y = A \cdot X + B$), `Deadband`, `Значение`, `Качество`, `Время`, `Действия`
  - [x] Быстрый поиск и фильтрация по подстроке (TagId, Имя, Адрес, Подключение) и по качеству тега (Все, Good, Stale, Bad, [M] Overridden)
  - [x] Статистические счетчики в тулбаре: Всего, Достоверных, Устаревших, С ошибками, С фиксацией
  - [x] Буферизованный прием телеметрии (`Buffer(50ms, 20)`) с маршалингом в UI-поток без лагов
  - [x] CRUD операции: Добавить (`TagEditWindow.axaml`), Редактировать, Дублировать, Удалить с сохранением в `ITagManagerService` и `config.json`
  - [x] Runtime управление: Принудительное задание значения (Force Override) через `TagForceWindow.axaml` с предупреждением оператора и снятие фиксации (Clear Override)
- [x] Импорт и экспорт базы сигналов (`TagExportImportService.cs`, `TagImportExportWindow.axaml` & `TagImportExportViewModel.cs`):
  - [x] Поддержка форматов CSV и JSON
  - [x] Автоопределение разделителей (`;`, `,`, `\t`)
  - [x] Поддержка русских и английских заголовков из таблиц сигналов Codesys, TIA Portal, Excel
  - [x] Двусторонний буфер обмена (Копировать в буфер / Вставить из буфера)
- [x] Интеграция с редактором виджетов (`WidgetEditorWindow.axaml` & `WidgetEditorViewModel.cs`):
  - [x] Модальный браузер тегов `TagPickerWindow.axaml` с быстрым поиском и выбором в 1 клик
  - [x] Автоматическое заполнение `TagId`, `ConnId`, `Address`, `DataType`, `Title`, `Unit`, `Format`
- [x] Интеграция с главным окном (`MainWindow.axaml` & `MainViewModel.cs`):
  - [x] Кнопка «🏷️ Теги» в тулбаре режима редактирования
  - [x] Горячая клавиша `Ctrl+T` для быстрого открытия
- [x] Масштабирование сигналов ($Y = A \cdot X + B$):
  - [x] Поля `ScaleA`, `ScaleB` в `TagDefinition.cs`
  - [x] Интеграция линейного преобразования в `TagManagerService.UpdateTagValue` с культуронезависимым парсингом
- [x] Тестирование и верификация:
  - [x] Разработан комплексный автоматический тест №20 в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Успешное прохождение всех 20 тестов (20/20 PASS, 100%)
  - [x] Headless-рендеринг `TagManagerWindow` в `artifacts/ui_preview.png` и `artifacts/ui_tree.json`
  - [x] Чистая сборка: 0 ошибок, 0 предупреждений



# Tasks: Industrial SCADA Controls Library Extraction & Hierarchical Reorganization (Сессия 46 — Выполнено)

- [x] Архитектурное проектирование и дизайн-документ:
  - [x] Завершить концептуальный бриф (`concepts_brief.md`)
  - [x] Подготовить, согласовать и утвердить технический дизайн-документ в `docs/designs/controls_library_extraction_and_restructuring.md`
- [x] Фаза 1: Создание проекта `AvaloniaApplication1.Controls.csproj` и связка в `.sln`:
  - [x] Создать проект `AvaloniaApplication1.Controls/AvaloniaApplication1.Controls.csproj` (.NET 8, Avalonia 12.0.4)
  - [x] Создать `AvaloniaApplication1.Controls/Properties/AssemblyInfo.cs` с регистрацией `[XmlnsDefinition]`
  - [x] Добавить проект в решение `AvaloniaApplication1.sln`
  - [x] Добавить `<ProjectReference>` в `AvaloniaApplication1.csproj` и `AvaloniaApplication1.UIValidation.csproj`
- [x] Фаза 2: Миграция чистых визуальных контролов в `AvaloniaApplication1.Controls`:
  - [x] Перенести `ValveControl.cs` -> `Controls/Equipment/`
  - [x] Перенести `ReactorControl.cs` -> `Controls/Equipment/`
  - [x] Перенести `HeatExchangerControl.cs` -> `Controls/Equipment/`
  - [x] Перенести `LevelSensorControl.cs` -> `Controls/Equipment/`
  - [x] Перенести `PipeControl.cs` -> `Controls/Piping/` с декаплингом от прямого каста `PipeWidgetViewModel`
  - [x] Перенести `TrendLineControl.cs` -> `Controls/Charting/`
  - [x] Перенести `ColorPickerBox.axaml[.cs]` -> `Controls/Common/`
  - [x] Перенести `FormatEditorBox.axaml[.cs]` -> `Controls/Common/`
  - [x] Верифицировать сборку библиотеки `AvaloniaApplication1.Controls.csproj` (0 ошибок, 0 предупреждений)
- [x] Фаза 3: Иерархическая реорганизация `ViewModels/`:
  - [x] Разложить 37 ViewModels по 7 подсистемам: `Core/`, `Widgets/`, `Windows/Common`, `Windows/Connections`, `Windows/Tags`, `Popups/`, `Panels/`
  - [x] Обновить пространства имен C# строго по подпапкам
- [x] Фаза 4: Иерархическая реорганизация `Views/`:
  - [x] Сгруппировать `Views/Canvas/` (`DashboardPanel.cs`, helpers, overlays)
  - [x] Сгруппировать `Views/Panels/` (`DashboardView.axaml[.cs]`)
  - [x] Сгруппировать `Views/Popups/` (`ValveControlPopupView`, `CalculatorView`, `NumpadView`)
  - [x] Сгруппировать `Views/Windows/` (`Common/`, `Connections/`, `Tags/`)
- [x] Фаза 5: Синхронизация XAML, DI и диалогов:
  - [x] Подключить `xmlns:scada="https://github.com/avaloniaapplication1/controls"` в `DashboardView.axaml` и окнах
  - [x] Обновить `x:DataType` и `DataTemplate` на `vmWidgets:` и `vmCore:`
  - [x] Обновить `App.axaml.cs` и `DialogService.cs` с новыми `using`
- [x] Фаза 6: Верификация и тестирование:
  - [x] Обновить пространства имен в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Собрать всё решение `dotnet build AvaloniaApplication1.sln -c Debug --nologo` (0 ошибок, 0 предупреждений)
  - [x] Запустить полный тест-раннер `dotnet run --project AvaloniaApplication1.UIValidation` (20/20 PASS)
  - [x] Запустить headless-рендер `render_ui.ps1 MainWindow`
  - [x] Зафиксировать коммит в git

# Tasks: Controls Library Hardening, Test 21 & UIValidation Reliability (Сессия 47 — Выполнено)

- [x] Аудит и устранение скрытых дефектов миграции библиотеки контролов:
  - [x] Добавлена регистрация префикса `[assembly: XmlnsPrefix("https://github.com/avaloniaapplication1/controls", "scada")]` в `AssemblyInfo.cs`
  - [x] Добавлена двухсторонняя привязка `StartFitting` и `EndFitting` (`defaultBindingMode: BindingMode.TwoWay` в `PipeControl.cs` и `Mode=TwoWay` в `DashboardView.axaml`), устраняющая потерю настроек фитингов при редактировании
  - [x] Удалены неиспользуемые устаревшие директивы `using AvaloniaApplication1.ViewModels;` из code-behind файлов
  - [x] Удалены мертвые пространства имен `xmlns:v` из `DashboardView.axaml` и `xmlns:canvas` из `MainWindow.axaml`
- [x] Устранение дефектов тест-раннера и сериализации в `AvaloniaApplication1.UIValidation`:
  - [x] Устранен false-positive ранний выход по 6-секундному таймауту (`Thread.Sleep(6000); Environment.Exit(0);`), маскировавший сбои тестов на загруженном CPU
  - [x] Переход на детерминированный `ManualResetEventSlim` с таймаутом 60с и строгими кодами завершения процесса (1 при ошибке валидации, 2 при таймауте)
  - [x] Реализован интерфейс `IDisposable` в `MockDataCoreService` и `MockSimulationService`, устраняющий скрытое исключение `InvalidOperationException` при dispose DI-контейнера
  - [x] Исправлено падение `JsonException` (глубина дерева > 64) в `DumpVisualTree` при рендеринге глубоких окон (`WidgetEditorWindow`) через ограничение глубины (`currentDepth < 60`) и `MaxDepth = 128`
  - [x] Разработан и внедрен автоматический тест №21, тестирующий все 8 компонентов библиотеки `AvaloniaApplication1.Controls` (`ValveControl`, `ReactorControl`, `HeatExchangerControl`, `LevelSensorControl`, `PipeControl`, `TrendLineControl`, `ColorPickerBox`, `FormatEditorBox`)
- [x] Полная верификация:
  - [x] Сборка решения: 0 ошибок, 0 предупреждений
  - [x] Тесты UIValidation: 21/21 PASS (100%)
  - [x] Headless-рендер: `MainWindow` и `WidgetEditorWindow` формируют `ui_preview.png` и `ui_tree.json` без исключений


# Tasks: Two-Tier Header & Dedicated Design Toolbar (Сессия 48 — Выполнено)

- [x] Ликвидация переполнения и наложений элементов в заголовке `MainWindow.axaml`:
  - [x] Реорганизована корневая сетка окна на 3 строки: `Grid RowDefinitions="Auto,Auto,*"`
  - [x] Верхняя строка (Row 0): Чистый статус-бар (всегда виден):
    - [x] Слева: Логотип `HMI SCADA`, счетчик дочерних окон `[N]`, переключатели вкладок (`📊 Дашборд` / `📐 Мнемосхема`)
    - [x] Центр: Системное время/дата `🕒 HH:mm:ss | dd.MM.yyyy`, статус драйверов `📡 Связь`, счетчик аварий `⚠️ 0 Аварий` с идеальным центрированием (отступы по 159px с каждой стороны)
    - [x] Справа: Бейдж активного проекта `📁 config.json`, кнопка калькулятора `🧮`, акцентный переключатель режима `🔒 Runtime / ✏️ Design`
  - [x] Выделенная вторая строка (Row 1): Специализированный тулбар редактирования (виден строго при `IsDesignMode = true`):
    - [x] Группа «Проект»: `📂 Загрузить...`, `💾 Сохранить`, `💾 Как...`
    - [x] Разделитель
    - [x] Группа «Инженерия»: `🏷️ База тегов`, `📡 Менеджер связей`, `⚙️ Настройки`
    - [x] Справа: Лаконичная подсказка по управлению холстом в режиме редактирования
  - [x] В режиме исполнения (Runtime) вторая строка полностью схлопывается (`IsVisible = false`, `Height = 0`), отдавая максимальную высоту холсту
- [x] Тестирование и верификация:
  - [x] Добавлена поддержка таргета `MainWindowDesign` в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Сборка решения: 0 ошибок, 0 предупреждений
  - [x] Автоматические тесты: 21/21 PASS (100%)
  - [x] Headless-рендеринг в обоих режимах: `MainWindow` (Runtime) и `MainWindowDesign` (Design)
  - [x] Проверены визуальные границы: отсутствие наложений и усечений текста

# Tasks: Dynamic Theme Switching (Dark / Light) & Widget Opacity Fix (Сессия 49 — Выполнено)

- [x] Инфраструктура динамической смены тем (Dark / Light) на лету:
  - [x] Создан интерфейс `IThemeService` и реализация `ThemeService.cs` с управлением `Application.Current.RequestedThemeVariant`
  - [x] Зарегистрирован `IThemeService` в DI контейнере `App.axaml.cs`
  - [x] Добавлена персистентность темы `public string Theme { get; set; } = "Dark";` в `HmiConfiguration.cs` и `ProjectConfig.cs`
  - [x] Созданы семантические словари ресурсов `ThemeDictionaries` для `"Dark"` и `"Light"` в `App.axaml` (`ThemeBackgroundBrush`, `ThemeCanvasBackgroundBrush`, `ThemeForegroundBrush`, `ThemeSurfaceBrush`, `ThemeCardBackgroundBrush`, `ThemeHeaderBrush`, `ThemeToolbarBrush`, `ThemeSubtleBrush`, `ThemeBorderBrush`, `ThemeSeparatorBrush`, `ThemeTextPrimaryBrush`, `ThemeTextSecondaryBrush`, `ThemeMutedTextBrush`, `ThemeGridLineBrush`, `ThemeTabActiveBrush`, `ThemeTabInactiveBrush`, `ThemeAccentBrush`)
  - [x] Добавлена поддержка семантических ресурсов в `BoolToBrushConverter.cs` (`TrueResourceKey`, `FalseResourceKey`)
  - [x] Добавлена кнопка быстрого переключения темы (`🌙` / `☀️`) в заголовок `MainWindow.axaml` с привязкой к `ToggleThemeCommand`
  - [x] Добавлен селектор темы в окно настроек `SettingsWindow.axaml` и поддержка во вьюмодели `SettingsViewModel.cs`
  - [x] Семантические динамические ресурсы `{DynamicResource ...}` применены к `MainWindow`, `DashboardView`, `WidgetEditorWindow`, `SettingsWindow`, `ConnectionManagerWindow`, `TagManagerWindow`
- [x] Адаптация кастомных промышленных контролов и оверлеев:
  - [x] `GridOverlay.cs`: Кэшированы `DarkGridPen` и `LightGridPen` для нулевых аллокаций в `Render()`
  - [x] `TrendLineControl.cs`: Кэшированы `DarkGridPen` и `LightGridPen` для нулевых аллокаций
  - [x] `ReactorControl.cs`: Кэшированы статические кисти и перья `VesselBgBrushDark/Light`, `VesselOutlinePenDark/Light`
  - [x] `HeatExchangerControl.cs`: Кэшированы `BodyBgBrushDark/Light`, `PlateBgBrushDark/Light`, `OutlinePenDark/Light`
  - [x] `LevelSensorControl.cs`: Кэшированы `BubbleBgBrushDark/Light`, `TextLtBrushLight`, `TextTagBrushLight`
  - [x] `ValveControl.cs`: Кэшированы `FeedbackBarBgBrushDark/Light`, `FeedbackBarBgPenDark/Light`
  - [x] `ColorPickerBox.axaml` и `FormatEditorBox.axaml`: Переведены на `{DynamicResource ...}`
- [x] Исправление непрозрачности виджетов (Widget Opacity Fix):
  - [x] В `WidgetViewModelBase.cs` реализован метод `UpdateQualityOpacity()` и свойство `EffectiveOpacity`
  - [x] Подписка на `ProjectContext.PropertyChanged` для реакции на изменение `IsDesignMode`
  - [x] В режиме Design Mode (`IsDesignMode = true`) виджеты всегда 100% непрозрачны (`EffectiveOpacity = 1.0`, `QualityOpacity = 1.0`), исключая затемнение при отсутствии связи с контроллером
  - [x] В режиме Runtime (`IsDesignMode = false`) применяется стандартное диммирование ISA-101 (`0.55`) при сбоях связи (`CommError`, `Stale`)
  - [x] Устранены предупреждения компилятора CS8602/CS8618 во всех виджетных ViewModel (`CommandButtonViewModel`, `PumpWidgetViewModel`, `ReactorWidgetViewModel`, `SetValueViewModel`, `SliderViewModel`, `ValveWidgetViewModel`)
- [x] Тестирование и верификация:
  - [x] Разработан автоматический тест №22 в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Проверено переключение `ThemeVariant.Dark` <-> `ThemeVariant.Light`, сменяемость глифа `🌙`/`☀️`, разрешение семантических кистей, сериализация в JSON и инвариант прозрачности Design/Runtime
  - [x] Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: 0 ошибок, 0 предупреждений
  - [x] Все тесты пройдены: 22/22 PASS (100%)
  - [x] Сгенерированы артефакты `artifacts/ui_preview.png` и `artifacts/ui_tree.json`

# Tasks: Theme Review, Zero-Allocation Render & Full Dialog Migration (Сессия 50 — Выполнено)

- [x] Реактивная инвалидация рендера кастомных контролов при смене темы:
  - [x] Добавлены подписки на `ActualThemeVariantChanged` в `PipeControl`, `TrendLineControl`, `ValveControl`, `ReactorControl`, `HeatExchangerControl`, `LevelSensorControl`, `GridOverlay`, `SelectionOverlay`
  - [x] В `DashboardPanel.cs` обеспечена передача изменения темы на слои оверлеев
- [x] Устранение оставшихся аллокаций в методах `Render()`:
  - [x] В `TrendLineControl.cs` кэшировано создание перьев через `GetLinePen`
  - [x] В `ValveControl.cs` кэшировано создание кистей через `GetBodyBrush` и `GetActuatorBrush`
  - [x] В `PipeControl.cs` кэшированы перья фланцев и маркеров
- [x] Контрастность CAD-оверлеев и маркерных указателей:
  - [x] В `SelectionOverlay.cs` добавлен контрастный маркер центра привязки с обводкой `SnapCenterPen`
  - [x] Настроены темные и светлые кисти для плашки координат виджета
- [x] Миграция карточек дашборда и всех вспомогательных окон:
  - [x] В `DashboardView.axaml` заменены жестко заданные фоны карточек виджетов и тулбара на `Border.widget-card` со стилем `{DynamicResource ThemeCardBackgroundBrush}`
  - [x] В `MainWindow.axaml` табы переведены на стиль `.header-tab` с псевдоклассом `.active` и семантическими ресурсами
  - [x] Во всех 12 диалоговых и MDI-окнах устранены хардкод-цвета темной темы (`CalculatorView`, `NumpadView`, `ValveControlPopupView`, `ConfirmPromptWindow`, `PasswordPromptWindow`, `DashboardPropertiesWindow`, `ConnectionEditorWindow`, `TagEditWindow`, `TagForceWindow`, `TagImportExportWindow`, `TagPickerWindow`, `TagManagerWindow`)
  - [x] В `App.axaml` добавлен словарь по умолчанию `x:Key="Default"`
- [x] Дополнительное тестирование:
  - [x] В `AvaloniaApplication1.UIValidation/Program.cs` добавлен тест 22.7 на проверку смены темы в живом визуальном дереве со всеми кастомными контролами
  - [x] Сборка 0 ошибок, 0 предупреждений
  - [x] Все 22 теста пройдены успешно (100% PASS)
  - [x] Актуализирован снимок `artifacts/ui_preview.png` и `artifacts/ui_tree.json`

# Tasks: UI Debugging Infrastructure Analysis & Two-Tier Hybrid Adoption (Сессия 51 — Выполнено)

- [x] Сравнительный анализ инструментов отладки UI Avalonia:
  - [x] Исследован скрипт headless-рендеринга `scripts/render_ui.ps1` + `AvaloniaApplication1.UIValidation`
  - [x] Исследован MCP-сервер `trrahul/XamlMcp` (In-process агент через Named Pipe + Stdio процесс)
  - [x] Сформулирована гибридная архитектура (Two-Tier Protocol), объединяющая скорость офлайн TDD и глубину онлайн E2E
- [x] Актуализация системных промптов и регламентов разработки:
  - [x] Обновлен `AGENTS.md` (секция 👁️ VISUAL FEEDBACK & UI DEBUGGING PROTOCOL: Tier 1 и Tier 2)
  - [x] Обновлен `GEMINI.md` (синхронизирован с AGENTS.md)
  - [x] Обновлен `AGENT_RULES.md` (секция 5: регламент двухуровневой валидации и TDD)
  - [x] Обновлен `.antigravity/rules.md` (актуализирован регламент в конфигурации Antigravity)
  - [x] Обновлен `docs/agent.md` (секция 27: VISUAL FEEDBACK & UI DEBUGGING PROTOCOL)
- [x] Актуализация скиллов агента (Skills):
  - [x] В локальный скилл `.agents/skills/xaml-mcp/SKILL.md` добавлена сравнительная таблица и матрица выбора Tier 1 / Tier 2
  - [x] Синхронизирован глобальный скилл `C:\Users\erch\.gemini\config\skills\xaml-mcp\SKILL.md`
- [x] Верификация:
  - [x] Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: 0 ошибок, 0 предупреждений
  - [x] Экспорт стенограммы сессии через `powershell -ExecutionPolicy Bypass -File scripts/export_chat.ps1`
  - [x] Фиксация в `docs/development_log.md` и коммит в git-репозиторий

# Tasks: Pipe-Valve Assembly, Inline Auto-Split, Aspect Ratio Lock & Presets (Сессия 52 — Выполнено)

- [x] Сервисы чистой геометрии трубопроводов (`Services/Piping/`):
  - [x] Реализован `PipeAutoSplitter.cs`: поиск сегмента трубы под клапаном (`FindSplitCandidate`), разбиение трубы на два отрезка (`SplitPipe`, `TryFindAndSplitPipe`) с фланцами на стыках, пересчет локальных координат и клонирование источников данных/стилей.
  - [x] Реализован `CollinearAssemblyService.cs`: валидация соосности 2 труб и 1 клапана (`CanAssemble`), сборка соосного узла (`AssembleCollinear`) по горизонтали и вертикали без зазоров, генерация двух труб для фланцев клапана (`CreatePipesForValveFlanges`).
- [x] Пресеты проекта и обратная совместимость:
  - [x] В `HmiConfiguration.cs` добавлены `PipingPresetsConfig`, `DefaultPipeThickness = 12.0`, `DefaultValveSize = 4` и списки стандартных калибров/размеров.
  - [x] Обеспечена 100% обратная совместимость со старыми конфигурациями проектов.
- [x] Aspect Ratio Lock для клапанов:
  - [x] В `DashboardPanel.cs` зафиксирована пропорция 1:1 (`SizeX = SizeY`) при ресайзе клапана за угол с выравниванием по шагу сетки.
  - [x] В `WidgetEditorViewModel.cs` синхронизированы свойства `SizeX` и `SizeY` для клапанов.
- [x] Управляемый Rubber-Banding и горячая клавиша Alt:
  - [x] В `DashboardViewModel.cs` добавлено реактивное свойство `IsRubberBandingEnabled` (по умолчанию `true`) и команда `ToggleRubberBandingCommand`.
  - [x] В `DashboardView.axaml` в плавающий тулбар добавлена кнопка-тумблер `🔗 Связи`.
  - [x] В `DashboardPanel.cs` добавлена временная инверсия резинки при зажатой клавише Alt во время перетаскивания: `isRubberBandingActive = IsRubberBandingEnabled ^ isAltPressed`.
- [x] Быстрая компоновка и контекстные меню:
  - [x] В тулбар мнемосхемы добавлена кнопка `🔗 Собрать узел`, активная при выделении 2 труб и 1 клапана.
  - [x] В контекстное меню добавлено действие «🔗 Собрать соосный узел».
  - [x] В контекстное меню клапана добавлено действие «➕ Присоединить две трубы (к фланцам)».
- [x] Inline Drop & Auto-Split:
  - [x] При перетаскивании клапана на существующий сегмент трубы отображается индикация прилипания, а при отпускании труба автоматически разрезается на 2 отрезка с фланцами, стыкующимися с клапаном.
- [x] Автоматическое и визуальное тестирование:
  - [x] В `AvaloniaApplication1.UIValidation/Program.cs` добавлен всесторонний Test 23 (пресеты, резка по горизонтали/вертикали, отсечение коротких сегментов, соосная сборка, генерация труб к фланцам, блокировка пропорций, формула инверсии резинки).
  - [x] Успешная сборка `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: 0 ошибок, 0 предупреждений.
  - [x] Пройдены все 23 теста (23/23 PASS, 100%).
  - [x] Headless-рендеринг `MimicView` и `MainWindowDesign` через `render_ui.ps1`: обновлены `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

# Tasks: Pipe-Valve Assembly Code Review, Edge-Case Hardening & Drift Elimination (Сессия 53 — Выполнено)

- [x] Устранение дефекта накопления смещения при drag-and-drop резинки (Multi-frame pointer move drift):
  - [x] Использовать исходный снимок вершин `_dragOriginalConnectedPipes` вместо мутирующих текущих координат `GetAbsoluteGridPoints()` в `DashboardPanel.cs`.
  - [x] Восстанавливать исходные координаты при отмене перетаскивания в `OnPointerCaptureLost` и очищать словарь в `ClearDragState()`.
- [x] Устранение залипания визуального маркера точки привязки (Ghost snap highlight):
  - [x] Добавить сброс `ActiveSnapTarget = null` при уводе курсора от трубы в `PointerMoved` и при завершении перетаскивания.
- [x] Исправление блокировки уменьшения размера клапана при Aspect Ratio Lock:
  - [x] Рассчитывать доминирующую дельту перемещения курсора (`dominantDelta`) вместо `Math.Max(newSizeX, newSizeY)` в `PointerMoved` и `PointerReleased`.
  - [x] Ограничить курсор изменения размера только одиночным выделением (`GetSelectedWidgets().Count == 1`).
- [x] Защита от дегенеративных труб нулевой длины (0-length / 1-point pipes):
  - [x] В `PipeAutoSplitter.cs` гарантировать минимальную длину остающихся сегментов (`minRemainingLength = 1.0`), исключая создание 1-точечных труб при врезке у краев.
  - [x] В `CollinearAssemblyService.cs` сохранять суммарную длину трассы (`ComputeTotalLength`) при сборке перпендикулярных/составных труб.
  - [x] В `CanAssemble` ограничить выборку строго 3 элементами (2 трубы и 1 клапан без посторонних виджетов).
- [x] Тестирование и верификация:
  - [x] Добавить в Test 23 проверки многокадрового драга резинки (20 кадров без дрейфа), ресайза клапана на уменьшение по одной оси, отсечения врезки при недостаточной длине и сборки перпендикулярных труб.
  - [x] Сборка `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
  - [x] Автоматические тесты: **23/23 PASSED (100%)**.
  - [x] Headless-рендеринг `render_ui.ps1 MimicView`: обновлены `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

# Tasks: EGM Brainstorm: History, Undo/Redo & Time-Travel Engine RFC (Сессия 54 — Выполнено)

- [x] Интерактивный брейншторм концепции подсистемы истории изменений (/egm-brainstorm):
  - [x] Проведен аудит требований: кольцевой стек на 30 шагов, охват холста и редакторов свойств, 20-минутный таймер в Runtime.
  - [x] Выполнен параллельный многолинзовый аудит (6 специализированных линз) через координатор `egm-synthesizer`.
  - [x] Локализован критический блокер: отсутствие `Id` в `WidgetConfig`, выработано решение по добавлению `Guid Id`.
  - [x] Спроектировано дифференциальное согласование (Reconciliation) ViewModels без разрыва подписок на телеметрию.
  - [x] Спроектирована выдвижная боковая шторка (Drawer 280px) таймлайна с прямым кликабельным переходом к шагу.
  - [x] Сформирован и опубликован RFC документ: `docs/designs/history_and_time_travel_engine.md`.
  - [x] Зарегистрирован в `docs/designs/SITEMAP.md`.

# Tasks: Change History, Undo/Redo & Time-Travel Engine Implementation (Сессия 55 — Выполнено)

- [x] Идентификация виджетов (Domain & Models):
  - [x] Добавлено уникальное свойство `public Guid Id { get; set; } = Guid.NewGuid();` в `WidgetConfig` (`HmiConfiguration.cs`).
  - [x] Проброшено свойство `public Guid Id => OriginalConfig?.Id ?? Guid.Empty;` в `WidgetViewModelBase.cs`.
  - [x] Обеспечена генерация свежего `clone.Id = Guid.NewGuid();` при клонировании/дублировании виджетов в `WidgetClipboard.cs` и `DashboardViewModel.DuplicateWidget`.
  - [x] Добавлен виртуальный метод `UpdateFromConfig(WidgetConfig newConfig)` в `WidgetViewModelBase.cs` с переопределениями во всех конкретных виджетах (`Pipe`, `Valve`, `Pump`, `Tank`, `ValueDisplay`).
- [x] Сервис истории и кольцевой буфер (Application Layer):
  - [x] Создана модель шага `HistoryStep` (`Models/History/HistoryStep.cs`) с заголовком, иконкой, снимком `DashboardConfig`, временной меткой и флагом `IsCurrent`.
  - [x] Создан интерфейс `IHistoryService` и реализация `HistoryService` (`Services/History/`) с кольцевым буфером FIFO емкостью 30 шагов (`Capacity = 30`).
  - [x] Реализовано ветвление истории (Truncate future steps upon new edit).
  - [x] Реализован 20-минутный таймер удержания истории при переключении в Runtime (`IsDesignMode = false`) с автоочисткой буфера при истечении 20 минут.
  - [x] Реализованы методы `Undo()`, `Redo()`, `JumpToStep(HistoryStep step)`, `RecordStep(title, iconKey, snapshot)`.
  - [x] Зарегистрирован `IHistoryService` как Transient-зависимость в `App.axaml.cs` для независимого владения каждым `DashboardViewModel`.
- [x] Дифференциальное согласование и защита от реентерабельности (Presentation Layer):
  - [x] В `DashboardViewModel.cs` реализован метод `RestoreSnapshot(DashboardConfig snapshot)`:
    - [x] In-place обновление координат и параметров существующих виджетов с совпадающим `Id` без пересоздания VM и без обрыва подписок на телеметрию.
    - [x] Корректное удаление и `Dispose()` исчезнувших виджетов.
    - [x] Создание и добавление новых восстановленных виджетов через фабрику `IWidgetFactory`.
    - [x] Автоматический пересчет связей труб через `ResolvePipeConnections()`.
  - [x] Внедрен флаг `_isReconciling` для подавления вторичной записи шагов истории при накате снимка.
  - [x] Внедрен таймер 400 мс (`_nudgeDebounceTimer`) в `DashboardPanel.cs` для объединения клавиатурных перемещений стрелками в единый атомарный шаг истории.
  - [x] Добавлены атомарные точки фиксации шагов: `OnPointerReleased` (перемещение, ресайз, редактирование вершин труб), врезка клапанов, соосная сборка узлов, удаление, добавление и сохранение в диалогах свойств.
- [x] Пользовательский интерфейс и эргономика (UI & Hotkeys):
  - [x] Разработана выдвижная боковая шторка `HistorySidePanel.axaml` / `HistoryPanelViewModel.cs` с интерактивным таймлайном, иконками, заголовками действий, временем, подсветкой активного шага и переходом к шагу в 1 клик.
  - [x] Добавлены кнопки `Undo` (↶), `Redo` (↷) и `История (N)` на тулбары в `DashboardView.axaml` и `MainWindow.axaml`.
  - [x] Настроены глобальные горячие клавиши: `Ctrl+Z` (Undo), `Ctrl+Y` (Redo), `Ctrl+Shift+Z` (Redo) в `DashboardPanel.cs` и `MainWindow.axaml`.
- [x] Автоматическое тестирование и верификация:
  - [x] В `AvaloniaApplication1.UIValidation/Program.cs` добавлен исчерпывающий блок **Test 24** (8 валидационных сценариев: генерация ID и дублирование, кольцевой буфер 30 шагов FIFO, Time-Travel Jump, ветвление истории, in-place reconciliation без разрыва телеметрии, reentrancy guard, 20-минутный Runtime таймер, UI команды панели).
  - [x] Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
  - [x] Все тесты пройдены: **24/24 PASSED (100%)**.
  - [x] Headless-рендеринг `render_ui.ps1 MimicView`: обновлены `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

# Tasks: Change History Hardening & Critical Review Fixes (Сессия 56 — Выполнено)

- [x] Устранение дефектов идентификации и мутации в редакторах свойств:
  - [x] В `WidgetEditorViewModel.ToWidgetConfig()` гарантировано сохранение `Id` и `GroupId` существующего виджета, предотвращая деградацию дифференциального сопоставления.
  - [x] В `DashboardViewModel.EditWidgetAsync` добавлена защитная синхронизация `result.Id` и `result.GroupId`.
  - [x] Внедрен рекурсивный метод `WidgetClipboard.AssignFreshIds` для обновления ID всех вложенных дочерних элементов `ContainerButton`.
- [x] Полноценная реализация `UpdateFromConfig` для всех типов виджетов:
  - [x] `CommandButtonViewModel`: обновление режима кнопки, меток, цветов, скруглений и перерисовка через `SyncVisual()`.
  - [x] `PilotLightViewModel`: обновление `TrueColor`, `FalseColor` и пересчет `UpdateState()`.
  - [x] `SliderViewModel`: свойства и обновление `MinValue`, `MaxValue`.
  - [x] `SetValueViewModel`: обновление `Format`, `MinValue`, `MaxValue`, `ValueColor`, `ValueFontSize` и пересчет `UpdateDisplayValue()`.
  - [x] `RealTimeTrendViewModel`: обновление `Format`, `MinY`, `MaxY`.
  - [x] `HeatExchangerWidgetViewModel`: обновление типа, цветов, фланцев, формата, вторичного источника и `UpdateDisplay()`.
  - [x] `ReactorWidgetViewModel`: обновление диапазонов, рубашки, цветов, источников мешалки/температуры и `UpdateLevel()`.
  - [x] `LevelSensorWidgetViewModel`: обновление типа датчика, единиц, формата, уставок `AlarmHigh`/`AlarmLow` и `UpdateState()`.
  - [x] `ContainerButtonViewModel`: обновление сетки, зума и дочерних конфигураций.
  - [x] `ValveWidgetViewModel`: строгая проверка `!string.IsNullOrEmpty(FeedbackSource?.Address)` и пересчет `UpdateState()`.
- [x] Восстановление Z-Index порядка слоев на мнемосхеме:
  - [x] В `DashboardViewModel.RestoreSnapshot` добавлен цикл упорядочивания `Widgets.Move` для точного совпадения порядка элементов со снимком при отмене/повторе `BringToFront`/`SendToBack`.
- [x] Атомарность фиксации врезки и защита горячих клавиш:
  - [x] В `DashboardPanel.cs` и `ReplacePipeWithSplit` устранена запись лишнего промежуточного шага при авто-врезке.
  - [x] В `DashboardPanel.OnKeyDown` сбрасывается таймер `_nudgeDebounceTimer` при нажатии `Ctrl+Z` / `Ctrl+Y`.
  - [x] В `DashboardViewModel.cs` методы `Undo()`, `Redo()`, `JumpToStep()` защищены от выполнения в Runtime (`IsDesignMode == false`).
  - [x] В `HistoryService.SetDesignMode(true)` восстанавливается базовый снимок при возврате в DesignMode после истечения таймаута.
- [x] Автоматическое тестирование:
  - [x] Разоблачен пустой assert в Test 24.5, фабрика виджетов переведена на локальный `mockCore`, проверка `!restoredValveVm.IsOpen` и `CurrentColor == "#00FF00"` сделана строгой.
  - [x] Добавлены сценарии 24.9 (ID & GroupId persistence), 24.10 (Z-order restoration), 24.11 (Runtime timeout baseline reset), 24.12 (Polymorphic `UpdateFromConfig`).
  - [x] Сборка `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
  - [x] Тесты: **24/24 PASSED (100%)**.
  - [x] Headless-рендеринг `render_ui.ps1 MimicView`: артефакты обновлены.

# Tasks: Industrial Multi-Pen RealTimeTrend Control (Сессия 57 — Выполнено)

- [x] EGM Brainstorm: Концепция и многолинзовый аудит промышленного тренд-контрола:
  - [x] Проведен сравнительный аудит требований: многоканальность (до 8 перьев), режимы Dual-Axis и Individual Scales, ступенчатая интерполяция Step для дискретных сигналов.
  - [x] Анализ нулевых аллокаций в `TrendLineControl.Render`: исключение `StreamGeometry`, устранение боксинга в `IEnumerable`, использование `RingBuffer<double>`.
  - [x] Спроектированы опциональные линии технологических границ: уставка SP, предупреждения (Warning H/L), аварии (Alarm HH/LL).
  - [x] Спроектирована табличная легенда с настраиваемыми колонками и адаптивным скрытием (Responsive Disclosure) при компактных размерах.
  - [x] Спроектирован интерактивный визир (Crosshair) с тултипом значений.
  - [x] Сформирован концептуальный документ: `concepts_brief.md` и `docs/designs/industrial_multi_pen_real_time_trend.md`.
  - [x] Зарегистрирован в `docs/designs/SITEMAP.md`.
- [x] Практическая реализация и интеграция (/boost):
  - [x] Создание моделей `TrendPenConfig` и расширение `RealTimeTrendConfig` с обратной совместимостью (`EnsureDefaultPen`).
  - [x] Разработка кольцевого буфера `RingBuffer<T>` с нулевыми аллокациями на push и O(1) чтением по индексу.
  - [x] Разработка `TrendPenViewModel` и переработка `RealTimeTrendViewModel` (квантование времени, пауза, визир, двойные шкалы, адаптивное скрытие легенды).
  - [x] Модернизация `TrendLineControl` (отрисовка кривых через `context.DrawLine` с кэшем `Pen`, Step/Linear интерполяция, линии SP/Warning/Alarm, интерактивный визир Crosshair).
  - [x] Обновление XAML разметки в `DashboardView.axaml` (двойные шкалы Y, временная ось X, карточка среза визира, сворачиваемая таблица легенды).
  - [x] Интеграция редактора перьев и настроек тренда в `WidgetEditorViewModel` и `WidgetEditorWindow.axaml`.
  - [x] Автоматизированное тестирование в `AvaloniaApplication1.UIValidation` (Блок Test 25: 9 сценариев проверки).
  - [x] Сборка решения: **0 ошибок, 0 предупреждений**, валидация **25/25 PASSED**, артефакты рендера `ui_preview.png` и `ui_tree.json` актуализированы.

# Tasks: RealTimeTrend Critical Review & Architecture Hardening (Сессия 58 — Выполнено)

- [x] Интеграция TagManager в редактор перьев (Requirement 6):
  - [x] Добавить кнопку `🏷️ Выбрать тег...` (`BrowsePenTagCommand`) и выпадающий список `AvailableTags` для перьев в `WidgetEditorWindow.axaml`.
  - [x] Добавить выпадающий список `AvailableConnections` для перьев.
  - [x] Реализовать `TrendPenEditModel.ApplyTag(TagDefinition)` и свойства `SelectedPenTag` в `WidgetEditorViewModel.cs`.
- [x] Поддержка тегов только по `TagId` и устранение утечки подписок в `TrendPenViewModel`:
  - [x] Автоматическое разрешение `ConnId` и `Address` из `DataService.TagManager`.
  - [x] Подписка на `SnapshotUpdates` для отслеживания ручных переопределений и словаря тегов.
  - [x] Замена накопления в `_disposables` на `SerialDisposable _subscriptionDisposable`.
- [x] Устранение зависания отрисовки и точность масштабирования в `TrendLineControl`:
  - [x] Добавить `SampleTickProperty`, `ScalingModeProperty`, `RightMinYProperty`, `RightMaxYProperty`.
  - [x] Реализовать `GetPenRange(ITrendPenRenderData)` с корректным масштабированием Left и Right перьев.
  - [x] Предотвратить ложный показ пороговых линий на границах при выходе за пределы шкалы.
  - [x] Привязать визир и маркеры пересечений к дискретной координате `snappedX`.
- [x] Динамическая временная ось `HH:mm:ss` и расширенная таблица легенды:
  - [x] Реализовать обновление меток `HH:mm:ss` по реальному времени в `UpdateTimeLabels()`.
  - [x] Добавить отображение `MinFormatted` и `MaxFormatted` в легенду `DashboardView.axaml`.
  - [x] Привязать видимость колонок легенды к `ShowLegendLatestValue`, `ShowLegendMinMax`, `ShowLegendUnits`.
- [x] Структурный итератор `RingBuffer<T>.Enumerator` с нулевыми аллокациями.
- [x] Автоматизированное тестирование:
  - [x] Добавить тесты прямого рендеринга `Render(DrawingContext)` через `DrawingGroup`, TagManager выборки и структурного итератора в Test 25.
  - [x] Сборка: **0 ошибок, 0 предупреждений**.
  - [x] Тесты: **25/25 PASSED (100%)**.
  - [x] Headless-рендеринг `render_ui.ps1 MimicView`: артефакты актуализированы.

# Tasks: Universal Industrial ToggleSwitch (Pill, Rocker, Lever) & Dual-Orientation (Сессия 46 — Выполнено)

- [x] Конфигурация и модели (`Models/Config/HmiConfiguration.cs`, `ConnectionType.cs`):
  - [x] Добавлены `SwitchStyles` (`Pill`, `Rocker`, `Lever`) и `SwitchOrientations` (`Horizontal`, `Vertical`)
  - [x] В `CommandButtonConfig` добавлены свойства `SwitchStyle` (по умолчанию `"Pill"`) и `Orientation` (по умолчанию `"Horizontal"`), автоинициализация `Type = "CommandButton"`
- [x] Логика и состояние виджета (`ViewModels/CommandButtonViewModel.cs`):
  - [x] Реактивные свойства `SwitchStyle`, `Orientation`, флаги стилей `IsPillStyle`, `IsRockerStyle`, `IsLeverStyle`, ориентации `IsVertical`, `IsHorizontal`
  - [x] Кэшированные кисти для нулевых аллокаций в UI: `ButtonBackground`, `BrushOn`, `BrushOff`, `OnLabelBrush`, `OffLabelBrush`, `TrackBackground`, `TrackBorderBrush`, `ActiveShoulderBg`, `InactiveShoulderBg`
  - [x] Обновлена логика `ExecuteCommandAsync` и обработчик телеметрии `OnTagValueUpdated`
- [x] Векторный рендеринг в `Views/DashboardView.axaml`:
  - [x] Стиль Pill: скругленный трек с круглым бегунком (Thumb) и центрированным цветным акцентом
  - [x] Стиль Rocker: промышленная двухплечевая клавиша с рельефными плечами, центральным разделителем и индикаторными полосками
  - [x] Стиль Lever: круглая гайка-основание, внутренний колодец и перекидной шток с углом наклона ±25° с металлическим набалдашником
  - [x] Поддержка горизонтальной (слева направо) и вертикальной (снизу вверх) ориентаций для всех 3 стилей
  - [x] Автомасштабирование через `Viewbox` и полноразмерный сенсорный хитбокс
- [x] Интеграция в Редактор виджетов (`Views/WidgetEditorWindow.axaml` & `ViewModels/WidgetEditorViewModel.cs`):
  - [x] Динамическое отображение секции «Параметры переключателя (ToggleSwitch)» при выборе режима `ToggleSwitch`
  - [x] Селекторы ComboBox для выбора стиля (`AvailableSwitchStyles`) и ориентации (`AvailableOrientations`)
  - [x] Двусторонняя синхронизация при загрузке и сохранении конфигурации `ToWidgetConfig()`
- [x] Тестирование и верификация:
  - [x] Разработан комплексный тест №21 в `AvaloniaApplication1.UIValidation/Program.cs` для проверки всех 6 комбинаций, переключения команд, телеметрии и редактора
  - [x] 21/21 тестов пройдено успешно (ALL AUTOMATED VALIDATIONS PASSED)
  - [x] Сборка `dotnet build AvaloniaApplication1/AvaloniaApplication1.csproj -c Debug --nologo` завершена с 0 ошибок и 0 предупреждений

# Tasks: Code Review Audit & Robustness Hardening (Сессия 47 — Выполнено)

- [x] Безопасность и подтверждение операций (ISA-101 / Concepts Brief Requirement 3):
  - [x] Добавлено свойство `RequireConfirmation` в `CommandButtonConfig`
  - [x] Интеграция модального диалога подтверждения `DialogService.ShowConfirmAsync` перед переключением состояния в `ExecuteCommandAsync`
  - [x] Поддержка чекбокса подтверждения в `WidgetEditorWindow.axaml` и сохранение в `WidgetEditorViewModel`
- [x] Устойчивость к граничным условиям разметки в `DashboardView.axaml`:
  - [x] Изолирован опциональный заголовок `Title` в отдельную строку Grid (`RowDefinitions="Auto,*"`) для предотвращения перекрытия переключателя
  - [x] Устранены жестко заданные `Width="124"` / `Height="124"`, вызывающие обрезку длинных меток (напр. "ВКЛЮЧЕНО" / "ВЫКЛЮЧЕНО")
  - [x] Добавлен `TextTrimming="CharacterEllipsis"` и отступы плеч в клавишном стиле `Rocker`
- [x] Надежность вьюмодели и fallback:
  - [x] Безопасный фоллбэк на стиль `Pill` при некорректных или пустых значениях `SwitchStyle`
  - [x] Регистронезависимое распознавание `ButtonMode` и стилей (`StringComparison.OrdinalIgnoreCase`)
  - [x] Сохранение `Icon`, `ShowIconOnly`, `CornerRadius` при редактировании в `WidgetEditorViewModel`
- [x] Расширенное тестирование в `UIValidation/Program.cs`:
  - [x] Проверка блокировки отправки команды при отмене оператором в диалоге подтверждения
  - [x] Проверка успешной отправки команды при подтверждении
  - [x] Проверка безопасного отката на стиль Pill при неизвестном стиле и нечувствительности к регистру
  - [x] 21/21 тестов пройдено успешно, 0 предупреждений, 0 ошибок

# Tasks: TagPicker UX Optimization, Multi-Column Sorting, Express Filtering & Secondary Valve Tags (Сессия 48 — Выполнено)

- [x] Окно выбора тегов TagPicker (`Views/TagPickerWindow.axaml` и `ViewModels/TagPickerViewModel.cs`):
  - [x] Интерактивная сортировка по клику на заголовки колонок: TagId, Наименование, Драйвер/Подключение, Адрес, Тип данных, Ед. изм.
  - [x] Отображение маркеров направления сортировки (▲ / ▼) в заголовках активных колонок
  - [x] Экспресс-фильтрация: комбинированный текстовый поиск `SearchText` + фильтр по подключению/драйверу (`AvailableConnectionsFilter`, `SelectedConnectionFilter`) + фильтр по типу данных (`AvailableDataTypesFilter`, `SelectedDataTypeFilter`)
  - [x] Поддержка предфильтрации через конструктор `targetDataType` (автоматический выбор фильтра при вызове для дискретных/специфичных сигналов)
  - [x] Навигация с клавиатуры: подтверждение по клавише Enter, отмена по Esc, переход из поисковой строки в список по стрелке Down, возврат по Up
  - [x] Исправлена раскладка колонок: гибкая ширина `*` отдана наименованию тега вместо масштаба, предотвращена обрезка длинных имен
  - [x] Кнопка «✕ Сброс» (`ResetFiltersCommand`) и отображение плейсхолдера при пустом результате поиска (`HasNoTags`)
  - [x] Поиск по типу данных в поисковой строке
  - [x] Устранено предупреждение компилятора MVVMTK0034 при переключении колонок сортировки
- [x] Редактор свойств виджетов (`Views/WidgetEditorWindow.axaml` и `ViewModels/WidgetEditorViewModel.cs`):
  - [x] Алфавитная сортировка выпадающего списка `AvailableTags` по `TagId` / `Name`
  - [x] Кнопки вызова браузера тегов «🏷️ Выбрать...» для концевиков клапанов SQH (Feedback), SQL (ClosedFeedback) и тега режима ModeSource
  - [x] Команды `BrowseFeedbackTagCommand` / `PickFeedbackTagCommand`, `BrowseClosedFeedbackTagCommand` / `PickClosedFeedbackTagCommand`, `BrowseModeTagCommand` / `PickModeTagCommand`
  - [x] Автоматическое добавление неизвестных подключений в `AvailableConnections` при выборе тега из базы
  - [x] Автоматическая предфильтрация `targetDataType="Bool"` для дискретных кнопочных виджетов и отсечных клапанов
- [x] Автоматическое тестирование и верификация:
  - [x] Разработан комплексный автотест (Тест 22) в `AvaloniaApplication1.UIValidation/Program.cs`
  - [x] Проверка сортировки по всем колонкам в обоих направлениях (Asc/Desc)
  - [x] Проверка сквозной фильтрации (поиск + драйвер + тип) и сброса фильтров через `ResetFiltersCommand`
  - [x] Проверка предварительной фильтрации конструктора (`targetDataType="Bool"`)
  - [x] Проверка выбора вторичных тегов клапана и сохранения конфигурации
  - [x] Проверка вызова `BrowseTagsCommand` для дискретных кнопок
  - [x] Успешное прохождение всех автотестов (22/22 PASS)
  - [x] Сборка проекта без ошибок и предупреждений (0 ошибок, 0 предупреждений)

# Tasks: TagManager & TagPicker Window Exit & Column Sorting (Сессия 49 — Выполнено)

- [x] Выход / закрытие окна базы тегов (`TagManagerWindow`):
  - [x] Добавлена кнопка «✕ Закрыть» в верхнем заголовке (Row 0)
  - [x] Добавлена кнопка «🚪 Выход» на панели инструментов (Row 1)
  - [x] Добавлена кнопка «Закрыть (Esc)» в статусном футере (Row 4)
  - [x] Реализовано закрытие по горячей клавише `Escape` в `TagManagerWindow.axaml.cs`
  - [x] Добавлена команда `CloseCommand` в `TagManagerViewModel` и вызов `CloseAction?.Invoke()`
- [x] Интерактивная сортировка по колонкам в базе тегов (`TagManagerWindow` / `TagManagerViewModel`):
  - [x] Интерактивные кнопки заголовков в разметке таблицы с `Classes="header-btn"` и индикаторами `▲`/`▼`
  - [x] Сортировка по столбцам: TagId, Наименование, Драйвер, Адрес, Тип данных, Ед. изм., Масштаб (Y), Апертура, Текущее (Live), Качество, Время
  - [x] Автоматическое переключение направления Ascending/Descending при повторном клике
  - [x] Привязка `SortCommand` и обработчик кликов `OnHeaderClick`
- [x] Доработка окна выбора тега (`TagPickerWindow` / `TagPickerViewModel`):
  - [x] Добавлена кнопка «✕ Закрыть» в заголовок окна
  - [x] Добавлена сортировка по колонке «Масштаб Y» (`ScalingHeader`, `Scaling`)
  - [x] Исправлены стили `Button.header-btn` с корректными псевдоклассами `:pointerover` и `:pressed` через шаблон `ContentPresenter`
  - [x] Установлен `IsHitTestVisible="False"` на дочерние `TextBlock` заголовков и добавлен `OnHeaderClick`
- [x] Автоматическое тестирование:
  - [x] Обновлён Тест 20 в `UIValidation`: проверка сортировки по `Name`, `TagId`, стрелок индикации и вызова `CloseCommand`
  - [x] Обновлён Тест 22 в `UIValidation`: проверка сортировки по колонке `Scaling`
  - [x] Все 22 автотеста успешно пройдены (22/22 PASS)
  - [x] Headless-рендеры `TagManagerWindow` и `TagPickerWindow` выполнены без замечаний

# Tasks: MCP Ecosystem Analysis & Multi-Agent Portable Harness (Сессия 59 — Выполнено)

- [x] Глубокий анализ экосистемы MCP-серверов для Avalonia 12 и .NET 10:
  - [x] Анализ Avalonia UI серверов (`avalonia_devtools`, `XamlMcp`, `DilettoLabs.AvaloniaUI.MCP`).
  - [x] Анализ семантических Roslyn серверов (`RoslynMcpServer`, `roslyncodelens.mcp`, `AmazingMCP` с ILSpy декомпиляцией).
  - [x] Анализ CLR диагностики и памяти (`dotnet-dump`, `dotnet-gcdump`, `frankbolero/dotnet-dump-mcp`, `mcp-dotnet-diagnostics`).
  - [x] Анализ официального .NET SDK `modelcontextprotocol/csharp-sdk` для создания in-app SCADA MCP bridge.
- [x] Проектирование и внедрение переносимого MCP-обвеса (Portable Harness) в репозиторий Git:
  - [x] Создание проектного манифеста .NET инструментов `.config/dotnet-tools.json` (версионирование `dotnet-dump`, `dotnet-gcdump`, `microsoft.aitools.binlogmcp`).
  - [x] Создание единых проектных конфигураций MCP для IDE/агентов: `.vscode/mcp.json` и `.cursor/mcp.json`.
  - [x] Разработка скрипта автоматического восстановления и синхронизации `scripts/setup_mcp.ps1`.
  - [x] Актуализация регламента и правил самозапуска агентов в `AGENTS.md` и `GEMINI.md`.
  - [x] Верификация: `dotnet tool restore`, чистая сборка решения (0 ошибок, 0 предупреждений), успешный прогон всех 25 тестов UIValidation (100% PASS).

# Tasks: Deployment of 5 Debug & Diagnostics MCP Solutions (Сессия 60 — Выполнено)

- [x] Развертывание всех 5 решений отладочного обвеса (.NET 10 / Avalonia 12 / In-App SCADA):
  - [x] Решение 1 (UI & Документация): Подключение официального HTTP MCP сервера `avalonia-docs` (`https://docs-mcp.avaloniaui.net/mcp`) в `.vscode/mcp.json` и `.cursor/mcp.json` + связка с Tier 1 (`scripts/render_ui.ps1`) и Tier 2 (`XamlMcp`).
  - [x] Решение 2 (Сборка и диагностика XAMLIL): Закрепление `microsoft.aitools.binlogmcp` (3.0.5) в манифесте `.config/dotnet-tools.json` и конфигах MCP (`binlog-mcp`).
  - [x] Решение 3 (Семантический анализ C#): Интеграция `sharplensmcp` (1.6.4) как локального CLI инструмента и Stdio MCP сервера (`sharplens`).
  - [x] Решение 4 (Декомпиляция и исследование API Avalonia 12 / .NET 10): Интеграция `ilspycmd` (8.2.0.7535) в `.config/dotnet-tools.json`.
  - [x] Решение 5 (Диагностика памяти 24/7): Интеграция `dotnet-dump` и `dotnet-gcdump` + разработка скрипта экспресс-анализа кучи `scripts/diag_memory.ps1`.
  - [x] Решение 6 (In-App SCADA Debug Bridge):
    - [x] Разработка `ScadaDebugBridge.cs` в `AvaloniaApplication1/Services/Debug/` под `#if DEBUG`.
    - [x] Реализация MCP JSON-RPC 2.0 сервера на эндпоинте `/mcp` с поддержкой методов: `initialize`, `tools/list`, `tools/call`.
    - [x] Реализация инструментов: `scada_get_status`, `scada_get_tags`, `scada_set_tag`, `scada_clear_override`, `scada_toggle_design_mode`.
    - [x] Реализация параллельного легковесного REST API: `/api/status`, `/api/tags`, `/api/tag/override`, `/api/tag/clear`, `/api/design-mode`.
    - [x] Разработка Stdio-прокси скрипта `scripts/scada_mcp.ps1` для подключения любых MCP-клиентов.
    - [x] Интеграция старта моста в `App.axaml.cs` при запуске приложения.
- [x] Автоматическое тестирование и верификация:
  - [x] Разработан автоматический тест (Тест 28) в `AvaloniaApplication1.UIValidation/Program.cs`.
  - [x] Проверка старта моста, вызовов `/api/status`, MCP `tools/list`, `scada_set_tag`, `scada_clear_override`, `scada_toggle_design_mode`.
  - [x] Все 28 автотестов успешно пройдены (28/28 PASS, 100%).
  - [x] Выполнен headless-рендер `scripts/render_ui.ps1 MimicView` с сохранением `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.
  - [x] Сборка решения `AvaloniaApplication1.sln` — 0 ошибок, 0 предупреждений.

# Tasks: Код-ревью ScadaDebugBridge / MCP-обвес (Сессия 61 — Выполнено)

- [x] Проведено код-ревью staged-изменений сессий 59–60 (`docs/code_review_2026-12-03.md`).
- [x] Проверены сборки Debug (0/0) и Release (CS0234), прогон UIValidation (28/28), DI-поведение `Lazy<T>`.
- [x] Зафиксированы 1 Blocker, 7 High, 7 Medium, 4 Low замечания.
- [ ] Исправление P0-находок (C1, H1, H2, H4) — ожидает решения владельца.

# Tasks: Подключение MCP-обвеса к Kimi Work (Сессия 62 — Выполнено)

- [x] Изучены проектные MCP-конфиги (`.vscode/mcp.json`, `.cursor/mcp.json`) и окружение машины.
- [x] Обойдён сбой `dotnet tool restore` (path1=null, урезанное окружение): пакеты `binlog-mcp` 3.0.5 и `sharplens` 1.6.4 развёрнуты вручную из nuget.org.
- [x] Smoke-тесты: `Microsoft.AITools.BinlogMcp.dll`, `SharpLensMcp.dll`, `XamlMcp.Server.dll` стартуют как MCP stdio-серверы.
- [x] Созданы, провалидированы (0 ошибок) и зарегистрированы плагины: `avalonia-docs`, `binlog-mcp`, `sharplens`, `scada-bridge`, `xamlmcp`.
- [x] Импортный конфиг сохранён: `scripts/kimi-mcp-import.json`.
- [ ] Пользователь: установить плагины кнопкой ＋ на вкладке Personal в Kimi.

# Tasks: Оценка проекта и код-ревью (Сессия 63 — Выполнено)

- [x] Сборка Debug (0/0) и Release (CS0234), прогон UIValidation (28/28 PASS).
- [x] Проверка статуса 19 находок ревью 03.12 — все актуальны, исправлений нет.
- [x] Новые находки N1–N7 (God Object DashboardPanel, аллокации в Render, Service Locator, репо-гигиена).
- [x] Отчёт сохранён: `docs/code_review_2026-12-08.md`.
- [ ] P0: C1 (Release), H1 (auth/CORS), H2 (IsDesignMode), H4 (запись в ПЛК) — ожидают решения владельца.
- [ ] Пользователь: нажать «Update» для плагинов binlog-mcp/sharplens/xamlmcp (новое env).

# Tasks — Проверка и настройка окружения

- [x] Восстановить зависимости и локальные .NET-инструменты, проверить Debug и UIValidation.
- [x] Обновить конфигурации XamlMcp и проверить инициализацию локальных MCP-серверов.
- [ ] Устранить CS0234 в Release-конфигурации UIValidation.
- [ ] Обновить экспорт истории для текущего чата Codex.


# Tasks: Исправление P0-находок код-ревью (Сессия 64 — Выполнено)

- [x] C1: изолировать Test 28 под `#if DEBUG` и устранить CS0234 в Release.
- [x] H1: удалить `Access-Control-Allow-Origin: *`, добавить `X-Debug-Token`, обновить stdio-прокси и проверку HTTP 401.
- [x] H2: изменять `IsDesignMode` только через UI-диспетчер с подтверждением применения до ответа.
- [x] H4: отключить запись в ПЛК из MCP/REST по умолчанию; сохранить прежнее поведение операторского UI через `writeToPlc = true`.
- [x] Расширить Test 28 проверками аутентификации и безопасного `scada_set_tag`; устранить взаимоблокировку ожидания в тесте.
- [x] Debug: 0 ошибок, 0 предупреждений; Release: 0 ошибок, 0 предупреждений; UIValidation: 28/28 PASS.
- [ ] P1: H3, H5–H7, N1–N2 и остальной технический долг из `docs/code_review_2026-12-08.md`.


# Tasks: Полное закрытие код-ревью (Сессия 65 — Выполнено)

- [x] P0: C1, H1, H2, H4 — Release, auth/CORS, UI dispatcher и безопасная запись в ПЛК.
- [x] P1: H3, H5, H6, H7 — DI debug bridge, Debug-only XamlMcp, удаление конфликтного ReactiveUI, портируемый MCP-обвес.
- [x] P2: M1–M7 и L1–L4 — JSON-RPC, синхронизация Subject, лимит запроса, lifecycle, валидация, тесты, скрипты и мелкие замечания.
- [x] N1: разделить `DashboardPanel`, устранить дублирование, добавить кэш точек и коалесцирование pointer move.
- [x] N2: убрать аллокации в `Render` у `ValveControl` и `PipeControl` через кэшированные модели.
- [x] N3: удалить глобальный Service Locator и реализовать асинхронный shutdown с освобождением DI.
- [x] N4: синхронизировать `_unifiedTagStream` и освобождать Subject.
- [x] N5: исключить генерируемые артефакты, логи, дампы, копию проекта и сырой transcript из Git.
- [x] N6: разделить монолит UIValidation на отдельные файлы тестов и устранить межтестовые зависимости.
- [x] N7: внедрить файловый `IApplicationLogger`, удалить production `Console.WriteLine`, добавить Test 29.
- [x] Проверить Debug solution: **0 ошибок, 0 предупреждений**.
- [x] Проверить Release solution: **0 ошибок, 0 предупреждений**.
- [x] UIValidation Debug: **29/29 PASS**; Release: **28/28 PASS**.
- [x] Выполнить и визуально проверить headless-рендер `MimicView`.
- [x] Запустить desktop через `dotnet run`, проверить главное окно и штатно закрыть без оставшихся процессов.
- [x] Обновить оба отчёта ревью, журнал разработки, трекер и историю чата.
- [ ] Создать коммит — отдельное действие по запросу владельца.

# Tasks: Перенос нативной Колонны 23Б в runtime SCADA (Сессия 66 — Выполнено)

- [x] Скопировать нативный HMI в ignored-референсы и составить карту экранов, тегов и логики.
- [x] Сопоставить нативные контролы с существующими runtime-виджетами без создания отдельного приложения.
- [x] Сгенерировать `config_kolonna23b.json`: 161 тег и 151 элемент мнемосхемы.
- [x] Добавить универсальные `StaticText` для ValueDisplay и `ShowValue` для Tank, включая редактор свойств.
- [x] Исправить шаблон `WidgetChrome`, восстановив отображение содержимого значений, ёмкостей и насосов.
- [x] Добавить Test 37 и визуальные проверки состава мнемосхемы.
- [x] Проверить Debug и Release solution: **0 ошибок, 0 предупреждений**.
- [x] UIValidation Debug: **37/37 PASS**; Release: **36/36 PASS**.
- [x] Выполнить и визуально проверить headless-рендер Колонны 23Б.
- [x] Проверить живой запуск с изолированной конфигурацией и реальный Modbus TCP `192.168.140.77:502`: подключение и живые значения подтверждены.
- [x] Проверить штатное завершение приложения и освобождение сервисов.
- [x] Обновить журнал разработки и трекер задач.


# Tasks: Уточнение мнемосхемы Колонны 23Б (Сессия 67 — Выполнено)

- [x] Установить мнемосхему стартовым экраном проекта Колонны и задать размер содержимого 1805×1121 без изменения общих настроек других проектов.
- [x] Поддержать индивидуальные `PixelWidth`/`PixelHeight` во ViewModel, Canvas, hit-test, selection overlay и ручном resize.
- [x] Расширить проект до 154 элементов: добавить 3 `StatePanel`, включая синюю панель, красную рамку и ПИД-статус по `xCubeAutoStart`.
- [x] Уточнить NativeRegulator, подписи и активные состояния трёх регуляторов.
- [x] Добавить `TankConfig.FillColor`, металлические шкалы и синее заполнение; исправить высоту узких Gauge 29а/29б.
- [x] Приблизить Compact Pump и NativeValueBlock к оригиналу, устранить обрезку значений и единиц измерения.
- [x] Обновить генератор конфигурации, Test 37 и визуальные проверки.
- [x] Проверить Debug solution: **0 ошибок, 0 предупреждений**; UIValidation: **37/37 PASS**.
- [x] Проверить Release solution: **0 ошибок, 0 предупреждений**; UIValidation: **36/36 PASS**.
- [x] Выполнить и визуально проверить финальный headless-рендер 1805×1121.
- [x] Проверить живой запуск с реальными значениями ПЛК и изолированным конфигом; остановить процесс и удалить временные файлы.
- [x] Обновить журнал разработки и трекер задач.


# Tasks: Точные runtime-виджеты Колонны 23Б (Сессия 68 — Выполнено)

- [x] Сравнить текущий рендер с нативным HMI и выявить структурные ограничения существующих виджетов.
- [x] Добавить универсальный `Vessel` с корпусами, днищами, крышками, поворотом, фланцами и текстом.
- [x] Добавить `NativeChrome` и настройки геометрии `WidgetChrome` без изменения стандартных проектов.
- [x] Уточнить NativeValueBlock, Circular/Gauge, конические днища и металлические градиенты.
- [x] Добавить NativeHorizontal Pump и 11 стрелок `EndFitting=Arrow`.
- [x] Исправить обрезку плашек частоты/тока насосов, сохранив координаты корпусов.
- [x] Обновить генератор конфигурации и Test 37: 161 тег, 154 элемента, 19 Vessel.
- [x] Проверить Debug solution: **0 ошибок, 0 предупреждений**; UIValidation: **37/37 PASS**.
- [x] Проверить Release solution: **0 ошибок, 0 предупреждений**; UIValidation: **36/36 PASS**.
- [x] Выполнить и визуально проверить финальные Debug/Release-рендеры 1805×1121.
- [x] Проверить живой Release-запуск с изолированной конфигурацией; остановить процесс и удалить временные файлы.
- [x] Обновить журнал разработки и трекер задач.

### Подгонка клапанов Колонны 23Б

- [x] Сверить четыре клапана с исходной мнемосхемой и выровнять стыки с трубами.
- [x] Воспроизвести мембранные приводы, показания открытия и подпись TV23Б.
- [x] Проверить результат на headless-рендере и выполнить UIValidation (37/37).

- [x] 12.12.2026 — Сравнить сборку рабочей копии и 370123b, проверить UIValidation на 370123b.

- [x] Оценить объём переноса Dashboard в WebView.

- [x] Оценить минимальные изменения для ускорения отладки UI.

- [x] Быстрый рендер, выбор контрола, компактная диагностика, свежесть снимков и Diff (ca80474).

- [x] Каталог HMI Component Studio, три темы, состояния и размеры, выбор образца.

- [x] Оценить применимость решений FreeSCADA.Avalonia.

- [x] Сравнить оригинальный FreeSCADA2 с портом Avalonia.

## 13.12.2026 — план развития редактора по итогам сравнения FreeSCADA

- [x] 1. Безопасная запись JSON. При сбое сохраняются предыдущий файл и путь. Ошибка чтения не вызывает запись шаблона.
- [x] 2. Расширение UI-тестов. Проверен клик сохранения при ошибке. Проверены перетаскивание, изменение размера, Undo/Redo и повторное открытие сцены.
- [x] 3. Пространственный индекс. Сверен результат поиска рамкой с полным перебором при перемещении и удалении.
- [x] 4. Дескрипторы виджетов. Единое описание типа, фабрики и редактируемых свойств.
- [x] 5. Генератор редактора свойств. Ввод, валидация и отмена правок по дескриптору.
- [x] 6. Система инструментов. Выбор, перемещение, масштаб и рисование. Отмена рисования через Esc.
- [x] 7. Графические примитивы. Прямоугольник, эллипс, текст, ломаная и полигон с сохранением геометрии.
- [x] 8. Динамические действия. Привязки к тегам, предпросмотр и освобождение подписок.
- [x] 9. Виртуализация Canvas. В режиме исполнения от 128 виджетов. Проверены прокрутка, масштаб, связь со скрытой трубой и выделения памяти UI-потока.
- [x] 10. Конструктор составных виджетов. Параметры, библиотека, повторное использование и загрузка из JSON.

- [x] Провести аудит интерфейса оператора и инженера, подготовить критерии приёмки.

- [x] Исправить цвета и доступ к нижним полям свойств виджетов при масштабе 85%.

- [x] Палитра цветов в панели «Графика»

## Аудит HMI от 13.12.2026
- [x] Опубликовать [план из 28 шагов](ui_roadmap.md) и аудит (d48656d).
- [x] 01. Проверить источник аварий и различать отсутствие данных и нулевое число аварий.

- [x] 02. Журнал аварий, квитирование, приоритеты, фильтры и навигация.
- [x] 03. Состояние отправки команды, ответ драйвера, подтверждение тегом и обработка отказов.
- [x] 04. Качество значений и разрывы трендов
- [x] 05. Контроль несохранённых изменений
- [x] 06. Черновики и резервные версии
- [x] 07. Диагностика выхода за границы и перекрытий
- [x] 08. Адаптивная шапка и компактные команды
- [x] 09. Ресурсы тем и стили окон
- [x] 10. Плотность интерфейса и доступность
- [x] 11. Оболочка оператора
- [x] 12. Оболочка редактора
- [x] 13. Дерево и слои
- [x] 14. Единый инспектор свойств
- [x] 15. Групповая правка и копирование оформления
- [x] 16. Навигация и инструменты схемы
- [x] 17. Библиотека и импорт SVG
- [x] 18. Менеджер тегов
- [x] 19. Индекс использования и замена тегов
- [x] 20. Проверка перед запуском
- [x] 21. Стартовая страница и шаблоны
- [x] 22. Пакеты и сравнение проектов
- [x] 23. Команды, клавиши и рабочие пространства
- [x] 24. Роли и журнал действий
- [x] 25. Диагностика и уведомления
- [x] 26. Контекст и подключение моделей
- [x] 27. Предпросмотр и применение предложений
- [x] 28. Сквозная приёмка и отчёт

- [x] Компактная шапка и меню, панели управления без двойной рамки, цвет и размеры отсечного клапана.

- [x] Системные кнопки главного окна в редакторе, рамка и ширина панелей контролов.

- [x] Скрыт системный заголовок в режиме исполнения.

- [x] Системные инструменты для Windows, Linux и macOS.

- [x] Наведение и привязка курсора тренда по времени.

- [x] Сверить и обновить [сведения об инструментах и MCP](tooling.md) после изменений предпросмотра.

- [x] Исправить команды запуска XamlMcp в VS Code и Cursor и прочитать живое дерево контролов.

- [x] Выровнять четыре клапана Колонны 23Б, вернуть плашки над приводами и исправить толщину и отводы труб. Подтверждено снимком XamlMcp.

- [x] Устранить зазоры нижних труб Колонны 23Б и сверить стыки на живом снимке XamlMcp.
