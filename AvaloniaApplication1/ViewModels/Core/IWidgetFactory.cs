using AvaloniaApplication1.Services;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.ViewModels.Core
{
    public interface IWidgetFactory
    {
        System.Collections.Generic.IEnumerable<WidgetDescriptor> Descriptors { get; }
        WidgetViewModelBase CreateWidgetViewModel(WidgetConfig config);
    }
}