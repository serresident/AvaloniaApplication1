using System;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApplication1.Services;

namespace AvaloniaApplication1.ViewModels.Windows.Tags;

public partial class TagManagerViewModel
{
    [ObservableProperty] private bool _unusedOnly;
    [ObservableProperty] private bool _duplicatesOnly;
    [ObservableProperty] private string _replacement = "";
    [ObservableProperty] private string _report = "";
    private Action? _undo;
    private string? _preview;

    partial void OnUnusedOnlyChanged(bool value) => ApplyFilter();
    partial void OnDuplicatesOnlyChanged(bool value) => ApplyFilter();
    partial void OnReplacementChanged(string value) => PreviewLinks();

    [RelayCommand]
    private void PreviewLinks()
    {
        _preview = null;
        if (SelectedTag is not {} tag) { Report = "Выберите тег"; return; }
        var links = new TagReferences(_config).Find(tag.TagId);
        var target = Tags.FirstOrDefault(t => t.TagId == Replacement.Trim());
        var valid = target != null && target != tag && links.Length>0 && target.Definition.DataType == tag.Definition.DataType;
        var title = valid ? $"{tag.TagId} → {target!.TagId} ({target.Definition.ConnId} / {target.Definition.Address})"
                          : $"{tag.TagId} • Для замены укажите другой тег того же типа";
        Report = title + $"\nСсылок {links.Length}\n" + string.Join("\n", links.Select(l => l.Path));
        if (valid) _preview = Report;
    }

    [RelayCommand]
    private void ReplaceLinks()
    {
        var previous = _preview;
        PreviewLinks();
        if (previous == null || previous != _preview) return;
        _undo = TagReferences.Replace(new TagReferences(_config).Find(SelectedTag!.TagId),
            Tags.Single(t => t.TagId == Replacement.Trim()).Definition);
        _preview = null;
        ApplyFilter();
        Report = "Ссылки заменены. Сохраните проект или отмените замену.";
    }

    [RelayCommand]
    private void UndoLinks()
    {
        if (_undo == null) return;
        _undo();
        _undo = null;
        ApplyFilter();
        PreviewLinks();
    }
}
