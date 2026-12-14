using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Windows.Common;

namespace AvaloniaApplication1.Views.Windows.Common;

public partial class MainWindow
{
    private readonly WorkspaceProfiles _profiles=new();
    private readonly KeyBinding[] _shortcuts;
    private readonly KeyGesture[] _defaults;
    private KeyBinding? Chosen(MainViewModel vm)
    {
        var i=Array.IndexOf(vm.CommandNames,vm.ChosenCommand);
        return i>=0 && i<_shortcuts.Length && KeyBindings.Contains(_shortcuts[i]) ? _shortcuts[i] : null;
    }

    private void CommandPicked(object? sender, SelectionChangedEventArgs args)
    {
        if (DataContext is MainViewModel vm && sender is ListBox { SelectedItem:string name })
        {
            vm.ChosenCommand=name;
            vm.KeyText=Chosen(vm)?.Gesture?.ToString() ?? "";
        }
    }

    private void RunChosen(object? sender,RoutedEventArgs args)
    {
        if (DataContext is not MainViewModel vm || Chosen(vm) is not {} key ||
            key.Command?.CanExecute(key.CommandParameter)!=true) return;
        vm.HidePaletteCommand.Execute(null);
        key.Command.Execute(key.CommandParameter);
    }

    private void AssignKey(object? sender,RoutedEventArgs args)
    {
        if (DataContext is not MainViewModel vm || Chosen(vm) is not {} key) return;
        try
        {
            var chosen=KeyGesture.Parse(vm.KeyText);
            var index=Array.FindIndex(_shortcuts,k => k!=key && Equals(k.Gesture,chosen));
            if (index>=0) { vm.KeyHint="Занято — "+vm.CommandNames[index]; return; }
            if (chosen.Key is Key.Escape or Key.F11 or Key.None ||
                (chosen.Key==Key.P && chosen.KeyModifiers.HasFlag(KeyModifiers.Control)) ||
                (chosen.KeyModifiers==KeyModifiers.None && (chosen.Key<Key.F1 || chosen.Key>Key.F24)))
            { vm.KeyHint="Системная клавиша или нет модификатора"; return; }
            key.Gesture=chosen;
            vm.KeyHint="Назначено "+chosen;
        }
        catch (Exception) { vm.KeyHint="Неверное сочетание клавиш"; }
    }

    private void SaveSlot(object? sender,RoutedEventArgs args)
    {
        if (DataContext is MainViewModel vm) SaveWorkspace(vm.Slot);
    }
    private void LoadSlot(object? sender,RoutedEventArgs args)
    {
        if (DataContext is MainViewModel vm) RestoreWorkspace(vm.Slot);
    }
    private void SaveWorkspace(int slot)
    {
        if (DataContext is not MainViewModel { HasLocalStorage:true, Dashboard:{} screen } vm) return;
        try
        {
            var keys=_shortcuts.Select((k,i) => (i,k)).ToDictionary(x => _defaults[x.i].ToString(),x => x.k.Gesture!.ToString());
            _profiles.Save(slot,new(Position.X,Position.Y,Bounds.Width,Bounds.Height,screen.TreeOpen,
                screen.Studio.IsOpen,screen.IsHistoryPanelOpen,vm.Density,keys));
            vm.KeyHint="Профиль записан";
        }
        catch (Exception ex) { vm.KeyHint=ex.Message; }
    }

    private void RestoreWorkspace(int slot)
    {
        if (DataContext is not MainViewModel { HasLocalStorage:true } vm) return;
        try
        {
            if (_profiles.Read(slot) is not {} profile) { vm.KeyHint="Нет сохранённого профиля"; return; }
            var point=new PixelPoint(profile.X,profile.Y);
            var display=Screens.ScreenFromPoint(point) ?? Screens.Primary;
            if (display!=null)
            {
                var area=display.WorkingArea;
                Width=Math.Min(Math.Max(MinWidth,profile.Width),area.Width/display.Scaling);
                Height=Math.Min(Math.Max(MinHeight,profile.Height),area.Height/display.Scaling);
                Position=new PixelPoint(Math.Clamp(point.X,area.X,Math.Max(area.X,area.Right-(int)(Width*display.Scaling))),
                    Math.Clamp(point.Y,area.Y,Math.Max(area.Y,area.Bottom-(int)(Height*display.Scaling))));
            }
            var keys=_defaults.Select(k => profile.Shortcuts.TryGetValue(k.ToString(),out var text) ? KeyGesture.Parse(text) : k).ToArray();
            if (keys.Distinct().Count()==keys.Length)
                for (int i=0;i<keys.Length;i++) _shortcuts[i].Gesture=keys[i];
            if (vm.Dashboard is {} screen && vm.ProjectContext.IsDesignMode)
            {
                screen.TreeOpen=profile.Tree;
                screen.Studio.IsOpen=profile.Inspector;
                screen.IsHistoryPanelOpen=profile.History;
                vm.SetDensityCommand.Execute(profile.Density);
            }
            vm.KeyHint="Профиль загружен";
        }
        catch (Exception ex) { vm.KeyHint=ex.Message; }
    }
}
