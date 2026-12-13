using System;
using System.Linq;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.ViewModels.Widgets;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Panels;

public sealed record SymbolCard(string Title, GraphicLayer[] Layers);
public sealed record WidgetCard(string Key, string Title, string Icon);

public sealed partial class DrawingStudio
{
    public SymbolCard[] SymbolCards => _project.Symbols.Select(s =>
        new SymbolCard(s.Title, s.Parts.Select(p => new GraphicLayer(p)).ToArray())).ToArray();

    public WidgetCard[] WidgetCards => _factory.Descriptors.Where(d => d.Key != "Graphic").Select(d =>
    {
        var (title, icon) = d.Key switch
        {
            "Valve" => ("Клапан","M1,5 L19,15 V5 L1,15 Z"),
            "Pump" => ("Насос","M10,1 A9,9 0 1 0 10.1,1 M5,5 L16,10 L5,15 Z"),
            "Tank" => ("Ёмкость","M2,1 H18 V19 H2 Z M4,3 V9 H16 V3 Z"),
            "RealTimeTrend" => ("Тренд","M0,16 L6,5 L11,11 L18,1 L20,3 L11,15 L6,9 L2,18 Z"),
            "PilotLight" => ("Лампа","M10,1 A9,9 0 1 0 10.1,1"),
            "Slider" => ("Ползунок","M0,9 H20 V11 H0 Z M5,3 H9 V17 H5 Z"),
            "Pipe" => ("Труба","M1,1 H18 V19 H13 V6 H1 Z"),
            "Vessel" => ("Аппарат","M6,1 H14 L17,4 V16 L14,19 H6 L3,16 V4 Z"),
            "HeatExchanger" => ("Теплообменник","M1,3 H19 V6 H4 V9 H19 V17 H1 V14 H16 V12 H1 Z"),
            "Reactor" => ("Реактор","M9,0 H11 V12 H15 V14 H5 V12 H9 Z M2,4 H4 V17 H16 V4 H18 V19 H2 Z"),
            "LevelSensor" => ("Уровень","M1,1 H5 V19 H1 Z M7,3 H19 V5 H7 Z M7,9 H14 V11 H7 Z M7,15 H19 V17 H7 Z"),
            "StatePanel" => ("Состояния","M1,1 H9 V9 H1 Z M11,1 H19 V9 H11 Z M1,11 H19 V19 H1 Z"),
            "ContainerButton" => ("Контейнер","M0,4 H8 L10,7 H20 V18 H0 Z"),
            "CommandButton" => ("Команда","M4,2 L18,10 L4,18 Z"),
            "SetValue" => ("Уставка","M0,8 H8 V0 H12 V8 H20 V12 H12 V20 H8 V12 H0 Z"),
            _ => ("Значение","M0,3 H20 V17 H0 Z M2,5 V15 H18 V5 Z")
        };
        return new WidgetCard(d.Key, title, icon);
    }).ToArray();

    [RelayCommand] private void InsertWidget(WidgetCard item)
    {
        if (!_dashboard.ProjectContext.IsDesignMode) return;
        var config = _factory.Descriptors.Single(d => d.Key == item.Key).Create();
        config.Title = item.Title;
        config.Position = new() { Col = 1, Row = 1, SizeX = 4, SizeY = 3 };
        _dashboard.AddWidgetFromConfig(config);
        Inspect();
    }

    [RelayCommand] private void PlaceSymbol(SymbolCard item)
    {
        SelectedSymbol = item.Title;
        InsertSymbol();
    }

    public void ImportSymbol(GraphicConfig symbol, string[] skipped)
    {
        if (!_dashboard.ProjectContext.IsDesignMode) return;
        string original = symbol.Title;
        for (int n=2; _project.Symbols.Any(s => s.Title == symbol.Title); n++) symbol.Title = $"{original} {n}";
        _project.Symbols.Add(symbol);
        OnPropertyChanged(nameof(Symbols));
        OnPropertyChanged(nameof(SymbolCards));
        SelectedSymbol = symbol.Title;
        Status = skipped.Length == 0 ? "SVG добавлен в библиотеку" : "Пропущено • " + string.Join(", ",skipped);
    }
}
