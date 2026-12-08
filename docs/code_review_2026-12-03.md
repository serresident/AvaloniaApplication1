# Код-ревью: ScadaDebugBridge, MCP-обвес и интеграционный тест (Test 28)

**Дата:** 03.12.2026  
**Предмет ревью:** staged-изменения сессий 59–60 (`git diff --cached`): `ScadaDebugBridge.cs`, `App.axaml.cs`, `UIValidation/Program.cs`, MCP-конфиги, PowerShell-скрипты, манифест инструментов, документация.  
**Метод:** чтение диффа и окружающего кода, статический анализ, сборка Debug/Release, прогон UIValidation, отдельный эксперимент по поведению DI с `Lazy<T>`.

---

## 1. Фактическая проверка

| Проверка | Команда | Результат |
|---|---|---|
| Восстановление пакетов | `dotnet restore AvaloniaApplication1.sln --force-evaluate` | ✅ OK |
| Сборка Debug | `dotnet build AvaloniaApplication1.sln -c Debug --nologo` | ✅ 0 ошибок, 0 предупреждений |
| Сборка Release | `dotnet build AvaloniaApplication1.sln -c Release --nologo` | ❌ **1 ошибка CS0234** |
| Автотесты | `dotnet run --project AvaloniaApplication1.UIValidation -c Debug --no-build` | ✅ 28/28 PASSED |
| Поведение DI (`Lazy<T>? = null`) | изолированный console-проект, `Microsoft.Extensions.DependencyInjection 10.0.8` | `Lazy: NULL` (параметр не резолвится, подставляется default) |

> Примечание по среде: самый первый `dotnet build` упал с `NETSDK1064: Package Avalonia 12.0.4 was not found`, потому что `project.assets.json` ссылался на старый путь после переноса каталога. Лечится `dotnet restore --force-evaluate`; к коду отношения не имеет, но после переноса папки restore нужно выполнять принудительно.

**Вывод:** фича функционально работает и покрыта тестом, но в текущем виде не готова к мержу: Release-сборка красная, а отладочный HTTP-мост имеет небезопасную модель доступа и два потоковых дефекта.

---

## 2. Сводка находок

| ID | Severity | Находка | Файл:строка |
|---|---|---|---|
| C1 | 🔴 Blocker | Release-сборка падает: тест использует тип, скомпилированный только в `#if DEBUG` | `AvaloniaApplication1.UIValidation/Program.cs:3578` |
| H1 | 🟠 High | HTTP-мост без аутентификации + `Access-Control-Allow-Origin: *` позволяет любому процессу/веб-странице управлять тегами и ПЛК | `ScadaDebugBridge.cs:146` |
| H2 | 🟠 High | `scada_toggle_design_mode` пишет `IsDesignMode` дважды, в том числе из HTTP-потока в обход UI-диспетчера | `ScadaDebugBridge.cs:432-436` |
| H3 | 🟠 High | `Lazy<MainViewModel>` никогда не резолвится встроенным DI → `activeProject` всегда `"default"`; плюс нарушение слоёв (сервис → ViewModel) | `ScadaDebugBridge.cs:54, 447` |
| H4 | 🟠 High | `scada_set_tag` не только делает override, но и пишет значение в реальный ПЛК (`WriteCommand` → драйвер) | `DataCoreService.cs:167-175` |
| H5 | 🟠 High | `XamlMcp.Avalonia` (preview) подключён в Release, хотя используется только под `#if DEBUG` | `AvaloniaApplication1.csproj:29` |
| H6 | 🟠 High | `Avalonia.ReactiveUI 11.3.8` собран против Avalonia 11.3.8, приложение — на Avalonia 12.0.4 | `AvaloniaApplication1.csproj:17` |
| H7 | 🟠 High | MCP-конфиги непортируемы: захардкоженный путь к `XamlMcp.Server.dll`, `setup_mcp.ps1` его не устанавливает | `.cursor/mcp.json:21`, `scripts/setup_mcp.ps1` |
| M1 | 🟡 Medium | JSON-RPC: parse error отдаётся как HTTP 500; notifications получают ответ; прокси теряет `id` и пересобирает JSON | `ScadaDebugBridge.cs:263, 376`; `scripts/scada_mcp.ps1:19, 30` |
| M2 | 🟡 Medium | `Subject<TagSnapshot>` без синхронизации: конкурентные `OnNext` из потока драйвера и HTTP-потока | `TagManagerService.cs:24, 220` |
| M3 | 🟡 Medium | Нет лимита тела запроса; `new byte[ContentLength64]` — локальный DoS / OOM | `ScadaDebugBridge.cs:379-392` |
| M4 | 🟡 Medium | Fire-and-forget обработчиков запросов; `StopAsync`/`DisposeAsync` не дожидаются цикла слушателя | `ScadaDebugBridge.cs:87, 92-119, 130` |
| M5 | 🟡 Medium | `ForceOverride` не проверяет существование тега → «успешный» ответ на опечатку в `tagId` | `TagManagerService.cs:213` |
| M6 | 🟡 Medium | Test 28: инвертированная проверка порта, хрупкие ассерты по русским подстрокам, блокирующие вызовы, нет таймаутов | `UIValidation/Program.cs:3583, 3612, 3627` |
| M7 | 🟡 Medium | `diag_memory.ps1`: переменная `$matches` перекрывает автоматическую `$Matches`; дампы не в `.gitignore` | `scripts/diag_memory.ps1:48` |
| L1 | 🔵 Low | Нет завершающего перевода строки в `App.axaml.cs` | `App.axaml.cs:96` |
| L2 | 🔵 Low | Мусорный неотслеживаемый дубликат `.vscode/mcp (1).json` | — |
| L3 | 🔵 Low | `Console.WriteLine` в сервисах (в WinExe консоли нет) | `TagManagerService.cs:221, 243` |
| L4 | 🔵 Low | Интерфейс `IScadaDebugBridge` в одном файле с реализацией | `ScadaDebugBridge.cs:18` |

---

## 3. Блокирующий дефект

### C1. Release-сборка падает (CS0234)

**Где:** `AvaloniaApplication1.UIValidation/Program.cs:3578`  
**Причина:** весь `ScadaDebugBridge.cs` обёрнут в `#if DEBUG` (строка 1), а Test 28 создаёт `ScadaDebugBridge` без условной компиляции:

```csharp
var bridge = new AvaloniaApplication1.Services.Debug.ScadaDebugBridge(testCore, testProjContext);
```

В Release тип отсутствует, и решение не собирается:

```
error CS0234: The type or namespace name 'Debug' does not exist in the namespace 'AvaloniaApplication1.Services'
```

**Почему это критично:** `docs/development_log.md` фиксирует «0 ошибок» — это верно только для Debug. Любой CI/релизный прогон по `AvaloniaApplication1.sln` красный.

**Исправление:** обернуть весь блок Test 28 в `#if DEBUG ... #endif` (вместе с `using`, если он появится), либо исключить `AvaloniaApplication1.UIValidation` из Release-конфигурации решения. Первый вариант предпочтительнее — тест остаётся рядом с кодом.

---

## 4. Высокие

### H1. Отладочный мост без аутентификации и с открытым CORS

**Где:** `ScadaDebugBridge.cs:140-155` (заголовки), маршруты `/api/tag/override`, `/api/tag/clear`, `/api/design-mode`, `/mcp`.

Слушатель поднимается на `127.0.0.1` (хорошо), но:

* аутентификации нет вообще;
* `Access-Control-Allow-Origin: *` и разрешённый preflight `OPTIONS` означают, что **любая открытая в браузере страница** может отправить `fetch` на `http://127.0.0.1:5110/api/tag/override` и прочитать ответ. Даже без чтения ответа сам запрос выполняется;
* эндпоинты меняют телеметрию (`ForceOverride`), режим редактирования и **пишут в ПЛК** (см. H4).

Для HMI/SCADA это не «теоретический» риск: стенд разработчика обычно подключён к реальному оборудованию, а в браузере параллельно открыты десятки вкладок.

**Рекомендация:**

1. Генерировать случайный токен при старте (`Guid.NewGuid().ToString("N")`), сохранять в `%TEMP%\scada_bridge.token` (права текущего пользователя) и требовать заголовок `X-Debug-Token` на всех маршрутах, кроме `/api/status`.
2. Убрать `Access-Control-Allow-Origin: *`; для локальных инструментов CORS не нужен.
3. Явно ограничить методы и добавить `Cache-Control: no-store`.

### H2. `scada_toggle_design_mode` меняет режим дважды, один раз — из HTTP-потока

**Где:** `ScadaDebugBridge.cs:426-437`

```csharp
_projectContext.IsDesignMode = enable.Value;          // HTTP-поток
Dispatcher.UIThread.Post(() =>
{
    _projectContext.IsDesignMode = enable.Value;      // UI-поток
});
```

`ProjectContextService` реализует `INotifyPropertyChanged` (`ProjectContextService.cs:24-29`), а `IsDesignMode` привязан в XAML (`MainWindow.axaml:65,70,75,135,156`, `DashboardView.axaml:65,664,938,1203`). Первое присваивание поднимает `PropertyChanged` в HTTP-потоке, и привязка обновляет `IsVisible`/свойства контролов вне UI-потока — это либо `InvalidOperationException` («Call from invalid thread»), либо неопределённое поведение. Второе присваивание избыточно и создаёт гонку.

Обратите внимание: REST-эндпоинт `/api/design-mode` (`ScadaDebugBridge.cs:224-227`) делает правильно — только `Post`. MCP-инструмент — нет. Тест проходит лишь потому, что проверяет `IsDesignMode` сразу после вызова (`Program.cs:3643`), т.е. опирается на «неправильное» синхронное присваивание.

**Исправление:**

```csharp
if (Dispatcher.UIThread.CheckAccess())
    _projectContext.IsDesignMode = enable.Value;
else
    await Dispatcher.UIThread.InvokeAsync(() => _projectContext.IsDesignMode = enable.Value);
```

(`ExecuteTool` придётся сделать async и дождаться его в `HandleMcpJsonRpcAsync`.) Тест после этого должен либо выполняться на UI-потоке, либо вызывать `Dispatcher.UIThread.RunJobs()` перед проверкой.

### H3. `Lazy<MainViewModel>` не резолвится → `activeProject` всегда `"default"`

**Где:** `ScadaDebugBridge.cs:54` (параметр), `:447` (использование).

```csharp
public ScadaDebugBridge(IDataCoreService dataCore, IProjectContextService projectContext,
                        Lazy<MainViewModel>? mainVm = null) { ... }
...
string? activeProject = _mainVm?.Value?.CurrentProjectName;
```

Встроенный контейнер `Microsoft.Extensions.DependencyInjection` **не умеет** резолвить `Lazy<T>` и `Func<T>`. Параметр необязательный, поэтому контейнер молча подставляет `null` — это подтверждено экспериментом (`Lazy: NULL`). Следовательно:

* `scada_get_status` всегда возвращает `activeProject: "default"`;
* ветка кода с `_mainVm` мертва.

Дополнительно это нарушение слоёв: сервис из `Services` зависит от `ViewModels.Windows.Common.MainViewModel` (Presentation), что противоречит правилу зависимостей из `AGENTS.md`. При этом `MainViewModel.CurrentProjectName` сам является производным от `IConfigurationService.CurrentFilePath` (`MainViewModel.cs:514`).

**Исправление:** убрать `Lazy<MainViewModel>` и внедрить `IConfigurationService`:

```csharp
string? activeProject = _configurationService.CurrentFilePath is { Length: > 0 } p
    ? Path.GetFileName(p)
    : null;
```

Это одновременно чинит баг, убирает зависимость Presentation → Service и не требует хаков с DI.

### H4. `scada_set_tag` пишет в реальный ПЛК

**Где:** `ScadaDebugBridge.cs:414` → `DataCoreService.ForceOverride` (`DataCoreService.cs:167-175`) → `WriteCommand` (`DataCoreService.cs:138-149`) → `driver.WriteAsync(...)`.

Инструмент описан как «для тестирования мнемосхемы», но фактически отправляет команду в Modbus/MQTT-драйвер. В SCADA-контексте это эквивалентно операторскому воздействию на оборудование, выполненному AI-агентом без подтверждения.

**Рекомендация:** разделить «локальный override для UI» и «запись в ПЛК»:

* по умолчанию `ForceOverride` из моста не должен вызывать `WriteCommand`;
* добавить в аргументы `writeToPlc: false` (по умолчанию) и требовать явного `true`;
* в описании инструмента явно указать, что это воздействие на оборудование.

### H5. `XamlMcp.Avalonia` (preview) попадает в Release

**Где:** `AvaloniaApplication1.csproj:29` — `<PackageReference Include="XamlMcp.Avalonia" ... />` без условия; в `Program.cs` вызов `AttachXamlMcp()` закрыт `#if DEBUG`.

В Release-сборку попадает preview-пакет и его транзитивные зависимости, недоступные по коду. Это лишний вес, расширение поверхности атаки и риск конфликтов версий.

**Исправление:**

```xml
<PackageReference Include="XamlMcp.Avalonia" Version="1.0.0-preview.3"
                  Condition="'$(Configuration)' == 'Debug'" />
```

### H6. Рассинхрон версий Avalonia и Avalonia.ReactiveUI

**Где:** `AvaloniaApplication1.csproj:15-17`

`Avalonia.ReactiveUI 11.3.8` по nuspec зависит от `Avalonia 11.3.8`, а приложение использует `Avalonia 12.0.4`. NuGet поднимет версию Avalonia до 12.0.4, но сборка `Avalonia.ReactiveUI` скомпилирована против 11.x. Любой затронутый внутренний API (`AvaloniaScheduler`, `UseReactiveUI`) даст `MissingMethodException`/`TypeLoadException` в рантайме — при этом компилятор промолчит.

Сейчас от ReactiveUI нужен только `RxApp.MainThreadScheduler` в двух VM (`HeatExchangerWidgetViewModel.cs:48`, `ReactorWidgetViewModel.cs:71`).

**Рекомендация:** либо обновить пакет до версии, соответствующей Avalonia 12, либо убрать зависимость и заменить `ObserveOn(RxApp.MainThreadScheduler)` на `Dispatcher.UIThread.Post(...)` (как сделано в остальных виджетах). Второй путь уменьшает связность и снимает риск.

### H7. MCP-обвес непортируем, хотя заявлен как portable harness

**Где:** `.cursor/mcp.json:19-22`, `.vscode/mcp.json` (server `xamlmcp`), `scripts/setup_mcp.ps1`.

* В `.cursor/mcp.json` захардкожен пользовательский путь `C:/Users/erch/.gemini/tools/xamlmcp/XamlMcp.Server.dll` — на другой машине сервер не запустится.
* `setup_mcp.ps1` восстанавливает только `dotnet tool`-манифест и проверяет наличие .NET 10; `XamlMcp.Server.dll` он не устанавливает и не проверяет, хотя в конце печатает «Все компоненты MCP готовы к работе».
* `AGENTS.md` описывает запуск XamlMcp как `$env:XAML_MCP=1; dotnet run` (in-process), что не соответствует запуску отдельного `XamlMcp.Server.dll` из конфигов.

**Рекомендация:** либо добавить в `setup_mcp.ps1` установку/проверку `XamlMcp.Server.dll` и генерировать путь в конфиг, либо убрать сервер `xamlmcp` из конфигов до появления воспроизводимого способа установки. В `.cursor/mcp.json` использовать `${env:USERPROFILE}` (если поддерживается) или документированный placeholder.

---

## 5. Средние

### M1. Соответствие JSON-RPC/MCP

* `HandleMcpJsonRpcAsync` (`ScadaDebugBridge.cs:263`) вызывает `JsonNode.Parse(body)`; `JsonException` уходит в общий `catch` (`:242`) и клиент получает **HTTP 500** вместо JSON-RPC `-32700 Parse error`.
* Уведомления MCP (`notifications/initialized` и др.) не имеют `id`, но мост отвечает на них `-32601` с `id: null` (`:376`). По спецификации на notification ответа быть не должно; некоторые клиенты считают такой ответ ошибкой протокола.
* `initialize` игнорирует `protocolVersion` клиента и всегда отвечает `2024-11-05` (`:272`); современные клиенты ожидают согласования версии.
* В прокси `scripts/scada_mcp.ps1:18-19` ответ проходит через `Invoke-RestMethod` → `ConvertTo-Json -Depth 10`. Это пересобирает JSON: меняет представление чисел, сворачивает/разворачивает массивы, обрезает глубину. Нужно писать сырой `Content`.
* В ошибке прокси (`:30`) всегда `id = $null`; клиент не сопоставит ответ с запросом. Нужно извлечь `id` из `$line`.

**Исправление прокси:**

```powershell
$resp = Invoke-WebRequest -Uri $EndpointUrl -Method Post -Body $line `
    -ContentType "application/json" -TimeoutSec 5
$stdout.WriteLine($resp.Content)
```

и для ошибки — `$reqId = ($line | ConvertFrom-Json -ErrorAction SilentlyContinue).id`.

### M2. `Subject<TagSnapshot>` без синхронизации

**Где:** `TagManagerService.cs:24`.

`Subject<T>` не потокобезопасен. После появления моста `OnNext` вызывается как минимум из двух источников: поток драйвера (`UpdateTagValue`) и HTTP-поток (`ForceOverride`). Конкурентный вызов может повредить список наблюдателей (потеря/дубли подписчиков, исключения).

**Исправление:** `private readonly ISubject<TagSnapshot> _snapshotSubject = Subject.Synchronize(new Subject<TagSnapshot>());` либо `lock` вокруг `OnNext`. Дополнительно стоит маршалить override в UI-поток (см. H2) — это снимет и эту гонку для моста.

### M3. Нет лимита тела запроса

**Где:** `ScadaDebugBridge.cs:379-392`.

```csharp
long len = req.ContentLength64;
byte[] buffer = new byte[len];
```

Локальный процесс может отправить `Content-Length` в гигабайты и уронить приложение по OOM. Нужен предел (например, 1 МиБ) с ответом `413`, а чтение — через поток с ограничением, а не `new byte[len]`.

Дополнительно: при chunked-запросе без `Content-Length` (`-1`) метод вернёт пустую строку, и клиент получит невнятную ошибку парсинга.

### M4. Жизненный цикл слушателя

**Где:** `ScadaDebugBridge.cs:61-138`.

* `StartAsync` проверяет `IsRunning` и запускает слушатель без блокировки — два параллельных вызова поднимут два слушателя (для debug-инструмента маловероятно, но защита стоит одной блокировки).
* `_ = ProcessRequestAsync(context, ct)` (`:130`) — fire-and-forget. Если запись ответа упадёт после отправки заголовков, исключение останется необработанным; `res.Close()` в `finally` тоже может бросить.
* `StopAsync` (`:92`) отменяет токен и закрывает слушатель, но не дожидается `_listenerLoop`; `DisposeAsync` (`:115`) возвращает завершённый `ValueTask`, хотя интерфейс предполагает асинхронное освобождение.
* При выходе приложения мост не останавливается: `ServiceProvider` в `App.axaml.cs` не диспозится, `ShutdownRequested` не обрабатывается. Процесс всё равно завершится, но корректное закрытие `HttpListener` — хорошая практика (особенно при повторных запусках из IDE).

### M5. `ForceOverride` не проверяет существование тега

**Где:** `TagManagerService.cs:213-222`.

Для неизвестного `tagId` создаётся override и снимок, `DataCoreService.ForceOverride` (`:170-174`) не находит определение тега и молча пропускает запись. В результате `scada_set_tag` с опечаткой отвечает «успешно переопределен», хотя тега нет. Нужна проверка `GetTagDefinition(tagId) != null` и внятная ошибка.

### M6. Качество Test 28

**Где:** `UIValidation/Program.cs:3578-3650`.

* `:3583` — `bridge.Port < 5120` не может быть истинным: `Port` инициализирован 5120 и только растёт при конфликте. Проверка ничего не проверяет; корректно `bridge.Port < 5120 || bridge.Port > 5124`.
* `:3612`, `:3627` — ассерты по русским подстрокам («успешно переопределен», «снято») хрупкие: любая правка текста ломает тест. Лучше вернуть структурированный результат (JSON с `success`/`tagId`) и проверять поля.
* `:3582, 3590, 3597, 3608, 3623, 3638, 3648` — `.GetAwaiter().GetResult()`; правило проекта запрещает блокирующие вызовы. Для консольного теста допустимо, но лучше сделать метод `async Task` и `await`.
* Нет `HttpClient.Timeout` — зависший мост повесит весь прогон.
* `JsonDocument` (`:3591, 3599, 3610, 3625`) не диспозится; `testCore` (`MockDataCoreService : IDisposable`) не диспозится.
* Фиксированный порт 5120: параллельные прогоны конфликтуют (ретрай спасает, но проверка порта сломана — см. выше).

### M7. `diag_memory.ps1`

* `:48` — `$matches` перекрывает автоматическую переменную `$Matches` (PowerShell нечувствителен к регистру). Работает, но это классическая ловушка; переименовать в `$hits`.
* Манифест `.config/dotnet-tools.json` фиксирует инструменты `10.0.750501` с `"rollForward": false`, а приложение — `net8.0`. На машине без .NET 10 Runtime `dotnet tool run dotnet-gcdump` упадёт; `setup_mcp.ps1` только предупреждает. Стоит либо разрешить `rollForward`, либо сделать проверку блокирующей.
* `artifacts/dumps/` не добавлен в `.gitignore`; `*.gcdump`/`*.dmp` могут случайно попасть в коммит (сотни мегабайт). Добавить:

```gitignore
artifacts/dumps/
*.gcdump
*.dmp
```

---

## 6. Мелочи

* `App.axaml.cs` — нет завершающего перевода строки (файл заканчивается `}` без `\n`).
* `.vscode/mcp (1).json` — неотслеживаемый дубликат-огрызок (только `avalonia-docs`). Удалить.
* `TagManagerService` пишет в `Console.WriteLine` (`:221, 243`) — в `WinExe` консоли нет, сообщения теряются; использовать `Debug.WriteLine`/`ILogger` и не форматировать строку на горячем пути.
* `IScadaDebugBridge` объявлен в `ScadaDebugBridge.cs` (`:18`) — по конвенции проекта интерфейсы лежат отдельно (`I*Service.cs`).
* `GetStatusPayload` дергает `TagManager.AllTags` (`TagManagerService.cs:30`), который каждый раз делает `ToList().AsReadOnly()`; для debug-эндпоинта терпимо, но при частом опросе — лишние аллокации.
* `JsonSerializerOptions.WriteIndented = true` для HTTP-ответов — лишние байты; для отладки удобно, для MCP-прокси не нужно.
* `AvaloniaApplication1.csproj:20-23`: `IncludeAssets`/`PrivateAssets` с условием внутри элемента выглядит нестандартно; надёжнее условие на весь `PackageReference`.
* `docs/development_log.md` фиксирует «0 ошибок» без указания конфигурации — фактически верно только для Debug (см. C1). Стоит явно писать `-c Debug` и добавить проверку Release в чек-лист.

---

## 7. Что сделано хорошо

* Мост изолирован `#if DEBUG` и не попадает в релизный код (кроме тестовой сборки — C1).
* Покрытие Test 28 реальное: старт, REST, MCP `tools/list`, `set/clear override`, смена режима — 28/28 проходят.
* Понятные описания MCP-инструментов и inputSchema, аккуратные асинхронные обработчики, `CancellationToken` в цикле слушателя.
* Диагностический обвес (binlog-mcp, gcdump, sharplens) и манифест инструментов — полезная и воспроизводимая идея.
* Обработка занятого порта с ретраем и корректный `finally`/`Close` в обработчике запроса.

---

## 8. План исправлений (по приоритету)

**P0 — до мержа**

1. C1: обернуть Test 28 в `#if DEBUG`; проверить `dotnet build -c Release`.
2. H2: убрать прямое присваивание `IsDesignMode`, использовать `CheckAccess`/`InvokeAsync`; поправить тест.
3. H1: убрать `Access-Control-Allow-Origin: *`, добавить токен.
4. H4: по умолчанию не писать в ПЛК из `scada_set_tag`.

**P1 — в ближайший спринт**

5. H3: заменить `Lazy<MainViewModel>` на `IConfigurationService`.
6. H5: условие Debug для `XamlMcp.Avalonia`.
7. H6: обновить/убрать `Avalonia.ReactiveUI`.
8. H7: починить портируемость MCP-конфигов и `setup_mcp.ps1`.

**P2 — технический долг**

9. M1: корректные JSON-RPC ошибки, notifications, сырой прокси.
10. M2: `Subject.Synchronize`.
11. M3: лимит тела запроса.
12. M4: жизненный цикл слушателя и остановка при выходе.
13. M5–M7: валидация тега, усиление теста, скрипты и `.gitignore`.


---

## 9. Закрытие находок — 08.12.2026

Все находки C1, H1–H7, M1–M7 и L1–L4 устранены. Подробное соответствие «находка → исправление» приведено в `docs/code_review_2026-12-08.md`.

Итоговая проверка:

* Debug solution — **0 ошибок, 0 предупреждений**;
* Release solution — **0 ошибок, 0 предупреждений**;
* UIValidation Debug — **29/29 PASSED**;
* UIValidation Release — **28/28 PASSED**;
* живой `dotnet run` — главное окно создано и отвечает;
* штатное закрытие — сервисы и DI освобождены, процесс завершился без зависания.

Настоящий документ сохраняет исходные условия и рассуждения ревью от 03.12.2026; приведённые выше в нём номера строк относятся к исходной ревизии, а не к исправленному коду.
