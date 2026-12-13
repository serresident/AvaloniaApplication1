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

public class MockDataCoreService : IDataCoreService, IDisposable
{
    private readonly Subject<TagData> _subject = new();
    private readonly Dictionary<string, object> _values = new();
    public ITagManagerService TagManager { get; } = new TagManagerService();

    public Task StartAsync() => Task.CompletedTask;
    public Task StopAsync() => Task.CompletedTask;
    public void PublishTag(TagData tag) 
    {
        _values[$"{tag.ConnId}:{tag.Address}"] = tag.Value;
        TagManager.UpdateTagValue(tag.ConnId, tag.Address, tag.Value, tag.Quality);
        _subject.OnNext(tag);
    }
    public IObservable<TagData> TagUpdates => _subject;
    public IObservable<TagSnapshot> SnapshotUpdates => TagManager.SnapshotUpdates;

    public Func<string, string, object, Task<WriteOutcome>>? CheckedWrite { get; set; }
    public Task<WriteOutcome> WriteCheckedAsync(string connId, string address, object value)
    {
        if (CheckedWrite != null) return CheckedWrite(connId, address, value);
        WriteCommand(connId, address, value);
        return Task.FromResult(WriteOutcome.Accepted);
    }

    public void WriteCommand(string connId, string address, object value) 
    {
        _values[$"{connId}:{address}"] = value;
        PublishTag(new TagData(connId, address, value));
    }
    public object? GetCurrentValue(string connId, string address) 
    {
        return _values.TryGetValue($"{connId}:{address}", out var v) ? v : null;
    }
    public TagSnapshot GetTagSnapshot(string tagId) => TagManager.GetSnapshot(tagId);
    public TagSnapshot GetTagSnapshot(string connId, string address) => TagManager.GetSnapshotByAddress(connId, address);
    public bool? LastForceOverrideWriteToPlc { get; private set; }
    public void ForceOverride(string tagId, object value, bool writeToPlc = true)
    {
        LastForceOverrideWriteToPlc = writeToPlc;
        TagManager.ForceOverride(tagId, value);
    }
    public void ClearOverride(string tagId) => TagManager.ClearOverride(tagId);
    public int ConnectedDriverCount => 0;
    public int TotalDriverCount => 0;
    public IReadOnlyDictionary<string, bool> GetDriverConnectionStates() => new Dictionary<string, bool>();
    public void Dispose() { _subject.Dispose(); TagManager.Dispose(); }
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}

public class MockSimulationService : ISimulationService, IDisposable
{
    public Task StartSimulationAsync() => Task.CompletedTask;
    public Task StopSimulationAsync() => Task.CompletedTask;
    public void ResetSimulation() { }
    public void Dispose() { }
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}

public class MockTestDialogService : IDialogService
{
    public bool ConfirmResult { get; set; } = true;
    public bool ShowConfirmCalled { get; set; }

    public SaveDecision Decision { get; set; }
    public Task<SaveDecision> AskSaveAsync(string project) => Task.FromResult(Decision);
    public Task<bool> ShowConfirmAsync(string title, string message)
    {
        ShowConfirmCalled = true;
        return Task.FromResult(ConfirmResult);
    }

    public Task<string?> ShowNumpadAsync(string title, string initialValue, double? x = null, double? y = null) => Task.FromResult<string?>("100");
    public Task ShowContainerDashboardAsync(string title, DashboardConfig config) => Task.CompletedTask;
    public Task<WidgetConfig?> ShowWidgetEditorAsync(WidgetConfig? existingConfig, List<ConnectionConfig> connections, WidgetPosition? initialPosition = null) => Task.FromResult<WidgetConfig?>(null);
    public Task<(double CellSize, double ZoomScale)?> ShowDashboardPropertiesAsync(double currentCellSize, double currentZoomScale) => Task.FromResult<(double, double)?>(null);
    public Task<ConnectionConfig?> ShowConnectionEditorAsync(ConnectionConfig? existingConfig) => Task.FromResult<ConnectionConfig?>(null);
    public Task ShowConnectionManagerAsync(HmiConfiguration config) => Task.CompletedTask;
    public Task<bool> PromptPasswordAsync(string expectedPassword, string title = "Вход в режим редактирования") => Task.FromResult(true);
    public Task ShowSettingsAsync(HmiConfiguration config, IConfigurationService configService) => Task.CompletedTask;
    public Task<string?> ShowOpenProjectDialogAsync() => Task.FromResult<string?>(null);
    public Task<string?> ShowSaveProjectAsDialogAsync(string? defaultFileName = null) => Task.FromResult<string?>(null);

    // Tag Manager Dialog mocks
    public Task ShowTagManagerAsync(HmiConfiguration config) => Task.CompletedTask;
    public Task<TagDefinition?> ShowTagEditorAsync(TagDefinition? existingTag, IEnumerable<ConnectionConfig> connections, IEnumerable<TagDefinition> existingTags) => Task.FromResult<TagDefinition?>(null);
    public TagDefinition? TagPickerResult { get; set; }
    public string? LastTagPickerTargetDataType { get; set; }
    public string? LastTagPickerInitialTagId { get; set; }
    public Task<TagDefinition?> ShowTagPickerAsync(IEnumerable<TagDefinition> availableTags, string? initialTagId = null, string? targetDataType = null)
    {
        LastTagPickerInitialTagId = initialTagId;
        LastTagPickerTargetDataType = targetDataType;
        return Task.FromResult(TagPickerResult);
    }
    public Task<(bool Confirmed, object? Value)> ShowTagForceDialogAsync(TagDefinition tag, object? currentValue) => Task.FromResult<(bool Confirmed, object? Value)>((true, currentValue ?? (object)100));
    public Task<List<TagDefinition>?> ShowTagImportExportAsync(bool isImportMode, IEnumerable<TagDefinition> currentTags, IHmiClipboardService? clipboard = null) => Task.FromResult<List<TagDefinition>?>(null);
}

public class InMemoryConfigService : IConfigurationService
{
    private readonly HmiConfiguration _config;
    public InMemoryConfigService(HmiConfiguration config) => _config = config;
    public string CurrentFilePath { get; set; } = string.Empty;
    public Task<HmiConfiguration> LoadConfigurationAsync(string? filePath = null) => Task.FromResult(_config);
    public bool FailWrite { get; set; }
    public Task SaveConfigurationAsync(HmiConfiguration config, string? filePath = null) =>
        FailWrite ? Task.FromException(new IOException("test")) : Task.CompletedTask;
}

public class CapturingDriverFactory : AvaloniaApplication1.Services.Protocols.IProtocolDriverFactory
{
    public List<DataSourceConfig> CapturedTags { get; } = new();
    public AvaloniaApplication1.Services.Protocols.IProtocolDriver? CreateDriver(ConnectionConfig config, IEnumerable<DataSourceConfig> tags)
    {
        CapturedTags.AddRange(tags);
        return null;
    }
}

public class BoundsDto
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}

public class ThicknessDto
{
    public double Left { get; set; }
    public double Top { get; set; }
    public double Right { get; set; }
    public double Bottom { get; set; }
}

public class VisualTreeNode
{
    public string Type { get; set; } = string.Empty;
    public string? Name { get; set; }
    public BoundsDto Bounds { get; set; } = new();
    public ThicknessDto? Margin { get; set; }
    public ThicknessDto? Padding { get; set; }
    public bool IsVisible { get; set; }
    public List<VisualTreeNode> Children { get; set; } = new();
}
