using System;
using System.Collections.Generic;
using System.Linq;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services.Piping;

namespace AvaloniaApplication1.Services;

public sealed record ProjectIssue(bool Error, string Message, Guid? Widget = null)
{
    public override string ToString() => (Error ? "Ошибка • " : "Предупреждение • ") + Message;
}

public static class ProjectCheck
{
    public static ProjectIssue[] Run(HmiConfiguration project)
    {
        var issues = new List<ProjectIssue>();
        var connections = project.Connections.Select(c => c.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var tag in project.Tags)
        {
            if (string.IsNullOrWhiteSpace(tag.TagId) || !tags.Add(tag.TagId))
                issues.Add(new(true,$"Пустой или повторный ID тега «{tag.TagId}»"));
            if (!connections.Contains(tag.ConnId) || string.IsNullOrWhiteSpace(tag.Address))
                issues.Add(new(true,$"Тег {tag.TagId} — проверьте подключение и адрес ({tag.ConnId})"));
        }
        foreach (var link in new TagReferences(project).Links)
        {
            var source = link.Read();
            if (!string.IsNullOrWhiteSpace(source.Id))
            {
                used.Add(source.Id);
                if (!tags.Contains(source.Id)) issues.Add(new(true,$"{link.Path} — нет тега {source.Id}",link.Widget));
            }
            else if ((!string.IsNullOrEmpty(source.Connection) || !string.IsNullOrEmpty(source.Address)) &&
                     (!connections.Contains(source.Connection) || string.IsNullOrWhiteSpace(source.Address)))
                issues.Add(new(true,$"{link.Path} — проверьте подключение и адрес ({source.Connection})",link.Widget));
        }
        foreach (var id in tags.Except(used,StringComparer.OrdinalIgnoreCase))
            issues.Add(new(false,$"Тег {id} не используется"));
        void Check(IEnumerable<WidgetConfig> widgets, string screen)
        {
            foreach (var w in widgets)
            {
                var title = screen+" / "+w.Title;
                if (w.GetType().GetProperty("MinValue")?.GetValue(w) is double min &&
                    w.GetType().GetProperty("MaxValue")?.GetValue(w) is double max &&
                    (!(min < max) || !double.IsFinite(min) || !double.IsFinite(max)))
                    issues.Add(new(true,title+" — неверный диапазон",w.Id));
                if (w is PipeConfig pipe)
                {
                    var points = PipePointsSerializer.Parse(pipe.PipePoints);
                    if (points.Count<2 || points[0]==points[^1] || points.Any(p => !double.IsFinite(p.X) || !double.IsFinite(p.Y)))
                        issues.Add(new(false,title+" — проверьте концы трубы",w.Id));
                }
                if (w is ContainerButtonConfig child) Check(child.Children,title);
            }
        }
        Check(project.Dashboard.Widgets,"Панель");
        Check(project.Mimic.Widgets,"Мнемосхема");
        return issues.OrderByDescending(i => i.Error).ToArray();
    }
}
