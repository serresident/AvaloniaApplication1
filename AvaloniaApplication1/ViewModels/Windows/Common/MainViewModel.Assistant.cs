using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    private readonly ModelClient? _modelClient;
    [ObservableProperty] private bool _assistantVisible;
    [ObservableProperty] private string _endpoint="http://127.0.0.1:11434/v1/chat/completions";
    [ObservableProperty] private string _modelName="";
    [ObservableProperty] private string _modelKey="";
    [ObservableProperty] private string _question="Проверь расположение выбранных объектов и предложи исправления.";
    [ObservableProperty] private string _contextPreview="";
    [ObservableProperty] private string _modelResult="";
    private string _context="";
    partial void OnQuestionChanged(string value) => ContextPreview=value+"\n"+_context;
    partial void OnEndpointChanged(string value) => ModelKey="";

    [RelayCommand]
    private void Assistant()
    {
        if (!ProjectContext.IsDesignMode || !Permit("Ассистент")) return;
        AssistantVisible=true;
        CollectContext();
    }

    [RelayCommand]
    private void CollectContext()
    {
        if (_currentConfig==null || Dashboard==null) return;
        _context=ModelClient.Context(Dashboard.Widgets.Where(w=>w.IsSelected).Select(w=>w.OriginalConfig),
            ProjectCheck.Run(_currentConfig));
        ContextPreview=Question+"\n"+_context;
    }

    [RelayCommand]
    private void HideAssistant()
    {
        SendModelCommand.Cancel();
        ModelKey="";
        AssistantVisible=false;
    }

    [RelayCommand(IncludeCancelCommand=true)]
    private async Task SendModelAsync(CancellationToken ct)
    {
        if (!AssistantVisible || !ProjectContext.IsDesignMode || !Permit("Запрос к модели")) return;
        if (_modelClient==null || string.IsNullOrWhiteSpace(ModelName)) { ModelResult="Укажите имя модели"; return; }
        ModelResult="Ожидание ответа…";
        try { ModelResult=await _modelClient.SendAsync(Endpoint,ModelName,ContextPreview,ModelKey,ct); }
        catch (OperationCanceledException) { ModelResult="Запрос отменён или истекло время ожидания"; }
        catch (Exception) { ModelResult="Нет ответа. Проверьте HTTPS или локальный HTTP, имя модели, ключ и формат Chat Completions."; }
    }
}
