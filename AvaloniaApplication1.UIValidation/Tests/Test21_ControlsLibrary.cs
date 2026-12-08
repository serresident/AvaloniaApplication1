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
    private static void RunTest21(MainViewModel mainVm, IServiceProvider sp)
    {
            // 21. Test Extracted AvaloniaApplication1.Controls Library Components
            Console.WriteLine("[UIValidation] Testing Extracted SCADA Controls Library (Test 21)...");
            {
                // 21.1 ValveControl StyledProperties
                var valveCtrl = new ValveControl
                {
                    ValveType = "Regulating",
                    IsOpen = true,
                    Setpoint = 75.0,
                    Feedback = 74.5,
                    ActuatorType = "Diaphragm",
                    IsVertical = true,
                    ActiveColor = "#00FF00",
                    InactiveColor = "#FF0000"
                };
                if (valveCtrl.ValveType != "Regulating" || valveCtrl.Setpoint != 75.0 || valveCtrl.ActuatorType != "Diaphragm")
                    throw new Exception("ValveControl StyledProperties failed.");

                // 21.2 ReactorControl Animation & Agitator Timer
                var reactorCtrl = new ReactorControl
                {
                    Level = 82.5,
                    Temperature = 65.0,
                    HasJacket = true,
                    IsAgitatorRunning = true
                };
                if (reactorCtrl.Level != 82.5 || !reactorCtrl.IsAgitatorRunning)
                    throw new Exception("ReactorControl StyledProperties failed.");
                reactorCtrl.IsAgitatorRunning = false;
                if (reactorCtrl.IsAgitatorRunning)
                    throw new Exception("ReactorControl Agitator stop failed.");

                // 21.3 HeatExchangerControl Configuration
                var hexCtrl = new HeatExchangerControl
                {
                    ExchangerType = "Plate",
                    PrimaryTemp = 90.0,
                    SecondaryTemp = 45.0,
                    Thickness = 14.0
                };
                if (hexCtrl.ExchangerType != "Plate" || hexCtrl.PrimaryTemp != 90.0 || hexCtrl.SecondaryTemp != 45.0)
                    throw new Exception("HeatExchangerControl properties failed.");

                // 21.4 LevelSensorControl Configuration & Thresholds
                var sensorCtrl = new LevelSensorControl
                {
                    Value = 88.0,
                    SensorType = "Waveguide",
                    TagNumber = "LT-511",
                    AlarmHigh = 90.0,
                    AlarmLow = 10.0
                };
                if (sensorCtrl.Value != 88.0 || sensorCtrl.SensorType != "Waveguide" || sensorCtrl.TagNumber != "LT-511")
                    throw new Exception("LevelSensorControl properties failed.");

                // 21.5 PipeControl TwoWay Points, StartFitting, EndFitting & HitTest
                var pipeCtrl = new PipeControl
                {
                    Points = "0,0;10,0;10,10",
                    CellSize = 15.0,
                    Thickness = 12.0,
                    StartFitting = "Flange",
                    EndFitting = "Elbow90"
                };
                if (pipeCtrl.Points != "0,0;10,0;10,10" || pipeCtrl.StartFitting != "Flange" || pipeCtrl.EndFitting != "Elbow90")
                    throw new Exception("PipeControl properties failed.");
                if (!pipeCtrl.HitTest(new Point(5 * 15 + 7.5, 7.5)))
                    throw new Exception("PipeControl HitTest on segment failed.");

                // 21.6 TrendLineControl Dynamic Decimation & Observable Data
                var trendCtrl = new TrendLineControl
                {
                    MinY = 0,
                    MaxY = 100,
                    Values = new double[] { 10, 25, 55, 80, 45, 90 }
                };
                if (trendCtrl.MinY != 0 || trendCtrl.MaxY != 100 || trendCtrl.Values == null)
                    throw new Exception("TrendLineControl properties failed.");

                // 21.7 ColorPickerBox Hex & Brush Synchronization
                var colorPicker = new ColorPickerBox();
                colorPicker.SelectedColorHex = "#FF00AA";
                if (colorPicker.SelectedColorHex != "#FF00AA" || !(colorPicker.SelectedBrush is SolidColorBrush scb && scb.Color.R == 0xFF && scb.Color.G == 0x00 && scb.Color.B == 0xAA))
                    throw new Exception("ColorPickerBox SelectedColorHex sync failed.");

                // 21.8 FormatEditorBox Preset & Format Text Sync
                var formatBox = new FormatEditorBox();
                formatBox.Format = "{0:F2} bar";
                if (formatBox.Format != "{0:F2} bar")
                    throw new Exception("FormatEditorBox Format sync failed.");
            }
    }
}
