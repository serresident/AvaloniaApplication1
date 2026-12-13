using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AvaloniaApplication1.Services;

public sealed class NotificationCenter
{
    private sealed record Notice(string Source,string Reason,DateTimeOffset First,DateTimeOffset Last,int Count,DateTimeOffset? Restored);
    private readonly List<Notice> _rows=[];
    private readonly object _gate=new();
    public void Report(string source,string reason)
    {
        lock (_gate)
        {
            var now=DateTimeOffset.Now;
            var index=_rows.FindIndex(n => n.Source==source && n.Reason==reason && n.Restored==null);
            if (index>=0)
            {
                var old=_rows[index];
                _rows.RemoveAt(index);
                _rows.Insert(0,old with { Last=now,Count=old.Count+1 });
            }
            else _rows.Insert(0,new(source,reason,now,now,1,null));
            if (_rows.Count>250) _rows.RemoveAt(250);
        }
    }
    public void Connection(string id,bool online)
    {
        var source="Связь / "+Clean(id);
        lock (_gate)
        {
            var index=_rows.FindIndex(n => n.Source==source && n.Restored==null);
            if (online && index>=0) _rows[index]=_rows[index] with { Restored=DateTimeOffset.Now };
            else if (!online && index<0) Report(source,"Драйвер не подключён");
        }
    }
    public static string Clean(string source) => Regex.IsMatch(source,@"^[\p{L}\d_. -]{1,80}$") ? source : "Скрытый источник";
    public string[] Snapshot()
    {
        lock (_gate)
            return _rows.Select(n => $"{n.First:dd.MM HH:mm:ss} — {n.Last:HH:mm:ss}   {n.Source}   {n.Reason} ×{n.Count}"+
                (n.Restored is {} t ? $"   Восстановлено {t:dd.MM HH:mm:ss}" : "")).ToArray();
    }
}
