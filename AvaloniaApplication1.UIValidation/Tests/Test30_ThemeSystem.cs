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
    private static void RunTest30(MainViewModel mainVm, IServiceProvider sp)
    {
            // Test 30: 3-Theme System (Dark, Light, IndustrialGray ISA-101)
            Console.WriteLine("[UIValidation] Testing 3-Theme System (Dark, Light, IndustrialGray) (Test 30)...");
            {
                var themeSvc = new ThemeService();
                if (!themeSvc.IsDarkTheme || themeSvc.CurrentTheme != "Dark")
                    throw new Exception($"Expected initial Dark theme, got {themeSvc.CurrentTheme}");

                themeSvc.ToggleTheme();
                if (themeSvc.CurrentTheme != "Light" || themeSvc.IsDarkTheme || themeSvc.IsIndustrialGrayTheme)
                    throw new Exception($"Expected Light after 1st toggle, got {themeSvc.CurrentTheme}");

                themeSvc.ToggleTheme();
                if (themeSvc.CurrentTheme != "IndustrialGray" || !themeSvc.IsIndustrialGrayTheme || themeSvc.IsDarkTheme)
                    throw new Exception($"Expected IndustrialGray after 2nd toggle, got {themeSvc.CurrentTheme}");

                if (Application.Current?.RequestedThemeVariant != ThemeService.IndustrialGrayVariant)
                    throw new Exception("Application.RequestedThemeVariant did not switch to IndustrialGrayVariant");

                var testPump = new PumpControl { Width = 48, Height = 48 };
                if (!testPump.IsSteadyAnimationSuppressed)
                    throw new Exception("Expected PumpControl.IsSteadyAnimationSuppressed=True in IndustrialGray");

                themeSvc.ToggleTheme();
                if (themeSvc.CurrentTheme != "Dark")
                    throw new Exception($"Expected Dark after 3rd toggle, got {themeSvc.CurrentTheme}");
            }
    }
}
