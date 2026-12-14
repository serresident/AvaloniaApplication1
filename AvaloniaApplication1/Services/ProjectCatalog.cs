using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.Services;

public sealed class ProjectCatalog(string folder)
{
    private readonly string _file = Path.Combine(folder,"recent.json");
    public string[] Recent { get; private set; } = [];
    public bool Exists(string path) => File.Exists(path);

    public async Task RememberAsync(string path)
    {
        Directory.CreateDirectory(folder);
        string[] paths = [];
        if (File.Exists(_file))
        {
            try { paths = JsonSerializer.Deserialize<string[]>(await File.ReadAllTextAsync(_file)) ?? []; }
            catch (JsonException) { }
        }
        Recent = paths.Prepend(Path.GetFullPath(path)).Distinct(OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal).Take(12).ToArray();
        var temp = _file+"."+Guid.NewGuid();
        try
        {
            await File.WriteAllTextAsync(temp,JsonSerializer.Serialize(Recent));
            File.Move(temp,_file,true);
        }
        finally { File.Delete(temp); }
    }

    public static HmiConfiguration Template(string name, bool tank)
    {
        var project = new HmiConfiguration { SchemaVersion=ConfigMigrationService.CurrentSchemaVersion };
        project.Project.Name=name;
        if (tank)
        {
            project.Dashboard.Widgets.Add(new TankConfig { Title="Ёмкость", Position=new() { Row=2,Col=2,SizeX=5,SizeY=8 } });
            project.Dashboard.Widgets.Add(new ValueDisplayConfig { Title="Уровень", Position=new() { Row=2,Col=8,SizeX=5,SizeY=2 } });
        }
        return project;
    }

    public static async Task CreateAsync(string path, HmiConfiguration project)
    {
        await using var stream = new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None);
        await JsonSerializer.SerializeAsync(stream,project);
    }
}
