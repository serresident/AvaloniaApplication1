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
    private static void RunTest31(MainViewModel mainVm, IServiceProvider sp)
    {
            // Test 31: Extracted Indication & Actuation Controls
            Console.WriteLine("[UIValidation] Testing Extracted Indication & Actuation Controls (Test 31)...");
            {
                var vd = new ValueDisplayControl { Title = "T1", DisplayValue = "42.0 °C", ShowTitle = true };
                var pl = new PilotLightControl { IsOn = true, Width = 32, Height = 32 };
                var tk = new TankControl { Level = 65, MinValue = 0, MaxValue = 100, Width = 60, Height = 120 };
                var cb = new CommandButtonControl { Title = "BTN", CurrentLabel = "START" };
                var ctn = new ContainerButtonControl { Title = "SUB" };
                var sl = new SliderControl { Title = "SP", Value = 55, Minimum = 0, Maximum = 100 };
                var sv = new SetValueControl { Title = "SV", DisplayValue = "50.0" };
                var pm = new PumpControl { OperationalState = EquipmentOperationalState.Running, IsRunning = true, IsManualMode = true, IsVfdMode = true, FrequencyText = "42.5 Hz", Width = 64, Height = 64 };

                if (vd.DisplayValue != "42.0 °C" || !pl.IsOn || Math.Abs(tk.Level - 65) > 0.01 || cb.CurrentLabel != "START" || ctn.Title != "SUB" || Math.Abs(sl.Value - 55) > 0.01 || sv.DisplayValue != "50.0" || !pm.IsManualMode)
                    throw new Exception("Extracted control properties failed sanity check");
            }
    }
}
