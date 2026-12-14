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
    private static void RunTest06(MainViewModel mainVm, IServiceProvider sp)
    {
        // 6. Test DashboardPropertiesViewModel
        var propVm = new DashboardPropertiesViewModel(40, 1.0);
        propVm.SetCellSizePresetCommand.Execute(20);
        propVm.SetZoomPresetCommand.Execute(150);
        if (propVm.CellSize != 20 || propVm.ZoomPercent != 150 || Math.Abs(propVm.ZoomScale - 1.5) > 0.001)
            throw new Exception("DashboardPropertiesViewModel preset commands failed.");
        propVm.ResetDefaultsCommand.Execute(null);
        if (propVm.CellSize != 40 || propVm.ZoomPercent != 100 || Math.Abs(propVm.ZoomScale - 1.0) > 0.001)
            throw new Exception("DashboardPropertiesViewModel ResetDefaults failed.");

    }
}
