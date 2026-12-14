using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaApplication1.Services;

namespace AvaloniaApplication1.Views.Windows.Common;

public partial class SavePromptWindow : Window
{
    public SavePromptWindow()
    {
        InitializeComponent();
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(SaveDecision.Cancel); };
    }
    private void Save(object? sender, RoutedEventArgs e) => Close(SaveDecision.Save);
    private void SaveAs(object? sender, RoutedEventArgs e) => Close(SaveDecision.SaveAs);
    private void Discard(object? sender, RoutedEventArgs e) => Close(SaveDecision.Discard);
    private void Cancel(object? sender, RoutedEventArgs e) => Close(SaveDecision.Cancel);
}
