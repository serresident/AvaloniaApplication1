using System.Text.Json;
using AvaloniaApplication1.Models.Config;
using AvaloniaApplication1.Services;

namespace AvaloniaApplication1.UIValidation;

public static partial class Program
{
    private static async Task TestRecoveryAsync()
    {
        var temp = Directory.CreateTempSubdirectory("hmi-recovery-");
        try
        {
            var path = Path.Combine(temp.FullName, "demo.json");
            var recovery = new ProjectRecovery(temp.FullName);
            var service = new ConfigurationService(recovery: recovery);
            var config = new HmiConfiguration();
            for (int i = 1; i <= 12; ++i)
            {
                config.Dashboard.CellSize = i;
                await service.SaveConfigurationAsync(config, path);
            }
            if (temp.GetFiles("backup-*.json", SearchOption.AllDirectories).Length != 10)
                throw new Exception("Backup retention");
            config.Dashboard.CellSize = 123;
            await recovery.StoreAsync(path, JsonSerializer.SerializeToUtf8Bytes(config));
            var restarted = new ProjectRecovery(temp.FullName);
            if ((await restarted.ReadAsync(path))?.Dashboard.CellSize != 123 ||
                (await service.LoadConfigurationAsync(path)).Dashboard.CellSize != 12 ||
                await restarted.ReadAsync(path + ".other") != null) throw new Exception("Recovery isolation");
            await restarted.StoreAsync(path, null);
            if (await restarted.ReadAsync(path) != null) throw new Exception("Draft remains");
        }
        finally { temp.Delete(true); }
    }
}
