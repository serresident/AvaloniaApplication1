# Быстрый просмотр Avalonia

Из корня проекта в PowerShell

```powershell
# После правки исходников
.\scripts\render_ui.ps1 PumpFaceplateView -Fast -Diff
# Та же сборка, область одного контрола и подробное дерево
.\scripts\render_ui.ps1 PumpFaceplateView -NoBuild -Fast -Target TextBox -Tree
# Финальная проверка с пересборкой и тестами
.\scripts\render_ui.ps1 PumpFaceplateView -Diff
# Проверка самих режимов после первой сборки
.\scripts\test_preview.ps1
```

В Bash используйте `bash scripts/render_ui.sh PumpFaceplateView --fast --target=TextBox --tree --diff`. Опция -NoBuild доступна в PowerShell и использует последнюю сборку bin/preview без проверки изменений исходников.

В artifacts сначала смотрите ui_preview.png и ui_summary.txt. Отчёт показывает до 30 узлов и до 10 подозрений на переполнение или многоточие. Проверьте их визуально. Полный ui_tree.json создаётся в обычном режиме либо с -Tree. Координаты отчёта заданы в логических единицах, размеры PNG в пикселях.

-Target ищет уникальное видимое имя, затем тип. Снимок вырезается из окна с учётом перекрытий. Неоднозначный запрос завершается ошибкой.
-Diff сравнивает с последним снимком того же окна и цели в ui_history. Первый запуск создаёт образец. Изменения помечаются пурпурным в ui_diff.png, прошлый снимок доступен в ui_before.png. Динамические данные тоже считаются изменениями.
Запускайте команды последовательно, поскольку пути общие. Проверяйте код завершения. Быстрый режим пропускает общий набор тестов.

## HMI Component Studio

Каталог запускается в UIValidation без открытия рабочего окна HMI. Используются настоящие контролы с тестовыми значениями. Анимация вращения насоса подавлена локально для повторяемого сравнения.

```powershell
# Обзор в Light, Dark и IndustrialGray по 64 DIP
.\scripts\render_ui.ps1 ComponentStudio -Fast -Diff
# Один виджет в трёх размерах и трёх темах
.\scripts\render_ui.ps1 ComponentStudio.Pump -Fast -NoBuild
# Одна тема
.\scripts\render_ui.ps1 ComponentStudio.Pump -Fast -NoBuild -Target Studio_Light
# Только работающий насос, 96 DIP
.\scripts\render_ui.ps1 ComponentStudio.Pump -Fast -NoBuild -Target Pump_Dark_96_1 -Diff
# Полная проверка
.\scripts\render_ui.ps1 ComponentStudio -Diff
```

Имена целей имеют вид `Виджет_Тема_Размер_Индекс`. Для отдельного компонента доступны 48, 96 и 144 DIP. В общем обзоре размер 64 DIP. Индекс идёт слева направо.

| Виджет | 0 | 1 | 2 |
|---|---|---|---|
| Pump | Остановлен | Работает | Авария |
| Valve | Закрыт | Открыт | Сбой датчика |
| Tank | 15 % | 60 % | 95 %, авария |
| PilotLight | Выключен | Включён | Авария |
| Reactor | Остановлен | Работает | Перегрев |
| LevelSensor | Нет связи | Норма | Верхний порог |
| HeatExchanger | Трубчатый | Пластинчатый | Без фланцев |

Для добавления компонента расширьте Samples в AvaloniaApplication1.UIValidation/ComponentStudio.cs. Каталог проверяет количество, уникальность имён, видимость, размеры и тему. Контраст и выход графики за границы проверяйте по снимку.
