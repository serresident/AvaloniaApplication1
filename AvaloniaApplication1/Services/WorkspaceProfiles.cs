using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AvaloniaApplication1.Services;

public sealed record WorkspaceProfile(int X,int Y,double Width,double Height,bool Tree,bool Inspector,
    bool History,string Density,Dictionary<string,string> Shortcuts);

public sealed class WorkspaceProfiles
{
    private readonly string _folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AvaloniaApplication1","Workspaces");
    private string FileName(int slot) => Path.Combine(_folder,$"layout-{slot}.json");
    public WorkspaceProfile? Read(int slot) => File.Exists(FileName(slot))
        ? JsonSerializer.Deserialize<WorkspaceProfile>(File.ReadAllBytes(FileName(slot))) : null;
    public void Save(int slot, WorkspaceProfile profile)
    {
        Directory.CreateDirectory(_folder);
        var file=FileName(slot);
        File.WriteAllBytes(file+".tmp",JsonSerializer.SerializeToUtf8Bytes(profile));
        File.Move(file+".tmp",file,true);
    }
}
