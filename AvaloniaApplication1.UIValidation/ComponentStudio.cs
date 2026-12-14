using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using AvaloniaApplication1.Controls.Actuation;
using AvaloniaApplication1.Controls.Indication;
using AvaloniaApplication1.Controls.Primitives;
using AvaloniaApplication1.Services;

namespace AvaloniaApplication1.UIValidation;

internal static class ComponentStudio
{
    private sealed record Sample(string Id, string Title, string[] Labels, Func<int, Control> Create);

    private static readonly Sample[] Samples =
    [
        new("Pump", "Насос", ["Остановлен", "Работает", "Авария"],
            i => new PumpControl { IsRunning = i == 1, IsFault = i == 2 }),
        new("Valve", "Клапан", ["Закрыт", "Открыт", "Сбой датчика"],
            i => new ValveControl { UseNativeLayout = true, IsOpen = i == 1, IsSensorFault = i == 2, ShowStaticAlarmIcon = i == 2 }),
        new("Tank", "Резервуар", ["15 %", "60 %", "95 % · авария"],
            i => new TankControl { Level = i switch { 0 => 15, 1 => 60, _ => 95 },
                MinValue = 0, MaxValue = 100, AlarmLow = 10, AlarmHigh = 90, IsHighAlarm = i == 2 }),
        new("PilotLight", "Индикатор", ["Выключен", "Включён", "Авария"],
            i => new PilotLightControl { IsOn = i == 1, IsFault = i == 2 }),
        new("Reactor", "Реактор", ["Остановлен", "Работает", "Перегрев"],
            i => new ReactorControl { Level = 55, Temperature = i == 2 ? 110 : 45,
                OperationalState = i == 1 ? EquipmentOperationalState.Running : EquipmentOperationalState.Stopped,
                HasTempAlarm = i == 2, IsFault = i == 2 }),
        new("LevelSensor", "Уровнемер", ["Нет связи", "Норма", "Верхний порог"],
            i => new LevelSensorControl { Value = i == 2 ? 95 : 52, IsOffline = i == 0,
                TagNumber = "LT-01", Unit = "%", MinValue = 0, MaxValue = 100, AlarmLow = 10, AlarmHigh = 90 }),
        new("HeatExchanger", "Теплообменник", ["Трубчатый", "Пластинчатый", "Без фланцев"],
            i => new HeatExchangerControl { ExchangerType = i == 1 ? "Plate" : "ShellAndTube", ShowFlanges = i != 2 })
    ];

    private static readonly ThemeVariant[] Themes =
        [ThemeVariant.Light, ThemeVariant.Dark, ThemeService.IndustrialGrayVariant];

    public static Window Create(string view)
    {
        var id = view.Split('.', 2);
        var sample = id.Length == 1 ? null : Samples.SingleOrDefault(s =>
            s.Id.Equals(id[1], StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Choose a widget: {string.Join(", ", Samples.Select(s => s.Id))}");
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*,*") };
        grid.Resources["HmiSuppressSteadyAnimations"] = true;
        for (int index = 0; index < Themes.Length; index++)
        {
            var theme = Themes[index];
            var scope = new ThemeVariantScope { RequestedThemeVariant = theme, Child = Panel(theme, sample) };
            Grid.SetColumn(scope, index);
            grid.Children.Add(scope);
        }
        return new Window
        {
            Title = "HMI Component Studio",
            SizeToContent = SizeToContent.WidthAndHeight,
            Content = grid
        };
    }

    private static Border Panel(ThemeVariant theme, Sample? sample)
    {
        IBrush Brush(string key) =>
            Application.Current!.TryGetResource(key, theme, out var value) && value is IBrush brush
                ? brush : throw new InvalidOperationException($"Missing {key} in {theme.Key}");
        var ink = Brush("ThemeTextPrimaryBrush");
        var card = Brush("ThemeCardBackgroundBrush");
        var panel = new StackPanel { Spacing = 6 };
        panel.Children.Add(new TextBlock
        {
            Text = $"{theme.Key}   /   {sample?.Id ?? "Обзор · 64 DIP"}",
            FontSize = 17, FontWeight = FontWeight.SemiBold, Foreground = ink, Margin = new Thickness(6)
        });

        void Add(Sample item, int size)
        {
            var group = new StackPanel { Spacing = 3 };
            group.Children.Add(new TextBlock
            {
                Text = sample == null ? item.Title : $"{item.Title}   ·   {size} × {size}",
                FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = ink
            });
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*,*") };
            for (int i = 0; i < item.Labels.Length; i++)
            {
                var widget = item.Create(i);
                widget.Classes.Add("studio-sample");
                widget.Name = $"{item.Id}_{theme.Key}_{size}_{i}";
                // Explicit test constraints exercise the control at its real layout size.
                widget.Width = widget.Height = size;
                var cell = new StackPanel { Spacing = 3, MinWidth = sample == null ? 112 : 154 };
                if (widget is ValveControl) widget.Margin = new Thickness(0, 0, 0, size * 0.08);
                cell.Children.Add(widget);
                cell.Children.Add(new TextBlock
                {
                    Text = item.Labels[i], HorizontalAlignment = HorizontalAlignment.Center,
                    FontSize = 12, Foreground = ink
                });
                Grid.SetColumn(cell, i);
                row.Children.Add(cell);
            }
            if (item.Id == "Valve") row.Margin = new Thickness(0, 4, 0, 0);
            group.Children.Add(row);
            panel.Children.Add(new Border
            {
                Background = card, CornerRadius = new CornerRadius(7),
                Padding = new Thickness(10, 5), Child = group
            });
        }

        if (sample == null)
            foreach (var item in Samples) Add(item, 64);
        else
            foreach (var size in new[] { 48, 96, 144 }) Add(sample, size);

        return new Border
        {
            Name = $"Studio_{theme.Key}", Background = Brush("ThemeBackgroundBrush"),
            Padding = new Thickness(10), Child = panel
        };
    }

    public static void Validate(Window window, string view)
    {
        int expected = (view.Contains('.') ? 3 : Samples.Length) * Themes.Length * 3;
        var widgets = window.GetVisualDescendants().OfType<Control>()
            .Where(c => c.Classes.Contains("studio-sample")).ToArray();
        if (widgets.Length != expected || widgets.Select(c => c.Name).Distinct().Count() != expected)
            throw new InvalidOperationException($"Expected {expected} unique samples, got {widgets.Length}.");
        foreach (var widget in widgets)
        {
            var parts = widget.Name!.Split('_');
            var size = int.Parse(parts[2]);
            if (!widget.IsEffectivelyVisible || widget.Bounds.Size != new Size(size, size) ||
                widget.ActualThemeVariant.Key.ToString() != parts[1])
                throw new InvalidOperationException($"Invalid sample {widget.Name}: {widget.Bounds}, {widget.ActualThemeVariant}");
        }
        Console.WriteLine($"[ComponentStudio] {expected} samples verified.");
    }
}
