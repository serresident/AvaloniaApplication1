using System;
using System.Collections.Generic;
using System.Linq;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.Services;

public sealed class TagReferences
{
    public sealed record Binding(string? Id, string Connection, string Address, string Type);
    public sealed record Link(string Path, Guid? Widget, Func<Binding> Read, Action<Binding> Write);
    public List<Link> Links { get; } = new();

    public TagReferences(HmiConfiguration config)
    {
        Visit(config.Dashboard.Widgets, "Панель");
        Visit(config.Mimic.Widgets, "Мнемосхема");
        Visit(config.Symbols, "Символы");
        int i = 0;
        foreach (var rule in config.BridgeRules)
        {
            i++;
            Bridge(rule.Source, $"Мост {i} / источник");
            Bridge(rule.Destination, $"Мост {i} / назначение");
        }
    }

    private void Bridge(BridgeEndpoint e, string path) =>
        Links.Add(new(path, null, () => new(e.TagId,e.ConnId,e.Address,""),
            v => (e.TagId,e.ConnId,e.Address) = (v.Id,v.Connection,v.Address)));

    private void Visit(IEnumerable<WidgetConfig> widgets, string parent)
    {
        foreach (var w in widgets)
        {
            var path = $"{parent} / {w.Title} [{w.Id.ToString()[..8]}]";
            void Source(DataSourceConfig d, string name) =>
                Links.Add(new(path+" / "+name,w.Id,() => new(d.TagId,d.ConnId,d.Address,d.DataType),
                    v => (d.TagId,d.ConnId,d.Address,d.DataType) = (v.Id,v.Connection,v.Address,v.Type)));
            foreach (var property in w.GetType().GetProperties())
                if (property.PropertyType == typeof(DataSourceConfig) && property.GetValue(w) is DataSourceConfig d)
                    Source(d,property.Name);
            if (w is ContainerButtonConfig c) Visit(c.Children,path);
            if (w is RealTimeTrendConfig t)
                for (int i=0;i<t.Pens.Count;i++) Source(t.Pens[i].Source,$"Перо {i+1}");
            if (w is GraphicConfig g)
            {
                int i=0;
                foreach (var p in g.Parts)
                    Links.Add(new($"{path} / Динамика {++i}",w.Id,() => new(p.TagId,"","",""),v => p.TagId=v.Id ?? ""));
            }
        }
    }

    public Link[] Find(string id) => Links.Where(l => string.Equals(l.Read().Id,id,StringComparison.OrdinalIgnoreCase)).ToArray();

    public static Action Replace(Link[] links, TagDefinition tag)
    {
        var before = links.Select(l => l.Read()).ToArray();
        var target = new Binding(tag.TagId,tag.ConnId,tag.Address,tag.DataType);
        foreach (var link in links) link.Write(target);
        return () => {
            for (int i=0;i<links.Length;i++) links[i].Write(before[i]);
        };
    }
}
