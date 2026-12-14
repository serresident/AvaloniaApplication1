using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Panels;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AvaloniaApplication1.Views.Panels;

public partial class DrawingStudioView : UserControl
{
    private async void ImportSvg(object? sender, RoutedEventArgs args)
    {
        if (DataContext is not DrawingStudio studio || TopLevel.GetTopLevel(this) is not { } top) return;
        try
        {
            var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Импорт SVG", AllowMultiple = false,
                FileTypeFilter = [new FilePickerFileType("SVG") { Patterns = ["*.svg"] }]
            });
            if (files.Count == 0) return;
            using var file = files[0];
            await using var stream = await file.OpenReadAsync();
            var name = Path.GetFileNameWithoutExtension(file.Name);
            var result = await Task.Run(() => SvgSymbolReader.Read(stream, name));
            studio.ImportSymbol(result.Symbol, result.Skipped);
        }
        catch (Exception ex) { studio.Status = $"Ошибка SVG • {ex.Message}"; }
    }

    public DrawingStudioView() => InitializeComponent();
}
