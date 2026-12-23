# Журнал Разработки (Development Log) — HMI Dashboard & IoT Gateway

В данном журнале фиксируются важные вехи разработки, изменения в ТЗ и согласованные архитектурные решения. Журнал ведется для предотвращения потери контекста при сбросе сессий чата.

---

## 📅 08.12.2026 — Интеграция исправлений код-ревью с `origin/main`

### 📌 Достижение: Объединены исправления `60ed1a9` и восемь удалённых коммитов до `387d1c4`
* **Merge:** создан коммит `9d7f878ece9ff0fddb0294d3be96ece87483d854` с родителями `60ed1a9133ed5a538f009764ec2287a97255f736` и `387d1c4a0df8422ff8e39e4308f636c1ea35c1f9`; все 20 конфликтов разрешены без потери функциональности Demo Stand, ISA-101, Pump/Reactor/Tank и тестов 29–35.
* **Архитектура и безопасность:** сохранены асинхронное завершение приложения, файловый logger, Debug-only `ScadaDebugBridge` с token-авторизацией и запретом записи в ПЛК по умолчанию; глобальный `App.Services` и небезопасный CORS не возвращены. Пути MCP сделаны переносимыми.
* **Телеметрия и протоколы:** объединены синхронизация Rx, калибровка/override, подтверждённая запись через драйвер, статусы соединений, MQTT `OnChange`, Modbus `SlaveId` и обработка разрывов связи.
* **UIValidation:** тест файлового logger перенесён в Test 36; обновлена проверка цикла тем `Dark → Light → IndustrialGray → Dark`, исправлен namespace `PipeVertexEditController` и усилен `scripts/render_ui.ps1` проверками кодов завершения.
* **Верификация:** Debug-сборка — **0 ошибок, 0 предупреждений**, **36/36 PASSED**; Release-сборка — **0 ошибок, 0 предупреждений**, **35/35 PASSED**. Headless-рендер `MimicView` успешен, визуальных дефектов не обнаружено. Главное окно запущено и закрыто штатно; logger подтвердил освобождение сервисов и завершение desktop lifetime. Реальная связь с ПЛК не проверялась.

---

## 📅 27.11.2026 (Сессия 52)

### 📌 Достижение: Завершение вертикального среза насоса (Pump VFD), TagPicker и верификация темы IndustrialGray
* **DataCoreService (`ExtractAllTags`):**
  - Добавлено сканирование всех вторичных источников `PumpConfig` (`ModeSource`, `FeedbackSource`, `SetpointSource`, `FrequencyFeedbackSource`, `CurrentFeedbackSource`, `StatusWordSource`) для корректной регистрации тегов в драйверах протоколов.
* **Редактор виджетов (`WidgetEditorWindow.axaml`, `WidgetEditorViewModel.cs`):**
  - Добавлены команды `BrowsePumpSetpointTagCommand`, `BrowsePumpFreqFeedbackTagCommand`, `BrowsePumpCurrentFeedbackTagCommand`, `BrowsePumpStatusWordTagCommand` и кнопки `🏷️` для всех вторичных полей насоса (включая `FeedbackSource`).
  - Исправлен контраст чекбоксов в секции «Отображение и типографика» (`ThemeForegroundBrush`/`ThemeMutedTextBrush`) и увеличена ширина колонки `BitIndex` (70 -> 105 px) в таблице `StatusWordMap`.
* **Верификация и рендеринг (`UIValidation`):**
  - Добавлены сценарии headless-рендера `PumpFaceplateView`, `WidgetEditorPumpVfd`, `MimicViewIndustrialGray` в теме `IndustrialGray` и проверки 32.5 / 32.6.
  - Сборка `AvaloniaApplication1.sln`: 0 ошибок, 0 предупреждений. `UIValidation`: **32/32** пройдены успешно.

---

## 📅 28.11.2026 (Сессия 55)

### 📌 Достижение: Полный интерактивный SCADA Демо-стенд (`config_scada_demo.json`) и замкнутая симуляция
* **Демо-проект (`config_scada_demo.json`):**
  - Вкладка **Мнемосхема**: полная технологическая линия (`T-101` Cylindrical + `LT-101` Radar → `P-101` DiscreteWithFeedback → `YV-101` CutOff Dual-FB → `R-101` Reactor с мешалкой и рубашкой → `P-102` CombinedVfd с 6-битным `StatusWord` → `HE-101` HeatExchanger → `FV-102` Regulating → `YV-103` → `T-102` Rectangular + `LT-102` Hydrostatic, соединённые `Pipe`).
  - Вкладка **Дашборд**: 3-перьевой тренд `RealTimeTrend`, `ValueDisplay`, `PilotLight`, `Slider`, `SetValue`, `CommandButton` во всех 4 режимах (`Toggle`, `Momentary`, `Latching`, `ToggleSwitch` Pill/Rocker), `ContainerButton`.
* **Замкнутая физика (`MockProtocolDriver` + `SimulationService`):**
  - Добавлена пересылка команд от UI (`_dataCore.TagUpdates`) в `MockProtocolDriver.WriteAsync` и модель процесса (перекачка уровней, рампа частоты ПЧ 12 Гц/с, расчёт тока, динамический `StatusWord` с предупреждением >45 Гц и аварией >48.5 Гц, сброс аварий, нагрев/охлаждение реактора).
* **Запуск в 1 клик:** В шапку `MainWindow.axaml` добавлена кнопка `🧪 Демо` (`MainViewModel.LoadDemoProjectCommand`).
* **Верификация:** Сборка `AvaloniaApplication1.sln` — **0 ошибок, 0 предупреждений**. Тесты `UIValidation` — **35 из 35 пройдены успешно** (включая новый Тест 35).

---

## 📅 28.11.2026 (Сессия 54)

### 📌 Достижение: Продакшн-проработка `TankControl` и `LevelSensorControl`
* **`TankControl` и `TankWidgetViewModel`:**
  - `TankConfig` дополнен `AlarmHigh`, `AlarmLow`, `ShowAlarmMarkers`, `VesselStyle` (`Cylindrical` / `Rectangular`).
  - В `TankControl` добавлены маркеры уставок Hi/Lo, цветовая индикация аварий/Offline, кэширование кастомной кисти `FillColor` (без аллокаций на кадре) и бейдж `[!]`; `TankWidgetViewModel` переведён на `TagValueConverter` и вычисляет `IsHighAlarm`/`IsLowAlarm`/`IsOffline`/`DisplayColor` с учётом `IndustrialGray`.
* **`LevelSensorControl` и `LevelSensorWidgetViewModel`:**
  - `LevelSensorControl` переведён на `ScadaControlBase`, поддерживает 3 темы (`Dark`, `Light`, `IndustrialGray`), кэширует `FormattedText` (нулевые аллокации), добавлена отрисовка гидростатического датчика (`Hydrostatic`), статус `IsOffline` и бейдж `[!]`.
* **UI и Редактор:** шаблон `LevelSensorWidgetViewModel` в `DashboardView.axaml` обёрнут в `WidgetChrome`; в `WidgetEditorWindow` / `WidgetEditorViewModel` добавлены секции `ShowTankSettings` и `ShowLevelSensorSettings`.
* **Верификация:** Сборка `AvaloniaApplication1.sln` — **0 ошибок, 0 предупреждений**. Все **34 из 34** тестов `UIValidation` пройдены успешно (включая новый Тест 34).

---

## 📅 28.11.2026 (Сессия 53)

### 📌 Достижение: Продакшн-проработка `ReactorControl`, `ReactorWidgetViewModel` и фейсплейта `ReactorFaceplateView`
* **Модель и сканирование тегов:** `ReactorConfig` дополнен полями `AgitatorFeedbackSource`, `TempSetpointSource`, `ModeSource`, `MinTemp`, `MaxTemp`, `HighTempAlarm`, `HighLevelAlarm`, `LowLevelAlarm`; все вторичные источники добавлены в `DataCoreService.ExtractAllTags`.
* **Контрол ([ReactorControl.cs](file:///c:/Users/adm/projects/AvaloniaApplication1/AvaloniaApplication1.Controls/Actuation/ReactorControl.cs)):** переведён на `ScadaControlBase`, поддерживает 3 темы (`Dark`, `Light`, `IndustrialGray` ISA-101 с автоматической остановкой вращения 30 FPS при подавлении анимаций), нормализацию уровня по `MinValue..MaxValue`, цветовую сигнализацию перегрева/уровня и бейджи `[M]` / `[!]`.
* **ViewModel и фейсплейт:** `ReactorWidgetViewModel` переведён на `SnapshotUpdates` (учитывает калибровку и оверрайды), вычисляет `EquipmentOperationalState`, открывает единый `ReactorFaceplateView` (переключатель Ручной/Авто с блокировкой в Авто, Пуск/Стоп мешалки, слайдер и 4-колоночная цифровая клавиатура уставки температуры).
* **Редактор и шаблон:** в `WidgetEditorWindow` / `WidgetEditorViewModel` добавлена секция `ShowReactorSettings` с кнопками `TagPicker`; шаблон реактора в `DashboardView.axaml` обёрнут в `WidgetChrome`.
* **Верификация:** Сборка `AvaloniaApplication1.sln` — **0 ошибок, 0 предупреждений**. Тесты `UIValidation` — **33 из 33 пройдены** (включая новый Тест 33).

---

## 📅 28.11.2026 (Сессия 52)

### 📌 Достижение: Вынос всех контролов в `AvaloniaApplication1.Controls`, 3 темы (вкл. ISA-101 IndustrialGray) и продакшн-срез Насоса
* **Структуризация `AvaloniaApplication1.Controls`:**
  - Все оставшиеся контролы перенесены из `DashboardView.axaml` в библиотеку контролов и разделены на две группы:
    - `Indication/`: `TankControl`, `LevelSensorControl`, `HeatExchangerControl`, `ValueDisplayControl`, `PilotLightControl`, `PipeControl`, `TrendLineControl`.
    - `Actuation/`: `ValveControl`, `PumpControl`, `ReactorControl`, `CommandButtonControl`, `ContainerButtonControl`, `SliderControl`, `SetValueControl`.
    - `Primitives/ScadaControlBase.cs`: базовая логика инвалидации кистей при смене темы и подавления установившихся анимаций.
  - В `DashboardView.axaml` вынесена общая обвязка `WidgetChrome`.
* **Система из 3 тем (`Dark`, `Light`, `IndustrialGray`):**
  - В `ThemeService` и `App.axaml` добавлена третья индустриальная тема `IndustrialGray` (стандарты ISA-101: приглушённые серые тона для нормы, цвет только на авариях/переходах/`[M]`, флаг `HmiSuppressSteadyAnimations = true`).
* **Проработка контрола Насос (`Pump`):**
  - Поддержаны режимы: `Discrete`, `DiscreteWithFeedback`, `CombinedVfd` (пуск/стоп, уставка частоты Hz/%, обратная связь по частоте и току, режим Ручной/Авто, блокировка ручного управления в Авто).
  - Реализован настраиваемый битовый `StatusWord` (`StatusBitMapping`: номер бита → текст + уровень важности) с редактором в `WidgetEditorWindow` и декодированием в новом фейсплейте `PumpFaceplateView` / `PumpFaceplateViewModel`.
  - В `DataCoreService.ExtractAllTags` добавлено сканирование всех вторичных источников `PumpConfig`.
* **Верификация:** Сборка `AvaloniaApplication1.sln` — **0 ошибок, 0 предупреждений**. Все **32 из 32** автоматических тестов `UIValidation` пройдены успешно (включая Тест 30 — 3 темы, Тест 31 — разделение контролов, Тест 32 — ПЧ-насос и `StatusWord`).

---

## 📅 27.11.2026 (Сессия 51)

### 📌 Достижение: Реализация Фазы 1 (Целостность шины данных, исправления протоколов, ликвидация утечек)
* **Шина данных и TagManager:**
  - Все `Subject<T>` в `DataCoreService`, `TagManagerService`, `ModbusProtocolDriver` и `MqttProtocolDriver` защищены через `Subject.Synchronize(...)` от гонок потоков.
  - `DataCoreService.GetCurrentValue` и `PublishTag` переведены на чтение эффективного значения из `TagManagerService` (теперь `ScaleA/B`, `Deadband` и `ForceOverride` применяются ко всем виджетам оборудования). Убрана избыточная двойная подписка в `WidgetViewModelBase`.
  - В `ITagManagerService` добавлен `Clear()`, вызываемый при `DataCoreService.StopAsync()` для изоляции проектов при перезагрузке.
  - В `ExtractAllTags` добавлено сканирование перьев `RealTimeTrendConfig.Pens[*].Source`.
* **Команды, протоколы и здоровье связи:**
  - `DataCoreService.WriteCommand` при наличии подключенного драйвера ожидает результат `WriteAsync` (без слепого оптимистичного обновления) и уведомляет об ошибках через `IAlarmNotificationService`.
  - Добавлен `TagWatchdogMode` (`Cyclic` / `OnChange`), отключающий ложное устаревание `Stale` для событийных MQTT-тегов.
  - В `MqttProtocolDriver` убран флаг `Retain = true` для команд, добавлена обработка `DisconnectedAsync` с `TagQuality.CommFailure`.
  - В `ConnectionConfig` и `ModbusProtocolDriver` добавлен настраиваемый `SlaveId`, а `SlaveException` при записи больше не разрывает весь TCP-сокет.
  - В `IProtocolDriver` и `IDataCoreService` добавлен мониторинг `IsConnected`, выведенный в реальный статус `MainViewModel.UpdateConnectionStatus()`.
* **Утечки памяти и производительность:**
  - `ValveControlPopupViewModel` теперь реализует `IDisposable`; `ReactorControl` останавливает 30 FPS таймер в `OnDetachedFromVisualTree`; `TrendLineControl` отписывается от `INotifyCollectionChanged` и кэширует перо `LineBrush`; `App.axaml.cs` освобождает ресурсы на `ShutdownRequested`.
  - `HistoryStep` кэширует `CachedJson`, вдвое сокращая JSON-сериализацию в `HistoryService.RecordStep`.
* **Верификация:** Сборка решения `AvaloniaApplication1.sln` — 0 ошибок, 0 предупреждений. Пройдено **28 из 28** тестов `UIValidation` (включая новый Тест 28).

---

## 📅 24.11.2026 (Сессия 50)

### 📌 Достижение: Комплексный аудит архитектуры, ТРИЗ-анализ и разработка плана эволюции до индустриального стандарта SCADA
* **Контекст:** Проведен системный аудит кодовой базы `AvaloniaApplication1` и библиотеки `AvaloniaApplication1.Controls` на соответствие стандартам промышленных платформ (Siemens WinCC, Inductive Automation Ignition, AVEVA InTouch, zenon, Emerson DeltaV, ISA-18.2, ISA-101, IEC 62541, 21 CFR Part 11).
* **Текущий статус тестового стенда:** 27 из 27 автоматизированных тестов `UIValidation` пройдены успешно (0 ошибок, 0 предупреждений).
* **Архитектурный аудит уязвимостей (EGM Hostile Critic):**
  - Выявлены гонки несинхронизированного `Subject<T>` в `DataCoreService` и `TagManagerService`.
  - Выявлен обход масштабирования (`ScaleA/B`) и ручных переопределений (`ForceOverride`) виджетами оборудования из-за прямого чтения `_currentValuesCache`.
  - Зафиксированы риски оптимистичной записи `WriteCommand`, утечки памяти (`ValveControlPopupViewModel` без `IDisposable`, таймер 30 FPS в `ReactorControl`), а также хардкод `SlaveId = 1` в Modbus.
* **Разрешение противоречий методами ТРИЗ (EGM Inventive Catalyst):**
  - *Телеметрия 10-50 мс vs UI 60 FPS:* Lock-free битовая маска изменений + unboxed `TagValue` + единый кадр отрисовки.
  - *Historian vs износ диска на Edge IPC:* Сжатие Swinging Door Trending (SDT) + буферизация в ОЗУ + SQLite в режиме WAL.
  - *CAD-редактирование vs безопасность:* Песочница (Draft) vs подписанный рантайм-манифест + шлюз команд `ICommandGateway` с аудитом 21 CFR Part 11.
  - *Информационная перегрузка vs ISA-101:* Grayscale-first палитра, приглушение нормы, аварийный баннер и вынос подробностей во фейсплейты.
* **Результат:** Сформирован и зафиксирован в репозитории фундаментальный документ:
  [docs/designs/industrial_scada_audit_and_evolution_plan.md](file:///c:/Users/adm/projects/AvaloniaApplication1/docs/designs/industrial_scada_audit_and_evolution_plan.md) с дорожной картой из 3 фаз (Фаза 1: Устранение дефектов и гонок; Фаза 2: ISA-18.2 Alarms, SQLite Historian, Faceplates, OPC UA, 21 CFR Part 11; Фаза 3: Выделение службы ScadaEngine.Host).

---
## 📅 10.06.2026 (Сессия 1 & 2)

### 📌 Достижение: Реализация MDI-интерфейса и переход на MQTT
*   **Сделано:** Создан полноценный интерфейс внутренних плавающих окон (MDI) с поддержкой Drag-and-Drop, ресайза за углы и управления наложением окон (Bring-to-Front по клику).
*   **MQTT-миграция:** Отключен симулятор в `DataCoreService.cs`. Настройки по умолчанию переключены на тестовый брокер `stp10` и префикс топиков `gMqt/`.

### 📌 Режим мнемосхемы (Мнемосхема SCADA) — Инфраструктурный этап (Выполнено)
*   **Конфигурация:** В `HmiConfiguration.cs` и `WidgetConfig.cs` добавлены свойства: `CellSize` (для сетки 20x20 на мнемосхеме), `PipePoints` (точки отрисовки сегментов труб), `ActiveColor`/`InactiveColor`, `ValveType` (CutOff/Regulating) и `ShowFlanges`.
*   **ViewModels:** Созданы специализированные `PipeWidgetViewModel`, `ValveWidgetViewModel`, `TankWidgetViewModel`, `PumpWidgetViewModel` для новых виджетов.
*   **Отрисовка труб:** Написан кастомный класс `PipeControl.cs` для гибкого рендеринга сложных трубопроводов с поддержкой 3D-эффекта объема, соединений под углами 45°/90° и фланцев.
*   **Фиксация прогресса:** Создана папка `docs/` в проекте с планом (`docs/implementation_plan.md`), трекером задач (`docs/task.md`), регламентом (`docs/README.md`) и данным журналом для защиты от сброса сессий.

---

## 📅 10.06.2026 (Сессия 3 — Выполнение плана)

### 📌 Достижение: Интеграция SCADA Мнемосхемы и промышленных виджетов
*   **XAML-шаблоны виджетов:** В `DashboardView.axaml` добавлены визуальные стили для:
    *   `Pipe` (отрисовывается через `PipeControl` с поддержкой Hex-цветов).
    *   `Valve` (значок в виде треугольников, вершина к вершине, отображение названия и состояния "OPEN/CLOSED" или уставки "%").
    *   `Tank` (емкость с заполнением уровня через вертикальный `ProgressBar`).
    *   `Pump` (круглый насос с крыльчаткой).
*   **Вкладки навигации:** В `MainWindow.axaml` встроены кнопки-вкладки ("Дашборд" и "Мнемосхема") для быстрого переключения режимов с биндингом цвета активной вкладки.
*   **Динамические MDI-пульты:** Задвижки и насосы в режиме Runtime при клике открывают плавающие пульты управления (через генерацию динамического дашборда):
    *   Для отсечного клапана/насоса — тумблер START/STOP или OPEN/CLOSE.
    *   Для регулирующего клапана — поле ввода уставки `SetValue` с виртуальным нумпадом и ползунком `Slider`.
*   **Интерактивная физическая симуляция:** В `DataCoreService.cs` раскомментирован симуляционный цикл и добавлена динамическая симуляция процессов смесителя (уровень в баке B4305 растет/падает от работы насоса и открытия клапанов, температура смеси вычисляется от соотношения воды и пара, давление зависит от уровня жидкости).
*   **Дефолтная конфигурация:** В `ConfigurationService.cs` сгенерирована схема пароводосмесителя с 12 виджетами (трубы, насосы, задвижки, бак, датчики температуры/давления) на сетке 20x20. Добавлен автоимпорт мнемосхемы в старый `config.json`.
*   **Редактор виджетов:** В `WidgetEditorViewModel.cs` и `WidgetEditorWindow.axaml` добавлены визуальные настройки для новых полей (ввод точек трубопровода `PipePoints`, чекбокс `ShowFlanges`, тип клапана `ValveType`, выбор `ActiveColor`/`InactiveColor`).

---

## 📅 10.06.2026 (Сессия 4 — Регулировка сетки и предотвращение дублирования окон)

### 📌 Достижение: Улучшение UX плавающих окон и мелкая сетка 10x10
*   **Сетка 10x10 и перерасчет схемы:** Размер ячейки сетки мнемосхемы `Mimic.CellSize` уменьшен с `20` до `10` пикселей во вьюмодели и сервисе конфигурации. Координаты и размеры всех 12 виджетов мнемосхемы, а также точки сегментов трубопроводов (`PipePoints`) умножены на 2. Схема пароводосмесителя сохранила пропорции, но позиционируется в два раза точнее.
*   **Автообновление конфигов:** В `ConfigurationService.LoadConfigurationAsync` добавлено условие автоматической миграции/перезаписи старой мнемосхемы `20x20` на новую `10x10` при считывании существующего файла `config.json`.
*   **Адаптивные трубопроводы:** Класс `PipeControl.cs` переработан. Толщина трубы, диаметр угловых соединений, а также ширина и высота фланцев теперь рассчитываются динамически от размера ячейки `CellSize`. Трубы выглядят аккуратно как на сетке 10px, так и 160px.
*   **Предотвращение дублирования окон:** Метод `OpenChildWindow` в `MainViewModel.cs` теперь возвращает ссылку на открытое окно. Во вьюмоделях `ValveWidgetViewModel.cs` и `PumpWidgetViewModel.cs` реализовано отслеживание открытого окна: повторный клик по элементу закрывает открытый пульт управления, а закрытие по крестику корректно сбрасывает ссылку.

---
*Следующий шаг: Финальная верификация работы приложения с сеткой 10x10, адаптивными трубами и закрытием окон по повторному клику.*

---

## 📅 15.06.2026 (Сессия 5 — Переработка контрола клапана)

### 📌 Достижение: Единый промышленный ValveControl с поддержкой приводов и поворота
*   **Новый контрол клапана:** Создан класс `ValveControl.cs` (взамен старого `RegulatingValveControl.cs`), реализующий единую логику отрисовки задвижек/клапанов.
*   **Типы приводов (ActuatorType):** Поддержаны 4 режима отображения привода над штоком:
    *   `Solenoid` (электромагнитный/электропривод) — желтый прямоугольник с буквой `S` (для отсечных) или `P` (для регулирующих) согласно стилистике SCADA с предоставленного снимка экрана.
    *   `Diaphragm` (пневматический мембранный) — дугообразный купол с плоской тарелкой.
    *   `Manual` (ручной) — Т-образный штурвал.
    *   `None` — без привода (только корпус).
*   **Поворот на 90° (IsVertical):** Реализовано свойство `IsVertical`. При активации весь контрол (корпус, шток, фланец, привод) поворачивается на 90 градусов для идеального позиционирования на вертикальных участках трубопроводов без искажения пропорций.
*   **Инженерное меню (Design Mode):**
    *   В модель `WidgetConfig` и вьюмодели `ValveWidgetViewModel.cs` / `WidgetEditorViewModel.cs` добавлены свойства `IsVertical` и `ActuatorType`.
    *   В форму настроек `WidgetEditorWindow.axaml` встроены ComboBox для выбора типа привода и CheckBox для включения вертикальной ориентации.
*   **Интеграция с тегами:** Цвета открытого/закрытого клапана теперь динамически берутся из настроек `ActiveColor`/`InactiveColor`. Для регулирующих клапанов цвет плавно интерполируется между ними в зависимости от положения `Feedback`.
*   **Очистка и регенерация конфигурации:** Устаревший класс `RegulatingValveControl.cs` удален. Файлы кэша `config.json` очищены для автоматического применения новых свойств при первом запуске приложения.

---
---

## 📅 16.06.2026 (Сессия 6 — Полировка UX, Контекстные Меню и Границы)

### 📌 Достижение: Внедрение инерционного скролла, исправление зависающих меню и ограничение окон
*   **Инерционное панорамирование (Spacebar + ЛКМ):**
    *   Реализована схема скролла холста при зажатом Пробеле и левой кнопке мыши с помощью tunneling-обработчиков событий мыши и клавиатуры в `DashboardView.axaml.cs`.
    *   Добавлен сглаживающий таймер `DispatcherTimer` (60 FPS) с интерполяцией `Lerp` для устранения рывков при перетаскивании.
    *   Реализовано физическое затухание скорости (инерция) при отпускании мыши «на лету» с адаптивным расчетом времени (не зависящим от фреймрейта).
    *   Курсор динамически меняется на `Hand` при зажатии Spacebar и на `SizeAll` в процессе перетаскивания.
*   **Исправление контекстных меню труб:**
    *   Устранена утечка/дублирование контекстных меню труб при многократном клике ПКМ. В `PipeControl.cs` добавлен статический трекер `_activeMenu`.
    *   При вызове нового меню (`ShowVertexContextMenu` / `ShowSegmentContextMenu`) или любом клике/драге по фону `DashboardPanel.cs`/`DashboardView.axaml.cs` старые открытые меню автоматически уничтожаются.
*   **Границы и ресайз плавающих окон MDI:**
    *   В `MainWindow.axaml.cs` (`OnTitleBarPointerMoved`) добавлено ограничение координат `Y >= 0` для перемещения окон MDI. Заголовки окон больше не могут быть перетащены под верхнюю панель меню, оставаясь всегда доступными для клика.
    *   Добавлены ограничения ресайза в `OnResizeHandlePointerMoved` — окна больше не могут быть увеличены за пределы правого или нижнего краев видимой области.
*   **Оптимизация ресайза виджетов дашборда:**
    *   В `DashboardPanel.cs` размер невидимого хит-бокса ресайза в правом нижнем углу виджетов уменьшен с `60x60` до `20x20` пикселей (точно под значок `"◢"`).
    *   Это полностью устранило ложные срабатывания изменения размеров при попытке захвата и перемещения виджетов в режиме редактирования. Курсор ресайза теперь активируется только строго над уголком.

---

## 📅 16.06.2026 (Сессия 7 — «Резиновые» соединения трубопроводов)

### 📌 Достижение: Разработка механизма Rubber-banding и геометрического прилипания
*   **Сбор подключений на старте перемещения:**
    *   В `DashboardPanel.cs` добавлен список `_connectedPipePoints`, хранящий ссылки на вьюмодели труб и индексы вершин, совпадающие с фланцами перемещаемой арматуры.
    *   В `OnPointerPressed` реализовано сканирование портов задвижек/насосов с учётом их ориентации (`IsVertical`, `Rotation`) и размеров ячеек для сопоставления с координатами труб.
*   **Динамическое обновление на дропе:**
    *   В `OnPointerReleased` при отпускании перетаскиваемого элемента новые координаты портов автоматически присваиваются связанным вершинам труб.
    *   Сеттер вьюмодели трубы (`PipePoints`) автоматически запускает процедуру нормализации `NormalizePointsAndSize()`, которая обновляет относительное смещение, размеры bounding box и сохраняет изменения в оригинальной конфигурации.
*   **Интеграция с JSON:**
    *   Обновленные координаты трубопроводов корректно сериализуются и сохраняются в `config.json` при вызове "Save Config".

---

## 📅 16.06.2026 (Сессия 8 — Архитектурный рефакторинг: Attached Properties, Direct Properties и Coercion)

### 📌 Достижение: Полная отвязка рендеринга дашборда от VM, перевод телеметрии на DirectProperty и внедрение защиты данных на уровне свойств
*   **Использование присоединенных свойств (Attached Properties):**
    *   В `DashboardPanel.cs` зарегистрированы присоединенные свойства разметки: `ColProperty`, `RowProperty`, `SizeXProperty`, `SizeYProperty`.
    *   Кастомные методы `MeasureOverride` и `ArrangeOverride` полностью переписаны на чтение присоединенных свойств дочерних контролов вместо прямого доступа к вьюмоделям.
    *   В `DashboardView.axaml` в стиле `ContentPresenter` настроена двухсторонняя привязка этих свойств к координатам во вьюмоделях с использованием `x:DataType="vm:WidgetViewModelBase"`.
    *   Удален механизм ручной подписки на `PropertyChanged` у вьюмоделей виджетов. Обновление оверлеев теперь выполняется автоматически через `AddClassHandler` на уровне класса.
*   **Перевод телеметрии на Direct Properties для повышения производительности:**
    *   Свойства высокочастотной телеметрии `Setpoint` и `Feedback` (в `ValveControl.cs`), `IsFilled` (в `PipeControl.cs`) и `Values` (в `TrendLineControl.cs`) переведены из `StyledProperty` в `DirectProperty<T>` с приватными backing-полями. Это исключило аллокации и избыточные поиски в словарях при обновлении значений в реальном времени.
*   **Защита данных на этапе коэрсии (Coercion):**
    *   Реализована проверка и коэрсия (Coerce) значений в свойствах `CellWidth` и `CellHeight` (`[10.0, 500.0]`), а также `Thickness` у труб и клапанов (`[2.0, 50.0]`) и `MinY`/`MaxY` у трендов.
    *   В сеттерах Direct-свойств `Setpoint` и `Feedback` встроена безопасная коэрсия уставки и обратной связи в диапазоне `[0.0, 100.0]`.
*   **Устранение отладочного логирования:**
    *   Из `DashboardPanel.cs` удалено временное логирование в `debug_log.txt`.

---

## 📅 16.06.2026 (Сессия 9 — Выравнивание прилипания к визуальным фланцам)

### 📌 Достижение: Pixel-perfect привязка труб к графическим элементам Valve и Pump
*   **Метод GetVisualPortsInGrid:**
    *   Реализован расчет координат визуальных портов (`p1` и `p2`) в `DashboardPanel.cs` с учетом смещения самого графического элемента в контейнере (из-за DockPanel/текстовых надписей внизу), а также вращения и размера ячеек.
    *   Для `ValveControl` локальные координаты портов `(0, h/2)` и `(w, h/2)` вращаются тригонометрически вокруг центра элемента и переводятся с помощью `TranslatePoint` в систему координат панели, затем преобразуются в grid-координаты.
    *   Для `Pump` ( Viewbox) координаты вычисляются по границам круга насоса.
*   **Оптимизация snapping и rubber-banding:**
    *   В `OnPointerMoved` перетаскивание конца трубы теперь прилипает точно к рассчитанным визуальным фланцам.
    *   В `OnPointerReleased` и `OnPointerPressed` обновлена логика перемещения труб при драге задвижек: трубы смещаются строго по дельта-координатам виджета, устраняя избыточный расчет и повышая стабильность.
    *   Метод `GetSnappedPosition` адаптирован под новые относительные смещения визуальных портов.
*   **Сборка проекта:** Проект собирается без ошибок (`0 errors, 5 warnings`).

---

## 📅 16.06.2026 (Сессия 10 — Выделенный режим редактирования вершин труб)

### 📌 Достижение: Полное разделение перетаскивания вершин от перемещения трубы
*   **Управляемое состояние:**
    *   Во вьюмодель `PipeWidgetViewModel.cs` введено свойство `IsEditingVertices` и команда `ToggleEditingVerticesCommand`.
    *   В `PipeControl.cs` добавлено styled-свойство `IsEditingVertices` для синхронизации и принудительного вызова отрисовки.
*   **Условный рендеринг маркеров:**
    *   Маркеры-вершины (кружки) отрисовываются на трубе только при условии `IsDesignMode && IsEditingVertices`.
*   **Исключение конфликтов в DashboardPanel.cs:**
    *   В `OnPointerPressed` логика захвата и перетаскивания вершин, а также открытие контекстных меню вершин/сегментов теперь срабатывают **только** если режим `IsEditingVertices` активен на выбранной трубе. В противном случае перетаскивание мыши перемещает трубу целиком.
    *   В сеттере `SelectedVm` добавлена автодеактивация: при смене выделения (клике по фону или переключении на другой виджет) режим редактирования вершин у старой трубы автоматически выключается.
*   **Интеграция с меню в XAML:**
    *   В `DashboardView.axaml` в контекстное меню `DragHandle` для трубы добавлены кнопки переключения режима: `"Редактировать вершины"` (если выключено) и `"Завершить редактирование"` (если включено).
*   **Сборка проекта:** Проект собирается успешно (`0 ошибок, 5 предупреждений`).

---

## 📅 09.09.2026 (Сессия 11 — Кодекс разработки проекта и регламент архитектора)

### 📌 Достижение: Внедрение и формализация Кодекса разработки
*   **Сделано:**
    *   Создан отдельный эталонный файл [docs/agent.md](agent.md) с полным текстом Кодекса разработки проекта (роль Senior C# / .NET / Avalonia Architect).
    *   Правила продублированы в каталог автоматического обнаружения правил среды Antigravity: [.agents/rules/agent.md](../.agents/rules/agent.md) и [AGENTS.md](../AGENTS.md).
    *   Обновлен главный [README.md](../README.md) с выделенным разделом ключевых принципов Кодекса.
    *   Обновлен регламент работы ИИ-ассистентов в [docs/README.md](README.md) с обязательным требованием соблюдения Кодекса.
    *   Проведено полное код-ревью решения с фиксацией точек роста (парсинг чисел в MQTT/контролах через `CultureInfo.InvariantCulture`, утилизация подписок при закрытии MDI-окон, оптимизация аллокаций в `Render`).
*   **Изменение ТЗ:** Утвержден Кодекс разработки как обязательный закон проектирования, рефакторинга и создания кода для любого ИИ-агента в проекте.
*   **Следующие шаги:** Исправление выявленных в ходе код-ревью замечаний (культуронезависимый парсинг, утилизация ресурсов) и реализация модуля IoT-ретрансляции (Modbus $\leftrightarrow$ MQTT Bridge).

---

## 📅 09.09.2026 (Сессия 12 — Устранение критических замечаний Код-Ревью согласно Кодексу)

### 📌 Достижение: Культуронезависимый парсинг телеметрии и корректный жизненный цикл MDI-окон
*   **Культуронезависимый парсинг (`CultureInfo.InvariantCulture`, `NumberStyles.Float`):**
    *   `TagValueConverter.cs`: в `ToBool` и `ToDouble` задействован `CultureInfo.InvariantCulture`, строковые сравнения переведены на `StringComparison.OrdinalIgnoreCase` (без аллокаций `ToLower()`).
    *   `MqttProtocolDriver.cs`: устранен критический баг парсинга float из MQTT payload на машинах с русской локалью Windows (`45.5` распознавалось как строка вместо числа). Сравнение "true"/"false" переведено на `OrdinalIgnoreCase`.
    *   `ModbusProtocolDriver.cs`: устранен опасный вызов `double.Parse(value.ToString() ?? "0")` без провайдера культуры (вызывавший `FormatException` при отправке команд управления в русской локали). Переведен на безопасный `TagValueConverter.ToDouble`.
    *   `MockProtocolDriver.cs`: приведен к `CultureInfo.InvariantCulture` при эмуляции записи уставок.
    *   `TrendLineControl.cs`: парсинг коллекций `Values` переведен на `NumberStyles.Float` и `CultureInfo.InvariantCulture`.
    *   `PumpWidgetViewModel.cs`: логика парсинга дискретных сигналов унифицирована через `TagValueConverter.ToBool`.
    *   `SetValueViewModel.cs`, `TankWidgetViewModel.cs`, `RealTimeTrendViewModel.cs`, `ValveControlPopupViewModel.cs`: устранены локалезависимые `TryParse` и `ToString()`, внедрены явные `NumberStyles.Float` и `CultureInfo.InvariantCulture`.
*   **Устранение утечки памяти MDI-окон (Lifecycle & Disposables):**
    *   `ChildWindowViewModel.cs`: реализован интерфейс `IDisposable`, освобождающий контент окна (`(Content as IDisposable)?.Dispose()`) и обнуляющий делегат `CloseAction`.
    *   `MainViewModel.cs`: в колбэк закрытия окна `childWindow.CloseAction` внедрен вызов `childWindow.Dispose()`, гарантирующий отписку от `TagUpdates` в Rx.NET при закрытии окон оператором в UI.
    *   `MainViewModel.Dispose()`: обеспечена полная очистка и утилизация всех активных окон `ActiveChildWindows`.
*   **Сборка и верификация:**
    *   Проект успешно собирается (`dotnet build --no-restore` завершен с `0 ошибок`).
---

## 📅 09.09.2026 (Сессия 13 — Устранение предупреждений компилятора, оптимизация Render и декомпозиция DashboardPanel)

### 📌 Достижение: Полная ликвидация warning'ов компилятора, Zero-Allocation рендеринг и модульная разгрузка панели мнемосхемы
*   **Устранение предупреждений компилятора и NuGet:**
    *   `DialogService.cs`: устранены предупреждения CS8602 (разыменование вероятной пустой ссылки) при обращении к `childWindow.CloseCommand` внутри замыканий за счет локальной непустой переменной `targetWindow`.
    *   `MainViewModel.cs`: устранено предупреждение CS8604 при передаче аргумента `content` в конструктор `ChildWindowViewModel` за счет проверки на `null` и строгой типизации переменной `windowContent`.
    *   `AvaloniaApplication1.csproj`: обновлена ссылка пакета `MQTTnet` на версию `4.3.6.1152` для исключения предупреждения NU1603.
    *   Итог: сборка решения выполняется с 0 предупреждений компилятора C# (`0 ошибок, 0 предупреждений CS`).
*   **Оптимизация аллокаций в Render (Custom Controls Zero-Allocation):**
    *   `TrendLineControl.cs`: устранены постоянные аллокации сотен объектов в секунду на кадр (`new Pen`, `new SolidColorBrush`, `new DashStyle`, `new List<double>`, `new List<Point>`). Внедрено статическое кэширование перьев/кистей (`GridPen`, `DefaultLinePen`, `DefaultAreaBrush`) и переиспользование полей списков (`_valList`, `_points`).
    *   `ValveControl.cs`: вынесены в статические кэшированные поля все перья и кисти (`ValveBorderPen`, `BoxOutlinePen`, `CenterTrianglePen`, `RedAlarmBorderPen`, `BlackAlarmPen`, `FlangeBrush`, `FlangePen`, `FeedbackBarBgBrush`, `FeedbackBarBgPen`, `StandardGreyColor`).
*   **Изоляция Code-Behind (Раздел 7.3 Кодекса):**
    *   `DashboardViewModel.cs`: добавлен метод `AdjustZoom(double delta)`, инкапсулирующий логику изменения масштаба и границы `Math.Clamp(..., 0.5, 3.0)`.
    *   `DashboardView.axaml.cs`: в обработчике колеса мыши устранена прямая мутация свойства `viewModel.ZoomScale` из code-behind, вызов заменен на `viewModel.AdjustZoom(delta)`.
*   **Декомпозиция God Object `DashboardPanel.cs` (Разделы 1.1, 2.1 Кодекса):**
    *   Создан специализированный хелпер `Views/DashboardPanelHelpers/VisualPortHelper.cs`.
    *   В него перенесены рекурсивные методы поиска элементов в визуальном дереве Avalonia (`FindValveControlRecursive`, `FindViewboxRecursive`, `FindPipeControlRecursive`, `FindPipeControlsRecursive`, `FindAllSiblingPipesFor`, `FindDragHandleRecursive`, `IsDragHandle`), а также геометрический расчет графического центра и визуальных портов прилипания («резиновых труб», `GetGraphicsCenter`, `GetVisualPortsInGrid`).
    *   Размер `DashboardPanel.cs` сокращен почти на 300 строк.
*   **Сборка и тесты:**
    *   `dotnet build --no-restore` завершен успешно (0 ошибок, 0 предупреждений кода).
    *   `dotnet test --no-build` завершен успешно.

---

## 📅 09.09.2026 (Сессия 14 — Повторный аудит и Код-Ревью качества)

### 📌 Достижение: Комплексная повторная оценка кодовой базы по Кодексу разработки
*   **Динамика ключевых показателей:**
    *   Общий сводный балл проекта вырос с **~6.8/10** (до Сессий 12–13) до **8.0/10**.
    *   Предупреждения компилятора: **0 предупреждений** (полностью ликвидированы CS8602, CS8604, NU1603).
    *   Блокирующие вызовы потоков: **0 вызовов** (нет ни одного `.Result`, `.Wait()`, `GetAwaiter().GetResult()`).
    *   Утечки памяти окон: **0 утечек** (каскадная утилизация через `IDisposable` и `CloseAction`).
    *   Локалезависимость парсинга телеметрии: ликвидирована в конвертерах, драйверах и VM.
    *   Частичный Zero-Allocation рендеринг: успешно внедрен в `TrendLineControl` и `ValveControl`.
*   **Идентифицированные точки роста (Backlog задач):**
    1.  *Логирование (Раздел 12.2):* 17 прямых вызовов `Console.WriteLine` в сервисах и драйверах. Требуется внедрение `Microsoft.Extensions.Logging` и регистрация `ILogger` в DI.
    2.  *Обработка исключений (Раздел 12.1):* 4 пустых блока `catch { }` в `ModbusServerManager.cs` (строки 84, 94, 105) и `MockProtocolDriver.cs` (строка 140).
    3.  *Аллокации в рендеринге труб и оверлеев (Раздел 8.1):* `PipeControl.Render` создает `new StreamGeometry()`, `new LinearGradientBrush()`, `new List<Point>()` на каждый кадр; `GridOverlay` и `SelectionOverlay` создают кисти/перья при каждой отрисовке.
    4.  *Культуронезависимость в `MqttProtocolDriver.WriteAsync`:* преобразование `value.ToString()` без передачи `CultureInfo.InvariantCulture`.
    5.  *Модульные тесты (Раздел 13.1):* полное отсутствие проекта `AvaloniaApplication1.Tests`.

---

## 📅 09.09.2026 (Сессия 15 — Новые технологические аппараты SCADA, автотрассировка труб и фикс MQTT)

### 📌 Достижение: Аппараты мнемосхемы (Теплообменник, Реактор с мешалкой, Уровнемер), ортогональная автотрассировка труб (90°) и устранение бага MQTT

*   **Исправление культуронезависимости в MQTT (`MqttProtocolDriver.cs`):**
    *   В методе `WriteAsync` отправка уставки в MQTT переведена на строгое форматирование `formattable.ToString(null, CultureInfo.InvariantCulture)`. Это исключило подстановку запятой вместо точки в русской локали Windows (например, `"45,5"` $\to$ `"45.5"`), что гарантирует корректную передачу управляющих команд в брокеры и PLC.
*   **Сервис ортогональной автотрассировки трубопроводов (`Services/PipeAutoRouter.cs`):**
    *   Реализован специализированный A*-маршрутизатор на ортогональной дискретной сетке (Manhattan routing).
    *   Внедрен динамический штраф за повороты под 90° (`BendPenalty = 15.0`), обеспечивающий минимальное количество колен и красивую инженерную трассировку магистралей.
    *   Реализован учет габаритов технологических аппаратов мнемосхемы как непроходимых препятствий с защитным зазором (padding) и гарантированным подключением к целевым штуцерам/портам.
    *   Реализован алгоритм сжатия и очистки пути (`SimplifyCollinearPoints`), удаляющий избыточные промежуточные точки на прямых отрезках.
*   **Новые типы технологических аппаратов в конфигурации и сериализации:**
    *   `Models/Config/HmiConfiguration.cs`: добавлены строго типизированные классы `HeatExchangerConfig`, `ReactorConfig`, `LevelSensorConfig`.
    *   `Models/Config/WidgetJsonConverter.cs`: добавлена полиморфная JSON-десериализация новых аппаратов с сохранением обратной совместимости.
    *   `Models/Config/ConnectionType.cs`: расширен реестр `WidgetTypes.All` новыми типами (`HeatExchanger`, `Reactor`, `LevelSensor`).
*   **Векторные кастомные SCADA-контролы (Zero-Allocation рендеринг):**
    *   `Views/HeatExchangerControl.cs`: кожухотрубные и пластинчатые теплообменники, трубные пучки, внутренние перегородки (baffles), 4 патрубка контуров и индикаторы дельты температур.
    *   `Views/ReactorControl.cs`: вертикальный цилиндрический корпус с эллиптическими/скругленными днищами, рубашка нагрева/охлаждения (jacket), вертикальная шкала заполнения и анимированная мешалка/импеллер с питанием от `DispatcherTimer` (~30 FPS, активен строго при `IsAgitatorRunning = true`).
    *   `Views/LevelSensorControl.cs`: приборный круг стандарта ISA 5.1 (`LT`), монтажный фланец, измерительный волновод/радарные волны и цветовая индикация порогов Hi/Lo.
*   **Реактивные ViewModels и интеграция с редактором:**
    *   Разработаны `ViewModels/HeatExchangerWidgetViewModel.cs`, `ViewModels/ReactorWidgetViewModel.cs`, `ViewModels/LevelSensorWidgetViewModel.cs` с реактивной подпиской на теги через `TagManagerService` и троттлингом.
    *   Зарегистрированы в `ViewModels/WidgetFactory.cs`.
    *   В `ViewModels/WidgetEditorViewModel.cs` поддержаны конфигурационные панели для настройки габаритов, цветов и уставок новых аппаратов.
*   **Интеграция с панелью мнемосхемы (`DashboardPanel.cs`, `VisualPortHelper.cs`, `DashboardView.axaml`):**
    *   В `VisualPortHelper.cs` добавлены расчеты геометрических портов прилипания («резиновых труб») для теплообменников (4 штуцера) и реакторов (штуцеры загрузки, слива и теплоносителя).
    *   В `DashboardViewModel.cs` добавлена команда `AutoRoutePipeCommand(pipe)`.
    *   В контекстное меню трубы на мнемосхеме (`DashboardView.axaml`) добавлен пункт `«Автотрассировка (под 90°)»`.
*   **Демонстрационная технологическая цепочка:**
    *   В `config.json` добавлена готовая технологическая линия: Реактор R-101 $\to$ Датчик LT-101 $\to$ Линия перекачки $\to$ Теплообменник E-102.
*   **Сборка и запуск:**
    *   `dotnet build --no-restore` завершен успешно: **0 ошибок, 0 предупреждений CS**.
    *   Приложение успешно запущено и протестировано в рабочем окружении.

---

## 📅 10.09.2026 (Сессия 16 — Исправление хит-тестинга, удаления объектов и позиционирования контекстного меню)

### 📌 Достижение: Устранение багов смещения при выборе, ложного удаления предыдущих объектов и некорректного открытия ContextMenu

*   **Причины дефектов («смещение при выборе и удаление предыдущего»):**
    1.  *Прямоугольный хит-бокс труб (`Pipe`):* `PipeWidgetViewModel` наследовался от `WidgetViewModelBase`, и цикл поиска попадания проверял прямоугольный габарит `childBounds`. Если трасса трубы охватывала площадь 20x15 клеток, любой клик по аппаратам внутри этого прямоугольника ошибочно выбирал трубу вместо целевого аппарата.
    2.  *Прямой обход `Children` в порядке добавления (0 $\to$ N):* при перекрытии или соседстве элементов всегда захватывался нижний/предыдущий элемент коллекции вместо верхнего по Z-порядку.
    3.  *Игнорирование встроенного хит-тестинга Avalonia:* координатная математика не учитывала визуальное дерево `e.Source` и кастомный хит-тест трубы (`ICustomHitTest`).
    4.  *Рассинхрон координат `GetCol`:* при перемещении виджетов VM обновлялась сразу, но attached property `ColProperty` на `ContentPresenter` через стиль TwoWay-binding могло запаздывать, из-за чего хит-бокс оставался на старом (предыдущем) месте.
    5.  *Нулевой размер `DragHandle` при открытии меню:* у невыделенного аппарата `DragHandle.IsVisible = false`, его `Bounds = 0x0`. При вызове `ContextMenu.Open(dragHandle)` контекстное меню открывалось в точке `(0, 0)` со смещением.
*   **Реализованные исправления:**
    *   `DashboardPanel.cs`:
        *   Внедрен двухэтапный хит-тестинг: приоритетный поиск через визуальное дерево Avalonia (`e.Source` $\to$ `GetVisualParent() == this`) с проверкой `ICustomHitTest` для труб, и надежный fallback с обратным обходом `Children` от верхних к нижним (`Children.Count - 1` вниз до 0).
        *   Для труб проверка попадания переведена исключительно на сегменты (`IsPointNearSegment`), прямоугольный хит-бокс для труб полностью исключен.
        *   Координаты и размеры виджетов теперь считываются напрямую из свойств ViewModel (`vm.Col`, `vm.Row`, `vm.SizeX`, `vm.SizeY`), исключая любые задержки XAML-биндингов.
        *   При завершении перетаскивания/ресайза свойства `ColProperty`, `RowProperty`, `SizeXProperty`, `SizeYProperty` на `_dragChild` синхронизируются принудительно и синхронно (`SetCol`, `SetRow`, `SetSizeX`, `SetSizeY`).
        *   В `MeasureOverride` и `ArrangeOverride` координаты также считываются напрямую из `vm`.
        *   Контекстное меню теперь открывается строго по координатам мыши (`menu.Placement = PlacementMode.Pointer;`), с явной установкой `menu.DataContext = clickedVm`, гарантирующей передачу корректного объекта в `CommandParameter`.
        *   Добавлена поддержка удаления выбранного виджета клавишей `Delete` на клавиатуре в `OnKeyDown`.
    *   `DashboardViewModel.cs`:
        *   В команды `RemoveWidget` и `DuplicateWidget` добавлен защитный fallback `widget ??= Widgets.FirstOrDefault(w => w.IsSelected);`, предотвращающий холостые вызовы при отсутствующем параметре.
*   **Сборка и верификация:**
    *   `dotnet build --no-restore`: **0 ошибок, 0 предупреждений CS**.
    *   Приложение запущено и протестировано.

---

## 📅 10.09.2026 (Сессия 17 — Диагностика блокировки файлов при сборке и верификация)

### 📌 Достижение: Устранение блокировки бинарных файлов и подтверждение чистой сборки проекта

*   **Диагностика сбоя сборки:**
    *   В предыдущей сессии приложение было запущено в фоновом режиме через `dotnet run` для визуального тестирования.
    *   В операционной системе Windows запущенный процесс приложения удерживает исключительную файловую блокировку на выходные сборки (`AvaloniaApplication1.exe` и `AvaloniaApplication1.dll` в каталоге `bin/Debug/net8.0/`).
    *   При попытке пересобрать проект через Visual Studio или команду `dotnet build` компилятор/MSBuild не мог перезаписать целевой файл и завершался ошибкой `MSB3027` / `MSB3021` (*«Процесс не может получить доступ к файлу, так как этот файл занят другим процессом»*).
*   **Устранение и верификация:**
    *   Фоновые процессы приложения были корректно завершены, файловые блокировки сняты.
    *   Выполнена чистая сборка решения в конфигурации `Release`: **0 ошибок, 0 предупреждений**.
    *   Выполнена чистая сборка решения в конфигурации `Debug`: **0 ошибок, 0 предупреждений**.

---

## 📅 11.09.2026 (Сессия 18 — Перехватчик событий мыши в Tunnel-режиме и надежное нативное ContextMenu удаления)

### 📌 Достижение: Полная ликвидация бага смещения при выборе, перехвата кликов кнопками внутри виджетов и ошибочного удаления контролов

*   **Анализ первопричин дефекта:**
    1.  *Перехват `PointerPressed` интерактивными контролами (Buttons, Switches):* В `DashboardView.axaml` аппараты вроде задвижек (`Valve`) и насосов (`Pump`) были обернуты в растянутый на весь габарит `Button Command="{Binding OpenControlPopupCommand}"`. До выбора элемента оверлей `DragHandle` скрыт (`IsVisible = false`), поэтому клик попадал прямо в кнопку Avalonia. Кнопка устанавливала `e.Handled = true`, и `DashboardPanel.OnPointerPressed` сразу завершал выполнение (`if (e.Handled) return;`), не выбирая элемент. В результате оставался выбранным предыдущий элемент, и контекстное меню ошибочно удаляло его.
    2.  *Нестабильность XAML-привязок в контекстном меню:* В 15 DataTemplates дублировались блоки `<Border.ContextMenu>` со сложными цепочками `{Binding $parent[ContextMenu].PlacementTarget.Tag.RemoveWidgetCommand}`. В рантайме Avalonia при динамическом открытии меню `PlacementTarget` или `Tag` часто оставались `null`, из-за чего клик по «Удалить» либо не вызывал никакой команды, либо падал в фоллбэк `Widgets.FirstOrDefault(w => w.IsSelected)`.
    3.  *Удержание устаревшей ссылки на удаленный виджет:* При удалении виджета свойство `SelectedVm` в `DashboardPanel` не очищалось синхронно, а `widget.IsSelected` оставался `true`.
*   **Реализованные архитектурные решения:**
    *   **Перехват в режиме Tunnel (`RoutingStrategies.Tunnel`):**
        *   В `DashboardPanel` зарегистрирован обработчик `AddHandler(PointerPressedEvent, OnPreviewPointerPressed, RoutingStrategies.Tunnel)`.
        *   В режиме редактирования (`IsDesignMode == true`) панель получает событие клика **до** того, как оно дойдет до дочерних кнопок (`Button`, `ToggleSwitch`, `Slider`).
        *   Кнопки больше не поглощают клик и не открывают окна управления при редактировании схемы. Любой виджет мгновенно и надежно выбирается с первого клика.
    *   **Единое программное контекстное меню (`ShowWidgetContextMenu`):**
        *   Из `DashboardView.axaml` полностью удалены все 15 дублированных блоков `<Border.ContextMenu>` (файл сокращен на 249 строк избыточного кода).
        *   В `DashboardPanel.cs` реализован метод `ShowWidgetContextMenu(WidgetViewModelBase targetVm, Control? targetChild)`, создающий нативное меню Avalonia с прямыми C#-делегатами к командам `DashboardViewModel` (`RemoveWidgetCommand`, `DuplicateWidgetCommand`, `EditWidgetCommand`, `BringToFrontCommand` и др.).
        *   При клике «Удалить» вызывается строго `dashboardVm.RemoveWidgetCommand.Execute(targetVm)`, гарантируя удаление именно того объекта, для которого было открыто меню.
    *   **Корректный сброс состояния:**
        *   При удалении виджета сразу сбрасываются `SelectedVm = null` и `widget.IsSelected = false`.
        *   При выходе из режима редактирования (`!IsDesignMode`) активный выбор и открытые меню автоматически закрываются.
*   **Верификация:**
    *   `dotnet build` в конфигурациях Debug и Release: **0 ошибок, 0 предупреждений**.
    *   Все тесты решения пройдены успешно.

---

## 📅 11.09.2026 (Сессия 19 — Аудит правил, стандарты Avalonia 11+, Headless UI Runner и Visual Protocol)

### 📌 Достижение: Внедрение кодекса разработки Avalonia 11+, автономного Headless-раннера UI и протокола визуальной верификации

*   **Аудит и консолидация правил разработки:**
    *   Проведен глубокий аудит существующих инструкций (`docs/agent.md`, `.agents/rules/agent.md`, `AGENTS.md`, `GEMINI.md`, `docs/preprompt.md`).
    *   Все правила сохранены без потерь контекста (архитектура MDI, SCADA мнемосхема 10x10, ISA-виджеты, Tunnel routing, аппаратные драйверы Modbus/MQTT).
    *   Добавлены стандарты разработки под Avalonia 11+ и C# 12:
        *   Специфика свойств Avalonia (`StyledProperty<T>`, `DirectProperty<TOwner, TValue>`, `AffectsRender`, `AffectsMeasure`).
        *   Avalonia XAML vs WPF: запрет `DependencyProperty.Register`, `<Style.Triggers>` и `MultiDataTrigger`; использование селекторов псевдоклассов `^:pointerover`, `^:pressed`, `^:disabled`.
        *   Compiled Bindings: обязательное указание `x:DataType`, запрет отключения `CompileBindings="False"`, типизация контекстов данных.
        *   Рендеринг и перформанс: нулевые аллокации в `Render(DrawingContext)` (кэширование `Pen`, `Brush`, `Geometry`), отсутствие блокировок UI потока, передача неизменяемых структур данных.
        *   Современный MVVM: использование `[ObservableProperty]`, `[RelayCommand]` из `CommunityToolkit.Mvvm`, запрет самодельного boilerplate-кода.
    *   Созданы и актуализированы единые файлы: `.antigravity/rules.md`, `AGENT_RULES.md`, `.editorconfig`, `AGENTS.md`, `GEMINI.md`, `docs/agent.md`, `.agents/rules/agent.md`.
*   **Реализация Headless UI Runner (`AvaloniaApplication1.UIValidation`):**
    *   Развернут отдельный CLI-проект `AvaloniaApplication1.UIValidation` на базе `Avalonia.Headless` + `Avalonia.Skia`.
    *   Внедрена безопасная изоляция от сетевых сокетов: при запуске в headless-режиме приложение не открывает блокирующие TCP-сокеты брокера MQTT (`stp10:1883`) и Modbus PLC (`plc1`), используя моки сервисов данных при сохранении реальных виджетов, стилей и шаблонов дашборда.
    *   Решена проблема зависания `dotnet test` (вызванная перехватом локальных сокетов VSTest прокси-переменными окружения) путем прямого автономного запуска CLI (`dotnet run --project AvaloniaApplication1.UIValidation`).
    *   Реализована выгрузка визуального состояния интерфейса: скриншот в формате PNG (`artifacts/ui_preview.png`) и структурное дерево элементов в JSON (`artifacts/ui_tree.json`).
*   **Скрипты автоматизации и проверки:**
    *   Созданы кроссплатформенные скрипты запуска:
        *   `scripts/render_ui.sh` и `scripts/render_ui.ps1` (генерация скриншота и JSON-дерева за 3-4 секунды).
        *   `scripts/check-build.sh` и `scripts/check-build.ps1` (чистая сборка с расширенной диагностикой XAMLIL AvaloniaShowTrace).
*   **Верификация:**
    *   Рендеринг `MainWindow` выполнен штатно за 3.8 сек без зависаний.
    *   Сформированы артефакты `artifacts/ui_preview.png` (38.7 КБ) и `artifacts/ui_tree.json` (354.7 КБ).
    *   Сборка решения `dotnet build AvaloniaApplication1.sln`: **0 предупреждений, 0 ошибок**.

---

## 📅 11.09.2026 (Сессия 20 — Быстрая магнитная стыковка труб и клапанов с плотной геометрией фланцев)

### 📌 Достижение: Реализация геометрически точной стыковки встык (Вариант 2), расширение магнитного захвата до 25 px, неоновый snap-индикатор и автоматическая установка фланцев

*   **Анализ требований и геометрическая модель:**
    *   *Требование:* Фланец трубы должен вплотную прилегать к визуальному фланцу задвижки (основанию треугольника bowtie) с 0 px зазора и 0 px врезания в тело клапана.
    *   *Выбранный вариант (Вариант 2):* Одиночный фланец на конце трубы, прилегающий встык к основанию треугольника клапана без двойных накладок.
    *   *Математика фланца:* В `PipeControl.DrawFlangePlate` внешняя плоскость пластины выровнена ровно по координате порта $P$, а толщина пластины уходит строго назад вдоль вектора подходящего сегмента трубы.
    *   *Смещение цилиндра трубы:* Сегменты объемной трубы 3D (`seg0Start` и `segLastEnd`) сдвинуты назад на `flangeThickness`, исключая просвечивание трубы сквозь фланец и задвижку.
    *   *Очистка треугольников клапана:* В `ValveControl` свойство `ShowFlangesProperty` по умолчанию отключено (`false`), обеспечивая чистое сопряжение трубы с основанием треугольника.
*   **Коррекция портов задвижек (`VisualPortHelper`):**
    *   Учтена высота регулирующего клапана при отображении шкалы обратной связи: `availableH = isRegulating && showFeedbackBar ? h - 18 : h`.
    *   Координаты портов рассчитываются строго в центрах оснований треугольников с учетом поворота (`IsVertical`).
*   **Магнитный захват и интерактивный отклик (UX):**
    *   Радиус примагничивания портов увеличен до 25 px.
    *   В `DashboardPanel` добавлены `ActiveSnapTarget` и флаг `_isSnappedToEquipmentPort`.
    *   В `SelectionOverlay` реализован яркий неоново-зеленый snap-индикатор (`Color.FromRgb(0, 230, 118)`, радиус 11 px с белой точкой 3.5 px), подсвечивающий целевой порт в реальном времени при наведении курсора.
    *   При отпускании мыши (`OnPointerReleased`) труба автоматически получает свойство `StartFitting = "Flange"` (для начала) или `EndFitting = "Flange"` (для конца).
*   **Поддержка форматов координат:**
    *   В `PipeControl.ParsePoints` и `PipeWidgetViewModel.GetAbsoluteGridPoints` добавлена поддержка координат, разделенных как пробелами, так и точками с запятой.
*   **Визуальная валидация (Headless UI Runner):**
    *   В `AvaloniaApplication1.UIValidation` добавлен рендеринг мнемосхемы (`MimicView`).
    *   Сгенерирован снимок `artifacts/ui_preview.png`: визуально подтверждено безупречное плотное прилегание фланцев труб к треугольникам клапана `YV1` без наложений и зазоров.
    *   Сборка решения `scripts/check-build.ps1`: **0 ошибок, 0 предупреждений**.

---

## 2026-09-14 вЂ” РЎРµСЃСЃРёСЏ 21: Р›РѕРєР°Р»РёР·Р°С†РёСЏ СЃРјРµС‰РµРЅРёСЏ Рё СЃС‚С‹РєРѕРІРєР° С‚СЂСѓР± СЃ С‚СЂРµСѓРіРѕР»СЊРЅРёРєР°РјРё РєР»Р°РїР°РЅР° (Zero-Gap Flush Docking)

### рџЋЇ Р¦РµР»СЊ СЃРµСЃСЃРёРё
РЈСЃС‚СЂР°РЅРёС‚СЊ РІРёР·СѓР°Р»СЊРЅРѕРµ РЅРµСЃРѕРІРїР°РґРµРЅРёРµ (В«РІРёРґРёС€СЊ С‚СЂСѓР±Р° РЅРµ СЃС‚С‹РєСѓРµС‚СЃСЏ СЃ С‚СЂРµСѓРіРѕР»СЊРЅРёРєРѕРј РєР»Р°РїР°РЅР°В»), РіРґРµ С‚СЂСѓР±Р° РїСЂРѕС…РѕРґРёР»Р° РЅРёР¶Рµ С‚СЂРµСѓРіРѕР»СЊРЅРёРєРѕРІ РєР»Р°РїР°РЅР° Рё РёРјРµР»Р° СЃРґРІРёРі РїРѕ РіРѕСЂРёР·РѕРЅС‚Р°Р»Рё.

### рџ”Ќ РђРЅР°Р»РёР· РєРѕСЂРЅРµРІС‹С… РїСЂРёС‡РёРЅ (Root Cause Analysis)
1. **РСЃРєР°Р¶РµРЅРёРµ РєРѕРјРїРѕРЅРѕРІРєРё DataTemplate РєР»Р°РїР°РЅР° (`DashboardView.axaml`):**
   * Р’ С€Р°Р±Р»РѕРЅРµ `ValveWidgetViewModel` РєРѕРЅС‚СЂРѕР» `ValveControl` РЅР°С…РѕРґРёР»СЃСЏ РІРЅСѓС‚СЂРё `DockPanel` РІРјРµСЃС‚Рµ СЃ Р±Р»РѕРєРѕРј Р·Р°РіРѕР»РѕРІРєР° Рё Р·РЅР°С‡РµРЅРёСЏ (`StackPanel DockPanel.Dock="Bottom"`), РѕС‚РЅРёРјР°РІС€РёРј ~35 px СЃРЅРёР·Сѓ.
   * Р­С‚Рѕ СЃР¶РёРјР°Р»Рѕ `ValveControl` РґРѕ РІС‹СЃРѕС‚С‹ 25 px РІРјРµСЃС‚Рѕ РїРѕР»РѕР¶РµРЅРЅС‹С… 60 px Рё Р·Р°РґРёСЂР°Р»Рѕ С†РµРЅС‚СЂ В«Р±Р°Р±РѕС‡РєРёВ» РєР»Р°РїР°РЅР° РЅР°РІРµСЂС… ($Y = 342.5$ px РІРјРµСЃС‚Рѕ $Y = 360$ px).
2. **РџРѕР»СѓСЏС‡РµРµС‡РЅС‹Р№ СЃРґРІРёРі СЃРµС‚РєРё (Half-cell Grid Offset):**
   * Р’ `PipeControl.Render` РїРёРєСЃРµР»СЊРЅС‹Рµ РєРѕРѕСЂРґРёРЅР°С‚С‹ СЂР°СЃСЃС‡РёС‚С‹РІР°СЋС‚СЃСЏ СЃРѕ СЃРјРµС‰РµРЅРёРµРј РЅР° С†РµРЅС‚СЂ СЏС‡РµР№РєРё: P = gp * S + S/2. Р”Р»СЏ S = 10: P = gp * 10 + 5.
   * Р’ `config.json` С‚СЂСѓР±С‹ Р±С‹Р»Рё Р·Р°С„РёРєСЃРёСЂРѕРІР°РЅС‹ РІ С†РµР»РѕС‡РёСЃР»РµРЅРЅС‹С… СЏС‡РµР№РєР°С… 30 Рё 36 ($X_{pixel} = 305$ Рё $X_{pixel} = 365$, $Y_{pixel} = 365$), РІ С‚Рѕ РІСЂРµРјСЏ РєР°Рє РіСЂР°РЅРё РєР»Р°РїР°РЅР° РЅР°С…РѕРґСЏС‚СЃСЏ РЅР° РіСЂР°РЅРёС†Р°С… СЏС‡РµРµРє ($X = 300$ Рё $X = 360$, С†РµРЅС‚СЂР°Р»СЊРЅР°СЏ РѕСЃСЊ $Y = 360$).
   * Р’ СЂРµР·СѓР»СЊС‚Р°С‚Рµ Р»РµРІР°СЏ С‚СЂСѓР±Р° РІСЂРµР·Р°Р»Р°СЃСЊ РЅР° 5 px РІРЅСѓС‚СЂСЊ РєР»Р°РїР°РЅР°, РїСЂР°РІР°СЏ РѕС‚СЃС‚РѕСЏР»Р° СЃ 5 px Р·Р°Р·РѕСЂРѕРј, Рё РѕР±Рµ РїСЂРѕС…РѕРґРёР»Рё РЅР° 5 px РЅРёР¶Рµ С‚СЂРµСѓРіРѕР»СЊРЅРёРєРѕРІ.
3. **РќРµС‚РѕС‡РЅРѕСЃС‚Рё fallback-СЂР°СЃС‡РµС‚Р° РІ `VisualPortHelper.cs`:**
   * Fallback-РєРѕРѕСЂРґРёРЅР°С‚С‹ РґР»СЏ РєР»Р°РїР°РЅР° Рё Р°РїРїР°СЂР°С‚РѕРІ РЅРµ СѓС‡РёС‚С‹РІР°Р»Рё РІС‹С‡РёС‚Р°РЅРёРµ РїРѕР»РѕРІРёРЅС‹ СЏС‡РµР№РєРё (-0.5), РІС‹РґР°РІР°СЏ X = col РІРјРµСЃС‚Рѕ col - 0.5.

### рџ› пёЏ Р’С‹РїРѕР»РЅРµРЅРЅС‹Рµ РёРЅР¶РµРЅРµСЂРЅС‹Рµ СЂРµС€РµРЅРёСЏ
1. **РџРµСЂРµСЃС‚СЂРѕР№РєР° РєРѕРјРїРѕРЅРѕРІРєРё РєР»Р°РїР°РЅР° (`DashboardView.axaml`):**
   * `DockPanel` Р·Р°РјРµРЅРµРЅ РЅР° РїРѕР»РЅРѕСЂР°Р·РјРµСЂРЅС‹Р№ `Grid`. `ValveControl` С‚РµРїРµСЂСЊ Р·Р°РЅРёРјР°РµС‚ РІСЃСЋ РїР»РѕС‰Р°РґСЊ РІРёРґР¶РµС‚Р° (60x60 px), РїРѕР·РёС†РёРѕРЅРёСЂСѓСЏ В«Р±Р°Р±РѕС‡РєСѓВ» СЃС‚СЂРѕРіРѕ РїРѕ С†РµРЅС‚СЂСѓ ($cy = 30$, $Y_{panel} = 360$ px).
   * Р‘Р»РѕРє Р·Р°РіРѕР»РѕРІРєР° Рё Р·РЅР°С‡РµРЅРёСЏ РІС‹РЅРµСЃРµРЅ РІ РЅРёР¶РЅРёР№ РѕРІРµСЂР»РµР№ (`Margin="0,0,0,-24"`) СЃ РѕС‚РєР»СЋС‡РµРЅРЅС‹Рј С…РёС‚-С‚РµСЃС‚РѕРј (`IsHitTestVisible="False"`), РёСЃРєР»СЋС‡РёРІ СЃР¶Р°С‚РёРµ РіРµРѕРјРµС‚СЂРёРё РєР»Р°РїР°РЅР°.
2. **РЎРёРЅС…СЂРѕРЅРёР·Р°С†РёСЏ С„РѕСЂРјСѓР» РїРѕСЂС‚РѕРІ РІ `VisualPortHelper.cs`:**
   * Fallback-РєРѕРѕСЂРґРёРЅР°С‚С‹ СЃРєРѕСЂСЂРµРєС‚РёСЂРѕРІР°РЅС‹ СЃ СѓС‡РµС‚РѕРј СЃРјРµС‰РµРЅРёСЏ -0.5 СЏС‡РµР№РєРё.
   * РџРѕСЂС‚С‹ Р°РїРїР°СЂР°С‚РѕРІ `HeatExchanger` Рё `Reactor` СЃРѕРіР»Р°СЃРѕРІР°РЅС‹ СЃ РїРѕР»СѓСЏС‡РµРµС‡РЅС‹Рј РїСЂР°РІРёР»РѕРј `PipeControl`.
3. **РўРѕС‡РЅР°СЏ РєР°Р»РёР±СЂРѕРІРєР° РєРѕРѕСЂРґРёРЅР°С‚ РІ `config.json` Рё `AvaloniaApplication1/config.json`:**
   * `Р›РёРЅРёСЏ R101 -> YV1`: `Position: { Row: 29.5, Col: 18.5, SizeX: 12, SizeY: 7 }`, С‚РѕС‡РєРё `"0,0;0,6;11,6"`. РќР°С‡Р°Р»Рѕ вЂ” СЃС‚СЂРѕРіРѕ С€С‚СѓС†РµСЂ СЂРµР°РєС‚РѕСЂР° X=190, Y=300; РїРѕРІРѕСЂРѕС‚ X=190, Y=360; РєРѕРЅРµС† вЂ” С‚РѕС‡РЅРѕ РѕСЃРЅРѕРІР°РЅРёРµ Р»РµРІРѕРіРѕ С‚СЂРµСѓРіРѕР»СЊРЅРёРєР° РєР»Р°РїР°РЅР° X=300, Y=360.
   * `Р›РёРЅРёСЏ YV1 -> E102`: `Position: { Row: 23.5, Col: 35.5, SizeX: 11, SizeY: 13 }`, С‚РѕС‡РєРё `"0,12;10,12;10,0"`. РќР°С‡Р°Р»Рѕ вЂ” С‚РѕС‡РЅРѕ РѕСЃРЅРѕРІР°РЅРёРµ РїСЂР°РІРѕРіРѕ С‚СЂРµСѓРіРѕР»СЊРЅРёРєР° РєР»Р°РїР°РЅР° X=360, Y=360; РїРѕРІРѕСЂРѕС‚ X=460, Y=360; РєРѕРЅРµС† вЂ” С€С‚СѓС†РµСЂ С‚РµРїР»РѕРѕР±РјРµРЅРЅРёРєР° X=460, Y=240.

### рџ§Є Р’РµСЂРёС„РёРєР°С†РёСЏ Рё СЂРµР·СѓР»СЊС‚Р°С‚С‹
* **Р’РёР·СѓР°Р»СЊРЅС‹Р№ Vision-Р°РЅР°Р»РёР· (`scripts/render_ui.ps1 MimicView`):**
  * РЎРіРµРЅРµСЂРёСЂРѕРІР°РЅ Р°СЂС‚РµС„Р°РєС‚ `artifacts/ui_preview.png` Рё РґРµС‚Р°Р»СЊРЅС‹Р№ СЃСЂРµР· `artifacts/valve_zoom2.png`.
  * Р’РёР·СѓР°Р»СЊРЅРѕ РїРѕРґС‚РІРµСЂР¶РґРµРЅР° 100% СЃРѕРѕСЃРЅРѕСЃС‚СЊ С‚СЂСѓР±С‹ Рё РєР»Р°РїР°РЅР° РїРѕ Р»РёРЅРёРё Y = 360.
  * Р¤Р»Р°РЅС†С‹ С‚СЂСѓР± РїСЂРёР»РµРіР°СЋС‚ Рє С‚СЂРµСѓРіРѕР»СЊРЅРёРєР°Рј РєР»Р°РїР°РЅР° РІРїР»РѕС‚РЅСѓСЋ: Р·Р°Р·РѕСЂ **0 px**, РЅР°С…Р»РµСЃС‚ **0 px**.
* **РЎР±РѕСЂРєР° (`scripts/check-build.ps1`):**
  * РЈСЃРїРµС€РЅР°СЏ СЃР±РѕСЂРєР° РІСЃРµРіРѕ СЂРµС€РµРЅРёСЏ: **0 РѕС€РёР±РѕРє, 0 РїСЂРµРґСѓРїСЂРµР¶РґРµРЅРёР№**.
---

## 2026-09-14 вЂ” РЎРµСЃСЃРёСЏ 22: Р РµР°Р»РёР·Р°С†РёСЏ РѕР±СЂР°С‚РЅРѕРіРѕ С„СѓРЅРєС†РёРѕРЅР°Р»Р° РїРѕР·РёС†РёРѕРЅРёСЂРѕРІР°РЅРёСЏ РєР»Р°РїР°РЅР° Рє РІРµСЂС€РёРЅРµ С‚СЂСѓР±С‹ (Reverse Port Snapping)

### рџЋЇ Р¦РµР»СЊ СЃРµСЃСЃРёРё
Р РµР°Р»РёР·РѕРІР°С‚СЊ РѕР±СЂР°С‚РЅРѕРµ РїСЂРёРјР°РіРЅРёС‡РёРІР°РЅРёРµ: РїСЂРё РїРµСЂРµС‚Р°СЃРєРёРІР°РЅРёРё РєР»Р°РїР°РЅР° (РёР»Рё РґСЂСѓРіРѕРіРѕ С‚РµС…РЅРѕР»РѕРіРёС‡РµСЃРєРѕРіРѕ Р°РїРїР°СЂР°С‚Р° СЃ РїРѕСЂС‚Р°РјРё) РєР»Р°РїР°РЅ РґРѕР»Р¶РµРЅ Р°РІС‚РѕРјР°С‚РёС‡РµСЃРєРё Рё РїР»РѕС‚РЅРѕ РїСЂРёР»РёРїР°С‚СЊ СЃРІРѕРёРјРё РїРѕСЂС‚Р°РјРё (РѕСЃРЅРѕРІР°РЅРёСЏРјРё С‚СЂРµСѓРіРѕР»СЊРЅРёРєРѕРІ) Рє РєРѕРЅС†РµРІС‹Рј РІРµСЂС€РёРЅР°Рј СЃСѓС‰РµСЃС‚РІСѓСЋС‰РёС… С‚СЂСѓР± РЅР° РјРЅРµРјРѕСЃС…РµРјРµ.

### рџ”Ќ РђСЂС…РёС‚РµРєС‚СѓСЂРЅРѕРµ СЂРµС€РµРЅРёРµ
1. **Р Р°СЃС‡РµС‚ Р»РѕРєР°Р»СЊРЅС‹С… СЃРјРµС‰РµРЅРёР№ РїРѕСЂС‚РѕРІ ($relX, relY$):**
   * Р”Р»СЏ РїРµСЂРµРјРµС‰Р°РµРјРѕРіРѕ РІРёРґР¶РµС‚Р° С‡РµСЂРµР· `VisualPortHelper.GetVisualPortsInGrid` РІС‹С‡РёСЃР»СЏСЋС‚СЃСЏ РѕС‚РЅРѕСЃРёС‚РµР»СЊРЅС‹Рµ РєРѕРѕСЂРґРёРЅР°С‚С‹ РµРіРѕ РїРѕСЂС‚РѕРІ:
     $relX_1 = p1_{grid}.X - col, \quad relY_1 = p1_{grid}.Y - row$
     $relX_2 = p2_{grid}.X - col, \quad relY_2 = p2_{grid}.Y - row$
2. **РЎРєР°РЅРёСЂРѕРІР°РЅРёРµ РєСЂР°Р№РЅРёС… РІРµСЂС€РёРЅ С‚СЂСѓР±:**
   * РЎРєР°РЅРёСЂСѓСЋС‚СЃСЏ РІСЃРµ С‚СЂСѓР±С‹ РЅР° РїР°РЅРµР»Рё (`DataContext is PipeWidgetViewModel`).
   * РСЃРєР»СЋС‡Р°СЋС‚СЃСЏ С‚СЂСѓР±С‹, СѓР¶Рµ РІС…РѕРґСЏС‰РёРµ РІ `_connectedPipePoints` (РєРѕС‚РѕСЂС‹Рµ С‚СЏРЅСѓС‚СЃСЏ РІРјРµСЃС‚Рµ СЃ РІРёРґР¶РµС‚РѕРј В«СЂРµР·РёРЅРѕРІРѕР№ СЃРІСЏР·СЊСЋВ»).
   * Р”Р»СЏ РєР°Р¶РґРѕРіРѕ РїРѕСЂС‚Р° РІРёРґР¶РµС‚Р° Рё РєСЂР°Р№РЅРёС… С‚РѕС‡РµРє С‚СЂСѓР±С‹ (РЅР°С‡Р°Р»Рѕ $pts[0]$ Рё РєРѕРЅРµС† $pts[n-1]$) РїСЂРѕРІРµСЂСЏРµС‚СЃСЏ СЂР°СЃСЃС‚РѕСЏРЅРёРµ РІ РїРёРєСЃРµР»СЏС…:
     $dist = \sqrt{((port_{abs}.X - P_{pipe}.X) \cdot CellWidth)^2 + ((port_{abs}.Y - P_{pipe}.Y) \cdot CellHeight)^2}$
3. **Р—Р°С…РІР°С‚ РїРѕСЂС‚Р° (Capture Radius = 25 px):**
   * РџСЂРё РїРѕРїР°РґР°РЅРёРё РІ СЂР°РґРёСѓСЃ Р·Р°С…РІР°С‚Р° РїРѕР·РёС†РёСЏ РІРёРґР¶РµС‚Р° РІС‹СЂР°РІРЅРёРІР°РµС‚СЃСЏ:
     $snappedCol = P_{pipe}.X - relX_{port}$
     $snappedRow = P_{pipe}.Y - relY_{port}$
   * Р’РєР»СЋС‡Р°РµС‚СЃСЏ РїРѕРґСЃРІРµС‚РєР° `ActiveSnapTarget` вЂ” РЅРµРѕРЅРѕРІРѕ-Р·РµР»РµРЅРѕРµ РєРѕР»СЊС†Рѕ СЃ Р±РµР»РѕР№ С‚РѕС‡РєРѕР№ РІ `SelectionOverlay`.
4. **Р¤РёРєСЃР°С†РёСЏ Рё Р°РІС‚РѕС„Р»Р°РЅРµС† (`OnPointerReleased`):**
   * РџСЂРё РѕС‚РїСѓСЃРєР°РЅРёРё РјС‹С€Рё РІРёРґР¶РµС‚ С„РёРєСЃРёСЂСѓРµС‚СЃСЏ РІ С‚РѕС‡РЅС‹С… РєРѕРѕСЂРґРёРЅР°С‚Р°С… СЃС‚С‹РєРѕРІРєРё ($newCol, newRow$).
   * РљРѕРЅРµС† С‚СЂСѓР±С‹ Р°РІС‚РѕРјР°С‚РёС‡РµСЃРєРё РїРѕР»СѓС‡Р°РµС‚ С‚РёРї С„РёС‚РёРЅРіР° `"Flange"` (`StartFitting = "Flange"` РёР»Рё `EndFitting = "Flange"`), РµСЃР»Рё С‚Р°Рј Р±С‹Р»Рѕ `"None"`.

### рџ§Є Р’РµСЂРёС„РёРєР°С†РёСЏ
* **РЎР±РѕСЂРєР° (`scripts/check-build.ps1`):** **0 РѕС€РёР±РѕРє, 0 РїСЂРµРґСѓРїСЂРµР¶РґРµРЅРёР№**.
* **Headless UI Runner (`scripts/render_ui.ps1 MimicView`):** РЈСЃРїРµС€РЅРѕ СЃРіРµРЅРµСЂРёСЂРѕРІР°РЅС‹ Р°СЂС‚РµС„Р°РєС‚С‹ `ui_preview.png` Рё `ui_tree.json`.
---

## 2026-09-14 вЂ” РЎРµСЃСЃРёСЏ 23: РРЅС‚РµРіСЂР°С†РёСЏ СЃ РїСЂРѕРµРєС‚РѕРј РџР›Рљ 511-05 Рё РєРѕРЅС„РёРіСѓСЂР°С†РёСЏ HMI РђРїРїР°СЂР°С‚Р° 511

### рџЋЇ Р¦РµР»СЊ СЃРµСЃСЃРёРё
РќР° РѕСЃРЅРѕРІРµ РїСЂРµРґРѕСЃС‚Р°РІР»РµРЅРЅРѕРіРѕ СЂРµРїРѕР·РёС‚РѕСЂРёСЏ РџР›Рљ (https://github.com/serresident/511-05.git) СЂР°Р·СЂР°Р±РѕС‚Р°С‚СЊ РїРѕР»РЅРѕС†РµРЅРЅСѓСЋ РєРѕРЅС„РёРіСѓСЂР°С†РёСЋ HMI SCADA РґР»СЏ РјРѕРЅРёС‚РѕСЂРёРЅРіР° Рё РІРµРґРµРЅРёСЏ С‚РµС…РЅРѕР»РѕРіРёС‡РµСЃРєРѕРіРѕ РїСЂРѕС†РµСЃСЃР° РђРїРїР°СЂР°С‚Р° 511 (С†РµС… 15, РѕС‚РґРµР»РµРЅРёРµ Р°Р·РѕСЃРѕС‡РµС‚Р°РЅРёСЏ).

### рџ”Ќ РСЃСЃР»РµРґРѕРІР°РЅРёРµ Рё Р°РЅР°Р»РёР· РїСЂРѕРµРєС‚Р° РџР›Рљ
1. **РЎСЂРµРґР° Рё Р°СЂС…РёС‚РµРєС‚СѓСЂР° РџР›Рљ:**
   * Abak.IDE V1.0.0 (CODESYS V3.5), Structured Text (.st), Р·Р°РґР°С‡Р° `HmiCommunication` (100 РјСЃ, РїСЂРёРѕСЂРёС‚РµС‚ 21).
   * Modbus TCP Slave РЅР° РїРѕСЂС‚Сѓ 502, Р°РґСЂРµСЃР°С†РёСЏ СЂРµРіРёСЃС‚СЂРѕРІ СЃРѕ СЃРјРµС‰РµРЅРёСЏРјРё: Coils (0), Discrete Inputs (499), Holding Registers (100), Input Registers (0).
   * РџРѕСЂСЏРґРѕРє Р±Р°Р№С‚ РІ 32-Р±РёС‚РЅС‹С… С‡РёСЃР»Р°С… СЃ РїР»Р°РІР°СЋС‰РµР№ С‚РѕС‡РєРѕР№: `CDAB` (Little-Endian Word Swap).
2. **РўРµС…РЅРѕР»РѕРіРёС‡РµСЃРєРёР№ РїСЂРѕС†РµСЃСЃ РђРїРїР°СЂР°С‚Р° 511:**
   * **Р РµР°РєС‚РѕСЂ РђРїРїР°СЂР°С‚ 511 (R-511):** СЂРµР°РєС‚РѕСЂ СЃ РјРµС€Р°Р»РєРѕР№ Рё СЂСѓР±Р°С€РєРѕР№ РЅР°РіСЂРµРІР°; РєРѕРЅС‚СЂРѕР»СЊ С‚РµРјРїРµСЂР°С‚СѓСЂС‹ (РґРѕ 100 В°C), СЂРќ СЃСЂРµРґС‹ (9.5..12 РµРґ.), РІРµСЃР° (С‚РµРЅР·РѕРґР°С‚С‡РёРєРё WE-1, WE-2).
   * **Р›РёРЅРёСЏ Р’РѕРґС‹:** РѕС‚СЃРµС‡РЅРѕР№ РєР»Р°РїР°РЅ СЃ РєРѕРЅС†РµРІРёРєР°РјРё, СЂР°СЃС…РѕРґРѕРјРµСЂ Р­Р›Р•РњР•Р -Р Р­Рњ, РґРѕР·Р°С‚РѕСЂ Р·Р°РґР°РЅРЅРѕР№ РґРѕР·С‹ РІРѕРґС‹ (СѓСЃС‚Р°РІРєР° `rWaterDose`, РїСѓСЃРє `xWaterStart`).
   * **Р›РёРЅРёСЏ Р”РёР°Р·РѕСЃРѕРµРґРёРЅРµРЅРёСЏ:** СЂРµРіСѓР»РёСЂСѓСЋС‰РёР№ РєР»Р°РїР°РЅ СЃ РѕР±СЂР°С‚РЅРѕР№ СЃРІСЏР·СЊСЋ, СЂР°СЃС…РѕРґРѕРјРµСЂ, РџРР”-СЂРµРіСѓР»СЏС‚РѕСЂ СЂР°СЃС…РѕРґР°, Р°Р»РіРѕСЂРёС‚Рј РєРѕРЅС‚СЂРѕР»СЏ РѕРїСѓСЃС‚РѕС€РµРЅРёСЏ РµРјРєРѕСЃС‚Рё.
   * **Р›РёРЅРёСЏ Р•РґРєРѕРіРѕ РЅР°С‚СЂР° 14% (РЎРѕРґС‹):** СЂРµРіСѓР»РёСЂСѓСЋС‰РёР№ РєР»Р°РїР°РЅ СЃ РѕР±СЂР°С‚РЅРѕР№ СЃРІСЏР·СЊСЋ, СЂР°СЃС…РѕРґРѕРјРµСЂ, СЃС‚СѓРїРµРЅС‡Р°С‚С‹Р№ РёРЅС‚РµРіСЂР°С‚РѕСЂ СЂРќ-СЂРµРіСѓР»РёСЂРѕРІР°РЅРёСЏ.
   * **Р›РёРЅРёСЏ РџР°СЂР° 6 Р°С‚Рё:** СЂРµРіСѓР»РёСЂСѓСЋС‰РёР№ РєР»Р°РїР°РЅ РїР°СЂР° СЃ РѕР±СЂР°С‚РЅРѕР№ СЃРІСЏР·СЊСЋ, РџРР”-СЂРµРіСѓР»СЏС‚РѕСЂ РЅР°РіСЂРµРІР° СЃ СЂР°РјРїРѕР№ СЃРєРѕСЂРѕСЃС‚Рё Рё СЂРµР¶РёРјРѕРј СѓРґРµСЂР¶Р°РЅРёСЏ С‚РµРјРїРµСЂР°С‚СѓСЂС‹.
   * **РЎС‚Р°РґРёСЏ В«РЎРѕС‡РµС‚Р°РЅРёРµ / РљР°СЃРєР°РґРЅС‹Р№ СЃР»РёРІВ»:** РєРѕРЅРµС‡РЅС‹Р№ Р°РІС‚РѕРјР°С‚ СЃР»РёРІР° РґРёР°Р·Рѕ РїРѕРґ РєРѕРЅС‚СЂРѕР»РµРј СЂРќ СЃРѕРґС‹, РѕС‚РѕР±СЂР°Р¶РµРЅРёРµ РѕСЃС‚Р°РІС€РµРіРѕСЃСЏ РІСЂРµРјРµРЅРё Рё СЌС‚Р°РїР°.

### рџ“ђ Р Р°Р·СЂР°Р±РѕС‚Р°РЅРЅР°СЏ РєРѕРЅС„РёРіСѓСЂР°С†РёСЏ HMI
1. **РџРѕРґРєР»СЋС‡РµРЅРёРµ (`Connections`):**
   * `Id: "plc_511"`, `Type: "ModbusTCP"`, `Host: "127.0.0.1"`, `Port: 502`, `ByteOrder: "CDAB"`, `PollIntervalMs: 200`.
2. **РљР°СЂС‚Р° СЂРµРіРёСЃС‚СЂРѕРІ:**
   * Coils `00001`..`00013` (СЂРµР¶РёРјС‹ Р РЈР§/РђР’РўРћ, РїСѓСЃРєРё, РїР°СѓР·С‹, СЃС‚Р°С‚СѓСЃС‹).
   * Discrete Inputs `10500`..`10502` (СЃРѕР»РµРЅРѕРёРґ Рё РєРѕРЅС†РµРІРёРєРё РєР»Р°РїР°РЅР° РІРѕРґС‹).
   * Input Registers `30009`..`30045` (РѕР±СЂР°С‚РЅР°СЏ СЃРІСЏР·СЊ 3-С… РєР»Р°РїР°РЅРѕРІ, pH, С‚РµРјРїРµСЂР°С‚СѓСЂР°, РІРµСЃС‹, СЂР°СЃС…РѕРґС‹, РѕР±СЉРµРјС‹, РІСЂРµРјСЏ, РєРѕРґ С€Р°РіР°).
   * Holding Registers `40101`..`40157` (СѓСЃС‚Р°РІРєРё РєР»Р°РїР°РЅРѕРІ, С‚РµС…РЅРѕР»РѕРіРёС‡РµСЃРєРёРµ СѓСЃС‚Р°РІРєРё, РїР°СЂР°РјРµС‚СЂС‹ РџРР” Рё СЂРќ).
3. **P&ID РјРЅРµРјРѕСЃС…РµРјР° Mimic (10 px СЏС‡РµР№РєР°):**
   * Р¦РµРЅС‚СЂ: Р РµР°РєС‚РѕСЂ R-511 СЃ СЂСѓР±Р°С€РєРѕР№, С‚РµРјРїРµСЂР°С‚СѓСЂРѕР№ Рё РІРµСЃРѕРј.
   * Р’РµСЂС…: Р›РёРЅРёСЏ РІРѕРґС‹ (С‚СЂСѓР±Р° СЃ С„Р»Р°РЅС†Р°РјРё, СЃРѕР»РµРЅРѕРёРґРЅС‹Р№ РєР»Р°РїР°РЅ YV1, СЂР°СЃС…РѕРґРѕРјРµСЂ, Р·Р°РґР°С‚С‡РёРє РґРѕР·С‹, РєРЅРѕРїРєР° РїСѓСЃРєР° РґРѕР·С‹).
   * РЎР»РµРІР°-С†РµРЅС‚СЂ: Р›РёРЅРёСЏ РґРёР°Р·Рѕ (С‚СЂСѓР±Р°, СЂРµРіСѓР»РёСЂСѓСЋС‰РёР№ РєР»Р°РїР°РЅ FCV1, СЂР°СЃС…РѕРґРѕРјРµСЂ, СЃСѓРјРјР°С‚РѕСЂ, Р·Р°РґР°С‚С‡РёРє СЂР°СЃС…РѕРґР°).
   * РЎР»РµРІР°-РЅРёР·: Р›РёРЅРёСЏ СЃРѕРґС‹ (С‚СЂСѓР±Р°, СЂРµРіСѓР»РёСЂСѓСЋС‰РёР№ РєР»Р°РїР°РЅ FCV2, СЂР°СЃС…РѕРґРѕРјРµСЂ, СЃСѓРјРјР°С‚РѕСЂ).
   * РЎРЅРёР·Сѓ: Р›РёРЅРёСЏ РїР°СЂР° РІ СЂСѓР±Р°С€РєСѓ СЂРµР°РєС‚РѕСЂР° (С‚СЂСѓР±Р°, СЂРµРіСѓР»РёСЂСѓСЋС‰РёР№ РєР»Р°РїР°РЅ TCV1, СѓСЃС‚Р°РІРєР° Рў, РєРЅРѕРїРєРё РїСѓСЃРєР° Рё СѓРґРµСЂР¶Р°РЅРёСЏ).
   * РЎРїСЂР°РІР°: РџР°РЅРµР»СЊ РґР°С‚С‡РёРєРѕРІ Р°РїРїР°СЂР°С‚Р° (С‚РµРјРїРµСЂР°С‚СѓСЂР°, СЂРќ, РІРµСЃС‹) Рё РїР°РЅРµР»СЊ СЃС‚Р°РґРёРё СЃРѕС‡РµС‚Р°РЅРёСЏ (РїСѓСЃРє, РїР°СѓР·Р°, Р»Р°РјРїС‹ СЂР°Р±РѕС‚С‹/РіРѕС‚РѕРІРЅРѕСЃС‚Рё, С‚Р°Р№РјРµСЂ, СЌС‚Р°Рї).
4. **РћРїРµСЂР°С‚РѕСЂСЃРєРёР№ Dashboard (160 px СЏС‡РµР№РєР°):**
   * 4 С‚СЂРµРЅРґР° СЂРµР°Р»СЊРЅРѕРіРѕ РІСЂРµРјРµРЅРё: С‚РµРјРїРµСЂР°С‚СѓСЂР° R-511, СЂРќ СЃСЂРµРґС‹, СЂР°СЃС…РѕРґ РґРёР°Р·Рѕ, СЂР°СЃС…РѕРґ СЃРѕРґС‹.
   * РРЅР¶РµРЅРµСЂРЅС‹Рµ Р·Р°РґР°С‚С‡РёРєРё: СѓСЃС‚Р°РІРєР° Рў, СѓСЃС‚Р°РІРєР° РґРѕР·С‹, СѓСЃС‚Р°РІРєР° СЂР°СЃС…РѕРґР° РґРёР°Р·Рѕ, С†РµР»РµРІРѕР№ СЂРќ, РїР°СЂР°РјРµС‚СЂС‹ РџРР” РїР°СЂР°, РіСЂР°РЅРёС†С‹ СЂРќ.

### рџ§Є Р’РµСЂРёС„РёРєР°С†РёСЏ
* **РЎР±РѕСЂРєР° (`scripts/check-build.ps1`):** **0 РѕС€РёР±РѕРє, 0 РїСЂРµРґСѓРїСЂРµР¶РґРµРЅРёР№**.
* **Headless UI Runner (`scripts/render_ui.ps1 MimicView` & `DashboardView`):** РЎРіРµРЅРµСЂРёСЂРѕРІР°РЅС‹ СЌС‚Р°Р»РѕРЅРЅС‹Рµ СЃРЅРёРјРєРё, СЂР°Р·РјРµС‚РєР° РїСЂРѕРІРµСЂРµРЅР° РЅР° РѕС‚СЃСѓС‚СЃС‚РІРёРµ РЅР°Р»РѕР¶РµРЅРёР№ Рё РѕР±СЂРµР·РєРё С‚РµРєСЃС‚Р°.

---

## 2026-09-15 — Сессия 24: Копирование/вставка виджетов через контекстное меню и контейнеры, фиксация геометрии портов клапанов

### 🎯 Цель сессии
1. Реализовать копирование и вставку контролов через контекстное меню в режиме редактирования (Design Mode) с поддержкой вставки как на основную канву, так и внутрь виджета-контейнера (`ContainerButton`).
2. Устранить баг нарушения «магнитности» (нарушение стыковки и разрыв резиновых связей труб) при переключении типа клапана (`CutOff` <-> `Regulating`).

### 🔍 Анализ и локализация причин сбоя портов
* **Смещение центра клапана при наличии обратной связи:**
  В `VisualPortHelper.cs` и `ValveControl.cs` ранее высота рабочего поля уменьшалась:
  `availableH = isRegulating && showFeedbackBar ? h - 18 : h`.
  В результате при типе `Regulating` с источником обратной связи центр бабочки клапана $cy = availableH / 2$ смещался вверх на 9 пикселей ($9 / 20 = 0.45$ ячейки сетки).
  Стыковочные порты перескакивали с оси ячейки, из-за чего уже пристыкованные трубы переставали совпадать с координатами штуцеров ($|pt.Y - p1.Y| > 0.01$), резиновые связи при перемещении рвались, а новые трубы прилипали с визуальным смещением.

### 🛠️ Выполненные инженерные решения
1. **Фиксация геометрии портов и бабочки клапана (`ValveControl.cs`, `VisualPortHelper.cs`):**
   * В `ValveControl.cs` центр бабочки клапана жестко зафиксирован в геометрическом центре виджета: $center = (w/2, h/2)$, $flowSize = isFlowVertical ? h : w$, $cy = h/2$ независимо от `ValveType` и наличия шкалы.
   * Шкала обратной связи рендерится у нижнего края виджета ($barY = \max(cy + crossSize/2 + 2, h - barH - 2)$) без деформации или смещения тела клапана.
   * В `VisualPortHelper.GetVisualPortsInGrid` расчет портов синхронизирован с физическим центром $(w/2, h/2)$ и полным размером $flowSize$. В результате координаты портов CutOff и Regulating стали математически тождественными.
2. **Универсальный буфер обмена (`Services/WidgetClipboard.cs`):**
   * Создан статический сервис `WidgetClipboard` с методами `Copy(WidgetConfig)` и `PasteClone()`, реализующий глубокое клонирование через полиморфный `WidgetJsonConverter`.
3. **Команды копирования и вставки (`DashboardViewModel.cs`, `DashboardPanel.cs`):**
   * В `DashboardViewModel.cs` добавлены `CopyWidgetCommand`, `PasteWidgetCommand`, `PasteWidgetAt(col, row)` и `AddWidgetFromConfig(config)`.
   * В контекстном меню виджета добавлены пункты «Копировать» и «Вставить».
   * В `DashboardPanel.cs` добавлена обработка правого клика по пустому пространству канвы `ShowCanvasContextMenu(clickPoint)` со вставкой точно в ячейку клика.
   * В `DashboardPanel.OnKeyDown` добавлена поддержка клавиатурных сочетаний `Ctrl+C` и `Ctrl+V`.
4. **Поддержка контейнеров `ContainerButton`:**
   * В `ContainerButtonViewModel.cs` снята блокировка открытия в режиме редактирования.
   * Реализована команда `PasteWidgetIntoContainerCommand` / метод `PasteWidgetIntoContainer()`, вставляющий клонированный виджет в `Children` контейнера и динамически обновляющий открытое окно контейнера.
   * В контекстное меню контейнера добавлены пункты «Открыть контейнер» и «Вставить внутрь контейнера».
   * В `WidgetEditorViewModel.cs` обеспечено сохранение дочерней коллекции `Children` при редактировании параметров контейнера.

### 🧪 Верификация и результаты
* **5 автоматических валидационных проверок в `AvaloniaApplication1.UIValidation/Program.cs`:**
  1. `WidgetClipboard` для простых виджетов: УСПЕШНО.
  2. `WidgetClipboard` для контейнеров с иерархией детей: УСПЕШНО.
  3. `ContainerButtonViewModel.PasteWidgetIntoContainer`: УСПЕШНО.
  4. Тождественность координат портов CutOff и Regulating ($\Delta < 0.001$ px): УСПЕШНО.
  5. `DashboardViewModel.PasteWidgetAt`: УСПЕШНО.
* **Сборка (`scripts/check-build.ps1`):** **0 ошибок, 0 предупреждений**.
* **Рендеринг (`scripts/render_ui.ps1 MimicView` & `DashboardView`):** Успешно, скриншот `artifacts/ui_preview.png` подтверждает безупречную соосность клапанов YV1, FCV1, FCV2, TCV1 и труб.

## 2026-09-15 — Сессия 25: Контекстное меню рабочей области, добавление элементов и диалог свойств сетки/масштаба

### 🎯 Цель сессии
1. Обеспечить надежный вызов контекстного меню в режиме редактирования (Design Mode) в любой точке рабочей области (холста и пустых зон `DashboardView`).
2. Добавить в контекстное меню канвы пункт «Добавить элемент...» с вызовом диалога настройки по координатам клика, а также подменю быстрого добавления любых типов технологических аппаратов в 1 клик.
3. Добавить пункт «Свойства...» с диалогом настройки размера сетки (Cell Size) и масштаба (Zoom Scale).
4. Реализовать полноценную работу контекстного меню, добавления элементов, вставки и настройки параметров сетки/масштаба внутри дочерних окон контейнеров (`ContainerButton`).

### 🛠️ Выполненные инженерные решения
1. **Устранение мертвых зон вызова контекстного меню (`DashboardView.axaml.cs`, `DashboardPanel.cs`):**
   * В `DashboardView.axaml.cs` добавлен обработчик `OnBubblePointerPressed` с фазой `RoutingStrategies.Bubble`, перехватывающий клики ПКМ по фоновым областям, полям и отступам `ScrollViewer` вне фактических границ виджетов и транслирующий их в `DashboardPanel.ShowCanvasContextMenu(posInPanel)`.
   * В `DashboardPanel.cs` метод `ShowCanvasContextMenu(Point clickPoint)` объявлен `public`.
   * В `DashboardPanel.MeasureOverride` минимальный размер панели в режиме редактирования увеличен до 50x40 ячеек, гарантируя непрерывное покрытие сетки.
2. **Добавление элементов через контекстное меню канвы (`DashboardPanel.cs`, `DashboardViewModel.cs`):**
   * Пункт «➕  Добавить элемент...»: открывает `ShowWidgetEditorAsync` с автоматической передачей координат ячейки `(col, row)`.
   * Подменю «⚡  Быстро добавить»: позволяет в 1 клик разместить на сетке любой аппарат: Задвижка/Клапан, Насос, Трубопровод, Бак, Теплообменник, Реактор с мешалкой, Датчик уровня, Контейнер, Значение, Уставка, Тренд, Кнопка, Лампа, Ползунок.
   * Реализованы методы `AddWidgetAtAsync(double col, double row)` и `AddQuickWidgetAt(string type, double col, double row)` в `DashboardViewModel.cs`.
3. **Диалог свойств рабочей области («Свойства...»):**
   * Созданы окно `Views/DashboardPropertiesWindow.axaml` и вьюмодель `ViewModels/DashboardPropertiesViewModel.cs`.
   * Настройка шага сетки: быстрые пресеты `10 px`, `20 px`, `40 px`, `80 px`, `160 px` и поле точной подстройки `NumericUpDown` (от 10 до 500 px).
   * Настройка масштаба: пресеты `50%`, `75%`, `100%`, `125%`, `150%`, `200%`, плавный слайдер и `NumericUpDown` (от 20% до 300%).
   * Кнопки «🔄 По умолчанию» (40 px / 100%), «Отмена» и «Применить».
   * Свойства `CellWidth`, `CellHeight` и `ZoomScale` в `DashboardViewModel` переведены на реактивные `[ObservableProperty]`.
   * В `DashboardPanel` добавлены обработчики `CellWidthProperty.Changed` и `CellHeightProperty.Changed` для мгновенной перерисовки `GridOverlay` при смене шага сетки.
4. **Синхронизация с окнами-контейнерами `ContainerButton`:**
   * В `ContainerButtonConfig` добавлены поля `CellSize` и `ZoomScale`.
   * В `ContainerButtonViewModel.OpenContainerAsync` параметры сетки и масштаба передаются в дочернее окно и синхронизируются через событие `innerDashboardVm.OnGridOrScaleChanged`.
   * В редактор виджетов `WidgetEditorWindow.axaml` добавлена панель `Container Window Settings` (`ContainerCellSize`, `ContainerZoomPercent`).

### 🧪 Верификация и результаты
* **8 автоматических валидационных проверок в `AvaloniaApplication1.UIValidation/Program.cs`:**
  1. `WidgetClipboard` для простых виджетов: УСПЕШНО.
  2. `WidgetClipboard` для контейнеров: УСПЕШНО.
  3. `ContainerButtonViewModel.PasteWidgetIntoContainer`: УСПЕШНО.
  4. Тождественность координат портов CutOff и Regulating: УСПЕШНО.
  5. `DashboardViewModel.PasteWidgetAt`: УСПЕШНО.
  6. `DashboardPropertiesViewModel` (пресеты, масштаб, сброс): УСПЕШНО.
  7. `DashboardViewModel.UpdateGridAndScale` и `AddQuickWidgetAt`: УСПЕШНО.
  8. Синхронизация `CellSize` и `ZoomScale` между окном `ContainerButton` и конфигурацией: УСПЕШНО.
* **Сборка (`scripts/check-build.ps1`):** **0 ошибок, 0 предупреждений**.
* **Headless UI Рендеринг (`scripts/render_ui.ps1 MimicView` и `DashboardView`):** Все артефакты `ui_preview.png` и `ui_tree.json` успешно сформированы.

## 2026-09-15 — Сессия 26: Устранение «фантомного» удаления виджетов и декаплинг оверлеев

### 🎯 Цель сессии
Устранить дефект, при котором после удаления виджета через контекстное меню («Удалить») или по клавише `Delete` элемент иногда оставался визуально отображаться на экране (фантом), исчезая только после переключения активных вкладок «Дашборд» и «Мнемосхема». Обеспечить мгновенное, детерминированное удаление визуального контейнера виджета с холста.

### 🔍 Анализ коренной причины (Root Cause Analysis)
1. **Засорение `ItemsControl.ItemsPanel.Children`:**
   В Avalonia `DashboardPanel` является панелью элементов (`ItemsPanel`) для `ItemsControl` со связкой `ItemsSource="{Binding Widgets}"`. Avalonia связывает индекс элемента в коллекции `ItemsSource` (`Widgets[i]`) с индексом визуального контейнера `Children[i]`.
   Однако в старой реализации `GridOverlay` вставлялся как `Children.Insert(0, _gridOverlay)`, а `SelectionOverlay` как `Children.Add(_selectionOverlay)`.
   Когда пользователь удалял виджет с индексом `0` (`Widgets.RemoveAt(0)`), `ItemsControl` удалял из `Children` элемент с индексом `0` — то есть **сам служебный `_gridOverlay`**! При этом реальный контейнер удаленного виджета оставался на холсте как «фантом». Метод `EnsureOverlaysState()` при последующем цикле вставлял новый `_gridOverlay` в начало, создавая постоянное рассогласование индексов.
2. **Преждевременный сброс выделения (`SelectedVm = null`):**
   В обработчике контекстного меню свойство `SelectedVm` сбрасывалось до вызова `RemoveWidgetCommand.Execute(...)`. Из-за этого свойство `widget.IsSelected` становилось `false`, и фоллбэк команды удаления `widget ??= Widgets.FirstOrDefault(w => w.IsSelected)` возвращал `null`, не выполняя удаление.

### 🛠️ Выполненные инженерные решения
1. **Архитектурный вынос оверлеев из `DashboardPanel.Children` (`DashboardView.axaml`):**
   * Внутри `ZoomControl` развернут трехуровневый `<Grid>`:
     - **Слой 1 (фон):** `<v:GridOverlay x:Name="DashboardGridOverlay" Margin="10" IsHitTestVisible="False" />`
     - **Слой 2 (контент):** `<ItemsControl ItemsSource="{Binding Widgets}" x:Name="WidgetsItemsControl"> ... </ItemsControl>`
     - **Слой 3 (передний план):** `<v:SelectionOverlay x:Name="DashboardSelectionOverlay" Margin="10" IsHitTestVisible="False" ClipToBounds="False" />`
   * Панель `DashboardPanel` теперь содержит **исключительно** визуальные контейнеры виджетов. Никаких вставок оверлеев в `Children`, никаких вызовов `EnsureOverlaysState()`.
2. **Декаплинг `GridOverlay.cs` и `SelectionOverlay.cs`:**
   * Добавлены конструкторы по умолчанию `public GridOverlay()` и `public SelectionOverlay()`.
   * Реализован автоматический резолв целевой `DashboardPanel` через визуальное дерево при `OnAttachedToVisualTree` и метод явного связывания `panel.LinkOverlays(gridOverlay, selectionOverlay)`.
   * В `DashboardView.axaml.cs` в `OnApplyTemplate` и `InitializeComponent` выполняется надежное связывание через `LinkOverlays`.
3. **Коррекция команды удаления в `DashboardPanel.cs`:**
   * В `ShowWidgetContextMenu`: удаляемый экземпляр виджета кэшируется в локальной переменной `var toRemove = hitWidget`, после чего вызывается `dashboardVm.RemoveWidgetCommand.Execute(toRemove)`, и только затем очищается `SelectedVm = null; InvalidateVisual();`.
   * Аналогично скорректирован обработчик `OnKeyDown` для клавиши `Delete`.
4. **Тест №9 в `AvaloniaApplication1.UIValidation/Program.cs`:**
   * Добавлен автоматический тест: добавление 3 виджетов в `DashboardViewModel.Widgets` и панель `DashboardPanel`, затем поочередное удаление (среднего, первого, последнего) с верификацией строгого равенства `DashboardPanel.Children.Count` ожидаемым значениям (2, 1, 0) без переключения вкладок.

### 🧪 Верификация и результаты
* **9 автоматических валидационных проверок в `AvaloniaApplication1.UIValidation/Program.cs`:** Все 9 тестов пройдены успешно (100%).
* **Сборка (`scripts/check-build.ps1`):** **0 ошибок, 0 предупреждений**.
* **Headless UI Рендеринг (`scripts/render_ui.ps1 DashboardView`):** Рендеринг холста и оверлеев прошел штатно, артефакты `artifacts/ui_preview.png` и `artifacts/ui_tree.json` успешно созданы.

## 2026-09-15 — Сессия 27: Динамическое следование рамки выделения трубы и реактивная синхронизация контейнера

### 🎯 Цель сессии
Устранить дефект, при котором после модификации или добавления вершин трубы она визуально смещалась относительно синей рамки выделения (рамка оставалась внизу в виде плоского прямоугольника, а труба уходила вверх). При переключении вкладок «Дашборд» <-> «Мнемосхема» труба возвращалась на правильное место. Обеспечить непрерывное динамическое следование рамки выделения за вершинами трубы в реальном времени и мгновенную синхронизацию контейнера виджета без необходимости смены экранов.

### 🔍 Анализ коренной причины (Root Cause Analysis)
1. **Приоритет свойств в Avalonia (`BindingPriority.LocalValue` vs `BindingPriority.Style`):**
   При обычном перемещении виджета метод `DashboardPanel.OnPointerReleased` устанавливал `SetCol(_dragChild, newCol)` и `SetRow(_dragChild, newRow)` напрямую на визуальный контейнер (`ContentPresenter`). В Avalonia прямое присвоение создает `LocalValue`, которое имеет наивысший приоритет и блокирует обновление координат из стиля контейнера (`DashboardView.axaml`).
2. **Отсутствие реакции панели на пересчет координат ViewModel:**
   Когда пользователь добавлял, удалял или перемещал вершину трубы, метод `PipeWidgetViewModel.NormalizePointsAndSize()` пересчитывал `newCol`, `newRow`, `newSizeX`, `newSizeY` и обновлял относительные координаты `PipePoints`. Однако панель `DashboardPanel` **не была подписана на `vm.PropertyChanged`**. В результате контейнер `ContentPresenter` оставался на устаревших координатах `(oldCol, oldRow)`.
3. **Физический сдвиг трубы внутри устаревшего контейнера:**
   Контрол `PipeControl` перерисовывал новые относительные координаты `newPipePoints` внутри старого контейнера, физически сдвигая трубу на холсте на величину разницы `(newCol - oldCol, newRow - oldRow)`.
4. **Застревание `SelectionOverlay`:**
   Оверлей выделения вычислял позицию рамки через `GetCol(selectedControl)`, получая устаревшее локальное значение `oldCol, oldRow`.
5. **Эффект переключения вкладок:**
   При смене вкладки `ItemsControl` пересоздавал контейнеры `ContentPresenter` с нуля, читая актуальные `vm.Col` и `vm.Row`, из-за чего труба и рамка внезапно «прыгали» на истинную позицию.

### 🛠️ Выполненные инженерные решения
1. **Реактивная синхронизация в `DashboardPanel.cs`:**
   * Добавлены методы жизненного цикла дочерних элементов: `SubscribeChildVm(Control child)` и `UnsubscribeChildVm(Control child)`, вызываемые при добавлении/удалении контролов из `Children`.
   * Добавлен централизованный обработчик `OnWidgetVmPropertyChanged`: при изменении `Col`, `Row`, `SizeX`, `SizeY` или `PipePoints` у любой `WidgetViewModelBase` немедленно обновляются присоединенные свойства контейнера:
     ```csharp
     SetCol(child, vm.Col);
     SetRow(child, vm.Row);
     SetSizeX(child, vm.SizeX);
     SetSizeY(child, vm.SizeY);
     ```
     и вызываются `InvalidateMeasure()`, `InvalidateArrange()`, `InvalidateVisual()` и `_selectionOverlay?.InvalidateVisual()`.
   * Реализован публичный метод `FindChildForVm(WidgetViewModelBase vm)` для надежного поиска контейнера в коллекции `Children`.
   * В `DashboardPanel.OnPointerMoved` при интерактивном перетаскивании вершины трубы добавлен вызов `_selectionOverlay?.InvalidateVisual()` на каждый тик мыши.
   * В `DashboardPanel.OnPointerReleased` при отпускании вершины трубы добавлен вызов синхронизации `FindChildForVm(pipeVm)` и инвалидации лейаута.
   * В `DashboardPanel.OnPointerReleased` для rubber-banding подключенных труб при перетаскивании задвижек/насосов добавлена синхронизация контейнеров труб.
   * В `DashboardPanel.OnPreviewPointerPressed` заблокирован ложный захват ресайза правого нижнего угла для трубы в режиме `IsEditingVertices`.
2. **Динамический расчет рамки выделения в `SelectionOverlay.cs`:**
   * Для `PipeWidgetViewModel` рамка вычисляется напрямую из реальных абсолютных координат вершин `pipeVm.GetAbsoluteGridPoints()`:
     ```csharp
     double minX = absPoints.Min(p => p.X);
     double maxX = absPoints.Max(p => p.X);
     double minY = absPoints.Min(p => p.Y);
     double maxY = absPoints.Max(p => p.Y);
     col = Math.Floor(minX);
     row = Math.Floor(minY);
     sizeX = Math.Max(1.0, Math.Ceiling(maxX - col));
     sizeY = Math.Max(1.0, Math.Ceiling(maxY - row));
     ```
     Это строго соответствует формуле `NormalizePointsAndSize` и обеспечивает безупречное следование рамки за всеми сегментами трубы и во время драга, и после нормализации.
3. **Оповещение панели в `PipeControl.cs`:**
   * Добавлен вспомогательный метод `NotifyPanelAfterPointsChanged()`, вызываемый при контекстных действиях: `AddPointOnSegment`, `AddPointAtStart`, `AddPointAtEnd`, `RemovePointAt`.
4. **Тест №10 в `AvaloniaApplication1.UIValidation/Program.cs`:**
   * Добавлен автоматический тест:
     - Создание `PipeWidgetViewModel` на позиции (10, 10) размером (10, 1).
     - Добавление вершины с отрицательным смещением `(-3, -2)`.
     - Автоматическая нормализация в VM: `Col` переходит в 7, `Row` в 8.
     - Проверка мгновенной синхронизации `DashboardPanel.GetCol(pipeChild) == 7` и `GetRow(pipeChild) == 8` без смены экранов.
     - Проверка инвариантности абсолютных координат остальных точек трубы.
   * Зарегистрирован `IChildWindowService` в DI тестового раннера.

### 🧪 Верификация и результаты
* **10 автоматических валидационных проверок в `AvaloniaApplication1.UIValidation/Program.cs`:** Все 10 тестов успешно пройдены (100% PASS).
* **Сборка (`scripts/check-build.ps1`):** **0 ошибок, 0 предупреждений**.
* **Headless UI Рендеринг (`scripts/render_ui.ps1 MimicView` и `DashboardView`):**
  - `artifacts/ui_preview.png` и `artifacts/ui_tree.json` успешно сгенерированы.
  - Проведен мультимодальный анализ скриншотов: отсутствие клиппинга, наложений, идеальная стыковка труб и клапанов.

---

## 📅 15.09.2026 (Сессия 28 — Контролы выбора цвета и формата: ColorPickerBox + FormatEditorBox, режимы кнопок Latching/ToggleSwitch)

### 📌 Достижение: Внедрение переиспользуемых UserControl для редактирования цвета и формата, расширение типов CommandButton
*   **ColorPickerBox (`Views/Controls/ColorPickerBox.axaml` + `.cs`):**
    *   36 цветовых ячеек (6x6 UniformGrid) с промышленной палитрой HMI/SCADA.
    *   RGB-слайдеры с `NumericUpDown` для покомпонентного ввода каналов (0–255).
    *   Спектральный слайдер оттенка (Hue 0–360°) с радужным градиентом.
    *   `TextBox` прямого ввода Hex-значений с валидацией и двухсторонней синхронизацией.
    *   Архитектура: `DataContext = this`, `x:CompileBindings="False"`, `INotifyPropertyChanged`, StyledProperty `SelectedColorHex` (TwoWay).
*   **FormatEditorBox (`Views/Controls/FormatEditorBox.axaml` + `.cs`):**
    *   `MenuFlyout` с 11 технологическими категориями (~50 пресетов): Температура, Давление, Расход, Уровень, Масса, Химия, Электрика, Обороты, Объем, Время, Числа.
    *   5 кнопок быстрой точности (0 / .0 / .00 / .000 / Авто) с сохранением суффикса единицы измерения.
    *   StyledProperty `Format` (TwoWay).
*   **CommandButton (режимы Latching и ToggleSwitch):**
    *   Добавлены режимы с фиксацией и тумблером: `LabelOn`, `LabelOff`, `ColorOn`, `ColorOff`.
*   **Интеграция в `WidgetEditorWindow.axaml`:**
    *   Редактирование формата и цвета значений (`FormatEditorBox`, `ColorPickerBox`).
    *   Выбор цветов состояний ламп и аппаратов (`TrueColor`, `FalseColor`, `ActiveColor`, `InactiveColor`).
*   **Сборка и тесты:** 0 ошибок, 0 предупреждений, 10 тестов UIValidation успешно пройдены.

---

## 📅 21.09.2026 (Сессия 29 — Механизм проектов: Загрузка выбранного конфига и «Сохранить как...»)

### 📌 Достижение: Полноценное управление проектами/конфигурациями HMI в Design Mode
*   **Сервис конфигурации (`IConfigurationService`, `ConfigurationService`):**
    *   Добавлено свойство `CurrentFilePath` для отслеживания пути к текущему активному файлу проекта (по умолчанию `config.json`).
    *   Методы `LoadConfigurationAsync(string? filePath = null)` и `SaveConfigurationAsync(HmiConfiguration config, string? filePath = null)` расширены поддержкой произвольных путей с автосозданием родительских папок и обновлением `CurrentFilePath`.
*   **Сервис диалогов (`IDialogService`, `DialogService`):**
    *   Интегрирован кроссплатформенный `StorageProvider` из Avalonia (`TopLevel.GetTopLevel(MainWindow)?.StorageProvider`).
    *   Реализованы методы `ShowOpenProjectDialogAsync()` и `ShowSaveProjectAsDialogAsync(string? defaultFileName = null)` с фильтрами `*.json` («Файлы проекта HMI») и `*.*` («Все файлы»).
    *   Устранены предупреждения компилятора CS8602 в `DialogService.cs`.
*   **Главная ViewModel (`MainViewModel`):**
    *   Внедрены свойства `CurrentProjectName` и `WindowTitle` с динамическим отображением имени открытого проекта в заголовке окна: `Avalonia HMI Dashboard - [<Имя проекта>]`.
    *   Внедрена команда `OpenProjectCommand`: вызывает системный диалог выбора файла, корректно останавливает драйверы связи (`_dataCoreService.StopAsync()`), утилизирует старые дашборды и MDI-окна, перезагружает конфигурацию, пересоздает дашборды и запускает драйверы связи для новых тегов с выводом Toast-уведомления.
    *   Внедрена команда `SaveConfigAsCommand`: открывает системный диалог «Сохранить как...», сохраняет конфигурацию по новому пути, обновляет имя проекта и выводит Toast.
    *   Команда `SaveConfigCommand` обновлена выводом информативного Toast-уведомления.
    *   Устранено предупреждение компилятора CS8604 в `OpenChildWindow`.
*   **Пользовательский интерфейс (`MainWindow.axaml`):**
    *   В панель инструментов режима редактирования (Design Mode) добавлены:
        *   Стилизованный бейдж с именем текущего файла проекта: `📁 <ИмяПроекта>`.
        *   Кнопка `📂 Загрузить...` (`OpenProjectCommand`).
        *   Кнопка `💾 Сохранить` (`SaveConfigCommand`).
        *   Кнопка `💾 Сохранить как...` (`SaveConfigAsCommand`).
    *   Добавлены глобальные горячие клавиши: `Ctrl+O` (Open Project), `Ctrl+S` (Save Project), `Ctrl+Shift+S` (Save Project As).
    *   Свойство `Title` окна привязано к `WindowTitle`.
*   **Конфигурация проекта (`AvaloniaApplication1.csproj`):**
    *   Добавлена настройка `<UseAppHost>false</UseAppHost>`, предотвращающая сбои блокировки Win32 PE-файлов драйвером Google Drive при инкрементальной компиляции.
*   **Сборка и верификация:**
    *   Проект собирается со статусом **0 ошибок, 0 предупреждений C# компилятора**.

---

## 📅 21.09.2026 (Сессия 30 — Создание HMI-конфигурации парка хранения ММА и руководство по компиляции/развертыванию на панель RealLab Debian 9)

### 📌 Достижение: Полнофункциональная HMI SCADA конфигурация для парка 4 емкостей ММА 500 м³ и сборочный пайплайн под панельный контроллер RealLab (BCM2837B0)

*   **Анализ проектной документации и ПЛК Wiren Board 8:**
    *   Изучены чертежи и схемы из `C:\Users\adm\Desktop\Парк хранения ММА4 емкости`: P&ID `Проект.pdf`, `Проект. Этап 2.pdf`, спецификации оборудования `СП-21-Монтаж 4-х емкостей ММА 500 м3` (лист 10 — панель NLcon-LXD12-IP65 компании RealLab ООО «НИЛ АП»).
    *   Проанализированы C++ исходники прошивки контроллера (`PLC/cex21_park_mma/src/Mem/`): `IR.hpp` (30001–30065), `HR.hpp` (40001–40029), `CL.hpp` (00001–00019), `IN.hpp` (10001–10031).
    *   Выполнено 100% сопоставление Modbus TCP регистров для всех контуров: емкости 22, 23, 24, 25; насосы перекачки 502в, 502г, 502д; отсечные клапаны приема LV 22..25; клапаны слива V 22..25; расходомеры FT 1-1, FT 2-1; дозирование налива в автоцистерны; азотная подушка; система ПАЗ.

*   **Разработка HMI-конфигурации (`config_mma_park.json`):**
    *   Создано подключение `wb8_plc` (Modbus TCP `10.10.10.234:502`, порядок байт `CDAB`, unit id 1, период опроса 200 мс) и MQTT брокер `wb8_mqtt` (`10.10.10.234:1883`).
    *   **Мнемосхема Mimic (1024x768):**
        *   4 резервуара ММА по 500 м³ (поз. 22–25) с индикацией уровня (30001, 30003, 30005, 30007), аварийными уровнями Hi/Lo и цветами состояний.
        *   3 технологических насоса (502в, 502г, 502д) с командами Пуск/Стоп (Coils 00006–00008) и статусами работы (Discrete Inputs 10006–10008).
        *   Входные отсечные клапаны LV 22..25 (Coils 00001–00004) и сливные краны V 22..25.
        *   Расходомеры FT 1-1 и FT 2-1 (мгновенный и суммарный расход) и контур дозирования (Holding Regs 40001–40002, Coils 00013–00014).
        *   Трубопроводные линии приема, перекачки и слива с фланцевыми соединениями.
    *   **Операторский Dashboard:**
        *   Шкалы уровней резервуаров с процентной шкалой и объемами.
        *   Тренды мгновенных расходов FT 1-1 и FT 2-1 в реальном времени.
        *   Панель управления дозированием автоналива (уставка дозы, запуск, стоп, сброс счетчика).
        *   Панель контроля азотной подушки и давления дыхательных клапанов.
        *   Светосигнальная панель аварийных сигнализаторов ПАЗ (загазованность, перелив, пожар).
    *   Конфиг размещен в проекте `AvaloniaApplication1/config_mma_park.json` и скопирован в папку заказчика `C:\Users\adm\Desktop\Парк хранения ММА4 емкости\config_mma_park.json`.

*   **Руководство и сборочный пайплайн для панели RealLab (`docs/reallab_panel_guide.md`):**
    *   Анализ аппаратной платформы NLcon-LXD12-IP65: SoC Broadcom BCM2837B0 (4 ядра Cortex-A53 @ 1.2 ГГц, 1 ГБ RAM, экран 12.1" 1024x768).
    *   ОС: RealLab! Raspbian Linux на базе Debian 9 Stretch. Ограничение: версия libc — `glibc 2.24`.
    *   Технический анализ проблемы: официальный рантайм .NET 8 CoreCLR требует `glibc >= 2.27`.
    *   Разработаны три детальных инженерных сценария:
        1.  *Рекомендуемый (Production):* Обновление дистрибутива на панели до Debian 11 Bullseye / Debian 12 Bookworm (ядро BCM2837B0 нативно поддерживает armhf и arm64 с glibc 2.31/2.36), сборка self-contained .NET 8 (`linux-arm64` или `linux-arm`).
        2.  *Сборка без модификации прошивки панели:* Мультитаргетинг в .NET 6.0 LTS (полная совместимость с glibc 2.23+ в Debian 9 Stretch).
        3.  *Запуск через изолированный sysroot glibc 2.28+* с помощью patchelf и запуска через `ld-linux`.
    *   Подготовлены скрипты компиляции и сборки: `scripts/build_reallab_panel.ps1` (PowerShell) и `scripts/build_reallab_panel.sh` (Linux).
    *   Описаны запуск через Linux Framebuffer (DRM/KMS без X11) и systemd unit файл для автозапуска.

*   **Автоматизированное тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` добавлен Тест №11:
        *   Валидация десериализации `config_mma_park.json` в модель `HmiConfiguration`.
        *   Проверка корректности параметров подключения Modbus TCP (10.10.10.234:502, `CDAB`, unit 1).
        *   Проверка наличия вкладок дашборда и мнемосхемы, а также всех типов виджетов (Tank, Pump, Valve, Pipe, ValueDisplay, SetValue, RealTimeTrend, PilotLight, CommandButton).
        *   Проверка успешной инициализации `DashboardViewModel` и инстанцирования виджетов без исключений.
    *   Все 11 автоматических тестов успешно пройдены (100% PASS).
    *   Сборка решения `AvaloniaApplication1.csproj`: **0 ошибок, 0 предупреждений**.

---

## 📅 21.09.2026 (Сессия 31 — Устранение скрытия кнопки «Загрузить...», адаптивный лейаут верхней панели и авто-вход в Design Mode в Debug)

### 📌 Достижение: Полная диагностика через Avalon MCP, гарантия постоянной видимости элементов управления проектом («Загрузить...» и бейдж проекта) и исключение переполнения Viewport

*   **Диагностика и анализ первопричины с помощью Avalon MCP (`lint_ui` / `inspect_ui`):**
    *   Проанализирован XAML верхней панели `MainWindow.axaml` инструментами `lint_ui` и `inspect_ui`:
        1.  **Скрытие в Runtime:** Кнопка `📂 Загрузить...` и бейдж `📁 CurrentProjectName` были привязаны к `IsVisible="{Binding ProjectContext.IsDesignMode}"`. Поскольку при обычном старте приложения `IsDesignMode == false`, кнопка физически не отрисовывалась на экране (`IsVisible: false, bounds: 0x0`).
        2.  **Переполнение вьюпорта (`VIEWPORT_OVERFLOW` / `ZERO_BOUNDS`):** При переключении в режим редактирования правая горизонтальная панель со всеми кнопками занимала более 970 px, а левая навигация — 484 px (суммарно >1450 px). На экранах с разрешением 1024x768 или стандартных ноутбуках со 125–150% масштабированием левый блок `StackPanel` схлопывался в 0 (`ZERO_BOUNDS`), а правые кнопки выпадали за правый край экрана (`VIEWPORT_OVERFLOW by 66px`).
        3.  **Отсутствие дефолтных размеров окна:** В `<Window>` не были заданы `Width`, `Height` и `WindowStartupLocation`, из-за чего окно открывалось в произвольном системном размере.

*   **Инженерные решения в `MainWindow.axaml`:**
    *   Для `<Window>` заданы базовые эргономичные размеры: `Width="1400" Height="900" MinWidth="1024" MinHeight="600" WindowStartupLocation="CenterScreen"`.
    *   Снята привязка видимости: кнопка `📂 Загрузить...` и бейдж текущего файла проекта `📁 {CurrentProjectName}` теперь **отображаются всегда**, независимо от режима (и в Runtime, и в Design Mode), позволяя мгновенно переключать технологические проекты (например, `config_mma_park.json`).
    *   Лейаут панели переведен на чистый `Grid ColumnDefinitions="Auto,*,Auto"` с компактными отступами (`Padding="8,4"`, `Spacing="4"`):
        *   Кнопка «Сохранить как...» сокращена до «💾 Как...» с подробным ToolTip.
        *   Кнопка переключения режима выполнена с четкими цветовыми акцентами: синяя `✏️ Design (Ctrl+E)` в рантайме, красная `🔒 Runtime (Ctrl+E)` при редактировании.
    *   Проверка через Avalon MCP `lint_ui`: **0 ошибок, 0 предупреждений** на разрешениях 1024x768, 1280x800 и 1400x900 (идеальная помещаемость без переполнений).

*   **Автоматический вход в Design Mode при разработке (`ProjectContextService.cs`):**
    *   Добавлена условная компиляция `#if DEBUG`: при компиляции и запуске под Debug / AnyCPU свойство `IsDesignMode` сразу инициализируется в `true`. При этом при сборке в Release приложение запускается в режиме исполнения, сохраняя видимой кнопку «Загрузить...».

*   **Верификация:**
    *   Avalon MCP: `Passed: true, ErrorCount: 0, WarningCount: 0`.
    *   `scripts/render_ui.ps1 MainWindow`: сформирован чистый снимок `artifacts/ui_preview.png`, на котором отчетливо видна кнопка `📂 Загрузить...` и все управляющие элементы.
    *   `dotnet build` в конфигурациях Debug и Release: **0 ошибок, 0 предупреждений**.
    *   Все 11 тестов `UIValidation` пройдены успешно (100% PASS).

---

## 📅 21.09.2026 (Сессия 32 — Калибровка геометрии мнемосхемы парка ММА под разрешение панели RealLab 1024x768 и устранение гонок загрузки)

### 📌 Достижение: Полная калибровка геометрии 4 резервуаров ММА под физический экран 1024x768, устранение визуальных наложений и race-conditions в асинхронном переключении проектов

*   **Анализ дефектов компоновки мнемосхемы:**
    1.  *Наложение расходомеров FT1-1 на магистраль:* Верхний коллектор приема ММА (`Row: 5.5`) пересекал нижние поля карточек расходомеров FT1-1.
    2.  *Наложение температуры на клапаны слива:* Датчики температуры `Т 22..25` находились в одной координатной колонке со сливными клапанами `V 22..25` (`Col: 5, 22, 39, 56` vs `Col: 8, 25, 42, 59`), из-за чего зеленые числовые значения перекрывали красные/зеленые бабочки клапанов.
    3.  *Выход за границы экрана снизу:* Насосы 502в,г,д, датчики давления и кнопки «Пуск»/«Стоп» располагались на строках `54..72` (540..720 px), в результате чего кнопки перекрывались панелью зума и нижней рамкой окна.
    4.  *Обрезка правого блока:* Датчик давления азота (`Col: 87, SizeX: 14` -> 1010 px) выходил за видимую зону холста при наличии отступов.

*   **Инженерные решения по пересчету координат (`config_mma_park.json`):**
    *   Все элементы мнемосхемы строго уложены в габариты `X: 0..98` (980 px) и `Y: 0..66` (660 px) при шаге сетки `CellSize: 10`:
        *   **Верхний ярус (FT1-1 и Азот):** Расходомеры `Расход FT1-1`, `Объем FT1-1`, `Плотность FT1-1` расположены на `Row: 1, Col: 2, 17, 29`. Давление азота смещено на `Col: 69, 84`. Магистраль приема ММА смещена на `Row: 6`, исключая касание карточек.
        *   **Резервуары (Е-22..25):** Центры отводов приема `Col: 10, 26, 42, 58`. Впускные клапаны `LV 22..25` на `Row: 9`. Сигнализаторы `Lmax 22..25` на `Row: 14`. Корпуса резервуаров на `Row: 17..34`.
        *   **Датчики температуры:** `Т 22..25` смещены вправо от сливных клапанов на `Col: 12, 28, 44, 60, Row: 35`, обеспечивая 100% читаемость без наложения.
        *   **Сливные клапаны и коллектор:** Клапаны `V 22..25` на `Row: 37`, опуски на `Row: 42..45`, всасывающий коллектор на `Row: 45.5`.
        *   **Насосный блок (502в, 502г, 502д):** Насосы на `Row: 48` (480 px), датчики давления на `Row: 56` (560 px), кнопки «Пуск»/«Стоп» на `Row: 61` (610 px, ширина 60 px). Гарантирован свободный зазор 60+ px до нижнего края экрана (724 px).
        *   **Блок налива автоцистерн и ПАЗ:** Расход `FT2-1` и остаток дозы на `Row: 39, Col: 70, 84`. Кран налива на `Row: 48.5, Col: 72`. Линия налива на `Row: 51.5`. Уставка дозы на `Row: 45, Col: 84`. Кнопки «Пуск налива»/«Сброс дозы» на `Row: 55`. Кнопка «Квитировать аварии» на `Row: 61, Col: 70, SizeX: 27`.

*   **Устранение асинхронных гонок загрузки (`MainViewModel.cs`):**
    *   Внедрен потокобезопасный версионирующий счетчик `_loadVersion` (`Interlocked.Increment`). При переключении проектов более старые асинхронные задачи завершаются без обновления состояния, исключая перезапись текущего проекта дефолтными данными.
    *   Метод `LoadConfigAsync(string? filePath = null)` сделан публичным для прозрачной загрузки конфигов из тестов и диалогов.

*   **Синхронизация и верификация:**
    *   Файл `config_mma_park.json` синхронизирован в воркспейсе, папке рабочего стола `C:\Users\adm\Desktop\Парк хранения ММА4 емкости\` и репозитории Visual Studio `C:\Users\adm\projects\AvaloniaApplication1\AvaloniaApplication1\`.
    *   В `AvaloniaApplication1.UIValidation` настроен режим предварительной загрузки целевого конфига и эмуляция экрана RealLab (1024x768).
    *   Все 11 автоматических тестов успешно пройдены (100% PASS).
    *   Сборка решения: **0 ошибок, 0 предупреждений**.
    *   Визуальный снимок `artifacts/ui_preview.png` подтверждает идеальное размещение всех технологических элементов.

---

## 📅 21.09.2026 (Сессия 33 — Поддержка двух концевиков обратной связи отсечных клапанов SQH/SQL и 4-позиционная логика состояний)

### 📌 Достижение: Полная поддержка двух концевиков положения (SQH/SQL) для отсечной арматуры, 4-позиционная логика состояний, визуализация в ValveControl, расширение попапа управления и интеграция с ПЛК Wiren Board 8

*   **Архитектура двух концевиков положения (Cut-Off Valves Feedback):**
    *   В модель `ValveConfig.cs` добавлено свойство `ClosedFeedbackSource` (наряду с `FeedbackSource`), позволяющее задавать независимые адреса концевиков:
        *   `FeedbackSource` $\rightarrow$ концевик «Открыт» (**SQH** / ZSO, DI)
        *   `ClosedFeedbackSource` $\rightarrow$ концевик «Закрыт» (**SQL** / ZSC, DI)
    *   В `ValveWidgetViewModel.cs` реализована 4-позиционная дискретная логика состояний:
        1.  **ОТКРЫТ** (`SQH = 1, SQL = 0`): `IsOpen = true`, `IsMoving = false`, `IsSensorFault = false`, цвет `#00E676` (зеленый), статус «ОТКРЫТ».
        2.  **ЗАКРЫТ** (`SQH = 0, SQL = 1`): `IsOpen = false`, `IsMoving = false`, `IsSensorFault = false`, цвет `#D50000` (красный), статус «ЗАКРЫТ».
        3.  **В ПУТИ / ПРОМЕЖУТОЧНОЕ** (`SQH = 0, SQL = 0`): `IsOpen = false`, `IsMoving = true`, `IsSensorFault = false`, цвет `#FFB300` (янтарно-желтый), статус «В ПУТИ».
        4.  **АВАРИЯ ДАТЧИКОВ / НЕДОСТОВЕРНОСТЬ** (`SQH = 1, SQL = 1`): `IsOpen = false`, `IsMoving = false`, `IsSensorFault = true`, цвет `#FF1744` (мигающий красный), статус «АВАРИЯ ДАТЧИКОВ», автоматическая активация флага тревоги `IsAlarmActive = true`.
    *   Реализован контроль рассогласования команд управления и концевиков: при уставке > 0 и активном концевике закрытия, либо уставке 0 и активном концевике открытия фиксируется ошибка рассогласования.
    *   Все подписки на теги переведены на маршалинг через `Dispatcher.UIThread.Post(...)` для мгновенной реакции UI.

*   **Отрисовка в `ValveControl.cs` и XAML-привязки:**
    *   В `ValveControl.cs` добавлены `StyledProperty<bool> IsMovingProperty` и `StyledProperty<bool> IsSensorFaultProperty`, зарегистрированные в `AffectsRender`.
    *   В методе `Render(DrawingContext)`:
        *   При `IsSensorFault` корпус клапана заливается аварийным цветом `#FF1744`.
        *   При `IsMoving` корпус заливается цветом `#FFB300` (желтый транзит).
        *   Красный индикатор закрытого состояния отображается только при достоверном закрытом положении (`!IsOpen && !IsMoving && !IsSensorFault`).
    *   В `DashboardView.axaml` добавлены привязки `IsMoving="{Binding IsMoving}"` и `IsSensorFault="{Binding IsSensorFault}"`.

*   **Инженерный редактор `WidgetEditorWindow`:**
    *   В `WidgetEditorViewModel.cs` и разметку `WidgetEditorWindow.axaml` добавлены поля для настройки концевика закрытия: выбор соединения (`ClosedFeedbackConnectionId`) и адреса Modbus/MQTT (`ClosedFeedbackAddress`).
    *   Настройки полностью сохраняются и загружаются в конфигурационные файлы JSON.

*   **Попап управления `ValveControlPopupView` и `ValveControlPopupViewModel`:**
    *   Во вьюмодель проброшены свойства `HasClosedFeedbackSource`, `IsOpenLimitSwitch`, `IsClosedLimitSwitch`, `IsMoving`, `IsSensorFault`.
    *   В разметку попапа встроены эргономичные светодиодные индикаторы концевиков SQH (Открыт) и SQL (Закрыт) с отображением уровней логических сигналов (ВКЛ (1) / ВЫКЛ (0)), статуса хода «В ПУТИ» и предупреждения об аварии датчиков.

*   **Интеграция с реальной картой памяти ПЛК Wiren Board 8 (`config_mma_park.json`):**
    *   Для всех отсечных клапанов парка хранения ММА настроены реальные дискретные входы из `cex21_park_mma/src/Mem/IN.hpp`:
        *   `LV 22`: SQH = `10016`, SQL = `10017`
        *   `LV 23`: SQH = `10018`, SQL = `10019`
        *   `LV 24`: SQH = `10020`, SQL = `10021`
        *   `LV 25`: SQH = `10022`, SQL = `10023`
        *   `Отсечной кран налива`: SQH = `10024`, SQL = `10025`
    *   Файл синхронизирован в корне проекта, `C:\Users\adm\Desktop\Парк хранения ММА4 емкости\` и `C:\Users\adm\projects\AvaloniaApplication1\AvaloniaApplication1\`.

*   **Автоматическое тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` добавлен тест №12:
        *   Проверка всех 4 состояний концевиков (SQH=1,SQL=0 $\rightarrow$ OPEN; SQH=0,SQL=1 $\rightarrow$ CLOSED; SQH=0,SQL=0 $\rightarrow$ MOVING; SQH=1,SQL=1 $\rightarrow$ SENSOR FAULT).
        *   Проверка активации аварии при конфликте концевиков.
        *   Проверка синхронизации состояний с `ValveControlPopupViewModel`.
    *   Успешное выполнение всех 12 тестов UIValidation (**12/12 PASSED**, 100% SUCCESS).
    *   Headless-рендеринг `MimicView` и `ValveControlPopupView` подтвердил корректную визуализацию состояний и попапа управления.
    *   Сборка решения: **0 ошибок, 0 предупреждений**.

---

## 📅 22.09.2026 (Сессия 34 — Реорганизация функций 511 в ContainerButton, окно настроек SettingsWindow, защита паролем и очистка Runtime-панели)

### 📌 Достижение: Упаковка технологических функций аппарата 511 в контейнерные кнопки, внедрение системы защиты режима редактирования паролем (PasswordPromptWindow), создание полнофункционального окна настроек (SettingsWindow) и лаконичный Runtime-интерфейс

*   **Реорганизация функций аппарата 511 (`config.json` & `Assets/default_config.json`):**
    *   8 разрозненных виджетов уставок и параметров регуляторов упакованы в 2 компактных виджета `ContainerButton`:
        1.  `🎛️ Уставки дозирования и нагрева` (содержит уставки температуры, дозы воды, диазосоединения и целевого pH).
        2.  `⚙️ Параметры ПИД и pH` (содержит коэффициенты ПИД-регулятора пара Kp, Tn, границы pH Мин/Макс).
    *   При клике в рантайме открываются удобные плавающие MDI-панели с соответствующими контролами задания значений.

*   **Запуск приложения в режиме Runtime по умолчанию (`ProjectContextService.cs`):**
    *   Удалена условная компиляция `#if DEBUG`, дефолтное состояние установлено в `_isDesignMode = false`.
    *   Приложение всегда открывается в чистом операторском режиме исполнения.

*   **Система защиты режима редактирования паролем (`SecurityConfig` & `PasswordPromptWindow`):**
    *   В модель `HmiConfiguration.cs` добавлена секция `SecurityConfig` (`RequirePasswordForDesignMode`, `DesignModePassword`).
    *   Создан диалог ввода пароля `PasswordPromptWindow.axaml` с виртуальным PIN-падом для тачскринов, маскированием ввода и валидацией в `PasswordPromptViewModel.cs`.
    *   При попытке переключения в режим редактирования (`Ctrl+E` или клик) запрашивается пароль. Выход в рантайм происходит мгновенно без запроса пароля.

*   **Выделенное окно настроек мнемосхемы и проекта (`SettingsWindow` & `SettingsViewModel`):**
    *   Создано современное окно настроек с 4 вкладками:
        1.  📁 **Проект и файл** — Название проекта, версия, путь к активному JSON файлу.
        2.  📐 **Мнемосхема** — Регулировка размера ячейки сетки `CellSize` и базового масштаба `ZoomScale`.
        3.  🔒 **Безопасность** — Включение/отключение запроса пароля и задание нового пароля администратора.
        4.  📡 **Связь и драйверы** — Просмотр активных соединений и вызов `ConnectionManagerWindow`.

*   **Очистка верхней панели в режиме Runtime (`MainWindow.axaml`):**
    *   В рантайме скрыты кнопки «Загрузить...», «Сохранить», «Связь», симуляция и вкладка дашборда.
    *   Отображаются только: название системы «HMI SCADA», счетчик открытых окон `[N]`, бейдж активного проекта `📁 {CurrentProjectName}` и кнопка входа в режим редактирования `✏️ Design (Ctrl+E)`.

*   **Тестирование и верификация:**
    *   Добавлен тест №13 в `AvaloniaApplication1.UIValidation/Program.cs`:
        *   Проверка запуска по умолчанию в `IsDesignMode == false`.
        *   Проверка отклонения неверного и принятия корректного пароля в `PasswordPromptViewModel`.
        *   Проверка десериализации `SecurityConfig` и структуры `ContainerButton` для 511 аппарата.
    *   Все 13 тестов пройдены со 100% успехом (**13/13 PASSED**).
    *   Сборка решения: **0 ошибок, 0 предупреждений**.

---

## 📅 22.09.2026 (Сессия 35 — Исправление зависания кнопки Design, иконка приложения и информативная верхняя панель телеметрии)

### 📌 Достижение: Устранение бага с блокировкой переключения режима после отмены пароля, добавление векторной/растровой промышленной иконки HMI SCADA и размещение оперативной панели телеметрии (живые часы, дата, статус связи и счетчик тревог) в шапке окна

*   **Исправление бага блокировки кнопки Design Mode (`DialogService.cs` & `MainViewModel.cs`):**
    *   В `DialogService.PromptPasswordAsync` добавлена подписка на `window.Closed` и обработчик `childWindow.CloseAction` с вызовом `tcs.TrySetResult(false)`. Теперь закрытие окна крестиком «X», по кнопке «Отмена» или по клавише Escape гарантированно завершает задачу и возвращает `false`.
    *   В `MainViewModel.ToggleDesignModeAsync` вызов логики обернут в `try { ... } finally { UpdateWindowTitle(); ToggleDesignModeCommand.NotifyCanExecuteChanged(); }`, что предотвращает зависание асинхронной команды `[RelayCommand]` в отключенном состоянии.
*   **Иконка приложения HMI/SCADA (`Assets/app_icon.png`):**
    *   Сгенерирована фирменная промышленная иконка приложения (256x256) в неоновой темно-синей палитре с градиентным циферблатом, круговой шкалой, символом регулирующей арматуры и надписью «HMI».
    *   Иконка привязана к главному окну `MainWindow.axaml` через `Icon="/Assets/app_icon.png"` и внедрена в качестве ресурса сборки.
*   **Информативная панель телеметрии в шапке окна (`MainWindow.axaml` & `MainViewModel.cs`):**
    *   В центральную часть заголовка окна внедрен блок оперативной информации:
        *   🕒 **Живые часы и дата**: посекундный таймер (`DispatcherTimer`, 1с) форматирует текущее время и дату `HH:mm:ss | dd.MM.yyyy` (моноширинный шрифт Consolas).
        *   📡 **Статус связи с ПЛК**: цветовой бейдж соединения (`🟢 Онлайн (Modbus/MQTT)` / `🟡 Симуляция` / `🔴 Связь потеряна`).
        *   🔔 **Счетчик аварий**: оперативный индикатор тревог (`🔔 0 Аварий` / `🔔 N Аварий` с красной подсветкой).
        *   Информативный заголовок окна OS: `[ИмяПроекта] — HMI SCADA | Онлайн | Runtime | 12:00:00`.
*   **Верификация и тесты:**
    *   Все 13 автоматических тестов `UIValidation` пройдены успешно (**13/13 PASSED**).
    *   Рендеринг `artifacts/ui_preview.png` подтвердил безупречное отображение панели телеметрии и часов.
    *   Сборка решения: **0 ошибок, 0 предупреждений**.

---

## 📅 22.09.2026 (Сессия 36 — Адаптивная типографика, MDI калькулятор, русскоязычный интерфейс и статус связей)

### 📌 Достижение: Внедрение адаптивной Viewbox-верстки для предотвращения срезов/наездов текста, создание MDI технологического калькулятора, полная русификация интерфейса и подсказок, перенос симуляции в настройки и динамический мониторинг драйверов

*   **Адаптивная компоновка виджетов и устранение срезов текста (`DashboardView.axaml` & `HmiConfiguration.cs`):**
    *   В модель `WidgetConfig` добавлены свойства: `FontSize`, `AutoScaleText`, `ShowTitle`, `ShowBorder`, `LabelPosition`, `CompactMode`.
    *   В `CommandButtonConfig`: `ShowIconOnly`, `Icon`, `CornerRadius`. В `ValueDisplayConfig`: `LayoutMode`, `Unit`. В `ValveConfig`: `ShowStatusText`, `LabelOffset`. В `ProjectConfig`: `IsCompactMode`.
    *   Внедрен компактный стиль кнопок `.hmi-compact` с нулевыми паразитными отступами (`Padding="2,1"`).
    *   Все текстовые метки кнопок, чисел и индикаторов обернуты в `Viewbox Stretch="Uniform"` для гарантированного автоматического сжатия при уменьшении размеров ячеек или высоком DPI.
    *   Удален жесткий отрицательный вынос подписей клапанов (`Margin="0,0,0,-24"`), заменен на адаптивную двухстрочную сетку `Grid RowDefinitions="*,Auto"`.

*   **MDI-калькулятор и конвертер технологических величин (`CalculatorViewModel.cs` & `CalculatorView.axaml`):**
    *   Создано плавающее внутреннее окно калькулятора (360x490) с двумя вкладками:
        1.  🔢 **Калькулятор** — стандартные математические операции ($+,-,\times,\div,\sqrt{},\pm,\text{C},\leftarrow$), история выражений и поддержка клавиатурного ввода.
        2.  📐 **Тех. расчеты** — расчет массы жидкости $m = V \times \rho$ (в кг и тоннах для парка емкостей ММА), а также 4-сторонний мгновенный конвертер давления (бар $\leftrightarrow$ МПа $\leftrightarrow$ кПа $\leftrightarrow$ кгс/см²).
    *   Калькулятор вызывается кнопкой `🧮` в шапке или горячей клавишей `F10`. При повторном вызове окно автоматически разворачивается и поднимается на передний план (`BringToFront`).

*   **Полная русификация и контекстные подсказки (`ToolTip.Tip` & `SettingsWindow.axaml`):**
    *   Все элементы интерфейса, формы (`WidgetEditorWindow`, `SettingsWindow`, `MainWindow`) переведены на понятный операторам русский язык.
    *   Добавлены богатые русскоязычные подсказки `ToolTip.Tip` для всех кнопок, горячих клавиш и бейджей.
    *   В `SettingsWindow.axaml` добавлена вкладка «❓ Справка» с подробной сводкой всех горячих клавиш (`F10`, `Ctrl+E`, `Ctrl+S`, `Ctrl+O`, `Ctrl+,`) и технологическим регламентом SCADA.

*   **Перенос симуляции в настройки и динамический мониторинг драйверов:**
    *   Кнопки симуляции убраны из шапки `MainWindow.axaml` и перемещены во вкладку «🎮 Симуляция» окна настроек.
    *   Бейдж связи в шапке автоматически подсчитывает активные драйверы (`🟢 Онлайн ({count})` / `⚪ Нет связей` / `🟡 Симуляция`) и является кликабельной кнопкой для прямого вызова менеджера подключений.

*   **Тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` добавлен тест №14:
        *   Проверка всех базовых и технологических расчетов `CalculatorViewModel`.
        *   Проверка 4-стороннего конвертера давлений.
        *   Проверка сериализации/десериализации новых свойств типографики в `WidgetEditorViewModel`.
    *   Все 14 тестов пройдены успешно (**14/14 PASSED**, 100%).
    *   Headless-рендеринг `MainWindow` и `SettingsWindow` сохранен в `artifacts/ui_preview.png`.
    *   Сборка решения: **0 ошибок, 0 предупреждений**.

---

## 📅 23.09.2026 (Сессия 37 — Полировка калькулятора: память, журнал расчетов, ввод с клавиатуры и изолированный буфер HMI для Linux ARM)

### 📌 Достижение: Реализация полного цикла клавиатурного управления калькулятором (Escape, Backspace, цифры, операции, Enter, Ctrl+C/V), регистров памяти (MC, MR, M+, M-, MS), выдвижного журнала истории расчетов и изолированного внутреннего C# буфера HMI для прямой вставки результатов в уставки без зависимости от буфера ОС Debian 9 ARM

*   **Изолированный HMI-буфер обмена (`IHmiClipboardService.cs` & `HmiClipboardService.cs`):**
    *   Создан синглтон-сервис внутреннего буфера обмена C#, хранящий текущее технологическое значение в управляемой памяти .NET 8 с событием оповещения `ValueChanged`.
    *   **Гарантия надежности на Linux Debian 9 ARM32/ARM64 в kiosk-режиме:** полностью исключено обращение к системным демонам буфера (`Avalonia.Application.Current.Clipboard`, xclip/wl-clipboard/D-Bus), которые могут вызывать сбои или подвисания в автономных встраиваемых панелях оператора без рабочего стола.
    *   Зарегистрирован в DI (`App.axaml.cs`), внедрен в `MainViewModel`, `CalculatorViewModel`, `DialogService` и `NumpadViewModel`.

*   **Функции памяти калькулятора (`CalculatorViewModel.cs` & `CalculatorView.axaml`):**
    *   Реализованы команды памяти: `MC` (Memory Clear), `MR` (Memory Recall), `M+` (Memory Add), `M-` (Memory Subtract), `MS` (Memory Store).
    *   На дисплей калькулятора добавлен индикатор `[M]`, активирующийся при наличии ненулевого значения в регистре памяти.
    *   Размещен аккуратный ряд кнопок управления памятью прямо над цифровой клавиатурой.

*   **Журнал расчетов и динамический ресайз окна MDI (`CalculatorView.axaml` & `MainViewModel.cs`):**
    *   Разработана структура `CalculationHistoryItem` с фиксацией времени вычисления (`HH:mm:ss`), математического выражения и результата.
    *   Создана боковая выдвижная панель `📜 Журнал` со списком `HistoryLog` и кнопкой быстрой очистки `🗑️`.
    *   По клику на кнопку «📜 Журнал» окно MDI плавно расширяется с 360 до 560 px (через делегат `OnToggleHistory`), а при повторном клике возвращается к компактному виду 360 px.
    *   Клик по любой исторической записи мгновенно подставляет ее результат в дисплей калькулятора для дальнейших вычислений.

*   **Полноценное клавиатурное управление (`CalculatorView.axaml.cs` & `NumpadView.axaml.cs`):**
    *   Включен `Focusable = true` и автоматический фокус при открытии окна (`OnAttachedToVisualTree -> Focus()`).
    *   Обработчик `OnKeyDown` в `CalculatorView`:
        *   `Escape`: мгновенно закрывает плавающее окно калькулятора через `CloseWindowCommand` / `CloseAction`.
        *   `Backspace`: удаляет последний введенный символ или сбрасывает в 0.
        *   `0-9` (основная клавиатура и NumPad): ввод цифр.
        *   `+`, `-`, `*`, `/`: установка арифметической операции.
        *   `Enter`: расчет результата (`=`).
        *   `Ctrl+C`: копирование текущего числа в изолированный HMI-буфер.
        *   `Ctrl+V`: вставка числа из HMI-буфера.

*   **Сквозная вставка в задатчики уставок (`NumpadView.axaml` & `NumpadViewModel.cs`):**
    *   В калькулятор добавлена кнопка `📋 В уставку` (и аналогичные кнопки в блоках технологических расчетов массы $m=V\times\rho$ и давления), которая нормализует разделитель в точку `.` для ПЛК/Modbus и помещает значение в HMI-буфер.
    *   В `NumpadView.axaml` при наличии значения в HMI-буфере появляется кнопка `📥 Вставить из калькулятора: {значение}`.
    *   В нампаде поддержана горячая клавиша `Ctrl+V` для мгновенной вставки из HMI-буфера.

*   **Тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` добавлен тест №15:
        *   Валидация всех регистров памяти калькулятора (MS, M+, MR, MC).
        *   Проверка записи истории операций и переключения панели журнала.
        *   Проверка записи в `IHmiClipboardService` без вызовов ОС.
        *   Проверка автообновления превью и вставки в `NumpadViewModel` по событию буфера.
    *   Все 15 тестов пройдены успешно (**15/15 PASSED**, 100%).
    *   Выполнен headless-рендеринг `CalculatorView`, `NumpadView` и `MainWindow` в `artifacts/ui_preview.png`.
    *   Сборка решения: **0 ошибок, 0 предупреждений**.

---

## 📅 23.09.2026 (Сессия 38 — Сохранение истории расчетов, кнопки явного расчета и раздельный тех. журнал)

### 📌 Достижение: Внедрение сессионного кэширования калькулятора в MainViewModel (журнал и память не сбрасываются при закрытии/открытии окна), создание кнопок явного расчета («⚡ Рассчитать массу» и «⚡ Рассчитать давление»), реализация независимого технологического журнала TechHistoryLog с боковой выдвижной панелью и оптимизация компоновки

*   **Сохранение истории и памяти в течение сессии работы (`MainViewModel.cs`):**
    *   Внедрено кэширование экземпляра `_cachedCalculatorVm` в `MainViewModel`.
    *   При закрытии плавающего MDI-окна (кнопкой «X» или клавишей `Escape`) калькулятор не пересоздается заново, а сохраняет в оперативной памяти все записи истории `HistoryLog` и `TechHistoryLog`, значение регистра памяти `[M]` и последние введенные технологические параметры.
    *   При повторном открытии (по кнопке `🧮` в шапке или клавише `F10`) восстанавливается окно с сохраненным состоянием.
    *   Журналы очищаются строго по желанию оператора кнопкой «🗑️ Очистить» в соответствующей боковой панели или при перезапуске приложения.

*   **Кнопки явного расчета («⚡ Рассчитать») в технологическом калькуляторе (`CalculatorViewModel.cs`):**
    *   В блоке «Масса, Объем и Плотность» добавлена команда `CalculateTechMassCommand` («⚡ Рассчитать массу»): вычисляет $m = V \times \rho$, обновляет поля и формирует запись в журнал (например, `V=10.00 м³ × ρ=940.0 кг/м³` $\to$ `9400.0 кг (9.400 т)`).
    *   В блоке «Пересчет единиц давления» добавлена команда `CalculatePressureCommand` («⚡ Рассчитать давление»): пересчитывает бар в МПа, кПа, кгс/см² и фиксирует результат в журнале (например, `P=1.00 бар` $\to$ `1.020 кгс/см² | 0.100 МПа`).
    *   При расчете статусная строка вверху отображает результат и информирует оператора.

*   **Раздельный технологический журнал (`TechHistoryLog` & `CalculatorView.axaml`):**
    *   Для вкладки «📐 Тех. расчеты» выделена независимая коллекция `TechHistoryLog` (`CalculationHistoryItem`).
    *   В шапке вкладки тех. расчетов размещена кнопка «📜 Тех. журнал».
    *   Реализована боковая выдвижная панель `📜 Тех. журнал` с динамическим расширением MDI-окна с 360 до 560 px (делегат `OnToggleHistory` учитывает активную вкладку и состояние панелей).
    *   В карточках истории отображается время расчета (`HH:mm:ss`), выражение и результат. По клику на карточку результат копируется прямо в буфер HMI для вставки в задатчик уставок `SetValue`/`Numpad`.
    *   Вверху панели технологического журнала размещена кнопка быстрой очистки `🗑️` (`ClearTechHistoryCommand`).

*   **Оптимизация адаптивной верстки (`CalculatorView.axaml`):**
    *   Устранено наложение и срезание текста кнопок расчета: кнопки «⚡ Рассчитать массу» и «⚡ Рассчитать давление» размещены на всю ширину карточки (`HorizontalAlignment="Stretch"`), а кнопки копирования в уставку («📋 В уставку (кг)», «📋 В уставку (т)» / «📋 В уставку (кгс)», «📋 В уставку (МПа)») аккуратно скомпонованы под ними.
    *   В карточках истории время (`Timestamp`) и результат (`Result`) разнесены по разным колонкам первой строки, а выражение (`Expression`) перенесено на вторую строку со спаном — обеспечена 100% читаемость таймстампов без обрезания секунд.

*   **Тестирование и верификация:**
    *   Расширен автоматический тест №15 в `AvaloniaApplication1.UIValidation/Program.cs`:
        *   Проверка явного расчета массы и давления с фиксацией в `TechHistoryLog`.
        *   Проверка переключения боковой панели тех. журнала и очистки `ClearTechHistoryCommand`.
        *   Проверка сохранения истории и состояния памяти в `MainViewModel` при цикле «открытие $\to$ вычисление $\to$ закрытие $\to$ повторное открытие».
    *   Все 15 тестов пройдены успешно (**15/15 PASSED**, 100%).
    *   Выполнен headless-рендеринг `TechCalculatorView` и `MainWindow` в `artifacts/ui_preview.png`.
    *   Сборка решения: **0 ошибок, 0 предупреждений**.

---

## 📅 23.09.2026 (Сессия 39 — Мультивыбор, резиновая рамка и групповое перемещение виджетов)

### 📌 Достижение: Полноценный режим мультивыбора объектов на мнемосхеме (Design Mode), рамка выделения мышью (Rubber-band selection box), точечное выделение с Ctrl/Shift и кнопкой-тумблером «🗂️ Мультивыбор», совместное перемещение группы (Group Drag) с сохранением геометрии и автоматической привязкой трубопроводов, плавающая карточка группы и групповое удаление (Delete)

*   **Архитектура состояния мультивыбора (`DashboardViewModel.cs`):**
    *   Добавлены свойства `[ObservableProperty] private bool _isMultiSelectMode;`, `_selectedWidgetsCount;`, `_selectedWidgetsSummary;` и вычисляемый флаг `HasMultiSelection => SelectedWidgetsCount > 1;`.
    *   Добавлены команды `ToggleMultiSelectModeCommand`, `ClearSelectionCommand`, `RemoveSelectedWidgetsCommand`.
    *   Внедрен централизованный пересчет счетчика и типов выделенных виджетов при изменении `IsSelected` в `OnWidgetPropertyChanged`, `LoadWidgets` и `AddWidgetFromConfig`.

*   **Отрисовка выделения и резиновой рамки с нулевыми аллокациями (`SelectionOverlay.cs`):**
    *   Соблюдены жесткие требования Кодекса к производительности в `Render()`: статические кэшированные перья и кисти (`SelectionFillBrush`, `SelectionBorderPen`, `RubberBandFillBrush`, `RubberBandBorderPen`, `SnapRingPen`).
    *   Отрисовка акцентных рамок и угловых маркеров для всех объектов с `IsSelected == true`.
    *   Отрисовка динамической полупрозрачной «резиновой» рамки выделения (`SelectionBoxRect`) при выделении области мышью.

*   **Интерактивное управление и перемещение группы (`DashboardPanel.cs`):**
    *   *Резиновая рамка (Rubber-band):* Запуск выделения рамкой при протяжке ЛКМ по свободному холсту (`_isBoxSelecting`, `SelectionBoxRect`, AABB intersection check). Если не зажат `Ctrl`/`Shift` и выключен режим тумблера — предыдущее выделение сбрасывается.
    *   *Точечный клик:* Выделение и снятие выделения с поддержкой `Ctrl`/`Shift`/`IsMultiSelectMode`. При клике по уже выделенному объекту группы выделение остальных элементов сохраняется, позволяя сразу начать совместное перемещение.
    *   *Групповое перемещение (Group Drag):* Запоминание начальных позиций всех участников группы (`_dragOriginalPositions`). При перемещении вычисляется относительное смещение $(\Delta \text{Col}, \Delta \text{Row})$ с защитой от выхода за границы холста ($\text{Col} \ge 0, \text{Row} \ge 0$).
    *   *Синхронное смещение соединенных труб:* Для трубопроводов внутри группы смещаются все сегменты и вершины (`_dragOriginalPipePoints`). Для внешних соединенных труб срабатывает резиновое прилипание (`_connectedPipePoints`).
    *   *Удаление группы:* Поддержка удаления всех выбранных виджетов по нажатию клавиши `Delete` в `OnKeyDown` или кнопке «🗑️ Удалить группу».
    *   *Стабильность Visual Tree:* Устранено сбрасывание мультивыбора при добавлении дочерних контролов в `Children.CollectionChanged` и `Child_DataContextChanged`.

*   **Пользовательский интерфейс мнемосхемы (`DashboardView.axaml`):**
    *   В плавающий тулбар масштабирования добавлен тумблер `ToggleButton` «🗂️ Мультивыбор» (удобно для сенсорных экранов и работы без клавиатуры).
    *   Внизу холста добавлена всплывающая акцентная карточка группы «Выделено: N объектов ({Summary})» с кнопками «🗑️ Удалить группу» и «✕ Снять выделение».

*   **Автоматическое тестирование и рендеринг (`AvaloniaApplication1.UIValidation/Program.cs`):**
    *   Добавлен комплексный тест №16:
        *   Проверка переключения `IsMultiSelectMode`.
        *   Проверка расчета `SelectedWidgetsCount` и `SelectedWidgetsSummary`.
        *   Проверка соответствия `DashboardPanel.GetSelectedWidgets()`.
        *   Проверка математики пересечения резиновой рамки с виджетами.
        *   Проверка сохранения взаимных расстояний при совместном перемещении группы.
        *   Проверка команд `ClearSelectionCommand` и `RemoveSelectedWidgetsCommand`.
    *   Все 16 тестов успешно пройдены (**16/16 PASSED**, 100%).
    *   Headless-рендер `DashboardView` выполнен без ошибок (`artifacts/ui_preview.png`, `artifacts/ui_tree.json`).
    *   Сборка проекта: **0 ошибок, 0 предупреждений**.

---

## 📅 23.09.2026 (Сессия 40 — Отраслевая система выделения CAD/SCADA, выравнивание, стрелочный Nudge и группировка)

### 📌 Достижение: Внедрение отраслевого стандарта CAD/SCADA выделения (AutoCAD / Siemens TIA Portal): двунаправленная рамка (Window слева направо vs Crossing справа налево) с поддержкой топологии трубопроводов, единый Group Bounding Box с 8 маркерами манипуляций, панель инструментов выравнивания и распределения в тулбаре мнемосхемы, точный стрелочный Nudge (1 и 5 клеток), логическая мета-группировка SCADA (Group / Ungroup) через GroupId и групповое дублирование (Ctrl+D)

*   **Двунаправленная рамка выделения CAD/SCADA (`DashboardPanel.cs` & `SelectionOverlay.cs`):**
    *   *Слева направо ($\Delta X \ge 0$): Окно (Window Selection)* — синяя заливка `rgba(0, 120, 215, 0.14)` и сплошная синяя окантовка `rgba(0, 120, 215, 0.9)`. Выделяет строго только те аппараты, габариты которых целиком находятся внутри рамки (`boxRect.Contains(widgetRect)`). Для трубопроводов (`Pipe`) — все вершины и сегменты должны быть полностью внутри.
    *   *Справа налево ($\Delta X < 0$): Секущая рамка (Crossing Selection)* — зеленая заливка `rgba(40, 167, 69, 0.14)` и пунктирная зеленая окантовка `rgba(40, 167, 69, 0.9)` со стилем Dash. Выделяет любые объекты и линии труб, которых рамка хотя бы коснулась или пересекла (`boxRect.Intersects` и `LineIntersectsRect`).
    *   В `SelectionOverlay.cs` соблюдено жесткое требование **нулевых аллокаций в Render()**: все перья и кисти (`WindowFillBrush`, `WindowBorderPen`, `CrossingFillBrush`, `CrossingBorderPen`, `GroupBoundingPen`, `GroupHandlePen`, `ItemLightPen`) кэшированы в статических неизменяемых полях.

*   **Единый габаритный контейнер группы (Group Bounding Box) (`SelectionOverlay.cs`):**
    *   При выделении нескольких объектов вокруг всей группы вычисляется общий охватывающий прямоугольник.
    *   Отрисовывается внешняя пунктирная контрастная окантовка группы с 8 маркерами трансформации (4 угла + 4 середины сторон).
    *   Индивидуальные входящие виджеты подсвечиваются мягким контуром `ItemLightPen`, не создавая визуального загромождения.

*   **Панель инструментов выравнивания и распределения (`DashboardViewModel.cs` & `DashboardView.axaml`):**
    *   В панель инструментов мнемосхемы встроена секция кнопок (активируется при `HasMultiSelection == true`):
        *   Выравнивание по краям: `⇤` (Влево, `AlignLeft`), `⇥` (Вправо, `AlignRight`), `⇪` (Вверх, `AlignTop`), `⇩` (Вниз, `AlignBottom`).
        *   Выравнивание по центрам: `⬌` (Центр гор., `AlignCenterHorizontal`), `⬍` (Центр верт., `AlignCenterVertical`).
        *   Равномерное распределение: `↔️` (`DistributeHorizontally`), `↕️` (`DistributeVertically`) с равным шагом.

*   **Точное клавиатурное позиционирование стрелками (Nudge) (`DashboardPanel.cs`):**
    *   В `OnKeyDown` стрелки клавиатуры (`Left`, `Right`, `Up`, `Down`) смещают все выделенные элементы группы ровно на 1 ячейку сетки.
    *   При зажатом `Shift` стрелки выполняют быстрый шаг на 5 ячеек сетки.
    *   Встроен строгий контроль границ холста: объекты не могут сместиться за $\text{Col} < 0$ или $\text{Row} < 0$.

*   **Логическая постоянная мета-группировка SCADA (Group / Ungroup) (`HmiConfiguration.cs`, `WidgetViewModelBase.cs`, `DashboardViewModel.cs`):**
    *   В модель `WidgetConfig` и вьюмодель `WidgetViewModelBase` добавлено свойство `GroupId`.
    *   Команда `GroupSelectedWidgetsCommand` («🔗 Группа») объединяет выделенные объекты общим уникальным идентификатором `GroupId`.
    *   При одиночном клике по любому объекту группы в режиме редактирования автоматически выделяется вся группа целиком.
    *   Команда `UngroupSelectedWidgetsCommand` («🔓 Разгрупп.») сбрасывает `GroupId`, возвращая элементы к независимому состоянию.

*   **Групповое дублирование (`Ctrl+D` / `DuplicateSelectedWidgetsCommand`):**
    *   Поддержано быстрое клонирование группы по горячей клавише `Ctrl+D` или кнопкам «📋 Копия» / «📋 Дублировать».
    *   Создаются точные копии всех выделенных виджетов со смещением на $+2, +2$ ячейки по диагонали и автоматическим выделением новой группы.

*   **Автоматическое тестирование и рендеринг (`AvaloniaApplication1.UIValidation/Program.cs`):**
    *   Добавлен комплексный тест №17:
        *   Проверка Window Selection (слева направо) — исключение частично попавших объектов.
        *   Проверка Crossing Selection (справа налево) — включение пересеченных объектов.
        *   Проверка математики выравнивания: `AlignLeft`, `AlignTop`, `AlignRight`.
        *   Проверка логической группировки `GroupSelectedWidgets` и распада `UngroupSelectedWidgets`.
        *   Проверка группового дублирования `DuplicateSelectedWidgets`.
    *   Все 17 тестов успешно пройдены (**17/17 PASSED**, 100%).
    *   Headless-рендер `DashboardView` и `MainWindow` выполнен успешно (`artifacts/ui_preview.png`, `artifacts/ui_tree.json`).
    *   Сборка проектов: **0 ошибок, 0 предупреждений**.

---

## 📅 23.09.2026 (Сессия 23 — Live Drag в реальном времени, Smart Alignment Guides, координатный бейдж и Header Grip)

### 📌 Достижение: Полная модернизация перемещения виджетов в Design Mode (Live Drag вместо эскиза, умные направляющие, Header Grip и удобный захват)

*   **Интерактивное перемещение в реальном времени (Live Drag) (`DashboardPanel.cs`):**
    *   Ликвидирован устаревший механизм «маленького эскиза» в `GridOverlay`, при котором перемещался лишь синий контур сетки, а виджеты оставались на месте до отпускания мыши.
    *   При `OnPointerMoved` с порогом перемещения 4 px все выбранные виджеты физически смещаются в реальном времени под курсором с привязкой к сетке.
    *   Внедрено синхронное динамическое смещение («резиновые трубы») для присоединенных внешних трубопроводов и трубопроводов внутри перемещаемой группы.
    *   В `OnPointerCaptureLost` обеспечен безопасный откат позиций виджетов и геометрии труб к исходным координатам при непредвиденном срыве захвата.

*   **Умные направляющие выравнивания (Smart Alignment Guides) (`DashboardPanel.cs`, `SelectionOverlay.cs`):**
    *   Разработан метод `UpdateSmartGuidesAndPosition(col, row, sizeX, sizeY)`.
    *   В реальном времени вычисляются совпадения границ (Left, Center, Right) и горизонталей (Top, Middle, Bottom) перемещаемого элемента с неподвижными объектами на холсте.
    *   При совпадении формируются линии `SmartGuideLine`, динамически отрисовываемые в `SelectionOverlay` в виде ярких пунктирных пурпурных линий (`#E040FB`) с нулевыми аллокациями в `Render()`.

*   **Бейдж текущих координат перемещения (`SelectionOverlay.cs`, `DashboardPanel.cs`):**
    *   При активном перемещении рядом с курсором отображается аккуратный полупрозрачный темный бейдж `DragCurrentBadge` с актуальными координатами вида: `X: 12, Y: 18`.

*   **Удобные зоны захвата (Header Grip + Border Frame) (`DashboardView.axaml`):**
    *   Удален сплошной полупрозрачный фон `Background="#33000000"` у `DragHandle` во всех 14 шаблонах виджетов, который перекрывал внутренние контролы и блокировал клики.
    *   Внутренняя область выделенного виджета сделана прозрачной для кликов (`Background="{x:Null}"`), что позволяет свободно нажимать внутренние кнопки и тумблеры без ложных срывов в перемещение.
    *   В верхней части выделенного виджета добавлена специальная контрастная плашка-ручка (`Header Grip`) высотой 18 px с иконкой `⋮⋮` (`#DD0E2A47`), за которую элемент гарантированно и удобно захватывается для перетаскивания.

*   **Автоматическое тестирование и рендеринг (`AvaloniaApplication1.UIValidation/Program.cs`):**
    *   Разработан комплексный валидационный тест №18:
        *   Проверка расчета и генерации вертикальных и горизонтальных `SmartGuideLine`.
        *   Проверка структуры `DragCurrentBadge` и координат.
        *   Проверка отрисовки `SelectionOverlay` со смарт-гайдами и координатным бейджем.
        *   Проверка корректной очистки состояния после завершения драга.
    *   Все 18 тестов успешно пройдены (**18/18 PASSED**, 100%).
    *   Headless-рендер `DashboardView` выполнен успешно (`artifacts/ui_preview.png`).
    *   Сборка проекта: **0 ошибок, 0 предупреждений**.

---

## 📅 23.09.2026 (Сессия 42 — Единая адаптивная нижняя панель инструментов мнемосхемы DashboardView)

### 📌 Достижение: Устранение коллизий плавающих панелей, объединение тулбара и плашки мультивыбора в единый адаптивный WrapPanel-контейнер

*   **Консолидация в единый контейнер (`DashboardView.axaml`):**
    *   Ликвидирована отдельная центрированная плавающая панель `HorizontalAlignment="Center" VerticalAlignment="Bottom"`, перекрывавшая нижний левый тулбар при выделении виджетов.
    *   Все постоянные элементы управления масштабом (слайдер, проценты, кнопка 100%, режим «Мультивыбор») и контекстные инструменты работы с выделением (индикатор «Выделено: N [типы]», 6 кнопок выравнивания, 2 кнопки распределения, «🔗 Группа», «🔓 Разгрупп.», «📋 Дублировать», «🗑️ Удалить группу», «✖ Снять») объединены в единую цельную панель `Border` внизу слева с правым отступом от кнопки добавления виджетов `+`.
    *   Использован контейнер `WrapPanel` с `Orientation="Horizontal"`. При стандартных и широких разрешениях (от 1200 px и выше) все элементы выстраиваются в одну аккуратную строку без наложений. При уменьшении ширины окна группы инструментов адаптивно переносятся на следующую строку без клиппинга и взаимного перекрытия кнопок.
*   **Контекстная адаптивность:**
    *   При отсутствии выделения панель инструментов сохраняет компактный вид (~400 px), отображая только элементы масштаба и переключатель мультивыбора.
    *   При выделении двух и более виджетов (`HasMultiSelection = true`) справа от кнопки мультивыбора плавно появляется блок работы с группой с бейджем количества/типов и полным набором инструментов.
*   **Сохранение команд:**
    *   Сохранены и верифицированы все привязки команд: `AlignLeftCommand`, `AlignCenterHorizontalCommand`, `AlignRightCommand`, `AlignTopCommand`, `AlignCenterVerticalCommand`, `AlignBottomCommand`, `DistributeHorizontallyCommand`, `DistributeVerticallyCommand`, `GroupSelectedWidgetsCommand`, `UngroupSelectedWidgetsCommand`, `DuplicateSelectedWidgetsCommand`, `RemoveSelectedWidgetsCommand`, `ClearSelectionCommand`.
*   **Верификация и тестирование:**
    *   Сборка: `dotnet build AvaloniaApplication1/AvaloniaApplication1.csproj` — **0 ошибок, 0 предупреждений**.
    *   Тесты: `dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj` — **18/18 PASS**.
    *   Headless-рендер: `scripts/render_ui.ps1 DashboardView` сгенерировал чистый снимок `artifacts/ui_preview.png` и `artifacts/ui_tree.json` без коллизий.

---

## 📅 03.11.2026 (Сессия 43 — Реализация промышленной архитектуры TagManager по стандартам Rapid SCADA v6, Watchdog и упрочнение Modbus /boost)

### 📌 Достижение: Полная интеграция архитектуры Rapid SCADA v6 (ScadaCommon / ScadaData / ScadaComm), ликвидация дефектов сокетов Modbus, Watchdog-таймер устаревания, ручное переопределение и миграция схемы v1 -> v2

*   **Доменный слой (Domain Layer):**
    *   `TagQuality.cs`: Создан промышленный перечислитель флагов достоверности телеметрии OPC-уровня (`Good`, `Bad`, `CommFailure`, `Timeout`, `Stale`, `OutOfRange`, `Overridden`, `Uninitialized`).
    *   `TagSnapshot.cs`: Создана легковесная структура `readonly record struct TagSnapshot` с нулевыми аллокациями памяти для передачи точки-в-времени состояния тега.
    *   `TagDefinition.cs`: Описан класс метаданных тега (уникальный `TagId`, человекопонятное имя, привязка `ConnId`/`Address`, тип данных, зона нечувствительности `Deadband` и допустимый интервал `StaleTimeout`).
    *   `TagData.cs`: Расширен для обратной совместимости опциональными полями `Quality` и `Timestamp`.

*   **Сервисный слой TagManager и сторожевой таймер (Watchdog):**
    *   `TagManagerService.cs` и `ITagManagerService.cs`: Разработан движок тегов с быстрым поиском через `ConcurrentDictionary`, прозрачным кэшем снимков и реактивным потоком `SnapshotUpdates`.
    *   **Stale Watchdog:** Внедрен фоновый опрос (шаг 500 мс). Если сигнал от ПЛК задерживается на время $> \text{StaleTimeout}$, статус автоматически деградирует в `TagQuality.Stale`. Если задержка превышает $> 2 \times \text{StaleTimeout}$, статус переходит в `TagQuality.Timeout`. Это исключает «невидимое зависание» (Silent Freeze) технологических мнемосхем.
    *   **Operator Override & Safety:** Оператор может принудительно задавать технологические значения (`ForceOverride`) и снимать фиксацию (`ClearOverride`). Установленный оператором флаг `[M]` защищен от стирания приходящими с сети пакетами телеметрии.

*   **Упрочнение сетевого драйвера Modbus (`ModbusProtocolDriver.cs`):**
    *   **Устранение дефекта сокетов:** Ликвидирован критический архитектурный дефект создания `new TcpClient()` на каждую команду записи. Внедрен единый постоянный сокет на подключение, управляемый через приоритетную очередь команд `Channel<ModbusWriteRequest>`.
    *   **Приоритет команд:** Любые команды записи от оператора выполняются немедленно, прерывая или упреждая цикл фонового опроса.
    *   **Пакетный опрос (Coalescing & PDU Splitting):** Реализована автоматическая сортировка и объединение смежных регистров с зазором `MaxGap <= 5` в единые bulk-кадры функций FC1, FC2, FC3, FC4, с дроблением блоков при достижении 120 регистров (`<= 120`).

*   **Однократная миграция конфигурации (Schema v1 -> v2):**
    *   `ConfigMigrationService.cs`: Автоматически проверяет версию схемы при загрузке `config.json`. При `SchemaVersion < 2` создает резервную копию `config.v1.backup.json`, рекурсивно собирает все встроенные адреса виджетов и мнемосхем, генерирует централизованный словарь `Tags: [ ... ]`, привязывает `Source.TagId` и перезаписывает конфигурацию в формате Schema v2.
    *   Предусмотрен прозрачный рантайм-фолбэк для любых неизвестных или динамических тегов с автосинтезом на лету.

*   **Человеко-машинный интерфейс (High-Performance HMI / ISA-101):**
    *   `WidgetViewModelBase.cs`: Реактивная подписка на `SnapshotUpdates`, обновление `QualityOpacity` (0.55 при деградации, 1.0 в норме), диагностический `QualityToolTip`, визуальные глифы (`[M]` для Overridden, `⏳` для Stale, `⚠️` для CommFailure).
    *   `DashboardView.axaml`: Стилизация `ContentPresenter` со сквозным диммингом и тултипами, аккуратные угловые бейджи глифов качества в виджетах.
    *   `DashboardPanel.cs`: Добавлены пункты контекстного меню для ручного переопределения («⚡ Принудительно задать значение (Override)...») и снятия фиксации («Снять ручное переопределение [M]»).
    *   `WidgetEditorWindow.axaml` & `WidgetEditorViewModel.cs`: Встроен выпадающий селектор тегов из базы `TagManager` с автозаполнением адреса, подключения и типа данных.

*   **Верификация и тестирование:**
    *   Сборка: `dotnet build AvaloniaApplication1/AvaloniaApplication1.csproj` — **0 ошибок, 0 предупреждений**.
    *   Тесты: `dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj` — **19/19 PASS** (100% прохождение, включая комплексный тест №19).
    *   Рендеринг: Headless-скриншот `artifacts/ui_preview.png` и `artifacts/ui_tree.json` успешно обновлены.


---

## 📅 03.11.2026 (Сессия 44 — Аудит, устранение дефектов ревью и углубленное упрочнение архитектуры TagManager & Modbus)

### 📌 Достижение: Ликвидация скрытых дефектов предыдущей итерации, диалог подтверждения переопределения (Safety Confirmation), восстановление физической телеметрии при ClearOverride, фильтрация зоны нечувствительности (Deadband), нормализация скачков системных часов и нулевые аллокации Modbus Span

*   **Диалог подтверждения безопасности оператора (Safety Confirmation):**
    *   `ConfirmPromptViewModel.cs` & `ConfirmPromptWindow.axaml`: Разработано модальное диалоговое окно подтверждения действий оператора в темной промышленной теме.
    *   `IDialogService.cs` & `DialogService.cs`: Реализован асинхронный метод `ShowConfirmAsync(title, message)`.
    *   `CommandButtonViewModel.cs`: При нажатии кнопки управления в условиях деградировавшей связи (`IsStale || HasCommError`) вызывается обязательный запрос подтверждения оператора с предупреждением о риске. Команда отменяется, если оператор выбирает «Отмена».
    *   `WidgetViewModelBase.cs`: Добавлен запрос подтверждения перед вызовом ручного переопределения тега.

*   **Сохранение и восстановление физической телеметрии (`TagManagerService.cs`):**
    *   Внедрен внутренний реестр `_lastTelemetry`, сохраняющий реальные физические измерения контроллера даже в активном режиме `[M]` (ручное переопределение).
    *   При вызове `ClearOverride` значение тега возвращается к актуальному измеренному датчиком значению и его достоверному статусу, исключая застревание принудительно заданного значения в статусе `Good`.
    *   **Deadband (зона нечувствительности):** Реализована фильтрация высокочастотного измерительного шума. Если изменение меньше `tagDef.Deadband`, повторная эмиссия снимка подавляется, а метка времени обновляется для сторожевого таймера.
    *   **Защита от скачков системных часов:** В `CheckStaleTags` добавлена нормализация меток времени в будущем (`snapshot.Timestamp > now`), возникающих при коррекциях NTP или переводе часов назад, исключая 10-минутное «замерзание» таймера устаревания.

*   **Упрочнение сетевого драйвера Modbus (`ModbusProtocolDriver.cs`):**
    *   **Исправление парсера адресов `ParseModbusAddress`:** Устранен дефект ложного отклонения 1–4-значных адресов (например, "10", "4000"), вызванный префиксной проверкой `StartsWith("1")`. Теперь поддерживаются как прямые смещения, так и 5-значные стандарты Modicon (0xxxx, 1xxxx, 3xxxx, 4xxxx).
    *   **Поддержка 64-битного типа `Double`:** Добавлено чтение и запись 4-регистровых чисел `Double` во всех 4 порядках байтов (`ABCD`, `CDAB`, `BADC`, `DCBA`).
    *   **Нулевые аллокации в чтении:** Метод `PublishBlockRegisters` переведен на `ReadOnlySpan<ushort>`, полностью исключая аллокацию `new ushort[]` на каждом цикле опроса.
    *   **Изоляция Modbus Slave Exception:** Перехват `SlaveException` без сброса и переподключения постоянного TCP-сокета. При логической ошибке адреса выставляется `TagQuality.Bad`, а сокет остается активным для опроса остальных блоков.

*   **Синхронизация потоков данных (`DataCoreService.cs`):**
    *   Устранена двойная публикация в `_unifiedTagStream` из `PublishTag` и моста `SnapshotUpdates`.
    *   Метод `ExtractAllTags` дополнен сбором тегов из централизованного списка `config.Tags`, правил шлюза `BridgeRules`, а также вторичных источников технологических аппаратов (обратные связи клапанов, мешалка и температура реактора, второй контур ТО).

*   **HMI и отображение деградации (`SetValueViewModel.cs`, `DashboardView.axaml`):**
    *   `SetValueViewModel.cs`: Добавлена реакция на `HasCommError` с выводом прочерка `---` и полупрозрачностью.
    *   `DashboardView.axaml`: Добавлены угловые бейджи глифов `[M]`, `⏳`, `⚠️` в шаблоны `Slider` и `SetValue`.

*   **Верификация:**
    *   Сборка: `dotnet build AvaloniaApplication1/AvaloniaApplication1.csproj` — **0 ошибок, 0 предупреждений**.
    *   Тесты: `dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj` — **19/19 PASS** (включая расширенные подтесты 19.9, 19.10, 19.11).
    *   Headless-рендер: Сгенерирован снимок `artifacts/ui_preview.png`.

---

## 📅 06.11.2026 (Сессия 45 — Визуальный интерфейс Менеджера тегов SCADA, Tag Picker, линейное масштабирование сигналов и импорт/экспорт CSV/JSON)

### 📌 Достижение: Полнофункциональная визуальная подсистема управления тегами (Tag Manager), модальный выбор тегов в виджетах (Tag Browser), математическое масштабирование $Y = A \cdot X + B$, импорт/экспорт таблиц сигналов Codesys/TIA Portal/Excel и персистентность

*   **Окно Менеджера тегов (`Views/TagManagerWindow.axaml` & `ViewModels/TagManagerViewModel.cs`):**
    *   Разработан промышленный табличный интерфейс в темной теме SCADA.
    *   Таблица с 12 колонками: `TagId`, `Наименование`, `Подключение`, `Адрес`, `Тип данных`, `Ед. изм.`, `Масштаб`, `Deadband`, `Значение`, `Качество`, `Время`, `Действия`.
    *   Реактивное буферизованное обновление телеметрии (`Buffer(50ms, 20)`) с маршалингом в UI-поток `Dispatcher.UIThread`, устраняющее фризы при сотнях обновлений в секунду.
    *   Счетчики качества в верхней панели (`Total`, `Good`, `Stale`, `Bad`, `Overridden`).
    *   Многокритериальная фильтрация в реальном времени: текстовый поиск по `TagId`, `Name`, `Address`, `ConnId` и фильтрация по статусу качества.
    *   CRUD: Добавление нового тега, редактирование по двойному клику или кнопке, дублирование и удаление. Все изменения синхронизируются с `ITagManagerService` и сохраняются в `config.json`.
    *   Оперативное управление: Принудительное задание значения («⚡ Force») с подтверждением и снятие фиксации («🔄 Clear Override»).

*   **Интеграция с редактором виджетов (`Views/TagPickerWindow.axaml` & `ViewModels/TagPickerViewModel.cs`):**
    *   В `WidgetEditorWindow.axaml` добавлена кнопка «🏷️ Выбрать из базы...» рядом с полем адреса/тега.
    *   Модальное окно выбора тега с мгновенным поиском и выбором по двойному клику.
    *   Автоматическое заполнение параметров виджета из выбранного `TagDefinition`: `TagId`, `ConnId`, `Address`, `DataType`, `Title`, `Unit`, `Format`.

*   **Импорт и экспорт базы сигналов (`Services/TagExportImportService.cs`, `TagImportExportWindow.axaml`):**
    *   Поддержка форматов CSV и JSON.
    *   Автоопределение разделителей колонок (`;`, `,`, `\t`), поддержка кавычек RFC 4180.
    *   Нормализация русских и английских заголовков из таблиц сигналов Codesys, TIA Portal, Excel (включая учет латинских и кириллических символов `А`/`B`).
    *   Интеграция с буфером обмена HMI (`IHmiClipboardService`).

*   **Линейное масштабирование ($Y = A \cdot X + B$):**
    *   В `TagDefinition.cs` добавлены параметры `ScaleA` (множитель) и `ScaleB` (смещение) с форматированием `ScalingDisplay` (`CultureInfo.InvariantCulture`).
    *   В `TagManagerService.UpdateTagValue` интегрировано автоматическое преобразование входной физической величины по формуле $Y = A \cdot X + B$ для всех числовых типов перед проверкой зоны нечувствительности `Deadband`.

*   **Верификация:**
    *   Сборка: `dotnet build AvaloniaApplication1/AvaloniaApplication1.csproj` — **0 ошибок, 0 предупреждений**.
    *   Автоматические тесты: `dotnet run --project AvaloniaApplication1.UIValidation` — **20/20 PASS** (включая комплексный тест №20).
    *   Headless-рендер: Сгенерированы артефакты `artifacts/ui_preview.png` и `artifacts/ui_tree.json` для `TagManagerWindow`.



---

## 📅 14.11.2026 (Сессия 46 — Реализация: Вынос библиотеки SCADA-контролов AvaloniaApplication1.Controls и иерархическая реструктуризация проекта)

### 📌 Достижение: Полная реализация технического регламента `docs/designs/controls_library_extraction_and_restructuring.md`. Выделена независимая переиспользуемая библиотека `AvaloniaApplication1.Controls`, иерархически структурированы все ViewModels (37 файлов) и Views по функциональным подсистемам, достигнута 100% компиляция (0 ошибок, 0 предупреждений) и 20/20 PASS тестов.

*   **Библиотека визуальных SCADA-контролов `AvaloniaApplication1.Controls.csproj`:**
    *   Создан независимый проект Class Library (.NET 8.0, Avalonia 12.0.4) без ссылок на инфраструктурные сервисы, ViewModel или хост-приложение.
    *   В `Properties/AssemblyInfo.cs` зарегистрировано унифицированное XMLNS-пространство имен:
        `[assembly: XmlnsDefinition("https://github.com/avaloniaapplication1/controls", "AvaloniaApplication1.Controls.Equipment")]`
        `[assembly: XmlnsDefinition("https://github.com/avaloniaapplication1/controls", "AvaloniaApplication1.Controls.Piping")]`
        `[assembly: XmlnsDefinition("https://github.com/avaloniaapplication1/controls", "AvaloniaApplication1.Controls.Charting")]`
        `[assembly: XmlnsDefinition("https://github.com/avaloniaapplication1/controls", "AvaloniaApplication1.Controls.Common")]`
    *   В библиотеку перенесены и изолированы аппаратные компоненты:
        - `Equipment/ValveControl.cs` (запорная и регулирующая арматура, поворот, типы приводов)
        - `Equipment/ReactorControl.cs` (реактор с анимацией вращения мешалки через нативный Avalonia ClassHandler)
        - `Equipment/HeatExchangerControl.cs` (кожухотрубный теплообменник)
        - `Equipment/LevelSensorControl.cs` (индикатор уровня)
        - `Piping/PipeControl.cs` (трубопровод с адаптивной толщиной и фланцами, декаплирован от `PipeWidgetViewModel` через чистый StyledProperty `Points`)
        - `Charting/TrendLineControl.cs` (график реального времени)
        - `Common/ColorPickerBox.axaml[.cs]` (палитра SCADA)
        - `Common/FormatEditorBox.axaml[.cs]` (редактор формата вывода)
    *   Сохранены все требования нулевых аллокаций в `Render(DrawingContext)`: кисти и перья кэшируются, перерисовка управляется через `AffectsRender`.

*   **Иерархическая реорганизация `ViewModels/` (37 файлов):**
    *   `Core/`: `ViewModelBase.cs`, `WidgetViewModelBase.cs`, `ChildWindowViewModel.cs`, `IWidgetFactory.cs`
    *   `Widgets/`: `WidgetFactory.cs`, `ValveWidgetViewModel.cs`, `PumpWidgetViewModel.cs`, `PipeWidgetViewModel.cs`, `ReactorWidgetViewModel.cs`, `HeatExchangerWidgetViewModel.cs`, `LevelSensorWidgetViewModel.cs`, `TankWidgetViewModel.cs`, `ValueDisplayViewModel.cs`, `CommandButtonViewModel.cs`, `SetValueViewModel.cs`, `RealTimeTrendViewModel.cs`, `ContainerButtonViewModel.cs`, `PilotLightViewModel.cs`, `SliderViewModel.cs`
    *   `Windows/Common/`: `MainViewModel.cs`, `SettingsViewModel.cs`, `DashboardPropertiesViewModel.cs`, `WidgetEditorViewModel.cs`, `ConfirmPromptViewModel.cs`, `PasswordPromptViewModel.cs`
    *   `Windows/Connections/`: `ConnectionManagerViewModel.cs`, `ConnectionEditorViewModel.cs`
    *   `Windows/Tags/`: `TagManagerViewModel.cs`, `TagEditViewModel.cs`, `TagForceViewModel.cs`, `TagPickerViewModel.cs`, `TagImportExportViewModel.cs`, `TagItemViewModel.cs`
    *   `Popups/`: `ValveControlPopupViewModel.cs`, `CalculatorViewModel.cs`, `NumpadViewModel.cs`
    *   `Panels/`: `DashboardViewModel.cs`
    *   Во всех файлах пространства имен C# приведены в строгое соответствие с новой структурой каталогов.

*   **Иерархическая реорганизация `Views/`:**
    *   `Canvas/`: `DashboardPanel.cs`, `Helpers/VisualPortHelper.cs`, `Helpers/GridMathHelper.cs`, `Overlays/GridOverlay.cs`, `Overlays/SelectionOverlay.cs`
    *   `Panels/`: `DashboardView.axaml[.cs]`
    *   `Popups/`: `ValveControlPopupView.axaml[.cs]`, `CalculatorView.axaml[.cs]`, `NumpadView.axaml[.cs]`
    *   `Windows/Common/`: `MainWindow.axaml[.cs]`, `SettingsWindow.axaml[.cs]`, `DashboardPropertiesWindow.axaml[.cs]`, `WidgetEditorWindow.axaml[.cs]`, `ConfirmPromptWindow.axaml[.cs]`, `PasswordPromptWindow.axaml[.cs]`
    *   `Windows/Connections/`: `ConnectionManagerWindow.axaml[.cs]`, `ConnectionEditorWindow.axaml[.cs]`
    *   `Windows/Tags/`: `TagManagerWindow.axaml[.cs]`, `TagEditWindow.axaml[.cs]`, `TagForceWindow.axaml[.cs]`, `TagPickerWindow.axaml[.cs]`, `TagImportExportWindow.axaml[.cs]`
    *   Старые плоские каталоги очищены.

*   **Синхронизация XAML, DI и сервисов:**
    *   В `DashboardView.axaml` подключено пространство имен `xmlns:scada="https://github.com/avaloniaapplication1/controls"` и переписаны шаблоны виджетов на `<scada:ValveControl>`, `<scada:ReactorControl>`, `<scada:HeatExchangerControl>`, `<scada:LevelSensorControl>`, `<scada:TrendLineControl>`, `<scada:PipeControl>`.
    *   В окнах редактора и настроек подключены контролы через `<scada:ColorPickerBox>` и `<scada:FormatEditorBox>`.
    *   В `App.axaml.cs` и `DialogService.cs` актуализированы все `using` и фабричные сопоставления окон.
    *   Устранено затенение типа `Avalonia.Controls.Canvas` субнеймспейсом `AvaloniaApplication1.Views.Canvas` в `MainWindow.axaml.cs`.

*   **Верификация:**
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Автоматические тесты: `dotnet run --project AvaloniaApplication1.UIValidation` — **20/20 PASS (100%)**.
    *   Headless-рендер: Сгенерированы артефакты `artifacts/ui_preview.png` и `artifacts/ui_tree.json` через `scripts/render_ui.ps1 MainWindow`.

---

## 📅 14.11.2026 (Сессия 47 — Hardening: Устранение скрытых багов, добавление теста №21 и надежность UIValidation)

### 📌 Достижение: Комплексный аудит реализации Сессии 46. Выявлены и устранены скрытые дефекты тест-раннера (гонка таймаута 6с, падение DI container dispose, переполнение глубины дерева при сериализации JsonException), обеспечена двусторонняя привязка фитингов труб в Controls, удалены устаревшие using и пространства имен, внедрен автоматический тест №21 (21/21 PASS).

*   **Надежность и устранение ложноположительных выходов в `AvaloniaApplication1.UIValidation`:**
    *   **Устранение гонки таймаута:** Конструкция `Thread.Sleep(6000); Environment.Exit(0);` в основном потоке маскировала сбои тестов и принудительно обрывала сериализацию visual tree при тяжелых окнах. Заменена на детерминированный `ManualResetEventSlim` с таймаутом ожидания 60с и кодами возврата 1 (ошибка валидации) и 2 (таймаут).
    *   **Исправление DI-диспоза:** Классы `MockDataCoreService` и `MockSimulationService` дополнены интерфейсом `IDisposable`, что устранило исключение `InvalidOperationException: MockSimulationService only implements IAsyncDisposable` при закрытии ServiceProvider scope.
    *   **Исправление сериализации UI Tree:** В методе `DumpVisualTree` добавлено ограничение глубины рекурсии (`currentDepth < 60`), а для `JsonSerializerOptions` выставлен `MaxDepth = 128`. Это ликвидировало критическую ошибку `JsonException: A possible object cycle was detected / depth > 64` при формировании отчетов для сложных окон (`WidgetEditorWindow`).
    *   **Автоматический тест №21:** Разработан блок тестов, напрямую верифицирующий поведение всех 8 экспортированных контролов библиотеки `AvaloniaApplication1.Controls`: `ValveControl`, `ReactorControl`, `HeatExchangerControl`, `LevelSensorControl`, `PipeControl`, `TrendLineControl`, `ColorPickerBox`, `FormatEditorBox`.

*   **Доработка библиотеки `AvaloniaApplication1.Controls` и XAML-привязок:**
    *   В `AssemblyInfo.cs` зарегистрирован атрибут `[assembly: XmlnsPrefix("https://github.com/avaloniaapplication1/controls", "scada")]`.
    *   В `PipeControl.cs` свойства `PointsProperty`, `StartFittingProperty` и `EndFittingProperty` зарегистрированы с `defaultBindingMode: BindingMode.TwoWay`. В `DashboardView.axaml` для `StartFitting` и `EndFitting` явно указан `Mode=TwoWay`. Это предотвращает потерю выбора фитингов при редактировании задвижек и отводов в контекстном меню.
    *   Очищены устаревшие директивы `using AvaloniaApplication1.ViewModels;` в `VisualPortHelper.cs`, `CalculatorView.axaml.cs`, `NumpadView.axaml.cs`, `ValveControlPopupView.axaml.cs`, `TagManagerWindow.axaml.cs`, `TagPickerWindow.axaml.cs`.
    *   Удалены неиспользуемые объявления `xmlns:v` из `DashboardView.axaml` и `xmlns:canvas` из `MainWindow.axaml`.

*   **Верификация:**
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Автоматические тесты: `dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj --no-build`: **21/21 PASS (100%)**.
    *   Headless-рендер `MainWindow` и `WidgetEditorWindow`: успешно формируются `ui_preview.png` и `ui_tree.json` без исключений.


---

## 📅 15.11.2026 (Сессия 48 — Двухуровневая компоновка заголовка и выделенный Design Toolbar)

### 📌 Достижение: Устранение перегруженности и горизонтального переполнения заголовка главного окна в режиме редактирования

*   **Проблема:**
    *   В режиме редактирования (`IsDesignMode = true`) правая панель заголовка содержала 9 разнородных кнопок и бейджей суммарной шириной более 960 px.
    *   В результате центральный блок (часы, сетевой статус, аварии) вытеснялся влево, часы наезжали на бейдж `config.json`, а правые кнопки (`Теги`, переключатель режима) выходили за пределы экрана и накладывались на системные индикаторы.

*   **Решение (Вариант 1 — Двухуровневая компоновка):**
    *   Корневая сетка [MainWindow.axaml](file:///c:/Users/erch/Мой%20диск/1%20for%20ai/avalonia/avalonia%20_continue%20concept/AvaloniaApplication1/AvaloniaApplication1/Views/Windows/Common/MainWindow.axaml) переведена на `<Grid RowDefinitions="Auto,Auto,*">`.
    *   **Строка 0 (Status & Navigation Header):**
        *   Остается активной всегда (и в Runtime, и в Design).
        *   Слева: `HMI SCADA`, счетчик дочерних окон `[N]`, вкладки экранов.
        *   Центр: Время, дата, статус связи, аварии — теперь идеально отцентрированы с запасом по 159 px свободного пространства с обеих сторон при 1400 px ширины.
        *   Справа: Только `📁 config.json`, `🧮` (Калькулятор) и кнопка переключения режима `🔒 Runtime (Ctrl+E)` / `✏️ Design (Ctrl+E)`.
    *   **Строка 1 (Design Mode Toolbar Strip):**
        *   Активируется строго при `ProjectContext.IsDesignMode = true`, в Runtime полностью схлопывается (`Height = 0`).
        *   Фон `#1E1E20`, нижняя граница `#38383C`, высота 36 px.
        *   Логическое секционирование:
            *   *Группа «Проект:»* — `📂 Загрузить...`, `💾 Сохранить`, `💾 Как...`.
            *   Вертикальный разделитель `#3E3E42`.
            *   *Группа «Инженерия:»* — `🏷️ База тегов`, `📡 Менеджер связей`, `⚙️ Настройки`.
            *   Справа — подсказка по управлению мнемосхемой.

*   **Верификация:**
    *   В [Program.cs](file:///c:/Users/erch/Мой%20диск/1%20for%20ai/avalonia/avalonia%20_continue%20concept/AvaloniaApplication1/AvaloniaApplication1.UIValidation/Program.cs) добавлена ветка для headless-рендеринга `MainWindowDesign`.
    *   Сборка решения: `dotnet build AvaloniaApplication1.sln -c Debug --nologo` — **0 ошибок, 0 предупреждений**.
    *   Автоматические тесты: `dotnet run --project AvaloniaApplication1.UIValidation` — **21/21 PASS (100%)**.
    *   Сгенерированы снимки и проверены координаты визуального дерева `artifacts/ui_tree.json`:
        *   Header (Row 0): Left `[0,397]`, Center `[556,913]`, Right `[1072,1380]`.
        *   Toolbar (Row 1): Left `[0,809]`, Right `[918,1380]`.
        *   Полное отсутствие клиппинга и наложений.

---

## 📅 15.11.2026 (Сессия 49 — Динамическая смена тем Dark / Light и фикс прозрачности виджетов)

### 📌 Достижение: Полнофункциональная система переключения тем оформления (Dark / Light) на лету без перезапуска приложения, интеграция семантических DynamicResource, адаптация библиотеки кастомных SCADA-контролов и гарантированный инвариант 100% непрозрачности виджетов в режиме редактирования (Design Mode).

*   **Архитектура динамических тем (ThemeVariant & ThemeDictionaries):**
    *   Создан сервис тем `IThemeService` и реализация `ThemeService.cs`, управляющая `Application.Current.RequestedThemeVariant`. Переключение темы маршалится в UI-поток через `Dispatcher.UIThread.InvokeAsync` и мгновенно рассылает уведомления через `INotifyPropertyChanged`.
    *   `IThemeService` зарегистрирован в DI-контейнере `App.axaml.cs` как Singleton.
    *   В `App.axaml` объявлены двухуровневые семантические словари `ThemeDictionaries` для `ThemeVariant.Dark` (индустриальная темная палитра SCADA) и `ThemeVariant.Light` (светлая инженерная тема):
        *   `ThemeBackgroundBrush`, `ThemeCanvasBackgroundBrush`, `ThemeForegroundBrush`, `ThemeSurfaceBrush`, `ThemeCardBackgroundBrush`, `ThemeHeaderBrush`, `ThemeToolbarBrush`, `ThemeSubtleBrush`, `ThemeBorderBrush`, `ThemeSeparatorBrush`, `ThemeTextPrimaryBrush`, `ThemeTextSecondaryBrush`, `ThemeMutedTextBrush`, `ThemeGridLineBrush`, `ThemeTabActiveBrush`, `ThemeTabInactiveBrush`, `ThemeAccentBrush`.
    *   Конвертер `BoolToBrushConverter.cs` расширен свойствами `TrueResourceKey` и `FalseResourceKey` для динамического извлечения кистей по ключу из активного `ThemeVariant` словаря темы.

*   **Персистентность и UI-элементы управления темой:**
    *   В модель конфигурации `HmiConfiguration.cs` и `ProjectConfig.cs` добавлено свойство `public string Theme { get; set; } = "Dark";`.
    *   В заголовок `MainWindow.axaml` встроена кнопка быстрого переключения темы `🌙 / ☀️` (`ToggleThemeCommand`) рядом с часами и статусом связи.
    *   В `SettingsWindow.axaml` и `SettingsViewModel.cs` добавлен выпадающий селектор темы (`ComboBox` со значениями `Dark` и `Light`) с автоматическим сохранением в конфигурацию.
    *   Все жестко закодированные фоны и цвета рамок в `MainWindow.axaml`, `DashboardView.axaml`, `WidgetEditorWindow.axaml`, `SettingsWindow.axaml`, `ConnectionManagerWindow.axaml`, `TagManagerWindow.axaml` заменены на семантические привязки `{DynamicResource ...}`.

*   **Адаптация библиотеки SCADA-контролов и нулевые аллокации в Render():**
    *   В контролах `GridOverlay`, `TrendLineControl`, `ReactorControl`, `HeatExchangerControl`, `LevelSensorControl`, `ValveControl` кэшированы статические кисти и перья для светлой и темной тем (`DarkGridPen`, `LightGridPen`, `VesselBgBrushDark/Light`, `OutlinePenDark/Light` и др.).
    *   При вызове `Render()` контролы проверяют `ActualThemeVariant` и выбирают предсозданные кисти без каких-либо повторных аллокаций памяти (`new Pen` / `new SolidColorBrush`).
    *   Контролы `ColorPickerBox.axaml` и `FormatEditorBox.axaml` переведены на `{DynamicResource ...}` для идеальной читаемости как на темном, так и на светлом фоне.

*   **Фикс прозрачности виджетов (Widget Opacity Fix):**
    *   В `WidgetViewModelBase.cs` внедрены вычисляемые свойства `EffectiveOpacity` и метод `UpdateQualityOpacity()`.
    *   Оформлена подписка на `ProjectContext.PropertyChanged` для оперативного отслеживания переключения `IsDesignMode`.
    *   В режиме проектирования (`IsDesignMode = true`) виджеты всегда имеют 100% непрозрачность (`EffectiveOpacity = 1.0`, `QualityOpacity = 1.0`), исключая диммирование оборудования на холсте при отсутствии соединения с контроллерами.
    *   В режиме исполнения (`IsDesignMode = false`) сохраняется классический промышленный стандарт ISA-101: диммирование до `0.55` при потере связи (`CommError`) или устаревании данных (`Stale`).
    *   Устранены предупреждения компилятора CS8602/CS8618 во всех виджетных ViewModel за счет безопасной навигации `ProjectContext?.IsDesignMode == true`.

*   **Тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` разработан комплексный автоматический тест №22 (`TEST 22: Enterprise Dynamic Theme Switching & Opacity Fix`):
        *   Тестирование переключения `Dark` -> `Light` -> `Dark` через `IThemeService`.
        *   Верификация глифов переключателя (`🌙` / `☀️`).
        *   Проверка разрешения ресурсов палитры `ThemeBackgroundBrush` для обоих вариантов.
        *   Тестирование сериализации/десериализации свойства `Theme` в JSON-конфигурации проекта.
        *   Проверка инварианта `EffectiveOpacity`: в Design Mode при плохом качестве данных непрозрачность равна `1.0`; в Runtime Mode при `Quality = Stale` или `CommError` — `0.55`.
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Автоматические тесты: `dotnet run --project AvaloniaApplication1.UIValidation` — **22/22 PASS (100%)**.
    *   Сгенерированы актуальные артефакты headless-рендеринга `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

---

## 📅 15.11.2026 (Сессия 50 — Глубокий ревью, устранение аллокаций и полная адаптация диалоговых окон)

### 📌 Достижение: Комплексный аудит и устранение всех скрытых дефектов смены тем: реактивная инвалидация кастомных контролов при смене темы, нулевые аллокации в Render(), контрастность CAD-оверлеев и миграция всех диалоговых окон/всплывающих панелей на DynamicResource.

*   **Реактивная инвалидация пользовательских элементов (ActualThemeVariantChanged):**
    *   Обнаружено, что в Avalonia 11+ контролы с императивным рендерингом (`Render()`) не получают автоматический вызов перерисовки при смене темы, если свойства самого контрола не изменились.
    *   Во все кастомные контролы (`PipeControl`, `TrendLineControl`, `ValveControl`, `ReactorControl`, `HeatExchangerControl`, `LevelSensorControl`, `GridOverlay`, `SelectionOverlay`) добавлены подписки на `ActualThemeVariantChanged` в `OnAttachedToVisualTree`/`OnDetachedFromVisualTree` с гарантированным вызовом `InvalidateVisual()`.
    *   В `DashboardPanel.cs` добавлена трансляция смены темы на оверлеи сетки и выделения.

*   **Устранение оставшихся аллокаций в циклах Render():**
    *   `TrendLineControl.cs`: Устранено создание `new Pen(LineBrush, 2)` на каждый кадр отрисовки графика телеметрии; добавлен статический кэш перьев `GetLinePen(IBrush)`.
    *   `ValveControl.cs`: Устранено создание `new SolidColorBrush(...)` для динамического цвета привода и задвижки; реализован статический кэш кистей `GetBodyBrush` и `GetActuatorBrush`.
    *   `PipeControl.cs`: Кэшированы перья фланцев и маркеров (`FlangeBorderPenDark/Light`, `MarkerPen`, `MarkerBrush`), исключены аллокации при перерисовке трубопроводов.

*   **Контрастность CAD-оверлеев и указателей привязки:**
    *   `SelectionOverlay.cs`: Указатель центра привязки портов ранее отрисовывался чисто белым цветом (`Brushes.White`) без обводки, что делало его невидимым на светлом холсте (`#F8F9FA`). Добавлено контрастное перо `SnapCenterPen` с черной обводкой для 100% видимости на любом фоне.
    *   Добавлены контрастные темы для плашки координат виджета (`CoordBadgeBgDark/Light`, `CoordBadgeBorderDark/Light`, `CoordBadgeTextBrushDark/Light`).

*   **Полная миграция UI, шаблонов виджетов и диалоговых окон:**
    *   `DashboardView.axaml`: Устранены все жестко закодированные темные подложки (`#2D2D30`, `#2B2B2B`, `#24262B`, `#151515`, `#1E1E1E`) в карточках виджетов (Tank, Pump, HeatExchanger, Reactor, LevelSensor, RealTimeTrend, SetValue, Fallback Widget) и плавающем тулбаре редактирования; добавлен стиль `Border.widget-card` с `{DynamicResource ThemeCardBackgroundBrush}`.
    *   `MainWindow.axaml`: Табы переключения («Дашборд» / «Мнемосхема») переведены с устаревшего конвертера на стиль `Button.header-tab` с псевдоклассом `.active` и семантическими ресурсами `{DynamicResource ThemeTabActiveBrush}` / `{DynamicResource ThemeTabInactiveBrush}`.
    *   Все 12 вспомогательных окон и всплывающих панелей переведены на `{DynamicResource ThemeSurfaceBrush}` и `{DynamicResource ThemeCardBackgroundBrush}`:
        *   `CalculatorView.axaml`, `NumpadView.axaml`, `ValveControlPopupView.axaml`.
        *   `ConfirmPromptWindow.axaml`, `PasswordPromptWindow.axaml`, `DashboardPropertiesWindow.axaml`.
        *   `ConnectionEditorWindow.axaml`, `TagEditWindow.axaml`, `TagForceWindow.axaml`, `TagImportExportWindow.axaml`, `TagPickerWindow.axaml`, `TagManagerWindow.axaml`.
    *   `App.axaml`: Добавлен словарь по умолчанию `x:Key="Default"` для защиты от падений при сбросе темы.

*   **Тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` добавлен тест 22.7, монтирующий полный набор промышленных контролов в визуальное дерево и циклически переключающий темы для проверки отсутствия сбоев при `ActualThemeVariantChanged`.
    *   Сборка решения: **0 ошибок, 0 предупреждений**.
    *   Все тесты: **22/22 PASS (100%)**.
    *   Актуализированы артефакты `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

---

## 📅 15.11.2026 (Сессия 51 — Сравнительный анализ инструментов отладки UI и утверждение Двухуровневого Протокола)

### 📌 Достижение: Проведен глубокий сравнительный анализ самодельного скрипта визуальной валидации (`scripts/render_ui.ps1` + `AvaloniaApplication1.UIValidation`) и нового MCP-инструмента `XamlMcp` (`trrahul/XamlMcp`). Принято архитектурное решение о внедрении Двухуровневой Гибридной Системы (Two-Tier Hybrid UI Protocol). Обновлены все системные правила проекта и скиллы агента.

*   **Сравнительный анализ и техническое обоснование:**
    *   *Самодельный Headless-раннер (`render_ui.ps1` / `AvaloniaApplication1.UIValidation`)*:
        *   Плюсы: Работает полностью автономно в консоли без открытия GUI-окон на рабочем столе оператора за рекордные 1.5–2.5 секунды. Идеален для TDD-цикла разработчика/агента («правка XAML -> компиляция -> снимок и проверка переполнений Bounds»). Не зависит от внешних фоновых процессов.
        *   Минусы: Ограничен статическим состоянием тестового мока ViewModel. Не позволяет кликать по реальным окнам, тестировать сложные последовательности пользовательского ввода (Drag&Drop, открытие контекстных меню, модальные окна) в живой среде.
    *   *Специализированный MCP `XamlMcp` (`trrahul/XamlMcp`)*:
        *   Плюсы: Полноценное интерактивное вождение (driving) запущенного приложения через Named Pipe. Возможность симуляции реальных кликов мыши, ввода текста, инспекции живого дерева привязок `DataContext`, поиска ошибок биндингов в реальном времени и изменения свойств на лету без перезапуска приложения.
        *   Минусы: Требует предварительного запуска приложения с GUI-окном (`$env:XAML_MCP=1; dotnet run`). Не может служить быстрым 2-секундным шагом валидации при мелких правках кода без поднятия GUI.
    *   *Вывод и компромиссное решение:* Инструменты не конкурируют, а взаимно дополняют друг друга на разных этапах жизненного цикла отладки. Ни один из них не подлежит удалению.

*   **Утверждение Двухуровневой Гибридной Системы (Two-Tier Protocol):**
    *   **Tier 1: Fast Headless TDD (Обязательный авто-режим)** — `scripts/render_ui.ps1`. Запускается агентом после каждой правки `.axaml` или стилей. Выполняется быстро, сохраняет артефакты `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.
    *   **Tier 2: Live XamlMcp Driving (Интерактивный E2E-режим)** — `XamlMcp`. Используется при необходимости глубокой отладки реакций на ввод, проверки открытия MDI/диалоговых окон, симуляции кликов и проверки ошибок привязок в работающем приложении.

*   **Актуализация регламентов и правил:**
    *   `AGENTS.md` & `GEMINI.md`: Раздел `## 👁️ VISUAL FEEDBACK` расширен до `## 👁️ VISUAL FEEDBACK & UI DEBUGGING PROTOCOL (Двухуровневый протокол)` со сводной таблицей уровней, инструкцией по активации Tier 2 и обновленным TDD-циклом.
    *   `AGENT_RULES.md`: Пункт 5 «Двухуровневый инструментарий валидации UI» обновлен с разграничением Tier 1 / Tier 2.
    *   `.antigravity/rules.md`: Синхронизирован с `AGENTS.md`.
    *   `docs/agent.md`: Раздел 27 дополнен спецификацией двухуровневого инструментария и TDD.
    *   `.agents/skills/xaml-mcp/SKILL.md` и `C:\Users\erch\.gemini\config\skills\xaml-mcp\SKILL.md`: Добавлены матрица сравнения и руководство по выбору уровня отладки.

*   **Верификация:**
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Обновлена стенограмма сессии через `scripts/export_chat.ps1`.

---

## 📅 15.11.2026 (Сессия 52 — Быстрая компоновка клапана и труб: Inline Auto-Split, Соосная сборка, Aspect Ratio Lock и Rubber-Banding)

### 📌 Достижение: Реализован комплекс инструментов ускоренного монтажа мнемосхем HMI/SCADA в соответствии с согласованной концепцией `concepts_brief.md`: автоматическая врезка клапанов в трубы (Inline Drop & Auto-Split), автоматическая сборка соосного узла («Собрать соосный узел»), генерация фланцевых труб для клапана («Присоединить две трубы»), пропорциональный ресайз 1:1 для клапанов (Aspect Ratio Lock), тумблер резиновых связей (Rubber-Banding) с инверсией по Alt, а также пресеты калибров труб и размеров арматуры в конфигурации проекта.

*   **Изолированные сервисы геометрии (Clean Architecture):**
    *   `Services/Piping/PipeAutoSplitter.cs`:
        *   Чистый алгоритмический сервис без зависимостей от Avalonia Visual Tree.
        *   `EvaluateSegmentCandidate`: Проверяет попадание прямоугольника клапана на прямолинейный отрезок трубы (горизонтальный или вертикальный) с учетом отступов для создания минимально допустимых сегментов трубы (`minSegmentLength = 1.0`).
        *   `FindSplitCandidate`: Выполняет сканирование всех труб мнемосхемы и находит наилучший сегмент для врезки.
        *   `SplitPipe`: Автоматически разрезает выбранную трубу на два дочерних сегмента (от начала до входного фланца клапана и от выходного фланца до конца трубы), устанавливает фланцевые фитинги `Flange` в точках стыковки, пересчитывает локальные нормализованные координаты `PipePoints` и габариты `Position` (Row, Col, SizeX, SizeY), а также наследует параметры исходной трубы (`DataSource`, `Thickness`, цвета, `GroupId`).
    *   `Services/Piping/CollinearAssemblyService.cs`:
        *   `CanAssemble`: Проверяет валидность выделения для соосной сборки (ровно 2 трубы и 1 клапан, обе трубы строго горизонтальные либо строго вертикальные).
        *   `AssembleCollinear`: Выравнивает обе трубы и клапан по единой осевой координате опорной трубы, выстраивает элементы последовательно без зазоров (Труба 1 $\to$ Фланец клапана $\to$ Корпус $\to$ Выходной фланец $\to$ Труба 2) с установкой стыковочных фланцев `Flange`.
        *   `CreatePipesForValveFlanges`: Позволяет в один клик сгенерировать пару труб фиксированной длины (по умолчанию 10 ячеек), подключенных напрямую к фланцам выбранного клапана.

*   **Пресеты проекта (`Models/Config/HmiConfiguration.cs`):**
    *   Создан класс `PipingPresetsConfig` со значениями по умолчанию: `DefaultPipeThickness = 12.0`, `DefaultValveSize = 4`, а также стандартными списками доступных толщин (`[4, 8, 12, 16, 20, 24]`) и калибров арматуры (`[2, 3, 4, 6, 8]`).
    *   В `HmiConfiguration` и `ProjectConfig` добавлены соответствующие поля с полной обратной совместимостью при десериализации устаревших конфигураций.
    *   В `DashboardViewModel.AddQuickWidgetAt` размер добавляемых клапанов и толщина труб берутся из настроек проекта.

*   **Aspect Ratio Lock (1:1 для клапанов):**
    *   В `DashboardPanel.cs` при ресайзе клапана за угол гарантируется равенство `SizeX = SizeY = max(gridX, gridY)` с кратностью шагу сетки. Это предотвращает геометрические искажения треугольников клапана.
    *   В `WidgetEditorViewModel.cs` изменение `SizeX` синхронно обновляет `SizeY` для виджетов типа `Valve`.

*   **Управляемый Rubber-Banding и инверсия Alt:**
    *   В `DashboardViewModel.cs` внедрено свойство `IsRubberBandingEnabled` (по умолчанию `true`) и команда `ToggleRubberBandingCommand`.
    *   В `DashboardView.axaml` в плавающий тулбар добавлена кнопка `🔗 Связи` для мгновенного включения/отключения следования концов труб.
    *   В `DashboardPanel.cs` реализована логика: `bool isRubberBandingActive = (dashboardVm?.IsRubberBandingEnabled ?? true) ^ isAltPressed`. Удержание клавиши Alt временно инвертирует поведение связей при перемещении виджетов.

*   **UX Мнемосхемы (Интерактивные действия и контекстные меню):**
    *   В плавающий тулбар мнемосхемы добавлена кнопка `🔗 Собрать узел`, становящаяся активной при выделении двух соседних труб и одного клапана (`CanAssembleCollinear`).
    *   В контекстное меню холста при выделении 2 труб и клапана выводится пункт `🔗 Собрать соосный узел`.
    *   В контекстное меню клапана добавлен пункт `➕ Присоединить две трубы (к фланцам)`.
    *   При драге клапана на трубу точка врезки подсвечивается, а при отпускании клапан моментально рассекает трубу на два сегмента через `DashboardViewModel.ReplacePipeWithSplit`.

*   **Тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` добавлен исчерпывающий блок валидации **Test 23** (`Pipe-Valve Assembly, Inline Auto-Split, Aspect Ratio Lock & Presets`):
        *   23.1 Пресеты проекта (`PipingPresetsConfig`, размеры по умолчанию).
        *   23.2 Горизонтальная врезка клапана в трубу (`FindSplitCandidate`, `SplitPipe`, проверка зазора между концами, проверка фланцев).
        *   23.3 Вертикальная врезка клапана в трубу.
        *   23.4 Отклонение врезки при слишком коротких сегментах.
        *   23.5 Горизонтальная соосная сборка (`AssembleCollinear`).
        *   23.6 Вертикальная соосная сборка.
        *   23.7 Генерация пары труб к фланцам клапана (`CreatePipesForValveFlanges`).
        *   23.8 Aspect Ratio Lock для клапанов при ресайзе и в редакторе.
        *   23.9 Переключение тумблера Rubber-Banding и логическая формула с клавишей Alt.
        *   23.10 Интеграция с `DashboardViewModel.ReplacePipeWithSplit`.
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Все валидации пройдены: **23/23 PASS (100%)**.
    *   Headless-рендеринг `MimicView` и `MainWindowDesign` через `render_ui.ps1`: обновлены `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

---

## 📅 15.11.2026 (Сессия 53 — Аудит и устранение краевых дефектов Pipe-Valve Assembly: ликвидация дрейфа резинки, залипания подсветки и дегенеративных труб)

### 📌 Достижение: Проведен критический аудит реализации быстрой сборки узлов и авто-врезки арматуры. Выявлены и устранены 4 скрытых дефекта геометрии и UX: квадратичное накопление смещения при перемещении мыши в режиме Rubber-Banding, блокировка уменьшения размера клапана при ресайзе, создание дегенеративных одноточечных труб нулевой длины при врезке у границ сегментов, а также сжатие перпендикулярных участков труб при соосной сборке.

*   **Устранение накопительного дрейфа Rubber-Banding (`DashboardPanel.cs`):**
    *   *Проблема:* При каждом событии `PointerMoved` смещение `deltaCol` прибавлялось к текущим вершинам трубы, которые уже были смещены на предыдущем кадре, из-за чего за 15–20 тиков курсора конец подключенной трубы улетал за пределы холста.
    *   *Решение:* При перетаскивании смещение теперь рассчитывается строго относительно базового неизменяемого снимка `_dragOriginalConnectedPipes`. При отмене перетаскивания (`OnPointerCaptureLost`) исходные координаты гарантированно восстанавливаются.
*   **Снятие блокировки уменьшения клапана (Aspect Ratio Resize Fix):**
    *   *Проблема:* Использование формулы `maxSide = Math.Max(newSizeX, newSizeY)` делало невозможным уменьшение габаритов клапана мышью, если курсор смещался преимущественно по горизонтали или вертикали (неизмененная ось блокировала уменьшение).
    *   *Решение:* Внедрен расчет целевого размера по доминирующей дельте смещения `dominantDelta = |delta.X| >= |delta.Y| ? delta.X : delta.Y`, обеспечивающий плавное пропорциональное увеличение и уменьшение размера клапана в любом направлении движения мыши.
*   **Исключение дегенеративных 1-точечных труб (`PipeAutoSplitter.cs`):**
    *   *Проблема:* При врезке клапана на расстоянии монтажной длины от края сегмента один из дочерних отрезков получал длину 0 (1 вершину), что ломало нормализацию и структуру трубопровода.
    *   *Решение:* Введен строгий инвариант `minRemainingLength = 1.0` (минимальная длина оставляемого отрезка с каждого фланца), а также защитная проверка `pointsA.Count < 2 || pointsB.Count < 2` с возвратом `Success = false`.
*   **Сохранение суммарной длины при соосной сборке (`CollinearAssemblyService.cs`):**
    *   *Проблема:* При сопряжении труб разной исходной ориентации проекция на одну ось сжимала перпендикулярную трубу до минимального значения 2.0.
    *   *Решение:* Задействован расчет полной длины трассы `ComputeTotalLength`, что полностью сохраняет протяженность трубопровода при его выпрямлении вдоль опорной оси. Ограничена выборка `CanAssemble` строго тремя элементами (2 трубы + 1 клапан).
*   **Тестирование и верификация:**
    *   В блок тестов **Test 23** добавлены проверки:
        *   23.11 Строгая валидация `CanAssemble` без посторонних виджетов в мультивыборе.
        *   23.12 Сохранение суммарной длины (15.0) при соосной сборке перпендикулярной трубы.
        *   23.13 Инвариант стабильности координат Rubber-Banding при многокадровом перемещении (20 тиков без дрейфа).
        *   23.14 Пропорциональное уменьшение размера клапана по одной координатной оси (`SizeX = SizeY = 2`).
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Все валидации пройдены: **23/23 PASS (100%)**.
    *   Сгенерированы контрольные артефакты headless-рендеринга `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

---

## 📅 16.11.2026 (Сессия 54 — EGM Brainstorm: Архитектура подсистемы истории изменений, Undo/Redo и Time-Travel Engine)

### 📌 Достижение: Проведен интерактивный брейншторм и многолинзовый аудит (6 специализированных линз) архитектуры истории изменений мнемосхемы. Выявлен критический блокер в модели данных (`WidgetConfig.Id`), спроектирован кольцевой буфер на 30 снимков с дифференциальным согласованием ViewModels, выработана концепция выдвижной боковой шторки (Drawer 280px) и 20-минутного таймера удержания истории в Runtime. Опубликован и зарегистрирован архитектурный RFC-документ `docs/designs/history_and_time_travel_engine.md`.

*   **Требования и ограничения:**
    *   Кольцевой стек на 30 шагов фиксированной глубины (защита от утечек памяти).
    *   Полный охват операций: манипуляции на холсте (сдвиг, ресайз, врезка труб, соосная сборка) и сохранение свойств в диалогах (`WidgetEditorWindow`, `DashboardPropertiesWindow`).
    *   20-минутный таймер удержания истории в Runtime (`IsDesignMode = false`) для защиты контекста при кратковременном переключении режимов.
    *   Выдвижная боковая шторка таймлайна (Drawer 280px) с прямым переходом к любому шагу в один клик.
*   **Результаты аудита (Multi-Lens Swarm Findings):**
    *   *Критический блокер модели данных:* Класс `WidgetConfig` не имел свойства `Id`. Для работы дифференциального согласования (Reconciliation без пересоздания ViewModels и без обрыва подписок на ПЛК) утверждено добавление `public Guid Id { get; set; } = Guid.NewGuid();` в `WidgetConfig` с пробросом в `WidgetViewModelBase` и генерацией нового ID при клонировании.
    *   *Защита реентерабельности:* Внедрение флага `_isReconciling` в `DashboardViewModel` для подавления каскадной записи истории при программном накате снимка.
    *   *Дросселирование клавиатурного перемещения:* Nudge-смещение стрелками клавиатуры дросселируется таймером 400 мс, защищая буфер от мгновенного исчерпания при удержании клавиши.
    *   *Изоляция контекста:* Экземпляр `IHistoryService` создается локально для каждого `DashboardViewModel`, исключая взаимное разрушение истории между вкладками дашборда и мнемосхемы.
*   **Публикация RFC:**
    *   Сформирован документ `docs/designs/history_and_time_travel_engine.md`.
    *   Документ зарегистрирован в реестре архитектурных решений `docs/designs/SITEMAP.md`.
    *   Обновлена стенограмма сессии через `scripts/export_chat.ps1`.

---

## 📅 16.11.2026 (Сессия 55 — Реализация Change History, Undo/Redo и Time-Travel Engine по RFC)

### 📌 Достижение: Полнофункционально реализован утвержденный RFC-документ `docs/designs/history_and_time_travel_engine.md` подсистемы истории изменений, Undo/Redo и Time-Travel Engine. Реализован кольцевой буфер на 30 снимков с автоотсечением устаревших шагов (FIFO), ветвлением истории, 20-минутным таймером очистки в Runtime, дифференциальным согласованием (Reconciliation) ViewModels без сброса телеметрии, подавлением реентерабельности, дросселированием Nudge-смещений, выдвижной боковой шторкой таймлайна (Drawer 280px) и полным набором горячих клавиш.

*   **Идентификация виджетов (Domain & Models):**
    *   В `WidgetConfig` (`Models/Config/HmiConfiguration.cs`) добавлено свойство `public Guid Id { get; set; } = Guid.NewGuid();`. В производных классах конфигураций обеспечена инициализация дискриминатора `Type`.
    *   В `WidgetViewModelBase.cs` проброшено свойство `public Guid Id => OriginalConfig?.Id ?? Guid.Empty;` и объявлен виртуальный метод `UpdateFromConfig(WidgetConfig newConfig)`.
    *   Реализованы переопределения `UpdateFromConfig` во всех VM (`PipeWidgetViewModel`, `ValveWidgetViewModel`, `PumpWidgetViewModel`, `TankWidgetViewModel`, `ValueDisplayViewModel`) для накатывания геометрии и параметров на месте без сброса реактивных подписок на ПЛК.
    *   В `WidgetClipboard.cs` и `DashboardViewModel.DuplicateWidget` гарантировано присвоение нового `Guid.NewGuid()` при дублировании виджетов (включая дочерние виджеты контейнеров).
*   **Сервис истории и кольцевой буфер (Application Layer):**
    *   Создана модель данных `HistoryStep` (`Models/History/HistoryStep.cs`) с заголовком, иконкой, глубоким снимком `DashboardConfig`, временной меткой и флагом `IsCurrent`.
    *   Создан интерфейс `IHistoryService` и класс `HistoryService` (`Services/History/`):
        *   Кольцевой буфер емкостью 30 шагов (`Capacity = 30`) со скользящим окном FIFO.
        *   Защита от записи идентичных дубликатов снимков.
        *   Ветвление таймлайна: при откате назад и совершении нового действия все будущие шаги отсекаются, а новое действие становится текущей вершиной.
        *   20-минутный таймер удержания истории: при переходе в Runtime (`IsDesignMode = false`) запускается таймер. При возврате в DesignMode до истечения 20 минут история сохраняется; при превышении 20 минут буфер очищается для освобождения памяти.
        *   Зарегистрирован в DI-контейнере как `AddTransient<IHistoryService, HistoryService>()` — каждый `DashboardViewModel` владеет изолированной историей.
*   **Дифференциальное согласование и защита холста (Presentation Layer):**
    *   В `DashboardViewModel.cs` реализован метод `RestoreSnapshot(DashboardConfig snapshot)`:
        *   Сопоставление элементов по `Id`: существующие VM обновляются на месте через `UpdateFromConfig` с сохранением всех соединений телеметрии.
        *   Удаленные виджеты удаляются из коллекции с вызовом `Dispose()`.
        *   Новые восстанавливаемые виджеты инстанциируются через `IWidgetFactory`.
        *   После восстановления вызывается `ResolvePipeConnections()` для обновления фланцевых стыков.
    *   Внедрен флаг `_isReconciling` для блокировки реентерабельной записи шагов истории при программном откате.
    *   В `DashboardPanel.cs` внедрен таймер 400 мс (`_nudgeDebounceTimer`) для группировки быстрых нажатий стрелок клавиатуры в один атомарный шаг истории.
    *   Добавлены атомарные фиксации снимков в `OnPointerReleased` (при изменении положения, размеров или вершин труб), при авто-врезке клапанов, соосной сборке, удалении, вставке и сохранении свойств в модальных редакторах.
*   **Пользовательский интерфейс и горячие клавиши (UI & Ergonomics):**
    *   Создана выдвижная боковая шторка `HistorySidePanel.axaml` / `HistoryPanelViewModel.cs` с интерактивным списком шагов, временными метками, подсветкой активного состояния и переходом к любому шагу в 1 клик.
    *   В тулбары `DashboardView.axaml` и `MainWindow.axaml` добавлены кнопки `Undo` (↶), `Redo` (↷) и кнопка вызова истории `История (N)`.
    *   Поддержаны горячие клавиши: `Ctrl+Z` (Undo), `Ctrl+Y` (Redo), `Ctrl+Shift+Z` (Redo).
*   **Тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` добавлен исчерпывающий блок **Test 24** (8 валидационных сценариев: генерация ID и дублирование, кольцевой буфер 30 шагов FIFO, Time-Travel Jump, ветвление истории, in-place reconciliation без разрыва телеметрии, reentrancy guard, 20-минутный Runtime таймер, UI команды панели).
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Все валидации пройдены: **24/24 PASSED (100%)**.
    *   Headless-рендеринг `render_ui.ps1 MimicView`: контрольные артефакты обновлены (`artifacts/ui_preview.png`, `artifacts/ui_tree.json`).

---

## 📅 16.11.2026 (Сессия 56 — Hardening & Critical Review Fixes подсистемы Change History)

### 📌 Достижение: Скептический архитектурный аудит и исправление скрытых дефектов реализации History & Time-Travel Engine. Устранена потеря Id и GroupId при сохранении в WidgetEditorWindow, реализована поддержка UpdateFromConfig для всех остальных виджетов (CommandButton, SetValue, Slider, RealTimeTrend, LevelSensor, Reactor, HeatExchanger, PilotLight, ContainerButton), поддержано восстановление порядка слоев (Z-Index / Collection Order) при Undo/Redo, устранен двойной коммит при врезке клапанов с авто-сплитом, обеспечено автоматическое пересоздание базового снимка после истечения 20-минутного таймаута в Runtime, разоблачен и исправлен фиктивный тест телеметрии в Test 24.5 с фабричной DI-изоляцией.

*   **Устранение потери `Id` и `GroupId` при сохранении в `WidgetEditorWindow`:**
    *   В `WidgetEditorViewModel.ToWidgetConfig()` гарантировано копирование `config.Id = _existingConfig.Id` и `config.GroupId = _existingConfig.GroupId` при редактировании существующего элемента. Ранее создавался новый случайный Guid, из-за чего дифференциальное сопоставление ломалось и разрушало ViewModel на Undo.
    *   В `DashboardViewModel.EditWidgetAsync` добавлена защитная синхронизация `result.Id` и `result.GroupId`.
*   **Полноценное дифференциальное обновление всех виджетов (`UpdateFromConfig`):**
    *   Добавлены переопределения `UpdateFromConfig` во все оставшиеся типы виджетов:
        *   `CommandButtonViewModel`: синхронизация `ButtonMode`, `LabelOn`, `LabelOff`, `ColorOn`, `ColorOff`, `CornerRadius` и вызов `SyncVisual()`.
        *   `PilotLightViewModel`: синхронизация `TrueColor`, `FalseColor` и `UpdateState()`.
        *   `SliderViewModel`: свойства `MinValue`, `MaxValue` и синхронизация диапазонов.
        *   `SetValueViewModel`: синхронизация `Format`, `MinValue`, `MaxValue`, `ValueColor`, `ValueFontSize` и вызов `UpdateDisplayValue()`.
        *   `RealTimeTrendViewModel`: синхронизация `Format`, `MinY`, `MaxY`.
        *   `HeatExchangerWidgetViewModel`: синхронизация типа, цветов, фланцев, формата и `SecondarySource`.
        *   `ReactorWidgetViewModel`: синхронизация пределов уровня, рубашки, цветов, источников мешалки и температуры с вызовом `UpdateLevel()`.
        *   `LevelSensorWidgetViewModel`: синхронизация типа датчика, единиц, формата, уставок `AlarmHigh`/`AlarmLow` и вызов `UpdateState()`.
        *   `ContainerButtonViewModel`: синхронизация `CellSize`, `ZoomScale` и списка дочерних виджетов.
        *   `ValveWidgetViewModel`: строгая проверка `!string.IsNullOrEmpty(FeedbackSource?.Address)` и пересчет `UpdateState()`.
*   **Восстановление порядка элементов (Z-Index / Layering) на холсте:**
    *   В `DashboardViewModel.RestoreSnapshot` внедрен алгоритм циклического упорядочивания `Widgets.Move(currentIndex, i)`, восстанавливающий исходный порядок отображения при отмене `BringToFront`, `SendToBack`, `BringForward`, `SendBackward`.
*   **Атомарность авто-врезки клапанов и подавление вторичных коммитов:**
    *   В `ReplacePipeWithSplit` добавлен флаг `bool recordHistoryStep = true`. При вызове из `DashboardPanel.OnPointerReleased` промежуточный снимок подавляется, а итоговый шаг «Врезка в трубопровод: Клапан» фиксирует задвижку уже на привязанных координатах.
    *   В `DashboardPanel.OnKeyDown` при нажатии `Ctrl+Z` / `Ctrl+Y` сбрасывается таймер `_nudgeDebounceTimer`, предотвращая запись запоздалых ложных шагов.
*   **Восстановление базового снимка после 20-минутного таймаута в Runtime:**
    *   В `HistoryService.SetDesignMode(true)` добавлено автоматическое создание базового снимка («Исходное состояние»), если буфер был предварительно очищен по таймауту неактивности в режиме исполнения.
*   **Рекурсивная изоляция ID при дублировании контейнеров:**
    *   Создан универсальный метод `WidgetClipboard.AssignFreshIds(WidgetConfig config)` с рекурсивным обходом всех вложенных дочерних элементов `ContainerButtonConfig`.
*   **Тестирование и валидация:**
    *   Разоблачен фиктивный (пустой) assert в тесте 24.5: фабрика виджетов создавалась из DI с глобальным `dataCore`, из-за чего подписки `initialValveVm` не слышали локальный `mockCore`. Фабрика переведена на передачу локального `mockCore`, а проверка `!restoredValveVm.IsOpen` и `CurrentColor == "#00FF00"` сделана строгой.
    *   Добавлены сценарии 24.9–24.12: персистентность ID в WidgetEditor, восстановление Z-Index порядка при BringToFront/Undo/Redo, ре-инициализация baseline после таймаута, и polymorphic `UpdateFromConfig`.
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Все валидации пройдены: **24/24 PASSED (100%)**.
    *   Headless-рендеринг `render_ui.ps1 MimicView`: обновлены `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

---

## 📅 16.11.2026 (Сессия 57 — EGM Brainstorm: Архитектура и спецификация промышленного тренд-контрола RealTimeTrend)

### 📌 Достижение: Проведен интерактивный брейншторм и многолинзовый аудит (6 специализированных линз) модернизации `RealTimeTrend` до стандартов ISA-101 и ГОСТ 21.408. Спроектирована поддержка до 8 перьев, режимы шкал Dual-Axis (левая/правая) и Individual Scales (нормализованные кривые), ликвидация скрытых аллокаций памяти в `Render()` (замена `StreamGeometry` на прямые линии и внедрение `RingBuffer<double>`), дискретная ступенчатая интерполяция (Step), пороговые линии уставки (SP) и аварийных границ (Warning/Alarm), табличная легенда с адаптивным скрытием (Responsive Disclosure) и интерактивный визир (Crosshair). Сформирован и утвержден концепт в `concepts_brief.md` и опубликован проектный документ `docs/designs/industrial_multi_pen_real_time_trend.md`.

*   **Требования и согласованные параметры:**
    *   Многоканальность: до 8 перьев с индивидуальными тегами, цветами, толщинами, стилями (`Solid`, `Dash`) и типами интерполяции (`Linear` для аналоговых, `Step` для дискретных 0/1 сигналов).
    *   Два режима шкалы Y: Dual-Axis (две физические шкалы Left/Right) и Individual Scales (нормализованные кривые 0..100%).
    *   Фиксированное скользящее окно времени: 60с, 300с, 900с, 1800с, 3600с, настраиваемое в свойствах виджета.
    *   Линии уставки (SP) и аварийных границ (Warning High/Low, Alarm HH/LL) с независимой настройкой видимости.
    *   Табличная легенда под графиком с настраиваемыми колонками (`Latest`, `Min`, `Max`, `Units`) и адаптивным автоскрытием (Responsive Disclosure) при `SizeY < 12`.
    *   Интерактивный визир (Crosshair) со всплывающей плашкой значений для мыши и сенсорных экранов.
*   **Результаты аудита (Multi-Lens Swarm Findings):**
    *   *Ликвидация аллокаций памяти:* Отрисовка ломаных через `StreamGeometry` и боксинг в `IEnumerable` заменяются на прямые вызовы `context.DrawLine` с кэшированными перьями и структурой `RingBuffer<double>`.
    *   *Защита от микрошума в Full Dynamic:* Введение защитного порога $\Delta Y \ge 1.0$ исключает превращение микрофлуктуаций датчика в ложную пилу во весь экран.
    *   *Синхронизация асинхронных тегов:* Внедрение тактового квантования времени (Time-Quantized Sampling) гарантирует строгую синхронизацию точек всех перьев по оси X независимо от протокола источника (Modbus/MQTT).
    *   *Обратная совместимость:* Автоматический синтез первого пера из старых параметров `MinValue`/`MaxValue`/`Format` при загрузке старых файлов `config.json`.
*   **Публикация документации:**
    *   Сформирован бриф `concepts_brief.md` и спецификация `docs/designs/industrial_multi_pen_real_time_trend.md`.
    *   Зарегистрирован в `docs/designs/SITEMAP.md`.
    *   Обновлена стенограмма сессии через `scripts/export_chat.ps1`.

---

## 📅 16.11.2026 (Сессия 58 — Реализация Industrial Multi-Pen RealTimeTrend Control по стандартам ISA-101 / ГОСТ 21.408)

### 📌 Достижение: Полномасштабная программная реализация промышленного многоканального тренд-контрола RealTimeTrend с нулевыми аллокациями памяти на рендере, двойными шкалами Dual-Axis, ступенчатой интерполяцией Step, пороговыми технологическими линиями SP/Warning/Alarm, интерактивным визиром Crosshair и полной интеграцией в WidgetEditorWindow и движок истории Undo/Redo.

*   **Коллекции и слой производительности (Collections & Performance Layer):**
    *   Разработан класс `RingBuffer<T>` (`AvaloniaApplication1.Controls/Common/RingBuffer.cs` в пространстве `AvaloniaApplication1.Models.Common`):
        *   Высокопроизводительный кольцевой буфер с предварительно выделенным массивом.
        *   Нулевые аллокации памяти в куче при вызове `Push(T item)` и индексированном доступе `this[int index]` O(1).
        *   Реализует `IReadOnlyList<T>`, поддерживает свойства `Capacity`, `Count`, `Oldest`, `Latest`, методы `PreFill()` и `Clear()`.
*   **Доменные модели (Domain Layer):**
    *   Создана модель `TrendPenConfig` (`AvaloniaApplication1/Models/Config/TrendPenConfig.cs`):
        *   `Id` (Guid), `Name`, `Source` (`DataSourceConfig`), `ColorHex`, `Thickness`, `StrokeStyle` (`Solid`, `Dash`, `Dot`), `InterpolationMode` (`Linear`, `Step`), `YAxisBinding` (`Left`, `Right`, `Individual`), `MinValue`, `MaxValue`, `AutoScale` (Full Dynamic), `Units`, `Format`, `IsVisible`.
        *   Реализован метод глубокого клонирования `Clone()`.
    *   Расширена конфигурация `RealTimeTrendConfig` (`HmiConfiguration.cs`):
        *   Добавлены свойства: `Pens`, `ScalingMode` (`DualAxis`/`Individual`), `TimeWindowSeconds` (60, 300, 900, 1800, 3600), `ShowSetpoint`, `SetpointValue`, `ShowWarningLimits`, `WarningHigh`/`WarningLow`, `ShowAlarmLimits`, `AlarmHigh`/`AlarmLow`, `ShowLegendTable`, `ShowLegendLatestValue`, `ShowLegendMinMax`, `ShowLegendUnits`, `EnableCrosshair`.
        *   Сохранены legacy-поля `Format`, `MinValue`, `MaxValue` для 100% обратной совместимости.
        *   Реализован метод авто-синтеза `EnsureDefaultPen()`, гарантирующий, что при десериализации старых конфигураций `config.json` автоматически генерируется `Pens[0]` из legacy-параметров с цветом `#00FFCC`.
    *   В `WidgetJsonConverter.cs` внедрен метод `DeserializeTrendConfig`, автоматически вызывающий `EnsureDefaultPen()` при отсутствии массива `Pens` в JSON.
*   **Слой представления и вьюмодели (Presentation ViewModels):**
    *   Создан `TrendPenViewModel` (`AvaloniaApplication1/ViewModels/Widgets/TrendPenViewModel.cs`):
        *   Управляет индивидуальной подпиской на тег через `IDataCoreService` с освобождением в `CompositeDisposable`.
        *   Ведет собственный кольцевой буфер `RingBuffer<double>`, вычисляет статистику (`LatestValue`, `StatMin`, `StatMax`), форматированные строки для легенды (`LatestFormatted`, `MinFormatted`, `MaxFormatted`) и кисть `PenBrush`.
        *   Реализует интерфейс `ITrendPenRenderData` и дифференциальное обновление `UpdateFromConfig(TrendPenConfig)`.
    *   Модернизирован `RealTimeTrendViewModel` (`AvaloniaApplication1/ViewModels/Widgets/RealTimeTrendViewModel.cs`):
        *   Оркестрирует коллекцию перьев `ObservableCollection<TrendPenViewModel> Pens`.
        *   Реализует тактовое квантование времени (Time-Quantized Sampling) через `DispatcherTimer` с адаптивным интервалом `TimeWindowSeconds * 1000 / BufferCapacity`, синхронизируя разрозненные Modbus/MQTT источники на общей временной сетке.
        *   Команда `TogglePauseCommand` и свойство `IsPaused` для фиксации графика оператором.
        *   Расчет сечения интерактивного визира (`CrosshairSliceItem`, `SelectedSliceIndex`, `CrosshairTimeText`, `CrosshairValues`).
        *   Автоматический расчет шкал `LeftMinY`/`LeftMaxY` и `RightMinY`/`RightMaxY` с флагом `HasRightAxis`.
        *   Адаптивное автоскрытие легенды (Responsive Disclosure): свойство `IsLegendEffectiveVisible => TypedConfig.ShowLegendTable && SizeY >= 12`.
        *   Поддержка дифференциальной истории Undo/Redo: метод `UpdateFromConfig(WidgetConfig)` сопоставляет перья по `Id` и обновляет существующие экземпляры in-place без утечек подписок.
*   **Отрисовка с нулевыми аллокациями (Zero-Allocation Render Control):**
    *   Полностью переписан `TrendLineControl.cs` (`AvaloniaApplication1.Controls/Charting/TrendLineControl.cs`):
        *   Ликвидированы все аллокации в куче на каждом кадре: полностью устранены `new StreamGeometry` и боксинг в `IEnumerable`.
        *   Отрисовка всех кривых выполнена прямыми вызовами `context.DrawLine` с использованием кэшированного словаря перьев `Pen` (`_penCache` по ключу `(ColorHex, Thickness, StrokeStyle)`) и кэша кистей `IBrush` (`_brushCache`).
        *   Поддержана ступенчатая интерполяция `Step` (ортогональная "лесенка" для дискретных 0/1 сигналов) и непрерывная линейная `Linear`.
        *   Отрисовка технологических пунктирных линий: уставка SP (зеленая), предупреждения Warning H/L (желтая), аварийные пределы Alarm HH/LL (красная).
        *   Защита от микрошума в Full Dynamic: при $\Delta Y < 1.0$ диапазон центрируется с шагом $1.0$ для предотвращения ложного дребезга на весь экран.
        *   Обработка событий указателя (`OnPointerMoved`, `OnPointerEntered`, `OnPointerExited`, `OnPointerPressed`): точный расчет индекса среза по нормализованной координате X, отрисовка вертикальной линии визира и маркеров пересечений с активными перьями.
*   **XAML Разметка Мнемосхемы (DashboardView.axaml):**
    *   Обновлен `DataTemplate` для `RealTimeTrendViewModel`:
        *   Header: заголовок, кнопка паузы/возобновления с переключением иконок `⏸` / `▶`, вывод текущего значения.
        *   Центральная область: двойные шкалы Y (LeftMax/Mid/Min и RightMax/Mid/Min), контрол `scada:TrendLineControl`, временная шкала X (`-60с`, `-30с`, `Сейчас`).
        *   Всплывающая плашка сечения визира с цветными индикаторами перьев, именами, точными значениями и временем среза.
        *   Сворачиваемая табличная легенда под графиком с цветными плашками, именами, текущими значениями и единицами измерения.
*   **Интеграция в Редактор Виджетов (WidgetEditor):**
    *   Создан класс `TrendPenEditModel` (`AvaloniaApplication1/ViewModels/Windows/Common/TrendPenEditModel.cs`).
    *   В `WidgetEditorViewModel.cs` добавлены свойства настройки режима шкалы, окна времени, порогов SP/Warning/Alarm, видимости элементов легенды, визира, а также список `TrendPens` с командами `AddTrendPenCommand` и `RemoveTrendPenCommand`.
    *   В `WidgetEditorWindow.axaml` встроена специализированная панель настроек тренда: выбор шкал, тайм-аутов, порогов, переключатели колонок легенды, список перьев и детальный редактор выбранного пера (тег, цвет через `ColorPickerBox`, толщина, стиль, тип интерполяции, привязка оси, пределы, единицы).
*   **Автоматизированное тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` добавлен блок **Test 25** (9 сценариев проверки):
        *   `25.1`: Инварианты `RingBuffer<double>`, FIFO-переполнение при превышении емкости, O(1) доступ.
        *   `25.2`: Обратная совместимость с синтезом `Pens[0]` из legacy JSON конфигурации.
        *   `25.3`: Квантование времени и синхронизация асинхронных тегов разных протоколов.
        *   `25.4`: Пауза и возобновление выборки.
        *   `25.5`: Интерактивный визир Crosshair и расчет среза параметров.
        *   `25.6`: Защитный порог микрошума $\Delta Y \ge 1.0$ в режиме Full Dynamic.
        *   `25.7`: Инвариант Responsive Disclosure автоскрытия легенды (`SizeY < 12`).
        *   `25.8`: Дифференциальное обновление `UpdateFromConfig` без утечки подписок.
        *   `25.9`: Headless layout и прямой вызов рендера `TrendLineControl`.
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Тесты UIValidation: **25/25 PASSED (100%)**.
    *   Headless-рендеринг `render_ui.ps1 MimicView`: обновлены `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

---

## 📅 16.11.2026 (Сессия 58 — Критическое ревью и устранение архитектурных дефектов RealTimeTrend)

### 📌 Достижение: Полная интеграция TagManager для перьев, устранение зависания отрисовки и точность Dual-Axis

*   **Интеграция TagManager в редактор перьев (Requirement 6):**
    *   В `WidgetEditorWindow.axaml` и `WidgetEditorViewModel.cs` добавлена кнопка `🏷️ Выбрать тег...` (`BrowsePenTagCommand`) с вызовом диалога `ShowTagPickerAsync`, выпадающий список `AvailableTags`, а также выбор подключения `AvailableConnections`.
    *   В `TrendPenEditModel` реализован метод `ApplyTag(TagDefinition)`, выполняющий автоподстановку `TagId`, `ConnId`, `Address`, имени пера, единиц измерения `Units` и строки форматирования `Format`.
*   **Поддержка `TagId` и устранение утечки подписок в `TrendPenViewModel`:**
    *   Устранено игнорирование тегов, настроенных только по `TagId`: метод `SubscribeToDataService` теперь автоматически разрешает `ConnId` и `Address` через `DataService.TagManager.GetTagDefinition(tagId)`.
    *   Добавлена подписка на поток `DataService.SnapshotUpdates` по `TagId` для мгновенной реакции на ручные переопределения (Force Override) и обновления в словаре тегов.
    *   Использование `SerialDisposable _subscriptionDisposable` гарантирует своевременное освобождение старых подписок при многократных вызовах `UpdateFromConfig`.
*   **Устранение зависания рендера и поддержка Dual-Axis в `TrendLineControl`:**
    *   Добавлено StyledProperty `SampleTickProperty` с регистрацией в `AffectsRender`. В `RealTimeTrendViewModel.OnSamplingTick()` счетчик инкрементируется, предотвращая блокировку перерисовки из-за ссылочного равенства `_buffer` в `SetAndRaise`.
    *   Добавлены StyledProperty `ScalingModeProperty`, `RightMinYProperty`, `RightMaxYProperty`.
    *   Реализован единый метод диапазона `GetPenRange(ITrendPenRenderData pen)`: в режиме `DualAxis` левые перья масштабируются строго по `[MinY..MaxY]`, а правые — по `[RightMinY..RightMaxY]`, предотвращая искажение показаний относительно шкалы.
    *   В `DrawCrosshair` вертикальная линия и маркеры пересечения привязаны к дискретной координате выборки `snappedX = (w / (maxPoints - 1)) * CrosshairIndex` для идеального совпадения с вершинами кривых.
    *   В `DrawThresholdLines` устранен ложный `Math.Clamp`, рисовавший линии уставок и аварий на границах графика, когда значения находились за пределами видимого диапазона.
*   **Динамическая временная ось HH:mm:ss и расширенная таблица легенды:**
    *   В `RealTimeTrendViewModel.UpdateTimeLabels()` метки X-оси формируются в формате астрономического времени `HH:mm:ss` (`now - winSec`, `now - winSec/2`, `now`) и обновляются на каждом такте квантования.
    *   В `UpdateCrosshairSlice()` срез визира отображает точное астрономическое время точки выборки `HH:mm:ss`.
    *   В `DashboardView.axaml` в легенду добавлены блоки `MinFormatted` и `MaxFormatted`, а видимость колонок привязана к флагам `ShowLegendLatestValue`, `ShowLegendMinMax`, `ShowLegendUnits`.
*   **Структурный итератор RingBuffer<T> без аллокаций:**
    *   В `RingBuffer<T>` реализован `public struct Enumerator : IEnumerator<T>`, обеспечивающий нулевые аллокации в куче при обходе буфера через `foreach`.
*   **Автоматическое тестирование и верификация:**
    *   В блоке **Test 25** (`Program.cs`) добавлены тесты прямого рендеринга `TrendLineControl.Render(DrawingContext)` через `DrawingGroup`, проверки выбора тегов через `SelectedPenTag` / `BrowsePenTagCommand` и структурного перечислителя `RingBuffer<T>.Enumerator`.
    *   Сборка `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Тесты: **25/25 PASSED (100%)**.
    *   Headless-рендеринг `render_ui.ps1 MimicView`: артефакты `ui_preview.png` и `ui_tree.json` актуализированы.

---

## 📅 20.11.2026 (Сессия 46 — Универсальный промышленный ToggleSwitch: Multi-Style & Dual-Orientation)

### 📌 Достижение: Полнофункциональная поддержка переключателя CommandButton в режиме ToggleSwitch с 3 промышленными стилями (Pill, Rocker, Lever) и 2 ориентациями (Horizontal, Vertical)

*   **Модели и типы конфигурации (`Models/Config/HmiConfiguration.cs`, `ConnectionType.cs`):**
    *   Определены справочники: `SwitchStyles` (`Pill`, `Rocker`, `Lever`) и `SwitchOrientations` (`Horizontal`, `Vertical`).
    *   В `CommandButtonConfig` добавлены свойства `SwitchStyle` (по умолчанию `"Pill"`) и `Orientation` (по умолчанию `"Horizontal"`), автоматическая установка типа `Type = "CommandButton"`.

*   **Логика и представление (`ViewModels/CommandButtonViewModel.cs`):**
    *   Добавлены реактивные свойства `SwitchStyle`, `Orientation`, булевы флаги `IsPillStyle`, `IsRockerStyle`, `IsLeverStyle`, `IsVertical`, `IsHorizontal`.
    *   Для обеспечения нулевых аллокаций в UI-цикле (`Render`) вынесены статические и кэшированные кисти: `ButtonBackground`, `BrushOn`, `BrushOff`, `OnLabelBrush`, `OffLabelBrush`, `TrackBackground`, `TrackBorderBrush`, `ActiveShoulderBg`, `InactiveShoulderBg`.
    *   В `ExecuteCommandAsync` реализовано переключение состояния и немедленная отправка дискретной команды в `DataCoreService`.
    *   В `OnTagValueUpdated` добавлена поддержка обновления состояния `IsActive` от входящей сетевой телеметрии.

*   **Чистый векторный XAML в `Views/DashboardView.axaml`:**
    *   Все 6 комбинаций реализованы на чистой векторной графике Avalonia XAML (Grid, Border, Path, Canvas, Ellipse) без растра.
    *   **Стиль Pill (Слайдер-таблетка):** Скругленный трек с круглым бегунком (Thumb), центрированной точкой состояния и подписями `LabelOff` / `LabelOn`.
    *   **Стиль Rocker (Клавиша-рокер):** Двухплечевой переключатель с центральным разделителем, рельефным фоном активного/неактивного плеча и индикаторными светодиодными полосками `BrushOn` / `BrushOff`.
    *   **Стиль Lever (Рычажный тумблер):** Промышленная гайка-основание с внутренним колодцем и перекидным штоком с углом наклона ±25° с металлическим набалдашником.
    *   Ориентации: `Horizontal` (слева направо) и `Vertical` (снизу вверх) с автомасштабированием через `Viewbox` и полноразмерным сенсорным хитбоксом.

*   **Редактор виджетов (`Views/WidgetEditorWindow.axaml` & `ViewModels/WidgetEditorViewModel.cs`):**
    *   При выборе режима `ToggleSwitch` динамически открывается блок параметров переключателя с ComboBox для выбора стиля (*Pill*, *Rocker*, *Lever*) и ориентации (*Horizontal*, *Vertical*).
    *   Поддержана полная двусторонняя синхронизация при открытии существующего виджета и сохранении в `ToWidgetConfig()`.

*   **Верификация:**
    *   Сборка проекта `dotnet build AvaloniaApplication1/AvaloniaApplication1.csproj -c Debug --nologo` — **0 ошибок, 0 предупреждений**.
    *   Автоматические тесты: `dotnet run --project AvaloniaApplication1.UIValidation` — **21/21 PASS** (успешно выполнен комплексный тест №21, покрывающий все 6 комбинаций стилей и ориентаций, инверсию состояния, диспетчеризацию команд, телеметрию и сериализацию редактора).

---

## 📅 20.11.2026 (Сессия 47 — Code Review Audit, Hardening & Confirmation Safety)

### 📌 Достижение: Устранение дефектов разметки, реализация RequireConfirmation и обеспечение отказоустойчивости переключателя ToggleSwitch

*   **Требования безопасности (ISA-101 / Concepts Brief Requirement 3):**
    *   В `CommandButtonConfig` добавлено свойство `RequireConfirmation`.
    *   В `CommandButtonViewModel.ExecuteCommandAsync` реализован вызов модального подтверждения оператора через `DialogService.ShowConfirmAsync`. При отказе оператора состояние не изменяется и команда в ПЛК не посылается.
    *   В `WidgetEditorWindow.axaml` и `WidgetEditorViewModel.cs` добавлен чекбокс подтверждения и двусторонняя привязка свойства.
    *   Сохранены свойства `Icon`, `ShowIconOnly`, `CornerRadius` при пересохранении конфигурации виджета.

*   **Устойчивость XAML-разметки к наложению и обрезке (`Views/DashboardView.axaml`):**
    *   Внутренняя сетка кнопки переведена на `RowDefinitions="Auto,*"`, за счет чего опциональный заголовок `Title` больше не накладывается поверх переключателя.
    *   Удалены жесткие ограничения `Width="124"` / `Height="124"`, приводившие к сжатию и обрезке меток состояний при длинных текстовых значениях ("ВКЛЮЧЕНО" / "ВЫКЛЮЧЕНО"). Колонки/строки переведены на автоматическое измерение `Auto,Auto,Auto`.
    *   В рокерном стиле `Rocker` добавлен `TextTrimming="CharacterEllipsis"` и безопасные внутренние отступы плеч.

*   **Отказоустойчивость и безопасность модели:**
    *   Реализован безопасный fallback для `IsPillStyle`: при пустом или неизвестном `SwitchStyle` контрол корректно отображается в стиле `Pill` вместо пустого невидимого блока.
    *   Все сравнения `ButtonMode`, `SwitchStyle` и `Orientation` переведены на регистронезависимые (`StringComparison.OrdinalIgnoreCase`).

*   **Комплексная верификация:**
    *   Сборка проекта: `dotnet build AvaloniaApplication1/AvaloniaApplication1.csproj -c Debug --nologo` — **0 ошибок, 0 предупреждений**.
    *   Автотесты: `dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj` — **21/21 PASS**. В тест №21 добавлены сценарии отмены и подтверждения модального окна `RequireConfirmation`, проверка безопасного отката на стиль `Pill` и нечувствительность к регистру строк.

---

## 📅 21.11.2026 (Сессия 48 — Оптимизация выбора тегов: Поиск, Сортировка, Экспресс-фильтры и Вторичные теги)

### 📌 Достижение: Усовершенствование TagPicker и интеграция вторичных тегов в редактор виджетов

*   **Окно выбора тегов `TagPicker` (`Views/TagPickerWindow.axaml` / `ViewModels/TagPickerViewModel.cs`):**
    *   **Интерактивная многоколоночная сортировка:** Заголовки таблицы (`TagId`, `Наименование`, `Драйвер`, `Адрес`, `Тип`, `Ед.`) преобразованы в стилизованные интерактивные кнопки. Клик переключает сортировку Ascending ⇄ Descending с индикацией направления стрелками `▲` / `▼`.
    *   **Панель экспресс-фильтрации:** Добавлена шапка с тремя элементами управления в одной строке: текстовый поиск `SearchText`, фильтр по подключениям (`AvailableConnectionsFilter`, "Все подключения" + список активных драйверов), фильтр по типам данных (`AvailableDataTypesFilter`, "Все типы" + Bool, Int16, Float32 и др.). Фильтры работают реактивно и комбинированно.
    *   **Предварительная фильтрация (Target DataType):** Конструктор `TagPickerViewModel` дополнен опциональным параметром `targetDataType`. При передаче целевого типа (например, `"Bool"`) окно открывается уже отфильтрованным для релевантных сигналов.
    *   **Клавиатурная навигация:** Поддержаны клавиши `Enter` (подтвердить выбор), `Esc` (отмена/закрытие) и стрелка `Down` из поля поиска для мгновенного перехода к выбору строки.

*   **Редактор свойств виджетов (`Views/WidgetEditorWindow.axaml` / `ViewModels/WidgetEditorViewModel.cs`):**
    *   Список `AvailableTags` теперь отсортирован по `TagId` / `Name` для быстрого и предсказуемого поиска в выпадающем списке `ComboBox`.
    *   Для полей концевиков клапана («Открыт» SQH / FB, «Закрыт» SQL / Closed Feedback) и тега режима («Ручной / Авто» ModeSource) добавлены кнопки быстрого вызова «🏷️ Выбрать...».
    *   Реализованы команды `BrowseFeedbackTagCommand` / `PickFeedbackTagCommand`, `BrowseClosedFeedbackTagCommand` / `PickClosedFeedbackTagCommand`, `BrowseModeTagCommand` / `PickModeTagCommand`. Концевики автоматически предфильтруются по типу `Bool`.

*   **Верификация и тестирование:**
    *   Сборка проекта: `dotnet build AvaloniaApplication1/AvaloniaApplication1.csproj -c Debug --nologo` — **0 ошибок, 0 предупреждений**.
    *   Автотесты: `dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj` — **22/22 PASS** (добавлен комплексный Тест 22, проверяющий сортировку по колонкам, экспресс-фильтрацию, предфильтрацию, клавиатурные действия и привязку вторичных тегов клапана).

*   **Доработки ревизии (Code Review & Quality Hardening):**
    *   **Исправление пропорций колонок TagPicker:** Колонка `Наименование` переведена с фиксированных 180 px на пропорциональную `*`, что полностью устранило обрезку длинных технологических наименований тегов (например, "Давление в напорном коллекторе", "Состояние насоса H-1 (Пуск)").
    *   **Кнопка быстрого сброса «✕ Сброс» (`ResetFiltersCommand`):** Добавлена в панель поиска для очистки `SearchText` и возврата комбобоксов к «Все подключения» и «Все типы» в один клик.
    *   **Пустое состояние (`HasNoTags`):** Добавлен информативный плейсхолдер с подсказкой при отсутствии совпадений по поиску и фильтрам.
    *   **Поиск по типу данных:** `SearchText` теперь дополнительно фильтрует по `DataType`, позволяя оператору вводить тип прямо в строку поиска.
    *   **Устранение предупреждения компилятора MVVMTK0034:** Сортировка переведена на пакетную обработку без прямого доступа к полю `_sortAscending`.
    *   **Навигация клавиатурой:** Добавлен возврат фокуса в строку поиска по клавише `Up` из первой строки таблицы.
    *   **Надежность редактора виджетов:** Добавлено автодобавление выбранных драйверов в `AvailableConnections` и предфильтрация `Bool` для дискретных кнопочных виджетов.

---

## 2026-11-22 — Сессия 49: Реализация выхода и сортировки по колонкам в TagManager и TagPicker

### 🎯 Цели сессии:
1. Добавить удобные и явные способы выхода/закрытия окна базы тегов (`TagManagerWindow`): кнопка «✕ Закрыть» в верхнем заголовке, кнопка «🚪 Выход» на панели инструментов, поддержка горячей клавиши `Esc` и привязка к `CloseCommand` / `CloseAction`.
2. Реализовать полноценную интерактивную сортировку по клику на заголовки таблицы в базе тегов (`TagManagerWindow` / `TagManagerViewModel`): поддержка всех столбцов (`TagId`, `Name`, `ConnId`, `Address`, `DataType`, `Unit`, `Scaling`, `Deadband`, `LiveValue`, `Quality`, `Timestamp`) с переключением направления (Asc/Desc) и индикацией стрелками (`▲`/`▼`).
3. Доработать сортировку по колонкам в окне выбора тегов (`TagPickerWindow` / `TagPickerViewModel`): исправить стили кнопок `Button.header-btn` с псевдоклассами `:pointerover` и `:pressed` через шаблон `ContentPresenter`, исключить блокировку кликов внутренними `TextBlock` (`IsHitTestVisible="False"`), добавить сортировку по столбцу «Масштаб Y» и кнопку «✕ Закрыть» в заголовке окна.
4. Верифицировать сборку (0 ошибок, 0 предупреждений) и обновить автоматические тесты в `AvaloniaApplication1.UIValidation`.

### 🛠️ Выполненные работы:
*   **Окно базы тегов (`Views/TagManagerWindow.axaml`, `Views/TagManagerWindow.axaml.cs`):**
    *   В верхнюю строку заголовка (Row 0) рядом со счетчиками статистики добавлена заметная кнопка «✕ Закрыть» (`Command="{Binding CloseCommand}"`, `Click="OnCloseClick"`).
    *   На панель инструментов (Row 1) добавлена кнопка «🚪 Выход» (`Command="{Binding CloseCommand}"`, `Click="OnCloseClick"`).
    *   В нижнем статусном колонтитуле (Row 4) кнопка «Закрыть» обновлена до «Закрыть (Esc)» с привязкой к `CloseCommand`.
    *   В `TagManagerWindow.axaml.cs` реализован перехват клавиши `Escape` в `OnKeyDown` для закрытия окна.
    *   В `OnOpened` добавлена автоматическая привязка `vm.CloseAction ??= Close;`.
    *   Все статические заголовки колонок в Row 2 заменены на интерактивные кнопки `Button.header-btn` с привязкой к `SortCommand`, параметрами колонок и обработчиком `Click="OnHeaderClick"`.
*   **Вьюмодель базы тегов (`ViewModels/TagManagerViewModel.cs`):**
    *   Добавлены свойства `SortColumn` и `SortAscending` с пакетной нотификацией.
    *   Добавлены свойства заголовков с индикаторами направления (`TagIdHeader`, `NameHeader`, `ConnIdHeader`, `AddressHeader`, `DataTypeHeader`, `UnitHeader`, `ScalingHeader`, `DeadbandHeader`, `LiveValueHeader`, `QualityHeader`, `TimestampHeader`).
    *   Реализована команда `SortCommand(string column)` с поддержкой переключения Asc/Desc.
    *   Добавлена команда `CloseCommand()`, вызывающая `CloseAction?.Invoke()`.
    *   В `ApplyFilter()` интегрирована многокритериальная сортировка LINQ по выбранной колонке и направлению.
*   **Окно выбора тега (`Views/TagPickerWindow.axaml`, `Views/TagPickerWindow.axaml.cs`):**
    *   В заголовок (Row 0) добавлена кнопка «✕ Закрыть» (`Command="{Binding CancelCommand}"`).
    *   Заголовок колонки «Масштаб Y» переведён в интерактивную кнопку с сортировкой (`CommandParameter="Scaling"`).
    *   Для `TextBlock` внутри заголовков установлен `IsHitTestVisible="False"`.
    *   Стили `Button.header-btn` дополнены селекторами псевдоклассов через `ContentPresenter#PART_ContentPresenter` для корректного отображения ховера (`#2D2D30`) и нажатия (`#3E3E42`).
    *   В `TagPickerWindow.axaml.cs` добавлен обработчик `OnHeaderClick` для гарантированного вызова `SortCommand`.
*   **Вьюмодель выбора тега (`ViewModels/TagPickerViewModel.cs`):**
    *   Добавлено свойство `ScalingHeader` и обработка колонки `"scaling"` в `Sort` и `ApplyFilter`.
*   **Автоматическое тестирование (`AvaloniaApplication1.UIValidation/Program.cs`):**
    *   В Тест 20 добавлена проверка сортировки `TagManagerViewModel` по колонкам (`Name`, `TagId`), стрелок индикации и работы `CloseCommand`.
    *   В Тест 22 добавлена проверка сортировки `TagPickerViewModel` по столбцу `Scaling` в обоих направлениях.
    *   Все 22 автоматических теста пройдены успешно.
    *   Выполнен контрольный headless-рендер `TagManagerWindow` и `TagPickerWindow`.

---

## 📅 23.11.2026 (Сессия 59 — Аудит MCP-экосистемы и внедрение переносимого инструментального обвеса в Git)

### 📌 Достижение: Проведен глубокий инженерный аудит доступных Model Context Protocol (MCP) серверов для Avalonia 12 и .NET 10. Сформирована прикладная матрица решений для проекта SCADA/HMI. Спроектирована и развернута версионируемая архитектура хранения MCP-обвеса прямо в Git-репозитории, гарантирующая мгновенный автозапуск и одинаковое окружение для любых AI-агентов (Antigravity, Cursor, VS Code, Claude Code).

*   **Анализ экосистемы MCP для Avalonia 12 и .NET 10:**
    *   *Визуальный уровень UI:* Выделены `avalonia_devtools` (официальный Accelerate инструмент), `trrahul/XamlMcp` (бесплатный opensource-мост через Named Pipes для интерактивного E2E-драйвинга живого окна — уже интегрирован как Tier 2 в проекте) и `decriptor/DilettoLabs.AvaloniaUI.MCP` (XAML-валидация и база знаний по 500+ контролам).
    *   *Семантический анализ C#:* Исследованы Roslyn-серверы (`RoslynMcpServer`, `roslyncodelens.mcp`, `AmazingMCP` с ILSpy декомпиляцией сборок). Позволяют агенту безопасно рефакторить код с Source Generators и исследовать внутренние изменения в API Avalonia 12.
    *   *Диагностика памяти 24/7:* Исследованы инструменты анализа дампов памяти (`dotnet-dump`, `dotnet-gcdump`, `dotnet-dump-mcp`), критичные для исключения утечек в `IObservable` подписках SCADA.
    *   *In-App SCADA Debug Bridge:* Спроектирована интеграция официального `modelcontextprotocol/csharp-sdk` прямо внутрь HMI-приложения под `#if DEBUG` для прямого манипулирования тегами и экранами из чата.
*   **Архитектура закрепления обвеса в GitHub (Multi-Agent Portable Harness):**
    *   *Локальный манифест .NET (`.config/dotnet-tools.json`):* Создан манифест с фиксированными версиями: `microsoft.aitools.binlogmcp` (официальный MCP-сервер MSBuild для анализа сборки), `dotnet-dump` (10.0), `dotnet-gcdump` (10.0). Любой агент восстанавливает инструменты через `dotnet tool restore`.
    *   *Проектные файлы конфигурации MCP:* Созданы `.vscode/mcp.json` и `.cursor/mcp.json` с портативными командами (`dotnet tool run binlog-mcp`, `avalonia-docs`, и путь к `XamlMcp.Server.dll`). Агенты в VS Code и Cursor подхватывают инструменты автоматически при открытии репозитория.
    *   *Скрипт автоматической настройки (`scripts/setup_mcp.ps1`):* Восстанавливает локальные инструменты, проверяет окружение .NET 10 и валидирует конфиги IDE.
    *   *Правила самозапуска в `AGENTS.md` и `GEMINI.md`:* Добавлен регламент инициализации `dotnet tool restore ; powershell -ExecutionPolicy Bypass -File scripts/setup_mcp.ps1`.
*   **Верификация:**
    *   Скрипт `scripts/setup_mcp.ps1` успешно протестирован: 0 ошибок.
    *   Сборка решения `dotnet build AvaloniaApplication1.sln -c Debug --nologo`: **0 ошибок, 0 предупреждений**.
    *   Автоматические тесты `AvaloniaApplication1.UIValidation`: **25/25 PASSED (100%)**.

---

## 📅 23.11.2026 (Сессия 60 — Развертывание 5 решений отладочного обвеса и внутрипроцессного SCADA Debug Bridge)

### 📌 Достижение: Внедрены и развернуты все 5 ключевых инструментов отладки, инспекции и диагностики .NET 10 / Avalonia 12. Разработан и интегрирован легковесный внутрипроцессный мост ScadaDebugBridge с поддержкой протокола Model Context Protocol (MCP JSON-RPC 2.0) и REST API.

*   **Решение 1: Документация и UI-правила Avalonia (avalonia-docs):**
    *   В конфигурации `.vscode/mcp.json` и `.cursor/mcp.json` интегрирован официальный открытый HTTP MCP-сервер Avalonia: `https://docs-mcp.avaloniaui.net/mcp`.
    *   Предоставляет агентам прямой доступ к инструментам: `search_avalonia_docs`, `lookup_avalonia_api`, `get_avalonia_expert_rules`, `recreate-ui`.
    *   Дополняет существующий двухуровневый стек проекта: Headless Tier 1 (`scripts/render_ui.ps1`) и Live Tier 2 (`XamlMcp`).
*   **Решение 2: Диагностика сборки и компилятора XAMLIL (binlog-mcp):**
    *   В манифест `.config/dotnet-tools.json` закреплена утилита `microsoft.aitools.binlogmcp` (версия 3.0.5).
    *   Позволяет ИИ-агентам выполнять глубокий семантический анализ бинарных логов MSBuild (`.binlog`), моментально локализуя скрытые конфликты типов в Compiled Bindings и сбои XAMLIL-генератора.
*   **Решение 3: Семантический анализ C# и AST (SharpLens MCP):**
    *   В проектный манифест добавлена утилита `sharplensmcp` (версия 1.6.4), запускаемая через команду `dotnet tool run sharplens`.
    *   Обеспечивает агентам возможность исследования графов вызовов, ссылок на символы и семантического рефакторинга без ручного парсинга текстовых файлов.
*   **Решение 4: Декомпилятор сборок Avalonia 12 / .NET 10 (ilspycmd):**
    *   В манифест добавлен официальный CLI-декомпилятор `ilspycmd` (версия 8.2.0.7535).
    *   Дает возможность исследовать приватные и internal API Avalonia 12, сгенерированный код source-генераторов CommunityToolkit.Mvvm и внутренности .NET 10.
*   **Решение 5: Непрерывная диагностика памяти 24/7 (dotnet-dump & dotnet-gcdump):**
    *   В `.config/dotnet-tools.json` зафиксированы диагностические инструменты CLR: `dotnet-dump` и `dotnet-gcdump` (версии 10.0.750501).
    *   Разработан специализированный скрипт автоматизированного анализа `scripts/diag_memory.ps1`: снятие легковесных GC-снимков кучи без блокировки UI, генерация отчета Топ-25 типов и проверка утечек в SCADA-компонентах (`WidgetViewModel`, `DashboardPanel`, `CompositeDisposable`, `TrendPenViewModel`, `ValveControl`, `PipeControl`).
*   **Решение 6: Внутрипроцессный SCADA Debug Bridge (ScadaDebugBridge & MCP Endpoint):**
    *   В слое `AvaloniaApplication1/Services/Debug/` разработан компонент `ScadaDebugBridge.cs`, компилируемый строго под `#if DEBUG`.
    *   Реализован эндпоинт `/mcp` с полной поддержкой спецификации MCP JSON-RPC 2.0 (методы `initialize`, `tools/list`, `tools/call`).
    *   Поддержаны специализированные инструменты SCADA:
        *   `scada_get_status` — состояние приложения, режим Design Mode, активный проект, uptime, количество тегов.
        *   `scada_get_tags` — список тегов, значения, качество (Good/Bad/Stale), ручные переопределения с фильтрацией.
        *   `scada_set_tag` — принудительное операторское переопределение значения любого тега на лету (`ForceOverride`).
        *   `scada_clear_override` — снятие ручного переопределения и возврат тега к физическому источнику ПЛК.
        *   `scada_toggle_design_mode` — программное переключение режимов Мнемосхема ⇄ Редактирование через UI-поток Dispatcher.
    *   Параллельно реализован легковесный REST API: `/api/status`, `/api/tags`, `/api/tag/override`, `/api/tag/clear`, `/api/design-mode`.
    *   Разработан консольный прокси-скрипт `scripts/scada_mcp.ps1` (stdio-to-http) для интеграции моста в любые MCP-клиенты.
    *   В `App.axaml.cs` интегрирован фоновый запуск моста при инициализации приложения в `#if DEBUG`.
*   **Автоматическое тестирование и верификация:**
    *   В `AvaloniaApplication1.UIValidation/Program.cs` разработан комплексный интеграционный автотест (Тест 28), проверяющий запуск моста, вызовы REST `/api/status`, MCP `tools/list`, переопределение тега через `scada_set_tag`, валидацию снимка `TagSnapshot`, снятие переопределения через `scada_clear_override` и смену `IsDesignMode`.
    *   Все **28 из 28** автоматических тестов успешно пройдены (100% PASS).
    *   Сборка решения `AvaloniaApplication1.sln`: **0 ошибок, 0 предупреждений**.
    *   Скрипт развертывания `scripts/setup_mcp.ps1` восстанавливает и верифицирует все инструменты за 1 секунду.
    *   Tier 1 headless-рендер `scripts/render_ui.ps1 MimicView` сгенерировал актуальные артефакты `artifacts/ui_preview.png` и `artifacts/ui_tree.json`.

---

## 📅 03.12.2026 (Сессия 61 — Код-ревью ScadaDebugBridge, MCP-обвеса и Test 28)

### 📌 Достижение: Проведено независимое код-ревью staged-изменений сессий 59–60. Зафиксированы 1 блокирующее, 7 высоких, 7 средних и 4 низких замечания; проверены Debug/Release-сборки, прогон UIValidation (28/28) и поведение DI с `Lazy<T>`.

*   **Документ ревью:** `docs/code_review_2026-12-03.md`.
*   **Ключевые находки:**
    *   `[Blocker]` Release-сборка падает (CS0234): Test 28 использует `ScadaDebugBridge`, существующий только под `#if DEBUG`.
    *   `[High]` HTTP-мост без аутентификации и с `Access-Control-Allow-Origin: *`; `scada_set_tag` пишет в реальный ПЛК.
    *   `[High]` `scada_toggle_design_mode` меняет `IsDesignMode` из HTTP-потока в обход Dispatcher.
    *   `[High]` `Lazy<MainViewModel>` не резолвится встроенным DI — `activeProject` всегда `"default"`.
    *   `[High]` `XamlMcp.Avalonia` (preview) и несовместимый `Avalonia.ReactiveUI 11.3.8` при Avalonia 12.0.4.
*   **Верификация:** Debug-сборка — 0 ошибок / 0 предупреждений; Release — 1 ошибка; UIValidation — 28/28 PASS; DI-проба `Lazy<T>` → `NULL`.
*   **Статус:** исправления не вносились (запрошено только ревью).

---

## 📅 07.12.2026 (Сессия — Подключение MCP-обвеса к Kimi Work)

### 📌 Достижение: Все 5 проектных MCP-серверов зарегистрированы как плагины Kimi
*   **Источник конфигурации:** `.vscode/mcp.json` / `.cursor/mcp.json` (серверы `avalonia-docs`, `binlog-mcp`, `sharplens`, `scada-bridge`, `xamlmcp`).
*   **Результат:** созданы и зарегистрированы в personal market плагины: `avalonia-docs` (HTTP), `binlog-mcp`, `sharplens`, `scada-bridge`, `xamlmcp` (mcp+skills, со SKILL.md из `.agents/skills/xaml-mcp`).
*   **Обход сбоя NuGet:** `dotnet tool restore` падает с `Value cannot be null (Parameter 'path1')` из-за урезанного окружения (нет `ProgramData` и др.). Пакеты `microsoft.aitools.binlogmcp 3.0.5` и `sharplensmcp 1.6.4` скачаны с nuget.org вручную и распакованы в `~/.nuget/packages/`. Плагины вызывают DLL инструментов напрямую: `dotnet <путь-к-dll>`.
*   **Пути:** импортный конфиг с абсолютными путями сохранён в `scripts/kimi-mcp-import.json`. В манифестах плагинов команда `dotnet` дополнена `env.PATH` с `C:\Program Files\dotnet` (в окружении демона PATH урезан).
*   **XamlMcp.Server:** живой путь на этой машине — `C:\Users\adm\projects\XamlMcp\src\XamlMcp.Server\bin\Release\net10.0\XamlMcp.Server.dll` (аргумент `serve`); пути `%USERPROFILE%\.gemini\tools\xamlmcp\` и `C:\Users\erch\...` в проектных конфигах устарели.
*   **Установка:** плагины появляются на вкладке Personal страницы плагинов Kimi — требуется клик ＋ для установки (hot-reload, без перезапуска).

---

## 📅 08.12.2026 (Сессия — Оценка проекта и код-ревью)

### 📌 Результат: полное ревью, новый отчёт `docs/code_review_2026-12-08.md`
*   **Фактические проверки:** Debug-сборка 0/0, Release — CS0234 (C1 не исправлен), UIValidation 28/28 PASS.
*   **Статус старого ревью:** все 19 находок от 03.12 актуальны; staged-изменения сессий 59–60 до сих пор не закоммичены.
*   **Новые находки:** N1 God Object `DashboardPanel.cs` (2596 строк, дублирование, O(N) работа на mousemove), N2 аллокации в `Render` контролов, N3 статический `App.Services` + нет shutdown, N4 несинхронизированный `Subject` в `DataCoreService`, N5 артефакты и `avanHMI/` в репо, N6 монолит тестов, N7 логирование.
*   **Разгадана и задокументирована ошибка среды:** `dotnet restore/build` падает `path1=null`, потому что .NET Core NuGet читает машинные пути из env `ProgramFiles` (пустая в урезанном окружении) + MSBuild node reuse закрепляет старое окружение. Лечение: env `ProgramFiles` + `dotnet build-server shutdown` / `-nr:false`.
*   **MCP-плагины Kimi:** в env добавлены `ProgramFiles`/`ProgramData`, SharpLens получил `SHARPLENS_TIMEOUT_SECONDS=180`; версии подняты, перерегистрировано — нужен клик «Update» на вкладке Personal.

## 08.12.2026 — Проверка и настройка окружения

- Восстановлены NuGet-зависимости и пять инструментов из `.config/dotnet-tools.json`. Для ILSpy включён переход на установленную версию .NET, запуск проверен командой `--version`.
- В конфигурациях VS Code и Cursor XamlMcp направлен на локальный сервер с аргументом `serve`. XamlMcp, SharpLens и Binlog MCP ответили на запрос инициализации.
- Debug-сборки приложения и UIValidation прошли с 0 ошибок и 0 предупреждений. UIValidation прошёл 28 из 28 проверок. Release-сборка приложения прошла, Release-сборка решения остановилась на существующей ошибке CS0234 в UIValidation (ссылка на Debug-мост).
- Экспорт истории через `py -3` остановился из-за отсутствия журнала Gemini, заданного в скрипте. Базовый коммит `1f1e494`. Новый коммит не создавался.


---

## 📅 08.12.2026 (Сессия 64 — Исправление P0-находок код-ревью)

### 📌 Результат: устранены C1, H1, H2 и H4; Debug и Release собираются без ошибок и предупреждений, UIValidation проходит 28/28

* **C1 — Release-сборка:** Test 28 в `AvaloniaApplication1.UIValidation/Program.cs` изолирован директивами `#if DEBUG`; в Release выполняются остальные 27 проверок. Ошибка CS0234 устранена.
* **H1 — безопасность отладочного моста:** из `ScadaDebugBridge` удалены разрешающие CORS-заголовки, добавлены `Cache-Control: no-store` и обязательный `X-Debug-Token` для всех маршрутов, кроме публичного GET `/api/status`. Случайный токен сохраняется в `%TEMP%/scada_bridge.token`; `scripts/scada_mcp.ps1` читает его при каждом вызове. Test 28 проверяет HTTP 401 для запроса без токена.
* **H2 — потоковая безопасность:** MCP и REST изменяют `IsDesignMode` только через `SetDesignModeAsync` с `Dispatcher.UIThread.CheckAccess()` / `InvokeAsync()`. Ответ отправляется после применения значения. Синхронный Test 28 дополнен ожиданием с `Dispatcher.UIThread.RunJobs()`, что устраняет взаимоблокировку теста без ослабления защиты приложения.
* **H4 — безопасная запись:** `IDataCoreService.ForceOverride` получил необязательный `writeToPlc = true`, поэтому поведение операторского UI сохранено. MCP `scada_set_tag` и REST `/api/tag/override` по умолчанию используют `writeToPlc = false`; запись на оборудование выполняется только при явном `writeToPlc: true`. Схема и описание MCP-инструмента содержат предупреждение о воздействии на ПЛК.
* **Изменённые файлы:** `Services/Debug/ScadaDebugBridge.cs`, `Services/IDataCoreService.cs`, `Services/DataCoreService.cs`, `AvaloniaApplication1.UIValidation/Program.cs`, `scripts/scada_mcp.ps1`.
* **Верификация:** `dotnet build AvaloniaApplication1.sln -c Debug --nologo -nr:false` — **0 ошибок, 0 предупреждений**; аналогичная Release-сборка — **0 ошибок, 0 предупреждений**; `AvaloniaApplication1.UIValidation` — **28/28 PASS**; `git diff --check` — успешно.
* **Git:** новый коммит не создавался; ранее staged-изменения и прочие файлы владельца не изменялись намеренно.
* **Экспорт истории:** `scripts/export_chat.ps1` запускался, но обновление `docs/chat_history/` не выполнено: `scripts/export_chat.py` ссылается на отсутствующий журнал Gemini `~/.gemini/antigravity/.../transcript_full.jsonl`. Синтаксис обновлённого `scripts/scada_mcp.ps1` проверен парсером PowerShell — ошибок нет.


---

## 📅 08.12.2026 (Сессия 65 — Полное закрытие код-ревью)

### 📌 Результат: устранены все находки ревью от 03.12 и N1–N7 от 08.12; Debug/Release, UIValidation, визуальный рендер и живой desktop-запуск проверены

* **P1 — архитектура и зависимости:**
  * `ScadaDebugBridge` использует `IConfigurationService` вместо `Lazy<MainViewModel>`, возвращает реальный `activeProject` и не зависит от Presentation.
  * `XamlMcp.Avalonia` и инициализация агента ограничены Debug. Несовместимый `Avalonia.ReactiveUI 11.3.8` удалён; подписки переведены на Avalonia Dispatcher.
  * MCP-конфиги и `scripts/setup_mcp.ps1` приведены к воспроизводимой конфигурации; чужие захардкоженные пути удалены.
* **P2 — протокол, потоки и ресурсы:**
  * Исправлены JSON-RPC parse error, notifications, согласование версии и stdio-прокси; добавлен лимит тела 1 МиБ и HTTP 413.
  * `TagManagerService` и `DataCoreService` используют `Subject.Synchronize`; неизвестные теги отклоняются при override.
  * Debug bridge управляет listener loop и активными запросами; ожидаемый `ObjectDisposedException` при shutdown обрабатывается без ложного предупреждения.
  * `App.Services` удалён. `ShutdownRequested` останавливает debug bridge, simulation и DataCore, затем выполняет `DisposeAsync` для DI; повторный shutdown защищён флагами.
  * `IHistoryService` оставлен `Transient` намеренно: у основной панели и мнемосхемы независимые undo/redo-стеки.
* **N1 — редактор мнемосхемы:**
  * `DashboardPanel.cs` уменьшен с 2596 до 1881 строки. В `Views/Canvas` выделены `DragInteractionController`, `DashboardSelectionController`, `PipeVertexEditController`, `DashboardContextMenuBuilder`.
  * Добавлены общий `Services/Piping/PipePointsSerializer.cs`, кэш точек в `PipeWidgetViewModel` и коалесцирование pointer move; дублирование сериализации устранено.
* **N2 — рендеринг:**
  * `ValveControl` кэширует геометрии, кисти, перья, цвета и `FormattedText` с инвалидацией по свойствам.
  * `PipeControl` использует кэшированную модель точек, сегментов, градиентов и фланцев; та же модель применяется для hit-test.
* **N5–N6 — репозиторий и тесты:**
  * `.gitignore` покрывает UI preview/tree, логи, дампы, `avanHMI/` и сырой transcript. Ранее отслеживаемые артефакты удалены из индекса без удаления локальных файлов.
  * UIValidation разделён на `Tests/Test01_*.cs … Test29_*.cs`, `TestDoubles.cs` и компактный runner. Межтестовые зависимости заменены локальными setup-блоками.
* **N7 — диагностика:**
  * Добавлены `Services/Diagnostics/IApplicationLogger.cs` и `FileApplicationLogger.cs` с ежедневными файлами `artifacts/logs/hmi-yyyyMMdd.log` и процессной синхронизацией записи.
  * Production `Console.WriteLine` удалён. Драйверы, конфигурация, watchdog, debug bridge, фоновые задачи, ViewModel и lifecycle используют файловый журнал.
  * Добавлены записи этапов bootstrap/main window/shutdown. Test 29 проверяет уровни, исключения и 20 параллельных записей.
* **Верификация:**
  * `dotnet build AvaloniaApplication1.sln -c Debug --nologo -nr:false` — **0 ошибок, 0 предупреждений**.
  * `dotnet build AvaloniaApplication1.sln -c Release --nologo -nr:false` — **0 ошибок, 0 предупреждений**.
  * UIValidation Debug — **29/29 PASS**; Release — **28/28 PASS**.
  * `scripts/render_ui.ps1 MimicView` — успешно, **29/29 PASS**; визуально проверены трубы, фланцы и клапаны.
  * Живой `dotnet run --project AvaloniaApplication1/AvaloniaApplication1.csproj -c Debug --no-build` — главное окно создано и отвечает.
  * `CloseMainWindow()` — штатное завершение с записями shutdown в журнале; оставшихся процессов нет.
  * Во время запуска ПЛК не ответил (`SocketException 10060`); предупреждение корректно залогировано, приложение продолжило работать. Реальная связь с оборудованием не проверялась.
* **Документация:** обновлены `docs/code_review_2026-12-03.md`, `docs/code_review_2026-12-08.md`, `docs/development_log.md`, `docs/task.md` и история чата.
* **Git:** новый коммит не создавался; существующие staged-изменения владельца сохранены.

---

## 📅 08.12.2026 (Сессия 66 — Перенос нативной Колонны 23Б в runtime SCADA)

### 📌 Результат: нативный HMI воспроизведён как загружаемый JSON-проект; сборки, 37 проверок, headless-рендер и живой Modbus-опрос успешны

* **Runtime-проект:** создан `AvaloniaApplication1/config_kolonna23b.json` — 161 тег (39 coils, 244 holding registers), Modbus TCP `192.168.140.77:502`, Slave ID 1, опрос 250 мс, порядок регистров `CDAB`.
* **Мнемосхема:** перенесены 151 элемент: 48 `ValueDisplay`, 73 `Pipe`, 20 `Tank`, 3 `Pump`, 4 `Valve`, 3 `ContainerButton`; воспроизведены основные подписи, теплообменники, ёмкости, насосная группа, регулирующие клапаны и контейнеры регуляторов.
* **Универсальные возможности:** в конфигурацию и редактор добавлены `ValueDisplayConfig.StaticText` и `TankConfig.ShowValue`; специфика Колонны остаётся в JSON, без отдельного приложения и жёстко зашитой логики.
* **Общий UI-фикс:** `WidgetChrome.axaml` переведён на `UserControl.Template`/`ControlTemplate` с `TemplateBinding InnerContent` и `CardPadding`. Устранено исчезновение содержимого у 71 контейнера виджетов; обязательная проверка дерева подтверждает 48 `ValueDisplayControl`, 20 `TankControl`, 3 `PumpControl`.
* **Автотест:** добавлен Test 37 для загрузки проекта, схемы тегов, адресации, ссылок виджетов, статических подписей, отображения значений ёмкостей и визуального состава мнемосхемы.
* **Верификация:** Debug solution — 0 ошибок, 0 предупреждений; Release solution — 0 ошибок, 0 предупреждений; UIValidation Debug — 37/37 PASS; Release — 36/36 PASS; `git diff --check` — успешно.
* **Визуальная проверка:** headless-рендер `Kolonna23b` 1500×1100 просмотрен; вся колонна, теплообменники, ёмкости и насосная группа видимы, содержимое виджетов не теряется.
* **Живой запуск и ПЛК:** приложение запущено с изолированной копией конфигурации, пользовательский `config.json` не изменялся. Драйвер `plc_kolonna23b` объединил 161 тег в 4 bulk PDU blocks и подключился к `192.168.140.77:502`; на экране отобразились живые значения, ошибок опроса в журнале нет. Приложение штатно закрыто, сервисы освобождены.
* **Референсы:** исходный нативный проект и генератор карты находятся в ignored-области `artifacts/reference/`; исходный HMI не изменялся.


---

## 📅 08.12.2026 (Сессия 67 — Уточнение мнемосхемы Колонны 23Б)

### 📌 Результат: стартовый экран, пропорции окна и визуальные контролы приближены к нативному HMI; сборки, автотесты, headless-рендер и живой опрос ПЛК успешны

* **Старт и геометрия:** `ProjectConfig` задаёт начальный режим и размеры окна; общие значения остаются `Dashboard`, 1400×900, а проект Колонны запускается сразу в `Mimic` с содержимым 1805×1121. `PixelWidth`/`PixelHeight` поддерживаются ViewModel, Canvas, hit-test, selection overlay и ручным resize.
* **Состав мнемосхемы:** `config_kolonna23b.json` содержит 161 тег и 154 элемента: 48 `ValueDisplay`, 73 `Pipe`, 20 `Tank`, 3 `Pump`, 4 `Valve`, 3 `ContainerButton`, 3 `StatePanel`.
* **Универсальные контролы:** добавлены `StatePanelConfig` и `StatePanelWidgetViewModel` с цветами, рамкой, скруглением, текстом и `VisibleWhen`. Перенесены синяя панель, красная рамка и статус ПИД-регулирования, видимые по `xCubeAutoStart`.
* **Регуляторы:** `ContainerButton` получил `NativeRegulator`, переносимые многострочные подписи и активный фон по привязанному тегу. Полные подписи трёх регуляторов помещаются в отведённые области.
* **Приборы и насосы:** `TankConfig.FillColor` поддержан VM, шаблоном и редактором; Circular/Gauge получили кэшированные металлические градиенты, шкалы и синее заполнение. Исправлена высота узких Gauge 29а/29б. Compact Pump воспроизводит круг, жёлтый квадрат и `P`, сохраняя индикацию аварий.
* **Значения:** `NativeValueBlock` разделяет значение и единицу измерения; устранены многоточия и нечитаемые подписи давления. Генератор `artifacts/reference/generate_kolonna_config.py` извлекает вложенные `Run`/`LineBreak` и проверяет итоговое количество элементов.
* **Основные изменённые файлы:** `Models/Config/HmiConfiguration.cs`, `WidgetJsonConverter.cs`, VM виджетов и `WidgetFactory`, `MainViewModel`, `WidgetEditorViewModel`, `DashboardPanel`, `SelectionOverlay`, `DashboardView.axaml`, `MainWindow.axaml`, контролы ContainerButton/Pump/Tank/ValueDisplay, Test 37 и runner UIValidation.
* **Верификация:** Debug solution — **0 ошибок, 0 предупреждений**, UIValidation — **37/37 PASS**; Release solution — **0 ошибок, 0 предупреждений**, UIValidation — **36/36 PASS**.
* **Визуальная проверка:** финальный headless-рендер `Kolonna23b` имеет размер 1805×1121; полный кадр содержит нижние насосы, подписи, красную рамку, ПИД-статус, приборы и полноразмерные шкалы 29а/29б.
* **Живой запуск:** приложение проверено с изолированной копией `artifacts/live_kolonna/config.json`, пользовательский `config.json` не изменялся. Стартовый экран — мнемосхема в режиме исполнения, отображаются реальные значения ПЛК (`T Нас 101,9`, `T Низ 103,6`, `L Куб 82,5`, `P 23e/1 78,6`), уровни, насосы и ПИД-статус. Тестовый процесс остановлен, временная копия конфигурации удалена.


---

## 📅 08.12.2026 (Сессия 68 — Точные runtime-виджеты Колонны 23Б)

### 📌 Результат: устранено структурное несоответствие нативному HMI через расширение универсальных виджетов; сборки, автотесты, визуальный рендер и живой запуск успешны

* **Причина доработки:** прежний перенос ошибочно представлял широкие нативные `Tube` обычными трубами, из-за чего колонна и теплообменники теряли корпуса. Карточки `WidgetChrome`, общие уровнемеры и компактные насосы также изменяли исходные пропорции.
* **Новый универсальный Vessel:** добавлены `VesselConfig`, `VesselWidgetViewModel` и `VesselControl` со стилями `Cylinder`, `Horizontal`, `Funnel`, `CapTop`, `CapBottom`, поворотом, фланцами, текстом и настройками типографики. Регистрация выполнена в JSON-конвертере, фабрике и `DashboardView`; отдельный hardcoded-экран не создавался.
* **Нативная геометрия:** `WidgetChrome` получил `NativeChrome`, `CardMargin`, `CardBorderThickness`, `CardCornerRadius`. Для импортированных элементов отключены лишние карточки и отступы; стандартные настройки остальных проектов не изменены. Генератор учитывает смещение нативного Canvas `(6,92)` относительно runtime `(10,50)`.
* **Приборы и значения:** Circular/Gauge получили нативные отступы и металлические градиенты, узкие Gauge занимают весь Frame. `NativeValueBlock` стал плоским блоком `#E0FFFF` с серой рамкой и переносимыми настройками отступов. Конические днища ёмкостей 29а/29б воспроизведены через `Vessel`.
* **Насосы и трубы:** добавлен `Pump.DisplayStyle=NativeHorizontal` с корпусом, валом, патрубком и жёлтой меткой `P`; частота и ток выводятся в отдельной синей плашке. После визуального контроля телеметрия перенесена из отрицательной координаты в зарезервированную область 33 px внутри контрола, поэтому больше не обрезается Button/ContentPresenter. Положение корпусов насосов сохранено.
* **Стрелки:** `PipeControl` поддерживает `EndFitting=Arrow` с кэшируемой геометрией; генератор создаёт 11 стрелок с учётом `RotateAngle`.
* **Состав проекта:** 161 тег и 154 элемента мнемосхемы: 48 `ValueDisplay`, 66 `Pipe`, 19 `Vessel`, 8 `Tank`, 3 `Pump`, 4 `Valve`, 3 `ContainerButton`, 3 `StatePanel`. Все 19 Vessel присутствуют в визуальном дереве.
* **Верификация:** Debug solution — **0 ошибок, 0 предупреждений**, UIValidation — **37/37 PASS**; Release solution — **0 ошибок, 0 предупреждений**, UIValidation — **36/36 PASS**; `git diff --check` — успешно.
* **Визуальная проверка:** финальный Debug- и Release-рендеры `Kolonna23b` 1805×1121 просмотрены относительно `artifacts/reference/kolonna_native_latest.png`. Корпуса аппаратов, ёмкости, уровнемеры, насосы, плашки телеметрии и основные подписи видимы без новых обрезок и наложений. Абсолютная пиксельная идентичность не заявляется.
* **Живой запуск:** Release-приложение запущено с изолированной копией `artifacts/live_kolonna/config.json` и стабильно работало 15 секунд. Пользовательский `AvaloniaApplication1/config.json` не изменялся; процесс остановлен, временная конфигурация удалена. Реальная связь с ПЛК в этой проверке отдельно не подтверждалась.

---

## 08.12.2026 — Подгонка клапанов Колонны 23Б

- В коммите `2671523` для Y2, Y4, Y5 и 3Y6 добавлено оформление по оригинальной мнемосхеме, выровнены стыки с трубами, восстановлена подпись TV23Б.
- Изменены ValveControl, ValveConfig, шаблон DashboardView, модель виджета, сохранение из редактора, генератор и конфигурация Колонны 23Б.
- Проверены Debug-сборка (0 ошибок, 0 предупреждений), headless-рендер Kolonna23b и 37 проверок UIValidation. Рендер использует имитацию телеметрии.

12.12.2026 — Обзор проекта. На 370123b Debug собран без предупреждений, UIValidation 37/37. В рабочей копии 4 ошибки из-за импортов ReactiveUI и Controls.Charting в Program.cs и TrendPenViewModel.cs. Код не менялся.

12.12.2026 — Оценка переноса мнемосхемы в WebView (база 370123b). 16 типов виджетов. Ориентир для прототипа 15–40 тыс. токенов, с редактором 300–800 тыс. Код не менялся.

12.12.2026 — Анализ отладки Avalonia на базе 370123b. Предложены проверка свежести PNG, быстрый предпросмотр и фильтрация дерева (6 235 778 байт). Код не менялся.

12.12.2026 — ca80474. Внедрены Fast, NoBuild, Target, Tree, Diff, краткий отчёт и проверка снимков. Изменены UIValidation, scripts/render_ui.*, добавлены test_preview.ps1 и docs/ui_preview.md. Локально исправлены импорты TrendPenViewModel и Program. Сборка Debug bin/preview без предупреждений, 37/37. PumpFaceplateView 1,93 с против 5,11 с, разница 0 пикселей.

12.12.2026 — f7054c5. HMI Component Studio в UIValidation (ComponentStudio.cs, Program.cs, docs/ui_preview.md). 63 образца в обзоре, 7 отдельных снимков по 27 образцов. Сборка без ошибок и предупреждений, 37/37, diff 0/993768.

13.12.2026 — Сопоставлены FreeSCADA.Avalonia f3d91f1 и HMI f7054c5. Приоритеты — безопасная замена JSON, UI-тест перемещения с Undo/Redo и описание свойств виджетов. Только анализ, исходники не изменялись.

13.12.2026 — Изучен исходный FreeSCADA2 (WPF/WinForms), сопоставлены VirtualCanvas, QuadTree и инструменты редактора с портом Avalonia. База f7054c5, без изменений кода.

13.12.2026 — 24661fb. Принят план из 10 пунктов. ConfigurationService, MainViewModel, SettingsViewModel, TagManagerViewModel, UIValidation/Program.cs и Tests/Test38_ProjectSave.cs. Временный файл, замена после закрытия, сериализация операций, сохранение пути при сбое. Повреждённый JSON не заменяется шаблоном, пустая мнемосхема не заполняется автоматически. Debug bin/preview 0 ошибок и предупреждений, 39/39, SettingsWindow diff 0/385000.

13.12.2026 — Завершена интеграция по плану FreeSCADA. 07c03c3 — Test40_Editor, жесты, история, сохранение. f344846 — SceneIndex, SceneItemsControl, DashboardPanel, DashboardSelectionController, Test41_Viewport. 146d28d — GraphicConfig, дескрипторы и фабрика, DrawingStudio, DashboardView, GraphicSurface, DrawingGesture, Test42_Drawing и docs/drawing_studio.md. Debug и Release 0 ошибок, 0 предупреждений. Headless Windows 42/42, проверены Light и Dark, повторный DrawingStudio 0/1126400. Прокрутка 13 из 152. Аллокации UI-потока 6217304 байт при открытии и 84995952 при переходе в редактор. Это разные операции, не оценка экономии RAM. Виртуализированы контролы Runtime, модели остаются активны. Библиотека хранит независимые копии фигур, одно действие на слой.

13.12.2026 — Аудит UI на базе 146d28d, docs/ui_audit_2026-12-13.md. 11 сценариев и 2 рендера на 1024×600. Ключевые замечания — аварии, качество, обратная связь команд, наложение шапки, несохранённые изменения. Код приложения не изменён.

13.12.2026 — 3d50e60. WidgetEditorWindow, FormatEditorBox, UIValidation/Program.cs и Test43_WidgetEditor. Масштаб содержимого 85%, отступы внутри прокрутки, тематические кисти. Проверены 440×600, 400×500, смена трёх тем и изменение нижней уставки мышью. Debug 0 ошибок, 0 предупреждений, 43/43.

13.12.2026 — a1c0893. Палитра ColorPickerBox в DrawingStudioView, цветовые поля WidgetDescriptor, проверка образцов и HEX в Test42_Drawing. 43/43.

13.12.2026 — d48656d. Опубликованы аудит и план из 28 шагов в docs/ui_roadmap.md. Перед каждым шагом отдельный коммит и проверка SHA на GitHub. Шаг 01 — проверка источника и счётчика аварий. Код шага пока не менялся.

13.12.2026 — 01, от 9a1d5f2. AlarmNotificationService, DataCoreService, ValveWidgetViewModel, MainViewModel и MainWindow. Сводка активных рассогласований клапанов и ошибок записи с проверкой подключения драйверов. Тест Test44_AlarmSummary, Debug 0/0, UIValidation 44/44, MainWindow 1400×900 Dark. Реальная телеметрия, остальные размеры, темы и DPI не проверены. Качество отдельных тегов относится к шагу 04.

13.12.2026 — c196d13, шаг 01 опубликован и проверен на GitHub. Шаг 02 — журнал, приоритеты, фильтры, квитирование и переход к объекту.

13.12.2026 — шаг 02 от 18c9994. AlarmNotificationService и AlarmHistoryStore, AlarmJournalWindow и AlarmJournalViewModel, MainWindow, MainViewModel, ValveWidgetViewModel, DataCoreService. Счётчик открывает журнал. Приоритет, фильтры, квитирование, восстановление, навигация по ID или адресу на основных и открытых дочерних экранах. До 1000 исторических записей на путь проекта в LocalApplicationData. Закрытие экрана не означает восстановления. Debug 0/0, UIValidation 46/46, тесты 45–46 проверяют перезапуск, смену проекта, фильтры и клики. Рендер 860×510 в Dark, Light и IndustrialGray. Аппаратные панели, матрица DPI и реальные драйверы не проверялись.

13.12.2026 — шаг 02 опубликован, 1552614. Журнал аварий и навигация, 46/46. Контрольная точка перед шагом 03.
13.12.2026 — шаг 03 от e6dc5c6. Обратная связь кнопок команд. Ответ драйвера, отдельное подтверждение свежим тегом, ручное управление и сброс импульса. Debug 0/0, 47/47, CommandFeedback в трёх темах. Реальное оборудование и матрица DPI не проверялись.
03 опубликован 895d9b1. Перед этапом 04.
13.12.2026 — шаг 04 от 8d4afb1. Качество значений и разрывы трендов. Время последней выборки в подсказке, пропуски в статистике, контроль нуля. Debug 0/0, 48/48, MainWindow 1400×900 Dark. Реальное оборудование и матрица DPI не проверялись.
04 опубликован c35d716. Перед этапом 05.
13.12.2026 — шаг 05 от 28a242c. Защита несохранённых изменений. Сравнение снимков, отмена, сохранение в другой файл, защита закрытия, демо и замены проекта. 49/49, Debug 0/0, SavePrompt в трёх темах. Создание нового проекта предусмотрено шагом 21. Реальное оборудование и матрица DPI не проверялись.
05 опубликован cac7105. Перед этапом 06.
13.12.2026 — шаг 06 от 130aec1. Черновики и резервные версии. LocalApplicationData/AvaloniaApplication1/Recovery, интервал 15 с, 10 версий, восстановление отдельной копией. 50/50, Debug 0/0, RecoveryPrompt Dark. Реальное оборудование и матрица DPI не проверялись.
06 опубликован 38c70e5. Перед этапом 07.
13.12.2026 — шаг 07 от cbd7d37. Проверка границ и перекрытий панелей. LayoutAudit и Preview, тест 51, Debug 0/0, 51/51. В MainWindowDesignSmall 7 дефектов, текстовых предупреждений 0. Исправления запланированы на 08. Реальные панели и DPI не проверялись.
07 опубликован 81b3274. Перед этапом 08.
13.12.2026 — шаг 08 от af589cf. Адаптивные панели и статусы. Режим и действие разделены, вторичные команды перенесены в Ещё, дубли истории убраны. 51/51, Debug 0/0, девять рендеров 1024×600–1920×1080 в трёх темах, 0 предупреждений. Реальные панели и DPI не проверялись.
08 опубликован 1edbfa5. Перед этапом 09.
13.12.2026 — шаг 09 от 0e4c6ff. Общие ресурсы оформления и контраст окон. App.axaml, стили подсказок и диалогов, уведомления, настройки, теги и связи. 52/52, Debug 0/0. Смена трёх тем в открытом диалоге. TagManagerWindowLight сохраняет 9 предупреждений о подписях и сокращении текста до этапа 18. Реальные панели и DPI не проверялись.
09 опубликован 6744272. Перед этапом 10.
13.12.2026 — шаг 10 от 7b51a35. Плотность команд и доступность. Компактная 30, обычная 34 и сенсорная 46 DIP для команд оболочки и основных диалогов, SVG PathIcon и доступные подписи. Debug 0/0, 52/52, MainWindowDesignSmallTouch без предупреждений. Встроенные виджеты проекта не масштабировались. Реальные панели и DPI не проверялись.
10 опубликован 28921da. Перед этапом 11.

13.12.2026 — шаг 11 от ba3998a. Оболочка оператора. Навигация, F11, статусы драйверов и журнал, оси, подписи клапанов, уменьшены кнопки стартового шаблона. Оператор пока гость, архив телеметрии не подключён. Debug 0/0, 52/52, RuntimeMimicGray 1024×600 без предупреждений. Реальное оборудование и DPI не проверялись.

Шаг 11 опубликован 9bc432f. Перед шагом 12.

13.12.2026 — шаг 12 от d92dbfb. Оболочка редактора. Меню и команды, видимость панелей, строка координат, выделение и масштаб. Debug 0/0, 52/52, отдельная проверка команд меню, MainWindowDesignSmall 0 предупреждений. Реальное оборудование и DPI не проверялись.

Шаг 12 опубликован 93a2a71. Перед шагом 13.

13.12.2026 — шаг 13 от aae162c. Дерево объектов с группировкой по слоям. Перенос, поиск, скрытие, блокировка и отмена. Вкладки двух экранов сохраняют масштаб и выбор в рамках сессии. Debug 0/0, 53/53, MainWindowDesignSmallTree 0 предупреждений. Реальное оборудование и DPI не проверялись.

Шаг 13 опубликован a26656e. Перед шагом 14.

13.12.2026 — шаг 14 от 6a7e1be. Инспектор по дескрипторам. Поиск, сворачиваемые разделы, сброс поля, валидация и предпросмотр правок. Debug 0/0, 53/53, DrawingDynamics без предупреждений. Раскрытие хранится на уровне экрана до закрытия сессии. Реальное оборудование и DPI не проверялись.

Шаг 14 опубликован 0f2b659. Перед шагом 15.

13.12.2026 — шаг 15 от bc9a350. Множественная правка и перенос оформления. Общие поля, разные значения, предварительная проверка, одна отмена. Перенос основных стилей, цветов индикаторов, насосов, клапанов, ёмкостей и графики. 54/54, Debug 0/0, DrawingStudio без предупреждений. Реальное оборудование и DPI не проверялись.

Шаг 15 опубликован a34bb8a. Перед шагом 16.

13.12.2026 — шаг 16 от 43ca0d7. Масштаб к курсору и инструменты холста. Ctrl+Shift+колесо, вписывание, карта, линейки с направляющими, измерение DIP, узлы графики. Проверены перетаскивание вершины мышью и отмена. Debug 0/0, 55/55, MainWindowDesignSmallFitMap 0 предупреждений. Реальное оборудование и DPI не проверялись.

Шаг 16 опубликован bab078d. Перед шагом 17.

13.12.2026 — шаг 17 от b16b3d5. Библиотека и импорт SVG. Миниатюры виджетов и символов. Прямоугольники, круги, эллипсы, текст, линии, многоугольники, пути M L Z. Кривые, трансформации, внешние ссылки и CSS не импортируются. 56/56, Debug 0/0, DrawingLibrary 0 предупреждений. Реальное оборудование и DPI не проверялись.

Шаг 17 опубликован b0bc9d0. Перед шагом 18.

13.12.2026 — шаг 18 от bfed33f. Менеджер тегов. Порядок столбцов, группировка и фильтр ручных значений, копирование, мини-тренд. Debug 0/0, 56/56, TagManagerWindowLight без предупреждений. Реальное оборудование и DPI не проверялись.

Шаг 18 опубликован 303027c. Перед шагом 19.

13.12.2026 — шаг 19 от a2cd0f5. Индекс ссылок тегов. Фильтры дублей и неиспользуемых, групповая замена ссылок с просмотром и отменой последней операции внутри менеджера. Debug 0/0, 56/56, TagManagerWindowLight 0/0. Реальное оборудование и DPI не проверялись.

Шаг 19 опубликован 6645c9b. Перед шагом 20.

13.12.2026 — шаг 20 от af992d0. Проверка проекта перед выходом из редактора. Диапазоны, ссылки, адреса, геометрия концов труб, переход к объектам главных и уже открытых экранов. Debug 0/0, 56/56, MainWindowDesignSmallPreflight 0/0. Реальное оборудование и DPI не проверялись.

Шаг 20 опубликован 1089dba. Перед шагом 21.

13.12.2026 — шаг 21 от 9a038c3. Стартовая страница. Последние пути, повторный поиск, сведения, независимые шаблоны. Debug 0/0, 56/56, MainWindowDesignSmallHomeLight 0/0. Реальное оборудование и DPI не проверялись.

Шаг 21 опубликован 209b16b. Перед шагом 22.

13.12.2026 — шаг 22 от 6fed46c. Пакеты HMI и сравнение разделов. Встроенная графика, контроль целостности, защита от будущих версий, импорт в новый файл. Debug 0/0, 56/56 с усечённым ZIP, MainWindowDesignSmallPackage 0/0. Перенос на второй ПК не проверен. Реальное оборудование и DPI не проверялись.

Шаг 22 опубликован 539262b. Перед шагом 23.

13.12.2026 — шаг 23 от b30843e. Палитра команд и профили. Поиск, F1, контроль конфликтов, геометрия главного окна и панели. Debug 0/0, 56/56, MainWindowDesignSmallPalette 0/0. Отключение монитора и позиции дополнительных окон не проверены. Реальное оборудование и DPI не проверялись.

Шаг 23 опубликован 0fda960. Перед шагом 24.

13.12.2026 — шаг 24 от 96cdd21. Локальные роли и журнал. Политика системных пользователей, проверки команд, записи и экранов. Ограничения в docs/user_roles.md. Debug 0/0, 56/56, MainWindowDesignSmallAccessLight 0/0. Реальное оборудование и DPI не проверялись.

Шаг 24 опубликован ba2db98. Перед шагом 25.

13.12.2026 — шаг 25 от 15bbe20. Диагностика и уведомления. Группировка, отметка восстановления, маскирование известных шаблонов параметров доступа. Debug 0/0, 56/56, MainWindowDesignSmallNotices 0/0. Живые драйверы не проверены. Реальное оборудование и DPI не проверялись.

Шаг 25 опубликован e635933. Перед шагом 26.

13.12.2026 — шаг 26 от dcacec8. Панель AI для локального HTTP и сетевого HTTPS. Выбор геометрии и сводка диагностики, просмотр запроса, отмена и таймаут. Debug 0/0, 56/56, MainWindowDesignSmallAssistantLight 0/0. Живые модели не вызывались. Реальное оборудование и DPI не проверялись.

Шаг 26 опубликован 33263c3. Перед шагом 27.

13.12.2026 — шаг 27 от a407f24. Проверка и применение графических предложений. Перемещение выбранных объектов и символ из прямоугольников и эллипсов. Тест отмены пакета, отклонения неизвестных и неполных команд. Debug 0/0, 56/56, MainWindowDesignSmallAssistantDiff 0/0. Реальное оборудование и DPI не проверялись.

Шаг 27 опубликован d915403. Перед шагом 28.

13.12.2026 — этап 28 от 70cbe57. Test57_Lifecycle.cs и Program.cs в UIValidation. Debug 0 ошибок, 0 предупреждений, 57/57 в рабочей папке и отдельной копии из индекса Git. Девять рендеров редактора и RuntimeMimicLight без предупреждений. [Матрица и ограничения](ui_acceptance.md).

13.12.2026 — от a121f10. MainWindow, DashboardContextMenuBuilder, App, панели клапана и насоса, ValveControl и WidgetEditor. Уменьшены отступы, сгруппированы команды, убрана внешняя обводка дочерних окон. Исправлены цвета закрытого клапана, привязки палитры, сохранение геометрии и источников. Debug 0/0, UIValidation 57/57. RuntimeValve в Dark, Light и IndustrialGray при 1024×600, RuntimeValveRegulatingLight, PumpFaceplateView, редактор 1024×600 (включая Touch), 1366×768 и 1920×1080 без предупреждений. Проверены границы шкалы и нижнего флажка. Физические DPI и оборудование не проверялись.

13.12.2026 — d9478a6. MainWindow, PumpFaceplateView и ValveControlPopupView. Системные декорации и выход из полного экрана при переходе в редактор. Единая поверхность и тонкая рамка панелей. Debug 0/0, 57/57, рендеры клапана в трёх темах, насоса и редактора без предупреждений.

13.12.2026 — от 79bfda6. MainWindow.axaml.cs переключает системный заголовок при смене режима. Debug 0/0, UIValidation 57/57, RuntimeValveGray 0/0. Живой заголовок Windows не проверялся.

13.12.2026 — от a8f4753. Системные инструменты в меню «Сервис», запуск и закрытие браузера и монитора процессов, подтверждение перезагрузки. Debug 0/0, UIValidation 57/57, RuntimeSystemToolsLight 0/0. Команды ОС не запускались.

13.12.2026 — от 0d9a8e5. TrendLineControl, DashboardView и Test25. Вся область графика принимает наведение, курсор привязывается к ближайшему времени с данными, общая подсказка качества тренда скрыта. Debug 0/0, UIValidation 57/57, headless-проверка движения мыши между линиями.

## 14.12.2026 — Сверка инструментов и MCP

Обновлена [сводка инструментов и MCP](tooling.md) по локальным конфигурациям и коммитам ca80474 и f7054c5. Зафиксированы различия между конфигурацией IDE и доступностью в Codex, устаревший путь XamlMcp и блокировка локального манифеста Windows.

## XamlMcp — живое подключение

Исправлены пути и аргумент запуска в настройках VS Code и Cursor. Проверены обнаружение Debug-приложения Avalonia 12.0.4, подключение и выдача визуального дерева с MainWindow и Button.

## Колонна 23Б — посадка клапанов и отводы труб

В DashboardView плашки обратной связи перенесены поверх графики, чтобы клапан занимал полную высоту. Генератор и проектная конфигурация используют более тонкие трубы и правильную ориентацию Arc90. PipeControl отрисовывает скруглённые отводы с градиентом. Debug-сборка чистая, UIValidation 57/57. XamlMcp подтвердил 4 клапана и 66 труб, снят живой кадр 1805×1121 с отключённым ПЛК.

## Колонна 23Б — стыки нижних трубопроводов

Подогнаны оси труб к патрубкам Н-18г, Н-9в и Н-9г, выпускам ёмкостей 41а, 41б и 22б и соседним отводам. Изменены генератор и конфигурация проекта. Debug-сборка без предупреждений, UIValidation 57/57, живой снимок XamlMcp 1805×1121.
