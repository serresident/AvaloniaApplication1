using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Windows.Common;
using AvaloniaApplication1.Views.Windows.Common;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static async Task TestProjectFilesAsync()
    {
        var dir = Directory.CreateTempSubdirectory("hmi-save-");
        var first = Path.Combine(dir.FullName, "first.json");
        var second = Path.Combine(dir.FullName, "second.json");
        var broken = Path.Combine(dir.FullName, "broken.json");
        try
        {
            var service = new ConfigurationService();
            var config = new HmiConfiguration { SchemaVersion = ConfigMigrationService.CurrentSchemaVersion };
            await service.SaveConfigurationAsync(config, first);
            var original = await File.ReadAllBytesAsync(first);
            File.Copy(first, second);
            config.Project.WindowWidth = double.NaN;
            try
            {
                await service.SaveConfigurationAsync(config, second);
                throw new InvalidOperationException("Invalid JSON number saved.");
            }
            catch (ArgumentException) { }
            if (service.CurrentFilePath != first || !original.SequenceEqual(await File.ReadAllBytesAsync(second)))
                throw new InvalidOperationException("Save As failed to preserve destination or current path.");

            config.Project.WindowWidth = 1234;
            try
            {
                await service.SaveConfigurationAsync(config, dir.FullName);
                throw new InvalidOperationException("Replaced directory with project.");
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            if (service.CurrentFilePath != first || dir.GetFiles("*.tmp").Length != 0)
                throw new InvalidOperationException("Failed commit changed path or left temporary files.");

            await service.SaveConfigurationAsync(config);
            if ((await service.LoadConfigurationAsync()).Project.WindowWidth != 1234)
                throw new InvalidOperationException("Retry did not update original project.");
            await service.SaveConfigurationAsync(config, second);
            await File.WriteAllTextAsync(broken, "{");
            try
            {
                await service.LoadConfigurationAsync(broken);
                throw new InvalidOperationException("Malformed input accepted.");
            }
            catch (JsonException) { }
            if (service.CurrentFilePath != second || await File.ReadAllTextAsync(broken) != "{")
                throw new InvalidOperationException("Load failure changed project or overwrote invalid JSON.");
            Console.WriteLine("[Validation] Project save, failed commit, retry and invalid JSON passed.");
        }
        finally
        {
            foreach (var path in new[] { first, second, broken }) File.Delete(path);
            dir.Delete();
        }
    }

    private static void TestSettingsSaveFailure()
    {
        var service = new ConfigurationService { CurrentFilePath = "invalid\0path" };
        var closed = false;
        var vm = new SettingsViewModel(new HmiConfiguration(), service, closeAction: () => closed = true);
        var window = new SettingsWindow { DataContext = vm, Width = 700, Height = 550 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var button = window.GetVisualDescendants().OfType<Button>()
                .Single(b => ReferenceEquals(b.Command, vm.SaveSettingsCommand));
            var point = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)
                ?? throw new InvalidOperationException("Save button not attached.");
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
            if (closed || !window.IsVisible || !vm.StatusMessage.StartsWith("Ошибка сохранения") || !button.IsEnabled)
                throw new InvalidOperationException($"Settings cannot retry after save failure: {vm.StatusMessage}");
        }
        finally { window.Close(); }
    }
}
