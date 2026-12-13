using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AvaloniaApplication1.Models.Config;

namespace AvaloniaApplication1.Services;

public sealed class ProjectRecovery(string root)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private string Folder(string project)
    {
        var path = Path.GetFullPath(project);
        if (OperatingSystem.IsWindows()) path = path.ToUpperInvariant();
        return Path.Combine(root, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path))));
    }

    public async Task StoreAsync(string project, byte[]? snapshot)
    {
        await _gate.WaitAsync();
        try
        {
            var folder = Folder(project);
            var target = Path.Combine(folder, "draft.json");
            if (snapshot == null) { if (File.Exists(target)) File.Delete(target); return; }
            Directory.CreateDirectory(folder);
            var temp = target + "." + Guid.NewGuid().ToString("N");
            try
            {
                await File.WriteAllBytesAsync(temp, snapshot);
                File.Move(temp, target, true);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
        finally { _gate.Release(); }
    }

    public async Task<HmiConfiguration?> ReadAsync(string project)
    {
        await _gate.WaitAsync();
        try
        {
            var path = Path.Combine(Folder(project), "draft.json");
            if (!File.Exists(path)) return null;
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<HmiConfiguration>(stream);
        }
        finally { _gate.Release(); }
    }

    public async Task BackupAsync(string project)
    {
        var directory = Directory.CreateDirectory(Folder(project));
        var path = Path.Combine(directory.FullName, $"backup-{DateTime.UtcNow:yyyyMMdd-HHmmss-fffffff}-{Guid.NewGuid():N}.json");
        await using (var input = File.OpenRead(project))
        await using (var output = File.Create(path + ".tmp"))
            await input.CopyToAsync(output);
        File.Move(path + ".tmp", path);
        foreach (var file in directory.GetFiles("backup-*.json").OrderByDescending(f => f.Name).Skip(10))
            file.Delete();
    }
}
