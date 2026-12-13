using System.Collections.Generic;
using System.Threading.Tasks;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.Services
{
    public enum SaveDecision { Cancel, Discard, Save, SaveAs }

    public interface IDialogService
    {
        Task<string?> ShowNumpadAsync(string title, string initialValue, double? x = null, double? y = null);
        Task ShowContainerDashboardAsync(string title, DashboardConfig config);

        // Design Mode dialogs
        Task<WidgetConfig?> ShowWidgetEditorAsync(WidgetConfig? existingConfig, List<ConnectionConfig> connections, WidgetPosition? initialPosition = null);
        Task<(double CellSize, double ZoomScale)?> ShowDashboardPropertiesAsync(double currentCellSize, double currentZoomScale);
        Task<ConnectionConfig?> ShowConnectionEditorAsync(ConnectionConfig? existingConfig);
        Task ShowConnectionManagerAsync(HmiConfiguration config);

        // Tag Manager & Signal Database dialogs
        Task ShowTagManagerAsync(HmiConfiguration config);
        Task<Models.TagDefinition?> ShowTagEditorAsync(Models.TagDefinition? existingTag, IEnumerable<ConnectionConfig> connections, IEnumerable<Models.TagDefinition> existingTags);
        Task<Models.TagDefinition?> ShowTagPickerAsync(IEnumerable<Models.TagDefinition> availableTags, string? initialTagId = null, string? targetDataType = null);
        Task<(bool Confirmed, object? Value)> ShowTagForceDialogAsync(Models.TagDefinition tag, object? currentValue);
        Task<List<Models.TagDefinition>?> ShowTagImportExportAsync(bool isImportMode, IEnumerable<Models.TagDefinition> currentTags, IHmiClipboardService? clipboard = null);

        // Security & Settings
        Task<bool> PromptPasswordAsync(string expectedPassword, string title = "Вход в режим редактирования");
        Task ShowSettingsAsync(HmiConfiguration config, IConfigurationService configService);

        // Confirmation & Operator Safety Overrides
        Task<SaveDecision> AskSaveAsync(string project);
        Task<bool> ShowConfirmAsync(string title, string message);

        // Project File dialogs
        Task<string?> ShowOpenProjectDialogAsync();
        Task<string?> ShowSaveProjectAsDialogAsync(string? defaultFileName = null);
    }
}