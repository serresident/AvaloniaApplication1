using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.Services;

public static class ProjectPackage
{
    private const int Maximum = 64*1024*1024;

    public static byte[] Pack(HmiConfiguration project)
    {
        // Symbols and graphic parts are embedded in the serialized configuration.
        var bytes = JsonSerializer.SerializeToUtf8Bytes(project);
        if (bytes.Length > Maximum) throw new InvalidDataException("Проект больше 64 МиБ");
        using var output = new MemoryStream();
        using (var zip = new ZipArchive(output,ZipArchiveMode.Create,true))
        {
            using (var stream = zip.CreateEntry("project.json").Open()) stream.Write(bytes);
            using var hash = zip.CreateEntry("sha256").Open();
            hash.Write(SHA256.HashData(bytes));
        }
        return output.ToArray();
    }

    public static HmiConfiguration Unpack(Stream input)
    {
        using var zip = new ZipArchive(input,ZipArchiveMode.Read,true);
        if (zip.Entries.Count!=2) throw new InvalidDataException("Неверный состав пакета");
        byte[] Read(string name, int limit)
        {
            var file = zip.GetEntry(name) ?? throw new InvalidDataException("Нет "+name);
            if (file.Length>limit) throw new InvalidDataException("Превышен размер "+name);
            using var stream = file.Open();
            var data = new byte[(int)file.Length];
            stream.ReadExactly(data);
            if (stream.ReadByte()!=-1) throw new InvalidDataException(name);
            return data;
        }
        var bytes = Read("project.json",Maximum);
        if (!SHA256.HashData(bytes).SequenceEqual(Read("sha256",32)))
            throw new InvalidDataException("Контрольная сумма не совпала");
        using var document = JsonDocument.Parse(bytes);
        foreach (var key in new[]{"Project","SchemaVersion","Dashboard","Mimic","Connections"})
            if (!document.RootElement.TryGetProperty(key,out var item) || item.ValueKind==JsonValueKind.Null)
                throw new InvalidDataException("Отсутствует "+key);
        var project = JsonSerializer.Deserialize<HmiConfiguration>(bytes) ?? throw new InvalidDataException();
        if (project.SchemaVersion is <1 or >ConfigMigrationService.CurrentSchemaVersion)
            throw new InvalidDataException("Неподдерживаемая версия");
        if (ConfigMigrationService.NeedsMigration(project)) ConfigMigrationService.Migrate(project);
        _ = ProjectCheck.Run(project);
        return project;
    }

    public static Task<HmiConfiguration> ReadAsync(string path) => Task.Run(() =>
    {
        using var input = File.OpenRead(path);
        return Unpack(input);
    });

    public static async Task ExportAsync(string path,HmiConfiguration project)
    {
        var data = Pack(project);
        await using var output = new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None);
        await output.WriteAsync(data);
    }

    public static string Compare(HmiConfiguration current,HmiConfiguration other)
    {
        var first = JsonSerializer.SerializeToElement(current);
        var second = JsonSerializer.SerializeToElement(other);
        var changed = first.EnumerateObject().Where(p =>
            p.Value.GetRawText()!=second.GetProperty(p.Name).GetRawText()).Select(p => p.Name);
        return $"{other.Project.Name} • формат {other.SchemaVersion}\nТеги {current.Tags.Count} → {other.Tags.Count}, символы {current.Symbols.Count} → {other.Symbols.Count}\nИзменённые разделы — "+string.Join(", ",changed.DefaultIfEmpty("нет"));
    }
}
