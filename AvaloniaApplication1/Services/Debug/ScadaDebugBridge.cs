#if DEBUG
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using AvaloniaApplication1.Models;

namespace AvaloniaApplication1.Services.Debug
{
    /// <summary>
    /// Внутрипроцессный мост отладки (In-App SCADA Debug Bridge & MCP Endpoint).
    /// Предоставляет JSON-RPC 2.0 эндпоинт Model Context Protocol (/mcp) и легковесный REST API (/api/*)
    /// для прямого взаимодействия AI-агентов с тегами, симуляцией, режимами и авариями SCADA.
    /// Компилируется строго в #if DEBUG и не влияет на релизную сборку.
    /// </summary>
    public sealed class ScadaDebugBridge : IScadaDebugBridge
    {
        private readonly IDataCoreService _dataCore;
        private readonly IProjectContextService _projectContext;
        private readonly IConfigurationService _configurationService;
        private readonly IApplicationLogger? _logger;
        private HttpListener? _listener;
        private CancellationTokenSource? _cts;
        private Task? _listenerLoop;
        private readonly SemaphoreSlim _lifecycleGate = new(1, 1);
        private readonly ConcurrentDictionary<int, Task> _inFlightRequests = new();
        private int _nextRequestId;
        private bool _disposed;
        private readonly DateTime _startTime = DateTime.UtcNow;
        private const string TokenHeader = "X-Debug-Token";
        private const string TokenFileName = "scada_bridge.token";
        private const int MaxRequestBodyBytes = 1024 * 1024;
        private const string McpProtocolVersion = "2025-06-18";
        private static readonly string[] SupportedMcpVersions = { "2024-11-05", "2025-03-26", McpProtocolVersion };
        private readonly string _debugToken = Guid.NewGuid().ToString("N");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public bool IsRunning => _listener?.IsListening ?? false;
        public int Port { get; private set; } = 5110;

        public ScadaDebugBridge(
            IDataCoreService dataCore,
            IProjectContextService projectContext,
            IConfigurationService configurationService,
            IApplicationLogger? logger = null)
        {
            _dataCore = dataCore ?? throw new ArgumentNullException(nameof(dataCore));
            _projectContext = projectContext ?? throw new ArgumentNullException(nameof(projectContext));
            _configurationService = configurationService ?? throw new ArgumentNullException(nameof(configurationService));
            _logger = logger;
        }

        public async Task StartAsync(int preferredPort = 5110)
        {
            await _lifecycleGate.WaitAsync();
            try
            {
                if (_disposed) throw new ObjectDisposedException(nameof(ScadaDebugBridge));
                if (IsRunning) return;

                File.WriteAllText(Path.Combine(Path.GetTempPath(), TokenFileName), _debugToken);

                int port = preferredPort;
                const int maxRetries = 5;
                for (int i = 0; i < maxRetries; i++)
                {
                    HttpListener? candidate = null;
                    try
                    {
                        candidate = new HttpListener();
                        candidate.Prefixes.Add($"http://127.0.0.1:{port}/");
                        candidate.Start();
                        _listener = candidate;
                        Port = port;
                        break;
                    }
                    catch (HttpListenerException)
                    {
                        candidate?.Close();
                        port++;
                        if (i == maxRetries - 1) throw;
                    }
                }

                var cts = new CancellationTokenSource();
                _cts = cts;
                _listenerLoop = Task.Run(() => ListenAsync(cts.Token));
                _logger?.Information("ScadaDebugBridge", $"Active on http://127.0.0.1:{Port}/ (MCP endpoint: /mcp)");
            }
            finally
            {
                _lifecycleGate.Release();
            }
        }

        public async Task StopAsync()
        {
            await _lifecycleGate.WaitAsync();
            try
            {
                var listener = _listener;
                var listenerLoop = _listenerLoop;
                var cts = _cts;
                if (listener == null && listenerLoop == null) return;

                try
                {
                    cts?.Cancel();
                    if (listener?.IsListening == true) listener.Stop();
                    listener?.Close();
                }
                catch (Exception ex)
                {
                    _logger?.Warning("ScadaDebugBridge", "Listener shutdown warning.", ex);
                }

                if (listenerLoop != null)
                {
                    await Task.WhenAny(listenerLoop, Task.Delay(1000));
                }

                var pendingRequests = _inFlightRequests.Values.ToArray();
                if (pendingRequests.Length > 0)
                {
                    await Task.WhenAny(Task.WhenAll(pendingRequests), Task.Delay(2000));
                }

                _listener = null;
                _listenerLoop = null;
                _cts = null;
                cts?.Dispose();
            }
            finally
            {
                _lifecycleGate.Release();
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed) return;
            _disposed = true;
            await StopAsync();
            _lifecycleGate.Dispose();
        }

        private async Task ListenAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var listener = _listener;
                    if (listener == null || !listener.IsListening) break;
                    var context = await listener.GetContextAsync().ConfigureAwait(false);
                    TrackRequest(ProcessRequestAsync(context, ct));
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    break;
                }
                catch (HttpListenerException) when (ct.IsCancellationRequested)
                {
                    break;
                }
                catch (ObjectDisposedException) when (ct.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger?.Warning("ScadaDebugBridge", "Accept warning.", ex);
                    if (ct.IsCancellationRequested) break;
                }
            }
        }

        private void TrackRequest(Task request)
        {
            int id = Interlocked.Increment(ref _nextRequestId);
            _inFlightRequests[id] = request;
            _ = request.ContinueWith(
                completed =>
                {
                    _inFlightRequests.TryRemove(id, out _);
                    if (completed.IsFaulted)
                    {
                        _logger?.Warning("ScadaDebugBridge", "Request warning.", completed.Exception?.GetBaseException());
                    }
                },
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
        }

        private async Task ProcessRequestAsync(HttpListenerContext ctx, CancellationToken ct)
        {
            var req = ctx.Request;
            var res = ctx.Response;

            res.Headers.Add("Cache-Control", "no-store");

            if (req.HttpMethod == "OPTIONS")
            {
                res.StatusCode = 200;
                res.Close();
                return;
            }

            string path = req.Url?.AbsolutePath.TrimEnd('/') ?? "";
            try
            {
                bool isPublicStatus = path.Equals("/api/status", StringComparison.OrdinalIgnoreCase) && req.HttpMethod == "GET";
                if (!isPublicStatus && !IsAuthorized(req))
                {
                    res.StatusCode = 401;
                    await WriteJsonAsync(res, new { error = $"Missing or invalid {TokenHeader} header" });
                    return;
                }

                if (path.Equals("/mcp", StringComparison.OrdinalIgnoreCase))
                {
                    await HandleMcpJsonRpcAsync(req, res, ct);
                    return;
                }

                if (path.Equals("/api/status", StringComparison.OrdinalIgnoreCase) && req.HttpMethod == "GET")
                {
                    await WriteJsonAsync(res, GetStatusPayload());
                    return;
                }

                if (path.Equals("/api/tags", StringComparison.OrdinalIgnoreCase) && req.HttpMethod == "GET")
                {
                    await WriteJsonAsync(res, GetTagsPayload());
                    return;
                }

                if (path.Equals("/api/tag/override", StringComparison.OrdinalIgnoreCase) && req.HttpMethod == "POST")
                {
                    string body = await ReadRequestBodyAsync(req, ct);
                    var node = JsonNode.Parse(body);
                    string? tagId = node?["tagId"]?.ToString();
                    var valNode = node?["value"];
                    object? parsedVal = ExtractValue(valNode);
                    bool writeToPlc = node?["writeToPlc"]?.GetValue<bool>() ?? false;

                    if (!string.IsNullOrEmpty(tagId) && parsedVal != null)
                    {
                        if (_dataCore.TagManager.GetTagDefinition(tagId) == null)
                        {
                            res.StatusCode = 404;
                            await WriteJsonAsync(res, new { success = false, error = $"Tag '{tagId}' is not registered" });
                        }
                        else
                        {
                            _dataCore.ForceOverride(tagId, parsedVal, writeToPlc);
                            await WriteJsonAsync(res, new { success = true, tagId, value = parsedVal, writeToPlc });
                        }
                    }
                    else
                    {
                        res.StatusCode = 400;
                        await WriteJsonAsync(res, new { success = false, error = "tagId and value are required" });
                    }
                    return;
                }

                if (path.Equals("/api/tag/clear", StringComparison.OrdinalIgnoreCase) && req.HttpMethod == "POST")
                {
                    string body = await ReadRequestBodyAsync(req, ct);
                    var node = JsonNode.Parse(body);
                    string? tagId = node?["tagId"]?.ToString();
                    if (!string.IsNullOrEmpty(tagId))
                    {
                        if (_dataCore.TagManager.GetTagDefinition(tagId) == null)
                        {
                            res.StatusCode = 404;
                            await WriteJsonAsync(res, new { success = false, error = $"Tag '{tagId}' is not registered" });
                        }
                        else
                        {
                            _dataCore.ClearOverride(tagId);
                            await WriteJsonAsync(res, new { success = true, tagId });
                        }
                    }
                    else
                    {
                        res.StatusCode = 400;
                        await WriteJsonAsync(res, new { success = false, error = "tagId is required" });
                    }
                    return;
                }

                if (path.Equals("/api/design-mode", StringComparison.OrdinalIgnoreCase) && req.HttpMethod == "POST")
                {
                    string body = await ReadRequestBodyAsync(req, ct);
                    var node = JsonNode.Parse(body);
                    bool? enable = node?["enable"]?.GetValue<bool>();
                    if (enable.HasValue)
                    {
                        await SetDesignModeAsync(enable.Value);
                        await WriteJsonAsync(res, new { success = true, isDesignMode = enable.Value });
                    }
                    else
                    {
                        res.StatusCode = 400;
                        await WriteJsonAsync(res, new { success = false, error = "enable boolean is required" });
                    }
                    return;
                }

                // Default 404
                res.StatusCode = 404;
                await WriteJsonAsync(res, new { error = "Not found", endpoints = new[] { "/mcp", "/api/status", "/api/tags", "/api/tag/override", "/api/tag/clear", "/api/design-mode" } });
            }
            catch (RequestBodyTooLargeException)
            {
                res.StatusCode = 413;
                await WriteJsonAsync(res, new { error = $"Request body exceeds {MaxRequestBodyBytes} bytes" });
            }
            catch (JsonException ex)
            {
                res.StatusCode = 400;
                await WriteJsonAsync(res, new { error = $"Invalid JSON: {ex.Message}" });
            }
            catch (Exception ex)
            {
                try
                {
                    res.StatusCode = 500;
                    await WriteJsonAsync(res, new { error = ex.Message });
                }
                catch (Exception writeException)
                {
                    _logger?.Warning("ScadaDebugBridge", "Response warning.", writeException);
                }
            }
            finally
            {
                try
                {
                    res.Close();
                }
                catch (Exception ex)
                {
                    _logger?.Warning("ScadaDebugBridge", "Response close warning.", ex);
                }
            }
        }

        private bool IsAuthorized(HttpListenerRequest req)
        {
            string? providedToken = req.Headers[TokenHeader];
            return !string.IsNullOrEmpty(providedToken) &&
                   string.Equals(providedToken, _debugToken, StringComparison.Ordinal);
        }

        private async Task HandleMcpJsonRpcAsync(HttpListenerRequest req, HttpListenerResponse res, CancellationToken ct)
        {
            if (req.HttpMethod != "POST")
            {
                res.StatusCode = 405;
                await WriteJsonAsync(res, new { error = "MCP endpoint expects POST" });
                return;
            }

            string body = await ReadRequestBodyAsync(req, ct);
            JsonNode? root;
            try
            {
                root = JsonNode.Parse(body);
            }
            catch (JsonException ex)
            {
                await WriteJsonRpcErrorAsync(res, null, -32700, $"Parse error: {ex.Message}");
                return;
            }

            if (root is not JsonObject)
            {
                await WriteJsonRpcErrorAsync(res, null, -32600, "Invalid Request: JSON-RPC object expected");
                return;
            }

            string? method = root["method"]?.ToString();
            var id = root["id"];
            bool isNotification = id == null;

            // JSON-RPC notifications never receive a response. State-changing tool calls
            // are still executed below, but their result is discarded.
            if (isNotification && method != "tools/call")
            {
                res.StatusCode = 202;
                res.ContentLength64 = 0;
                return;
            }

            if (method == "initialize")
            {
                string requestedVersion = root["params"]?["protocolVersion"]?.ToString() ?? McpProtocolVersion;
                string negotiatedVersion = SupportedMcpVersions.Contains(requestedVersion, StringComparer.Ordinal)
                    ? requestedVersion
                    : McpProtocolVersion;
                var initResult = new
                {
                    protocolVersion = negotiatedVersion,
                    serverInfo = new
                    {
                        name = "scada-debug-bridge",
                        version = "1.0.0"
                    },
                    capabilities = new
                    {
                        tools = new { listChanged = false }
                    }
                };
                await WriteJsonRpcResultAsync(res, id, initResult);
                return;
            }

            if (method == "tools/list")
            {
                var tools = new object[]
                {
                    new
                    {
                        name = "scada_get_status",
                        description = "Получить текущее состояние SCADA приложения: время работы, режим Design Mode, активный проект и количество тегов.",
                        inputSchema = new { type = "object", properties = new { } }
                    },
                    new
                    {
                        name = "scada_get_tags",
                        description = "Получить список зарегистрированных тегов SCADA, их текущие значения, статус качества (Good/Bad) и наличие ручного переопределения (Override).",
                        inputSchema = new
                        {
                            type = "object",
                            properties = new
                            {
                                filter = new { type = "string", description = "Опциональный фильтр по имени или идентификатору тега." }
                            }
                        }
                    },
                    new
                    {
                        name = "scada_set_tag",
                        description = "Принудительно установить (Force Override) значение технологического тега в DataCoreService для тестирования мнемосхемы, уставок, аварий или отклика виджетов. По умолчанию изменение выполняется только локально, без записи в ПЛК; реальное воздействие на оборудование требует явного writeToPlc=true.",
                        inputSchema = new
                        {
                            type = "object",
                            required = new[] { "tagId", "value" },
                            properties = new
                            {
                                tagId = new { type = "string", description = "Уникальный идентификатор тега (например: tag_t1, tag_l1, tag_plc1_40001)." },
                                value = new { description = "Устанавливаемое значение (число, строка или булево значение)." },
                                writeToPlc = new { type = "boolean", @default = false, description = "false (по умолчанию) — только локальный Override; true — также отправить команду записи в ПЛК и воздействовать на оборудование." }
                            }
                        }
                    },
                    new
                    {
                        name = "scada_clear_override",
                        description = "Снять ручное переопределение с тега и вернуть его в штатный режим сетевого опроса.",
                        inputSchema = new
                        {
                            type = "object",
                            required = new[] { "tagId" },
                            properties = new
                            {
                                tagId = new { type = "string", description = "Идентификатор тега для снятия переопределения." }
                            }
                        }
                    },
                    new
                    {
                        name = "scada_toggle_design_mode",
                        description = "Переключить режим работы HMI: Design Mode (редактирование схемы, перемещение виджетов) или Runtime Mode (исполнение и операторский интерфейс).",
                        inputSchema = new
                        {
                            type = "object",
                            required = new[] { "enable" },
                            properties = new
                            {
                                enable = new { type = "boolean", description = "true — включить режим редактирования, false — перейти в рантайм." }
                            }
                        }
                    }
                };
                await WriteJsonRpcResultAsync(res, id, new { tools });
                return;
            }

            if (method == "tools/call")
            {
                string? toolName = root?["params"]?["name"]?.ToString();
                var args = root?["params"]?["arguments"];

                var execution = await ExecuteToolAsync(toolName, args);
                if (isNotification)
                {
                    res.StatusCode = 202;
                    res.ContentLength64 = 0;
                    return;
                }

                var callResult = new
                {
                    content = new[]
                    {
                        new { type = "text", text = execution.Text }
                    },
                    isError = execution.IsError,
                    structuredContent = execution.StructuredContent
                };
                await WriteJsonRpcResultAsync(res, id, callResult);
                return;
            }

            // Default unknown method
            await WriteJsonRpcErrorAsync(res, id, -32601, $"Method '{method}' not found");
        }

        private static async Task<string> ReadRequestBodyAsync(HttpListenerRequest req, CancellationToken ct)
        {
            long declaredLength = req.ContentLength64;
            if (declaredLength > MaxRequestBodyBytes)
                throw new RequestBodyTooLargeException();
            if (declaredLength == 0)
                return string.Empty;

            int initialCapacity = declaredLength > 0
                ? (int)Math.Min(declaredLength, 81920)
                : 4096;
            using var body = new MemoryStream(initialCapacity);
            byte[] buffer = new byte[81920];

            while (true)
            {
                int read = await req.InputStream.ReadAsync(buffer.AsMemory(0, buffer.Length), ct);
                if (read == 0) break;
                if (body.Length + read > MaxRequestBodyBytes)
                    throw new RequestBodyTooLargeException();
                await body.WriteAsync(buffer.AsMemory(0, read), ct);
            }

            return (req.ContentEncoding ?? Encoding.UTF8).GetString(body.ToArray());
        }

        private sealed class RequestBodyTooLargeException : Exception
        {
        }

        private async Task<ToolExecutionResult> ExecuteToolAsync(string? toolName, JsonNode? args)
        {
            switch (toolName)
            {
                case "scada_get_status":
                    var status = GetStatusPayload();
                    return ToolExecutionResult.Success(JsonSerializer.Serialize(status, JsonOptions), status);

                case "scada_get_tags":
                    string? filter = args?["filter"]?.ToString();
                    var tags = GetTagsPayload(filter);
                    return ToolExecutionResult.Success(JsonSerializer.Serialize(tags, JsonOptions), tags);

                case "scada_set_tag":
                    string? tagId = args?["tagId"]?.ToString();
                    var valNode = args?["value"];
                    object? parsedVal = ExtractValue(valNode);
                    if (string.IsNullOrEmpty(tagId) || parsedVal == null)
                    {
                        return ToolExecutionResult.Error("Ошибка: tagId и value обязательны.", "tagId and value are required");
                    }
                    if (_dataCore.TagManager.GetTagDefinition(tagId) == null)
                    {
                        return ToolExecutionResult.Error($"Ошибка: тег '{tagId}' не зарегистрирован.", $"Tag '{tagId}' is not registered");
                    }
                    bool writeToPlc = args?["writeToPlc"]?.GetValue<bool>() ?? false;
                    _dataCore.ForceOverride(tagId, parsedVal, writeToPlc);
                    var setData = new { success = true, tagId, value = parsedVal, quality = "Good", isOverridden = true, writeToPlc };
                    return ToolExecutionResult.Success($"Тег '{tagId}' успешно переопределен на значение '{parsedVal}'.", setData);

                case "scada_clear_override":
                    string? clrTagId = args?["tagId"]?.ToString();
                    if (string.IsNullOrEmpty(clrTagId))
                    {
                        return ToolExecutionResult.Error("Ошибка: tagId обязателен.", "tagId is required");
                    }
                    if (_dataCore.TagManager.GetTagDefinition(clrTagId) == null)
                    {
                        return ToolExecutionResult.Error($"Ошибка: тег '{clrTagId}' не зарегистрирован.", $"Tag '{clrTagId}' is not registered");
                    }
                    _dataCore.ClearOverride(clrTagId);
                    var clearData = new { success = true, tagId = clrTagId, isOverridden = false };
                    return ToolExecutionResult.Success($"Переопределение с тега '{clrTagId}' снято.", clearData);

                case "scada_toggle_design_mode":
                    bool? enable = args?["enable"]?.GetValue<bool>();
                    if (!enable.HasValue)
                    {
                        return ToolExecutionResult.Error("Ошибка: параметр enable (bool) обязателен.", "enable boolean is required");
                    }
                    await SetDesignModeAsync(enable.Value);
                    var modeData = new { success = true, isDesignMode = enable.Value };
                    return ToolExecutionResult.Success($"Режим редактирования (IsDesignMode) установлен в: {enable.Value}.", modeData);

                default:
                    return ToolExecutionResult.Error($"Неизвестный инструмент: {toolName}", $"Unknown tool: {toolName}");
            }
        }

        private sealed record ToolExecutionResult(string Text, bool IsError, object? StructuredContent)
        {
            public static ToolExecutionResult Success(string text, object data) =>
                new(text, false, data);

            public static ToolExecutionResult Error(string text, string error) =>
                new(text, true, new { success = false, error });
        }

        private async Task SetDesignModeAsync(bool enable)
        {
            if (Dispatcher.UIThread.CheckAccess())
            {
                _projectContext.IsDesignMode = enable;
            }
            else
            {
                await Dispatcher.UIThread.InvokeAsync(() => _projectContext.IsDesignMode = enable);
            }
        }

        private object GetStatusPayload()
        {
            var uptime = DateTime.UtcNow - _startTime;
            string? activeProject = _configurationService.CurrentFilePath is { Length: > 0 } path
                ? Path.GetFileName(path)
                : null;
            return new
            {
                app = "AvaloniaApplication1 HMI/SCADA",
                status = "Running",
                isDesignMode = _projectContext.IsDesignMode,
                activeProject = string.IsNullOrEmpty(activeProject) ? "default" : activeProject,
                uptimeSeconds = (int)uptime.TotalSeconds,
                totalTagsCount = _dataCore.TagManager.AllTags.Count,
                httpPort = Port
            };
        }

        private object GetTagsPayload(string? filter = null)
        {
            var all = (IEnumerable<TagDefinition>)_dataCore.TagManager.AllTags;
            if (!string.IsNullOrEmpty(filter))
            {
                all = all.Where(t => t.TagId.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                                     t.Name.Contains(filter, StringComparison.OrdinalIgnoreCase));
            }

            return all.Select(t =>
            {
                var snap = _dataCore.GetTagSnapshot(t.TagId);
                return new
                {
                    tagId = t.TagId,
                    name = t.Name,
                    connId = t.ConnId,
                    address = t.Address,
                    dataType = t.DataType.ToString(),
                    unit = t.Unit,
                    value = snap.Value,
                    quality = snap.Quality.ToString(),
                    isOverridden = snap.IsOverridden,
                    timestamp = snap.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff")
                };
            }).ToList();
        }

        private static object? ExtractValue(JsonNode? node)
        {
            if (node == null) return null;
            if (node is JsonValue jval)
            {
                if (jval.TryGetValue<bool>(out bool b)) return b;
                if (jval.TryGetValue<double>(out double d)) return d;
                if (jval.TryGetValue<long>(out long l)) return l;
                return jval.ToString();
            }
            return node.ToString();
        }

        private static async Task WriteJsonAsync(HttpListenerResponse res, object payload)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(payload, JsonOptions);
            res.ContentType = "application/json; charset=utf-8";
            res.ContentLength64 = bytes.Length;
            await res.OutputStream.WriteAsync(bytes);
        }

        private static async Task WriteJsonRpcResultAsync(HttpListenerResponse res, JsonNode? id, object result)
        {
            var resp = new
            {
                jsonrpc = "2.0",
                id = id,
                result = result
            };
            await WriteJsonAsync(res, resp);
        }

        private static async Task WriteJsonRpcErrorAsync(HttpListenerResponse res, JsonNode? id, int code, string message)
        {
            var resp = new
            {
                jsonrpc = "2.0",
                id = id,
                error = new { code, message }
            };
            await WriteJsonAsync(res, resp);
        }
    }
}
#endif
