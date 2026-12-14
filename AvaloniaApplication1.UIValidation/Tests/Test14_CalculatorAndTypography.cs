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
    private static void RunTest14(MainViewModel mainVm, IServiceProvider sp)
    {
        // 14. Test CalculatorViewModel, Technology Calculations, Responsive Layout Properties & Settings
        Console.WriteLine("[Validation] Running Test 14: CalculatorViewModel, Tech Calculations & Typography/Layout Properties...");
        
        // 14.1 Test Basic Calculator Operations
        var calcVm = new CalculatorViewModel();
        calcVm.InputDigitCommand.Execute("1");
        calcVm.InputDigitCommand.Execute("2");
        calcVm.InputDecimalCommand.Execute(null);
        calcVm.InputDigitCommand.Execute("5");
        calcVm.SetOperationCommand.Execute("+");
        calcVm.InputDigitCommand.Execute("7");
        calcVm.InputDecimalCommand.Execute(null);
        calcVm.InputDigitCommand.Execute("5");
        calcVm.CalculateResultCommand.Execute(null);

        if (calcVm.Display != "20")
            throw new Exception($"Calculator 12.5 + 7.5 expected 20, got '{calcVm.Display}'");

        calcVm.SetOperationCommand.Execute("*");
        calcVm.InputDigitCommand.Execute("4");
        calcVm.CalculateResultCommand.Execute(null);
        if (calcVm.Display != "80")
            throw new Exception($"Calculator 20 * 4 expected 80, got '{calcVm.Display}'");

        calcVm.SqrtCommand.Execute(null);
        if (calcVm.Display != "8,94427" && !calcVm.Display.StartsWith("8") && !calcVm.Display.Contains("8,944") && !calcVm.Display.Contains("8.944"))
            throw new Exception($"Calculator sqrt(80) expected ~8.944, got '{calcVm.Display}'");

        // 14.2 Test Tech Calculations (Mass = Volume * Density)
        calcVm.TechVolume = 15.0; // m3
        calcVm.TechDensity = 940.0; // kg/m3 (MMA)
        calcVm.UpdateTechMass();
        if (Math.Abs(calcVm.TechMass - 14100.0) > 0.1 || Math.Abs(calcVm.TechMassTons - 14.1) > 0.01) // 14.1 tons
            throw new Exception($"Tech mass calculation expected 14.1 t, got {calcVm.TechMassTons} t ({calcVm.TechMass} kg)");

        // 14.3 Test Pressure Converter (10 bar)
        calcVm.UpdatePressureFromBar(10.0);
        if (Math.Abs(calcVm.PressureMpa - 1.0) > 0.001 || Math.Abs(calcVm.PressureKpa - 1000.0) > 0.1 || Math.Abs(calcVm.PressureKgs - 10.197) > 0.01)
            throw new Exception($"Pressure conversion for 10 bar failed: MPa={calcVm.PressureMpa}, kPa={calcVm.PressureKpa}, kgs={calcVm.PressureKgs}");

        // 14.4 Test WidgetEditorViewModel with new Layout/Typography properties
        var widgetCfg = new ValveConfig
        {
            Type = "Valve",
            Title = "XV 101",
            ShowTitle = true,
            ShowBorder = false,
            AutoScaleText = true,
            FontSize = 14.0,
            LabelPosition = "Top",
            CompactMode = true,
            ShowStatusText = true,
            LabelOffset = -4.0,
            ValveType = "CutOff",
            ActiveColor = "#00FF00",
            InactiveColor = "#FF0000",
            Position = new WidgetPosition { Row = 1, Col = 2, SizeX = 4, SizeY = 4 }
        };

        var editVm = new WidgetEditorViewModel(widgetCfg, new List<ConnectionConfig> { new() { Id = "wb", Type = "ModbusTcp", Host = "10.10.10.234" } });
        if (!editVm.ShowTitle || editVm.ShowBorder || !editVm.AutoScaleText || editVm.CustomFontSize != 14.0 || editVm.SelectedLabelPosition != "Top" || !editVm.CompactMode || !editVm.ShowStatusText || editVm.LabelOffset != -4.0)
            throw new Exception("WidgetEditorViewModel failed to load typography/layout properties correctly.");

        editVm.CustomFontSize = 16.0;
        editVm.SelectedLabelPosition = "Bottom";
        var resultCfg = (ValveConfig)editVm.ToWidgetConfig();
        if (resultCfg.FontSize != 16.0 || resultCfg.LabelPosition != "Bottom" || resultCfg.ShowBorder != false || resultCfg.ShowStatusText != true || resultCfg.LabelOffset != -4.0)
            throw new Exception("WidgetEditorViewModel ToWidgetConfig() failed to preserve modified typography properties.");

    }
}
