using Avalonia.Input.Platform;
using Avalonia.VisualTree;
using System.Linq;
using AvaloniaApplication1.ViewModels.Windows.Tags;
using AvaloniaApplication1.ViewModels.Core;
using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AvaloniaApplication1.Views.Windows.Tags
{
    public partial class TagManagerWindow : Window
    {
        public TagManagerWindow()
        {
            InitializeComponent();
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            if (DataContext is TagManagerViewModel vm)
            {
                vm.CloseAction ??= Close;
                vm.ColumnsChanged += RefreshColumns;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Escape)
            {
                if (DataContext is TagManagerViewModel vm)
                {
                    vm.CloseCommand.Execute(null);
                }
                else
                {
                    Close();
                }
                e.Handled = true;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (DataContext is TagManagerViewModel vm) vm.ColumnsChanged -= RefreshColumns;
            base.OnClosed(e);
        }

        private void RefreshColumns()
        {
            foreach (var grid in this.GetVisualDescendants().OfType<Grid>().Where(g => g.Classes.Contains("tag-columns")))
                SetColumns(grid);
        }

        private void LoadColumns(object? sender, RoutedEventArgs e)
        {
            if (sender is Grid grid) SetColumns(grid);
        }

        private void SetColumns(Grid grid)
        {
            if (DataContext is not TagManagerViewModel vm) return;
            var order = vm.Order;
            var widths = vm.Widths;
            for (int i=0; i<order.Length; i++)
                grid.ColumnDefinitions[i].Width = new GridLength(widths[order[i]]);
            foreach (var child in grid.Children)
            {
                child.Tag ??= Grid.GetColumn(child);
                if (child.Tag is int index) Grid.SetColumn(child, Array.IndexOf(order,index));
            }
        }

        private async void CopyAddress(object? sender, RoutedEventArgs e)
        {
            if (DataContext is TagManagerViewModel { SelectedTag: { } tag } && Clipboard != null)
                await CopyText(tag.Address);
        }

        private async void CopyValue(object? sender, RoutedEventArgs e)
        {
            if (DataContext is TagManagerViewModel { SelectedTag: { } tag } && Clipboard != null)
                await CopyText(tag.LiveValue);
        }

        private async System.Threading.Tasks.Task CopyText(string text)
        {
            if (Clipboard == null) return;
            try { await Clipboard.SetTextAsync(text); }
            catch (Exception error)
            {
                if (DataContext is TagManagerViewModel vm) vm.StatusSummaryText = error.Message;
            }
        }

        private void OnRowDoubleTapped(object? sender, TappedEventArgs e)
        {
            if (DataContext is TagManagerViewModel vm && vm.SelectedTag != null)
            {
                vm.EditTagCommand.Execute(null);
            }
        }
    }
}
