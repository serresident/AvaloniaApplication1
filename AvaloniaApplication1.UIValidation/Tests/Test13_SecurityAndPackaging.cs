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
    private static void RunTest13(MainViewModel mainVm, IServiceProvider sp)
    {
        // 13. Test SecurityConfig, Password Protection, Runtime Startup & ContainerButton Packaging
        Console.WriteLine("[Validation] Running Test 13: Security Config, Password Protection & 511 ContainerButtons...");
        
        // 13.1 Default startup mode is Runtime (IsDesignMode = false)
        var freshProjContext = new ProjectContextService();
        if (freshProjContext.IsDesignMode)
            throw new Exception("Default startup mode is NOT Runtime (IsDesignMode should be false).");

        // 13.2 PasswordPromptViewModel logic
        var promptTestVm = new PasswordPromptViewModel
        {
            ExpectedPassword = "5555",
            Password = "wrong"
        };
        bool? promptResult = null;
        promptTestVm.OnResult = res => promptResult = res;

        promptTestVm.ConfirmCommand.Execute(null);
        if (!promptTestVm.HasError || promptResult.HasValue)
            throw new Exception("PasswordPromptViewModel failed to reject incorrect password.");

        promptTestVm.ClearCommand.Execute(null);
        promptTestVm.AppendDigitCommand.Execute("5");
        promptTestVm.AppendDigitCommand.Execute("5");
        promptTestVm.AppendDigitCommand.Execute("5");
        promptTestVm.AppendDigitCommand.Execute("5");
        promptTestVm.ConfirmCommand.Execute(null);

        if (promptTestVm.HasError || promptResult != true)
            throw new Exception("PasswordPromptViewModel failed to accept correct password '5555'.");

        // 13.3 Test 511 default_config ContainerButton packaging
        var config511Path = Path.Combine(AppContext.BaseDirectory, "config.json");
        if (!File.Exists(config511Path))
            config511Path = Path.Combine("..", "..", "..", "..", "AvaloniaApplication1", "config.json");

        if (File.Exists(config511Path))
        {
            var config511Json = File.ReadAllText(config511Path);
            var parsed511 = JsonSerializer.Deserialize<HmiConfiguration>(config511Json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (parsed511 == null)
                throw new Exception("Failed to deserialize 511 config.json.");

            var containerButtons = parsed511.Dashboard.Widgets.OfType<ContainerButtonConfig>().ToList();
            if (containerButtons.Count < 2)
                throw new Exception($"Expected at least 2 ContainerButtons for 511 apparatus, found {containerButtons.Count}.");

            int totalChildren = containerButtons.Sum(c => c.Children?.Count ?? 0);
            if (totalChildren < 8)
                throw new Exception($"Expected 8 encapsulated SetValue widgets inside ContainerButtons, found {totalChildren}.");
        }

    }
}
