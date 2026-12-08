using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Reactive.Subjects;
using Avalonia;
using Avalonia.Styling;
using Avalonia.Headless;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia.Threading;
using Avalonia.Media;
using AvaloniaApplication1;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Views.Canvas;
using AvaloniaApplication1.Views.Panels;
using AvaloniaApplication1.Views.Popups;
using AvaloniaApplication1.Views.Windows.Common;
using AvaloniaApplication1.Views.Windows.Connections;
using AvaloniaApplication1.Views.Windows.Tags;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.Services.Piping;
using System.Linq;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Models.History;
using AvaloniaApplication1.Services.History;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Popups;
using AvaloniaApplication1.ViewModels.Windows.Common;
using AvaloniaApplication1.ViewModels.Windows.Connections;
using AvaloniaApplication1.ViewModels.Windows.Tags;
using AvaloniaApplication1.Controls.Primitives;
using AvaloniaApplication1.Controls.Indication;
using AvaloniaApplication1.Controls.Actuation;
using AvaloniaApplication1.Controls.Common;
using AvaloniaApplication1.Views.Canvas.Helpers;
using AvaloniaApplication1.Views.Canvas.Overlays;
using Microsoft.Extensions.DependencyInjection;


namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
#if DEBUG
    private static void RunTest28(MainViewModel mainVm, IServiceProvider sp)
    {
            // ---------------------------------------------------------
            // Test 28: In-App SCADA Debug Bridge & Diagnostics MCP Verification
            // ---------------------------------------------------------
            Console.WriteLine("[UIValidation] Testing In-App SCADA Debug Bridge & Diagnostics MCP (Test 28)...");
            {
                using var testCore = new MockDataCoreService();
                testCore.TagManager.RegisterTag(new TagDefinition { TagId = "bridge_test_t1", Name = "Bridge Test Tag", ConnId = "plc1", Address = "30001", DataType = "Float32" });
                var testProjContext = new ProjectContextService { IsDesignMode = false };
                var testConfigService = new ConfigurationService
                {
                    CurrentFilePath = Path.Combine(Path.GetTempPath(), "bridge_project.hmi")
                };
                var bridge = new AvaloniaApplication1.Services.Debug.ScadaDebugBridge(testCore, testProjContext, testConfigService);

                try
                {
                    bridge.StartAsync(5120).WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
                    if (!bridge.IsRunning || bridge.Port < 5120 || bridge.Port > 5124)
                        throw new Exception("ScadaDebugBridge failed to start within the expected port range");

                    string tokenPath = Path.Combine(Path.GetTempPath(), "scada_bridge.token");
                    string debugToken = File.ReadAllText(tokenPath).Trim();
                    using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                    http.DefaultRequestHeaders.Add("X-Debug-Token", debugToken);
                    string baseUrl = $"http://127.0.0.1:{bridge.Port}";

                    // 28.1 Test public /api/status and authentication on protected endpoints
                    using var anonymousHttp = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                    var statusJson = anonymousHttp.GetStringAsync($"{baseUrl}/api/status").GetAwaiter().GetResult();
                    using var statusDoc = System.Text.Json.JsonDocument.Parse(statusJson);
                    if (statusDoc.RootElement.GetProperty("status").GetString() != "Running")
                        throw new Exception("/api/status returned invalid status");
                    if (statusDoc.RootElement.GetProperty("activeProject").GetString() != "bridge_project.hmi")
                        throw new Exception("/api/status returned incorrect active project from IConfigurationService");

                    var unauthorizedResp = anonymousHttp.GetAsync($"{baseUrl}/api/tags").GetAwaiter().GetResult();
                    if (unauthorizedResp.StatusCode != System.Net.HttpStatusCode.Unauthorized)
                        throw new Exception("Protected debug endpoint accepted a request without X-Debug-Token");

                    // 28.2 Test /mcp tools/list
                    var toolsListPayload = new System.Net.Http.StringContent("{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"tools/list\"}", System.Text.Encoding.UTF8, "application/json");
                    var toolsResp = http.PostAsync($"{baseUrl}/mcp", toolsListPayload).GetAwaiter().GetResult();
                    var toolsJson = toolsResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    using var toolsDoc = System.Text.Json.JsonDocument.Parse(toolsJson);
                    var toolsArray = toolsDoc.RootElement.GetProperty("result").GetProperty("tools");
                    if (toolsArray.GetArrayLength() < 5)
                        throw new Exception($"Expected at least 5 MCP tools, found {toolsArray.GetArrayLength()}");

                    // 28.3 Test /mcp tools/call: scada_set_tag without PLC write by default
                    var setTagPayload = new System.Net.Http.StringContent(
                        "{\"jsonrpc\":\"2.0\",\"id\":2,\"method\":\"tools/call\",\"params\":{\"name\":\"scada_set_tag\",\"arguments\":{\"tagId\":\"bridge_test_t1\",\"value\":99.5}}}",
                        System.Text.Encoding.UTF8, "application/json");
                    var callResp = http.PostAsync($"{baseUrl}/mcp", setTagPayload).GetAwaiter().GetResult();
                    var callJson = callResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    using var callDoc = System.Text.Json.JsonDocument.Parse(callJson);
                    var callResult = callDoc.RootElement.GetProperty("result");
                    var callData = callResult.GetProperty("structuredContent");
                    if (callResult.GetProperty("isError").GetBoolean() ||
                        !callData.GetProperty("success").GetBoolean() ||
                        callData.GetProperty("tagId").GetString() != "bridge_test_t1" ||
                        callData.GetProperty("writeToPlc").GetBoolean())
                        throw new Exception($"scada_set_tag failed: {callJson}");

                    var snap = testCore.GetTagSnapshot("bridge_test_t1");
                    if (!snap.IsOverridden || Math.Abs(Convert.ToDouble(snap.Value) - 99.5) > 0.001)
                        throw new Exception("Tag snapshot was not overridden by ScadaDebugBridge");
                    if (testCore.LastForceOverrideWriteToPlc != false)
                        throw new Exception("scada_set_tag must not write to PLC unless writeToPlc=true is explicit");

                    // 28.4 Test /mcp tools/call: scada_clear_override
                    var clrPayload = new System.Net.Http.StringContent(
                        "{\"jsonrpc\":\"2.0\",\"id\":3,\"method\":\"tools/call\",\"params\":{\"name\":\"scada_clear_override\",\"arguments\":{\"tagId\":\"bridge_test_t1\"}}}",
                        System.Text.Encoding.UTF8, "application/json");
                    var clrResp = http.PostAsync($"{baseUrl}/mcp", clrPayload).GetAwaiter().GetResult();
                    var clrJson = clrResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    using var clrDoc = System.Text.Json.JsonDocument.Parse(clrJson);
                    var clrResult = clrDoc.RootElement.GetProperty("result");
                    var clrData = clrResult.GetProperty("structuredContent");
                    if (clrResult.GetProperty("isError").GetBoolean() ||
                        !clrData.GetProperty("success").GetBoolean() ||
                        clrData.GetProperty("isOverridden").GetBoolean())
                        throw new Exception($"scada_clear_override failed: {clrJson}");

                    var snapCleared = testCore.GetTagSnapshot("bridge_test_t1");
                    if (snapCleared.IsOverridden)
                        throw new Exception("Tag snapshot is still overridden after clear_override");

                    // 28.5 Test /mcp tools/call: scada_toggle_design_mode
                    var togglePayload = new System.Net.Http.StringContent(
                        "{\"jsonrpc\":\"2.0\",\"id\":4,\"method\":\"tools/call\",\"params\":{\"name\":\"scada_toggle_design_mode\",\"arguments\":{\"enable\":true}}}",
                        System.Text.Encoding.UTF8, "application/json");
                    var toggleTask = http.PostAsync($"{baseUrl}/mcp", togglePayload);
                    var toggleWaitStart = DateTime.UtcNow;
                    while (!toggleTask.IsCompleted)
                    {
                        Dispatcher.UIThread.RunJobs();
                        if ((DateTime.UtcNow - toggleWaitStart).TotalSeconds > 10)
                            throw new TimeoutException("Timed out waiting for scada_toggle_design_mode response");
                        Thread.Sleep(10);
                    }
                    Dispatcher.UIThread.RunJobs();
                    var toggleResp = toggleTask.GetAwaiter().GetResult();
                    var toggleJson = toggleResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    using var toggleDoc = System.Text.Json.JsonDocument.Parse(toggleJson);
                    var toggleResult = toggleDoc.RootElement.GetProperty("result");
                    if (toggleResult.GetProperty("isError").GetBoolean() ||
                        !toggleResult.GetProperty("structuredContent").GetProperty("isDesignMode").GetBoolean())
                        throw new Exception($"scada_toggle_design_mode failed: {toggleJson}");

                    if (!testProjContext.IsDesignMode)
                        throw new Exception("IsDesignMode was not updated by ScadaDebugBridge");

                    // 28.6 JSON-RPC parse errors and notifications
                    using var malformedPayload = new System.Net.Http.StringContent("{not-json", System.Text.Encoding.UTF8, "application/json");
                    using var malformedResp = http.PostAsync($"{baseUrl}/mcp", malformedPayload).GetAwaiter().GetResult();
                    if (!malformedResp.IsSuccessStatusCode)
                        throw new Exception("JSON-RPC parse error must not be returned as HTTP 500");
                    var malformedJson = malformedResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    using var malformedDoc = System.Text.Json.JsonDocument.Parse(malformedJson);
                    if (malformedDoc.RootElement.GetProperty("error").GetProperty("code").GetInt32() != -32700)
                        throw new Exception($"Expected JSON-RPC -32700, got: {malformedJson}");

                    using var notificationPayload = new System.Net.Http.StringContent("{\"jsonrpc\":\"2.0\",\"method\":\"notifications/initialized\"}", System.Text.Encoding.UTF8, "application/json");
                    using var notificationResp = http.PostAsync($"{baseUrl}/mcp", notificationPayload).GetAwaiter().GetResult();
                    var notificationBody = notificationResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    if (notificationResp.StatusCode != System.Net.HttpStatusCode.Accepted || notificationBody.Length != 0)
                        throw new Exception("MCP notification must receive HTTP 202 without a JSON-RPC response");

                    // 28.7 Unknown tags must return a structured tool error
                    using var unknownPayload = new System.Net.Http.StringContent(
                        "{\"jsonrpc\":\"2.0\",\"id\":5,\"method\":\"tools/call\",\"params\":{\"name\":\"scada_set_tag\",\"arguments\":{\"tagId\":\"missing_tag\",\"value\":1}}}",
                        System.Text.Encoding.UTF8, "application/json");
                    using var unknownResp = http.PostAsync($"{baseUrl}/mcp", unknownPayload).GetAwaiter().GetResult();
                    var unknownJson = unknownResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    using var unknownDoc = System.Text.Json.JsonDocument.Parse(unknownJson);
                    var unknownResult = unknownDoc.RootElement.GetProperty("result");
                    if (!unknownResult.GetProperty("isError").GetBoolean() ||
                        unknownResult.GetProperty("structuredContent").GetProperty("success").GetBoolean())
                        throw new Exception($"Unknown tag was reported as successful: {unknownJson}");

                    // 28.8 Request body limit
                    using var oversizedPayload = new System.Net.Http.StringContent(new string('x', 1024 * 1024 + 1), System.Text.Encoding.UTF8, "application/json");
                    using var oversizedResp = http.PostAsync($"{baseUrl}/mcp", oversizedPayload).GetAwaiter().GetResult();
                    if (oversizedResp.StatusCode != System.Net.HttpStatusCode.RequestEntityTooLarge)
                        throw new Exception("Oversized MCP request must return HTTP 413");

                    // 28.9 MCP protocol version negotiation
                    using var initializePayload = new System.Net.Http.StringContent("{\"jsonrpc\":\"2.0\",\"id\":6,\"method\":\"initialize\",\"params\":{\"protocolVersion\":\"2025-03-26\"}}", System.Text.Encoding.UTF8, "application/json");
                    using var initializeResp = http.PostAsync($"{baseUrl}/mcp", initializePayload).GetAwaiter().GetResult();
                    var initializeJson = initializeResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    using var initializeDoc = System.Text.Json.JsonDocument.Parse(initializeJson);
                    string? negotiatedVersion = initializeDoc.RootElement.GetProperty("result").GetProperty("protocolVersion").GetString();
                    if (negotiatedVersion != "2025-03-26")
                        throw new Exception($"MCP protocol version was not negotiated correctly: {initializeJson}");
                }
                finally
                {
                    var disposeTask = bridge.DisposeAsync().AsTask();
                    var disposeWaitStart = DateTime.UtcNow;
                    while (!disposeTask.IsCompleted)
                    {
                        Dispatcher.UIThread.RunJobs();
                        if ((DateTime.UtcNow - disposeWaitStart).TotalSeconds > 5)
                            throw new TimeoutException("Timed out waiting for ScadaDebugBridge disposal");
                        Thread.Sleep(10);
                    }
                    disposeTask.GetAwaiter().GetResult();
                }
            }
    }
#endif
}
