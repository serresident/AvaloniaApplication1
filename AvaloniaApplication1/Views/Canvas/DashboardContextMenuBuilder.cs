using System;
using Avalonia.Controls;
using AvaloniaApplication1.Services;
using AvaloniaApplication1.ViewModels.Core;
using AvaloniaApplication1.ViewModels.Panels;
using AvaloniaApplication1.ViewModels.Widgets;

namespace AvaloniaApplication1.Views.Canvas
{
    /// <summary>
    /// Builds editor menus without owning pointer, selection or layout state.
    /// </summary>
    internal static class DashboardContextMenuBuilder
    {
        public static ContextMenu BuildCanvasMenu(DashboardViewModel dashboardVm, double col, double row)
        {
            var menu = new ContextMenu();

            if (dashboardVm.CanAssembleCollinear)
            {
                var assembleItem = new MenuItem { Header = "🔗  Собрать соосный узел" };
                assembleItem.Click += (_, _) => dashboardVm.AssembleCollinearNodeCommand.Execute(null);
                menu.Items.Add(assembleItem);
                menu.Items.Add(new Separator());
            }

            var addEditorItem = new MenuItem { Header = "➕  Добавить элемент..." };
            addEditorItem.Click += async (_, _) => await dashboardVm.AddWidgetAtAsync(col, row);
            menu.Items.Add(addEditorItem);

            var quickMenu = new MenuItem { Header = "⚡  Быстро добавить" };
            void AddQuickItem(string header, string type)
            {
                var item = new MenuItem { Header = header };
                item.Click += (_, _) => dashboardVm.AddQuickWidgetAt(type, col, row);
                quickMenu.Items.Add(item);
            }

            AddQuickItem("🚰  Задвижка / Клапан", "Valve");
            AddQuickItem("⚙️  Насос", "Pump");
            AddQuickItem("═  Трубопровод", "Pipe");
            AddQuickItem("🛢️  Бак / Емкость", "Tank");
            AddQuickItem("🔄  Теплообменник", "HeatExchanger");
            AddQuickItem("🧪  Реактор с мешалкой", "Reactor");
            AddQuickItem("📊  Датчик уровня", "LevelSensor");
            quickMenu.Items.Add(new Separator());
            AddQuickItem("📁  Окно-контейнер", "ContainerButton");
            AddQuickItem("🔢  Индикатор значения", "ValueDisplay");
            AddQuickItem("🎛️  Задатчик уставки", "SetValue");
            AddQuickItem("📈  График тренда", "RealTimeTrend");
            AddQuickItem("🔘  Кнопка управления", "CommandButton");
            AddQuickItem("💡  Сигнальная лампа", "PilotLight");
            AddQuickItem("🎚️  Ползунок", "Slider");
            menu.Items.Add(quickMenu);

            var pasteItem = new MenuItem { Header = "📋  Вставить", IsEnabled = WidgetClipboard.HasWidget };
            pasteItem.Click += (_, _) => dashboardVm.PasteWidgetAt(col, row);
            menu.Items.Add(pasteItem);
            menu.Items.Add(new Separator());

            var propertiesItem = new MenuItem { Header = "⚙️  Свойства..." };
            propertiesItem.Click += async (_, _) => await dashboardVm.OpenPropertiesCommand.ExecuteAsync(null);
            menu.Items.Add(propertiesItem);
            return menu;
        }

        public static ContextMenu BuildWidgetMenu(
            DashboardViewModel dashboardVm,
            WidgetViewModelBase targetVm,
            Action removeWidget)
        {
            var menu = new ContextMenu();

            var order = new MenuItem { Header = "Порядок объектов" };
            menu.Items.Add(order);
            AddCommandItem(order, "На передний план", () => dashboardVm.BringToFrontCommand.Execute(targetVm));
            AddCommandItem(order, "Переместить вперед", () => dashboardVm.BringForwardCommand.Execute(targetVm));
            AddCommandItem(order, "Переместить назад", () => dashboardVm.SendBackwardCommand.Execute(targetVm));
            AddCommandItem(order, "На задний план", () => dashboardVm.SendToBackCommand.Execute(targetVm));
            menu.Items.Add(new Separator());

            if (dashboardVm.CanAssembleCollinear)
            {
                AddCommandItem(menu, "🔗 Собрать соосный узел", () => dashboardVm.AssembleCollinearNodeCommand.Execute(null));
                menu.Items.Add(new Separator());
            }

            if (targetVm is ValveWidgetViewModel valveVm)
            {
                AddCommandItem(menu, "Присоединить трубы",
                    () => dashboardVm.AttachPipesToValveCommand.Execute(valveVm));
                AddCommandItem(menu, "Повернуть", () => valveVm.RotateCommand.Execute(null));
                menu.Items.Add(new Separator());
            }

            if (targetVm is ContainerButtonViewModel containerVm)
            {
                var openItem = new MenuItem { Header = "Открыть контейнер" };
                openItem.Click += async (_, _) => await containerVm.OpenContainerCommand.ExecuteAsync(null);
                menu.Items.Add(openItem);

                var pasteIntoItem = new MenuItem
                {
                    Header = "Вставить внутрь контейнера",
                    IsEnabled = WidgetClipboard.HasWidget
                };
                pasteIntoItem.Click += (_, _) => containerVm.PasteWidgetIntoContainer();
                menu.Items.Add(pasteIntoItem);
                menu.Items.Add(new Separator());
            }

            AddCommandItem(menu, "Свойства", () => dashboardVm.EditWidgetCommand.Execute(targetVm));
            menu.Items.Add(new Separator());
            AddCommandItem(menu, "Копировать", () => dashboardVm.CopyWidgetCommand.Execute(targetVm));

            var pasteItem = new MenuItem { Header = "Вставить", IsEnabled = WidgetClipboard.HasWidget };
            pasteItem.Click += (_, _) => dashboardVm.PasteWidgetCommand.Execute(null);
            menu.Items.Add(pasteItem);

            AddCommandItem(menu, "Дублировать", () => dashboardVm.DuplicateWidgetCommand.Execute(targetVm));
            AddCommandItem(menu, "Удалить", removeWidget);

            if (targetVm.Source != null &&
                (!string.IsNullOrEmpty(targetVm.Source.TagId) || !string.IsNullOrEmpty(targetVm.Source.Address)))
            {
                menu.Items.Add(new Separator());
                if (targetVm.IsOverridden)
                {
                    AddCommandItem(menu, "Снять ручное значение",
                        () => targetVm.ClearOverrideCommand.Execute(null));
                }
                else
                {
                    var overrideItem = new MenuItem { Header = "Задать вручную…" };
                    overrideItem.Click += async (_, _) => await targetVm.ForceOverrideCommand.ExecuteAsync(null);
                    menu.Items.Add(overrideItem);
                }
            }

            if (targetVm is PipeWidgetViewModel pipeVm)
            {
                menu.Items.Add(new Separator());
                AddCommandItem(menu,
                    pipeVm.IsEditingVertices ? "Завершить редактирование" : "Редактировать вершины",
                    () => pipeVm.ToggleEditingVerticesCommand.Execute(null));
                AddCommandItem(menu, "Автотрассировка (под 90°)",
                    () => dashboardVm.AutoRoutePipeCommand.Execute(pipeVm));
            }

            return menu;
        }

        private static void AddCommandItem(Avalonia.Controls.ItemsControl menu, string header, Action execute)
        {
            var item = new MenuItem { Header = header };
            item.Click += (_, _) => execute();
            menu.Items.Add(item);
        }
    }
}
