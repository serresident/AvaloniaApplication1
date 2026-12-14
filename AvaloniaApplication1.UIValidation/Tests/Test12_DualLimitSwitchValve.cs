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
    private static void RunTest12(MainViewModel mainVm, IServiceProvider sp)
    {
        var projContext = sp.GetRequiredService<IProjectContextService>();

        // 12. Test Dual Limit Switch Valve Feedback (4 States & Alarm Mismatch)
        Console.WriteLine("[Validation] Running Test 12: Dual Limit Switch Valve Feedback & Fault Logic...");
        var dualValveConfig = new ValveConfig
        {
            Type = "Valve",
            Title = "LV 22 (Прием)",
            ValveType = "CutOff",
            ActiveColor = "#00E676",
            InactiveColor = "#D50000",
            Source = new DataSourceConfig { ConnId = "wb", Address = "00012", DataType = "Bool" },
            FeedbackSource = new DataSourceConfig { ConnId = "wb", Address = "10016", DataType = "Bool" }, // SQH
            ClosedFeedbackSource = new DataSourceConfig { ConnId = "wb", Address = "10017", DataType = "Bool" }, // SQL
            Position = new WidgetPosition { Col = 5, Row = 5, SizeX = 6, SizeY = 6 }
        };

        var mockData = new MockDataCoreService();
        var dualValveVm = new ValveWidgetViewModel(dualValveConfig, mockData, projContext);

        if (!dualValveVm.HasClosedFeedbackSource || !dualValveVm.HasFeedbackSource)
            throw new Exception("dualValveVm failed to identify dual feedback sources.");

        // State 1: SQH=1, SQL=0 -> OPEN
        mockData.PublishTag(new TagData("wb", "00012", true));
        mockData.PublishTag(new TagData("wb", "10016", true));
        mockData.PublishTag(new TagData("wb", "10017", false));
        Dispatcher.UIThread.RunJobs();

        if (!dualValveVm.IsOpen || dualValveVm.IsMoving || dualValveVm.IsSensorFault || dualValveVm.DisplayValue != "ОТКРЫТ" || dualValveVm.Feedback != 100)
            throw new Exception($"Dual limit switch state 1 (OPEN) failed: IsOpen={dualValveVm.IsOpen}, DisplayValue='{dualValveVm.DisplayValue}', Feedback={dualValveVm.Feedback}");

        // State 2: SQH=0, SQL=1 -> CLOSED
        mockData.PublishTag(new TagData("wb", "00012", false));
        mockData.PublishTag(new TagData("wb", "10016", false));
        mockData.PublishTag(new TagData("wb", "10017", true));
        Dispatcher.UIThread.RunJobs();

        if (dualValveVm.IsOpen || dualValveVm.IsMoving || dualValveVm.IsSensorFault || dualValveVm.DisplayValue != "ЗАКРЫТ" || dualValveVm.Feedback != 0)
            throw new Exception($"Dual limit switch state 2 (CLOSED) failed: IsOpen={dualValveVm.IsOpen}, DisplayValue='{dualValveVm.DisplayValue}', Feedback={dualValveVm.Feedback}");

        // State 3: SQH=0, SQL=0 -> MOVING / TRANSIT
        mockData.PublishTag(new TagData("wb", "10016", false));
        mockData.PublishTag(new TagData("wb", "10017", false));
        Dispatcher.UIThread.RunJobs();

        if (dualValveVm.IsOpen || !dualValveVm.IsMoving || dualValveVm.IsSensorFault || dualValveVm.DisplayValue != "В ПУТИ" || dualValveVm.CurrentColor != "#FFB300")
            throw new Exception($"Dual limit switch state 3 (MOVING) failed: IsMoving={dualValveVm.IsMoving}, DisplayValue='{dualValveVm.DisplayValue}', Color='{dualValveVm.CurrentColor}'");

        // State 4: SQH=1, SQL=1 -> SENSOR FAULT / ALARM
        mockData.PublishTag(new TagData("wb", "10016", true));
        mockData.PublishTag(new TagData("wb", "10017", true));
        Dispatcher.UIThread.RunJobs();

        if (dualValveVm.IsOpen || dualValveVm.IsMoving || !dualValveVm.IsSensorFault || dualValveVm.DisplayValue != "АВАРИЯ ДАТЧИКОВ" || !dualValveVm.IsAlarmActive)
            throw new Exception($"Dual limit switch state 4 (SENSOR FAULT) failed: IsSensorFault={dualValveVm.IsSensorFault}, IsAlarmActive={dualValveVm.IsAlarmActive}");

        // Test ValveControlPopupViewModel binding with dual limit switches
        var popupVm = new ValveControlPopupViewModel(dualValveVm, () => { });
        if (!popupVm.HasClosedFeedbackSource || !popupVm.IsOpenLimitSwitch || !popupVm.IsClosedLimitSwitch || !popupVm.IsSensorFault)
            throw new Exception("ValveControlPopupViewModel did not correctly reflect dual limit switch state.");

    }
}
