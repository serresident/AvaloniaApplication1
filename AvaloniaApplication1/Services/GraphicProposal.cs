using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.Services;

public sealed record GraphicProposal(DashboardConfig Draft,string Diff)
{
    private sealed record Move([property:JsonRequired] int Index,[property:JsonRequired] double Col,[property:JsonRequired] double Row);
    private sealed record Part(string Kind,[property:JsonRequired] double X,[property:JsonRequired] double Y,double Width,double Height,string Fill);
    private sealed record Proposal(Move[] Moves,Part[] Parts);
    public const string Format = "Верни только JSON без Markdown. Пример: "+
        """{"moves":[{"index":0,"col":1,"row":1}],"parts":[{"kind":"Ellipse","x":0,"y":0,"width":1,"height":1,"fill":"#22C55E"}]}"""+
        ". moves только для выделенных объектов. parts — один новый символ из Rectangle и Ellipse в координатах 0..1. Для ненужного массива верни [].";

    public static GraphicProposal Prepare(DashboardConfig copy,Guid[] selection,string json)
    {
        var options=new JsonSerializerOptions(JsonSerializerDefaults.General) {
            PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow };
        if (json.Length>65536) throw new JsonException();
        var proposal=JsonSerializer.Deserialize<Proposal>(json,options);
        if (proposal?.Parts is not { Length: <=64 } parts || proposal.Moves is not { Length: <=100 } moves ||
            moves.Length+parts.Length==0 || moves.Select(m=>m.Index).Distinct().Count()!=moves.Length) throw new JsonException();
        var diff=new List<string>();
        foreach (var move in moves)
        {
            if (move.Index<0 || move.Index>=selection.Length || !(move.Col>=0 && move.Col<=1000 && move.Row>=0 && move.Row<=1000))
                throw new JsonException();
            var w=copy.Widgets.Single(w=>w.Id==selection[move.Index]);
            if (w.LayerLocked || w.LayerHidden || w is PipeConfig) throw new JsonException();
            diff.Add($"#{move.Index} ({w.Position.Col}, {w.Position.Row}) → ({move.Col}, {move.Row})");
            w.Position.Col=move.Col;
            w.Position.Row=move.Row;
        }
        if (parts.Length>0)
        {
            var symbol=new GraphicConfig { Title="Символ AI",Position=new() { SizeX=5,SizeY=5,Row=1,Col=1 } };
            diff.Add("+ Символ 5×5 в (1, 1)");
            foreach (var p in parts)
            {
                if (p.Kind is not ("Rectangle" or "Ellipse") || !Regex.IsMatch(p.Fill,"^#[a-fA-F0-9]{6}$") ||
                    !(p.X>=0 && p.Y>=0 && p.Width>0 && p.Height>0 && p.X+p.Width<=1 && p.Y+p.Height<=1)) throw new JsonException();
                symbol.Parts.Add(new() { Kind=Enum.Parse<GraphicKind>(p.Kind),X=p.X,Y=p.Y,Width=p.Width,Height=p.Height,Fill=p.Fill });
                diff.Add($"+ {p.Kind} ({p.X}, {p.Y}) {p.Width}×{p.Height} {p.Fill}");
            }
            copy.Widgets.Add(symbol);
        }
        return new(copy,string.Join(Environment.NewLine,diff));
    }
}
