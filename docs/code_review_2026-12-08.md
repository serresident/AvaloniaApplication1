# Код-ревью проекта AvaloniaApplication1 — 08.12.2026

**Статус:** все замечания ревью от 03.12.2026 и новые находки N1–N7 устранены и проверены.

**Исходный предмет:** общая оценка `main` (HEAD `1f1e494`) и незакоммиченных изменений, включая `ScadaDebugBridge`, MCP-обвес, `DashboardPanel`, контролы мнемосхемы и UIValidation.

**Метод:** статическое ревью, исправление кода, Debug/Release-сборки решения, автоматические UI-проверки, headless-рендер `MimicView`, живой запуск desktop-приложения и штатное закрытие главного окна.

---

## 1. Итоговая фактическая проверка

| Проверка | Команда / способ | Результат |
|---|---|---|
| Debug solution | `dotnet build AvaloniaApplication1.sln -c Debug --nologo -nr:false` | ✅ **0 ошибок, 0 предупреждений** |
| Release solution | `dotnet build AvaloniaApplication1.sln -c Release --nologo -nr:false` | ✅ **0 ошибок, 0 предупреждений** |
| UIValidation Debug | `dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj -c Debug --no-build` | ✅ **29/29 PASSED** |
| UIValidation Release | `dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj -c Release --no-build` | ✅ **28/28 PASSED** (Test 28 только для Debug) |
| Headless UI | `powershell -ExecutionPolicy Bypass -File scripts/render_ui.ps1 MimicView` | ✅ Рендер создан; **29/29 PASSED** |
| Визуальная инспекция | `artifacts/ui_preview.png` | ✅ Трубы, фланцы и клапаны отображаются без наложений и обрезки |
| Desktop startup | `dotnet run --project AvaloniaApplication1/AvaloniaApplication1.csproj -c Debug --no-build` | ✅ Главное окно создано и отвечает |
| Desktop shutdown | `CloseMainWindow()` + ожидание выхода | ✅ Сервисы освобождены, процесс завершился, зависания и повторный shutdown отсутствуют |
| Diff hygiene | `git diff --check` / `git diff --cached --check` | ✅ Ошибки пробелов устранены |

Файловый журнал подтверждает последовательность `Bootstrap started` → `Main window initialized` → `Shutdown started` → `Services disposed; completing shutdown` → `Desktop lifetime exited`. Оставшихся процессов `AvaloniaApplication1` после закрытия нет.

Во время живой проверки Modbus зафиксировал `SocketException 10060`: внешний ПЛК из текущего окружения не ответил. Драйвер корректно записал предупреждение и продолжил цикл переподключения; это не ошибка сборки или запуска приложения. Связь с реальным оборудованием в рамках ревью не проверялась.

> Для воспроизводимой сборки в урезанном окружении агента необходимы `ProgramFiles=C:\Program Files`, `ProgramData=C:\ProgramData`, путь к `dotnet` в `PATH` и `-nr:false`, чтобы MSBuild не переиспользовал процесс со старым окружением.

---

## 2. Закрытие находок ревью от 03.12.2026

| ID | Результат исправления | Статус |
|---|---|---|
| C1 | Test 28 изолирован `#if DEBUG`; Debug и Release solution собираются без ошибок | ✅ |
| H1 | Открытый CORS удалён; защищённые маршруты требуют `X-Debug-Token`; ответ без токена проверен как HTTP 401 | ✅ |
| H2 | `IsDesignMode` изменяется только через `Dispatcher.UIThread` с ожиданием применения | ✅ |
| H3 | `Lazy<MainViewModel>` заменён на `IConfigurationService`; `activeProject` возвращает реальный файл конфигурации | ✅ |
| H4 | MCP/REST по умолчанию используют `writeToPlc = false`; запись возможна только при явном `true` | ✅ |
| H5 | `XamlMcp.Avalonia` подключён и инициализируется только в Debug | ✅ |
| H6 | Конфликтующий `Avalonia.ReactiveUI 11.3.8` удалён; телеметрия маршалится через Avalonia Dispatcher | ✅ |
| H7 | MCP-конфиги и `setup_mcp.ps1` синхронизированы с воспроизводимым локальным обвесом; абсолютные чужие пути удалены | ✅ |
| M1 | JSON-RPC parse error `-32700`, notifications HTTP 202 без тела, согласование версии, сырой ответ и сохранение `id` в прокси | ✅ |
| M2 | `Subject<TagSnapshot>` синхронизирован через `Subject.Synchronize` | ✅ |
| M3 | Тело запроса ограничено 1 МиБ, превышение возвращает HTTP 413 | ✅ |
| M4 | Жизненный цикл слушателя и запросов управляется; stop/dispose ожидают завершение; shutdown приложения освобождает DI | ✅ |
| M5 | `ForceOverride` отклоняет неизвестный `TagId`; тест проверяет структурированную ошибку | ✅ |
| M6 | Test 28 проверяет диапазон портов и структурированные поля, имеет таймауты и освобождает ресурсы | ✅ |
| M7 | Скрипт диагностики исправлен; dump-артефакты исключены из Git | ✅ |
| L1 | Завершающие переводы строк и гигиена файлов приведены в порядок | ✅ |
| L2 | Дубликат `.vscode/mcp (1).json` удалён | ✅ |
| L3 | `Console.WriteLine` удалён из production-кода; добавлен файловый журнал | ✅ |
| L4 | `IScadaDebugBridge` вынесен в отдельный файл | ✅ |

---

## 3. Закрытие новых находок N1–N7

| ID | Результат исправления | Статус |
|---|---|---|
| N1 | `DashboardPanel` уменьшен с 2596 до 1881 строки; выделены контроллеры drag/selection/vertex/context menu. Добавлены общий `PipePointsSerializer`, кэш точек `PipeWidgetViewModel`, коалесцирование pointer move и тесты | ✅ |
| N2 | `ValveControl` кэширует геометрии, Pen/Brush и `FormattedText`; `PipeControl` использует общую кэшированную render-модель для отрисовки и hit-test | ✅ |
| N3 | Глобальный `App.Services` удалён; добавлен асинхронный shutdown с остановкой debug bridge, simulation, DataCore и `DisposeAsync` | ✅ |
| N4 | `_unifiedTagStream` синхронизирован через `Subject.Synchronize(new Subject<TagData>())` и освобождается | ✅ |
| N5 | Сгенерированные preview/tree/log/dump, копия `avanHMI/` и сырой transcript исключены из Git; ранее tracked-артефакты удалены только из индекса, локальные файлы сохранены | ✅ |
| N6 | Монолит UIValidation разделён на `Tests/Test01_*.cs … Test29_*.cs`, общий runner и test doubles; тестовые setup-блоки независимы | ✅ |
| N7 | Добавлены `IApplicationLogger` и потокобезопасный `FileApplicationLogger`; ошибки драйверов, конфигурации, фоновых задач и lifecycle сохраняются в `artifacts/logs/hmi-yyyyMMdd.log` | ✅ |

### Решение по `IHistoryService`

`IHistoryService` намеренно оставлен `Transient`: основная панель и мнемосхема имеют независимые snapshot-provider и undo/redo-стеки. Singleton объединял бы историю разных редакторов и был бы ошибкой. Рекомендация первоначального ревью заменить его на singleton отклонена после проверки фактических зависимостей.

---

## 4. Дополнительные проверки качества

* В production-проекте `AvaloniaApplication1` не осталось `Console.WriteLine`.
* Все production-вызовы `FireAndForget` получают `IApplicationLogger` и контекст операции.
* Test 29 проверяет INFO/WARN/ERROR, исключения, ежедневный файл и 20 параллельных записей.
* Запуск и завершение приложения логируются; ожидаемый `ObjectDisposedException` `HttpListener` при отмене больше не записывается как предупреждение.
* UIValidation запускается в обеих конфигурациях; итоговый состав — 29 Debug-проверок и 28 Release-проверок.

---

## 5. Итог

Блокеры Release, риски debug-моста, потоковые гонки, утечки жизненного цикла, горячие аллокации указанных контролов, монолиты и репозиторный мусор устранены. Проект собирается и запускается в подтверждённом рабочем состоянии. Новый git-коммит в рамках исправления не создавался.
