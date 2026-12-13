using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaApplication1.Controls.Common;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Widgets;
using AvaloniaApplication1.Views.Canvas;
using AvaloniaApplication1.Views.Panels;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static void TestDrawingStudio(IServiceProvider sp, HmiConfiguration project)
    {
        using var core = new MockDataCoreService();
        var context = new ProjectContextService { IsDesignMode = true };
        var factory = new WidgetFactory(core, context, sp.GetRequiredService<IAlarmNotificationService>());
        foreach (var descriptor in factory.Descriptors)
            if (descriptor.Create().Type != descriptor.Key) throw new Exception("Descriptor and config disagree.");
        var scene = project.Mimic;
        scene.CellSize = 24;
        project.Tags.Add(new TagDefinition { TagId = "level", ConnId = "mock", Address = "01", DataType = "Float32" });
        core.TagManager.RegisterTag(project.Tags.Last());
        core.PublishTag(new TagData("mock", "01", 75.0));
        using var vm = new DashboardViewModel(scene, core, context, project, null, factory);
        var studio = vm.Studio;
        studio.IsOpen = true;
        var window = new Window { Width = 1200, Height = 800, Content = new DashboardView { DataContext = vm } };
        void Layout()
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
            Dispatcher.UIThread.RunJobs();
        }
        void Drag(Point start, Point end)
        {
            window.MouseMove(start);
            window.MouseDown(start, MouseButton.Left);
            window.MouseMove(end);
            window.MouseUp(end, MouseButton.Left);
            Layout();
        }
        try
        {
            window.Show();
            Layout();
            var tool = window.GetVisualDescendants().OfType<Button>().Single(b => b.CommandParameter as string == "Ellipse");
            var button = tool.TranslatePoint(new Point(20,12), window)!.Value;
            Drag(button, button);
            if (studio.Tool != "Ellipse") throw new Exception("Drawing tool not activated.");
            Drag(new Point(110,110), new Point(254,254));
            if (vm.Widgets.Single() is not GraphicViewModel first || first.Layers.Single().Part.Kind != GraphicKind.Ellipse)
                throw new Exception("Ellipse gesture failed.");
            first.Col = 6;
            first.OriginalConfig.Position.Col = 6;
            studio.Apply();
            if (first.Col != 6 || studio.Fields.Single(f => f.Label == "X").Value != "6")
                throw new Exception("Stale property editor changed geometry.");
            var widthField = studio.Fields.Single(f => f.Label == "Ширина");
            studio.PropertySearch = "Шир";
            if (!widthField.Matches || studio.Fields.Count(x => x.Matches) != 1) throw new Exception("Property search");
            studio.PropertySearch = "";
            widthField.Value = "-3";
            if (widthField.Error == null) throw new Exception("Expected inline validation");
            widthField.ResetCommand.Execute(null);
            if (widthField.Changed || widthField.Error != null) throw new Exception("Property reset");
            widthField.Value = "-3";
            studio.Apply();
            if (first.SizeX != 6) throw new Exception("Invalid width was committed.");
            studio.Inspect();
            studio.Action = GraphicAction.Rotation;
            studio.Tag = "level";
            studio.PreviewPercent = 50;
            if (studio.Preview.Single().Fraction != .5) throw new Exception("Preview not at midpoint.");
            studio.Apply();
            Layout();
            if (first.Layers.Single().Fraction != .75) throw new Exception("Live sample not applied: " + studio.Status);
            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            timer.Tick += (_, _) => frame.Continue = false;
            var activeLayer = first.Layers.Single();
            void Updated(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
            {
                if (activeLayer.Value == 25) frame.Continue = false;
            }
            activeLayer.PropertyChanged += Updated;
            try
            {
                timer.Start();
                core.PublishTag(new TagData("mock", "01", 25.0));
                Dispatcher.UIThread.PushFrame(frame);
            }
            finally
            {
                timer.Stop();
                activeLayer.PropertyChanged -= Updated;
            }
            if (activeLayer.Fraction != .25) throw new Exception("Live tag update timed out.");
            vm.UndoCommand.Execute(null);
            if (first.Layers.Single().Part.Action != GraphicAction.None) throw new Exception("Undo action failed.");
            vm.RedoCommand.Execute(null);
            if (first.Layers.Single().Part.Action != GraphicAction.Rotation) throw new Exception("Redo action failed.");
            studio.Choose("Rectangle");
            Drag(new Point(320,110), new Point(416,206));
            first.IsSelected = true;
            studio.SymbolName = "Module";
            studio.StoreSymbol();
            if (project.Symbols.Single().Parts.Count != 2) throw new Exception("Symbol missing parts.");
            studio.InsertSymbol();
            var copy = (GraphicViewModel)vm.Widgets.Last();
            if (copy.Layers.Count != 2 || copy.Id == project.Symbols[0].Id) throw new Exception("Insert failed.");
            studio.LayerIndex = 1;
            window.UpdateLayout();
            var fill = studio.PartFields.Single(f => f.Label == "Заливка");
            var picker = window.GetVisualDescendants().OfType<ColorPickerBox>()
                .Single(p => ReferenceEquals(p.Parent?.DataContext, fill));
            fill.Value = "#123456";
            if (picker.SelectedColorHex != fill.Value) throw new Exception("Не обновилась палитра слоя");
            var anchor = picker.FindControl<Button>("SwatchButton")!;
            var palette = (Flyout)anchor.Flyout!;
            palette.ShowAt(anchor);
            Dispatcher.UIThread.RunJobs();
            var swatch = ((Control)palette.Content!).GetVisualDescendants().OfType<Button>()
                .First(b => b.Tag is string);
            swatch.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            palette.Hide();
            if (fill.Value != (string)swatch.Tag!) throw new Exception("Не выбран образец палитры");
            var hex = picker.GetVisualDescendants().OfType<TextBox>().Single();
            hex.SetCurrentValue(TextBox.TextProperty, "#ABCDEF");
            if (fill.Value != "#ABCDEF") throw new Exception("Не обновилась заливка слоя");
            studio.Apply();
            if (copy.Layers[1].Part.Fill != "#ABCDEF" || project.Symbols[0].Parts[1].Fill == "#ABCDEF")
                throw new Exception("Instance properties leaked into the library.");
            studio.Choose("Polygon");
            foreach (var p in new[] { new Point(110,355), new Point(245,355), new Point(180,450), new Point(180,450) })
                Drag(p, p);
            if (vm.Widgets.Count != 4 || ((GraphicConfig)vm.Widgets.Last().OriginalConfig).Parts[0].Points.Count != 3)
                throw new Exception($"Polygon double-click did not commit three vertices: {vm.Widgets.Count} objects.");
            Layout();
            var polygon = (GraphicViewModel)vm.Widgets.Last();
            var surface = window.GetVisualDescendants().OfType<GraphicSurface>().First(x => x.DataContext == polygon);
            var shape = surface.Children.First();
            var initialPoint = polygon.Layers[0].Part.Points[0];
            var handle = shape.TranslatePoint(new Point(initialPoint.X * shape.Bounds.Width,
                initialPoint.Y * shape.Bounds.Height), window)!.Value;
            var vertexTool = window.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>()
                .Single(x => x.Name == "VertexButton");
            vertexTool.IsChecked = true;
            Drag(handle, handle + new Point(16,16));
            vertexTool.IsChecked = false;
            if (polygon.Layers[0].Part.Points[0] == initialPoint) throw new Exception("Vertex drag failed");
            vm.Undo();
            if (polygon.Layers[0].Part.Points[0] != initialPoint) throw new Exception("Vertex undo failed");
            studio.Choose("Polyline");
            Drag(new Point(300,355), new Point(300,355));
            window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            if (studio.Tool != "Select" || vm.Widgets.Count != 4) throw new Exception("Escape did not cancel drawing.");
            foreach (var kind in new[] { GraphicKind.Line, GraphicKind.Polyline, GraphicKind.Text })
                studio.Draw(kind, new WidgetPosition { Col = 2, Row = 13, SizeX = 4, SizeY = 3 },
                    kind == GraphicKind.Text ? [] : [new(0,0), new(1,0), new(.5,1)]);
            Layout();
            if (vm.Widgets.Count != 7) throw new Exception("Expected seven graphics.");
        }
        finally { window.Close(); }
    }
}
