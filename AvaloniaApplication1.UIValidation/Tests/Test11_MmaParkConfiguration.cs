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
    private static void RunTest11(MainViewModel mainVm, IServiceProvider sp)
    {
        // 11. Test MMA Park HMI Configuration Loading & Structure Validation
        Console.WriteLine("[Validation] Running Test 11: MMA Park Configuration Loading & Validation...");
        var mmaConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config_mma_park.json");
        if (!File.Exists(mmaConfigPath))
        {
            var fallback = Path.Combine(Directory.GetCurrentDirectory(), "AvaloniaApplication1", "config_mma_park.json");
            if (File.Exists(fallback)) mmaConfigPath = fallback;
            else fallback = Path.Combine(Directory.GetCurrentDirectory(), "config_mma_park.json");
            if (File.Exists(fallback)) mmaConfigPath = fallback;
        }

        var json = File.ReadAllText(mmaConfigPath);
        var mmaConfig = JsonSerializer.Deserialize<HmiConfiguration>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (mmaConfig == null || !mmaConfig.Project.Name.Contains("ММА"))
            throw new Exception($"MMA config Project Name '{mmaConfig?.Project?.Name}' does not contain 'ММА'.");
        if (mmaConfig.Connections.Count == 0 || mmaConfig.Connections[0].Host != "10.10.10.234")
            throw new Exception("MMA config does not contain Wiren Board 8 connection (10.10.10.234).");
        if (mmaConfig.Mimic.Widgets.Count < 30)
            throw new Exception($"MMA config Mimic widget count {mmaConfig.Mimic.Widgets.Count} is less than 30.");
        if (mmaConfig.Dashboard.Widgets.Count < 5)
            throw new Exception($"MMA config Dashboard widget count {mmaConfig.Dashboard.Widgets.Count} is less than 5.");

        var dataCore = sp.GetRequiredService<IDataCoreService>();
        var projContext = sp.GetRequiredService<IProjectContextService>();
        var dlgService = sp.GetRequiredService<IDialogService>();
        var wf = sp.GetRequiredService<IWidgetFactory>();

        using var mimicVm = new DashboardViewModel(mmaConfig.Mimic, dataCore, projContext, mmaConfig, dlgService, wf);
        if (mimicVm.Widgets.Count != mmaConfig.Mimic.Widgets.Count)
            throw new Exception($"MimicViewModel widgets count {mimicVm.Widgets.Count} != config widgets count {mmaConfig.Mimic.Widgets.Count}.");

        using var dashVm = new DashboardViewModel(mmaConfig.Dashboard, dataCore, projContext, mmaConfig, dlgService, wf);
        if (dashVm.Widgets.Count != mmaConfig.Dashboard.Widgets.Count)
            throw new Exception($"DashboardViewModel widgets count {dashVm.Widgets.Count} != config widgets count {mmaConfig.Dashboard.Widgets.Count}.");

    }
}
