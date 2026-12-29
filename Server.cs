using System.Text.Json;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace Suantou.ScavFreedom;

public sealed record Settings(bool Enabled, int ScavCooldownSeconds);

[Injectable(TypePriority = OnLoadOrder.PostLoad + 96000)]
public sealed class Server(ISptLogger<Server> log, GlobalTable globals) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        try
        {
            string path = Path.Combine(Path.GetDirectoryName(typeof(Server).Assembly.Location)!, "config.json");
            var cfg = JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), new JsonSerializerOptions
            {
                RespectRequiredConstructorParameters = true,
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            }) ?? throw new InvalidDataException("Empty configuration.");
            if (!cfg.Enabled)
            {
                log.Info("[ScavFreedom] Disabled.");
                return Task.CompletedTask;
            }
            if (cfg.ScavCooldownSeconds < 0)
                throw new InvalidDataException("ScavCooldownSeconds must be nonnegative.");

            if (cfg.ScavCooldownSeconds == 0)
            {
                try { ZeroTimer.Install(); log.Info("[ScavFreedom] Zero timer hooks active."); }
                catch (Exception e) { log.Warning("[ScavFreedom] Timer patch incomplete: " + e.Message); }
            }
            var config = globals.Configuration;
            var previous = config.SavagePlayCooldown;
            config.SavagePlayCooldown = cfg.ScavCooldownSeconds;
            log.Info($"[ScavFreedom] Scav cooldown: {previous} -> {config.SavagePlayCooldown} seconds.");
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException or InvalidDataException)
        {
            log.Warning($"[ScavFreedom] No changes applied: {ex.Message}");
        }
        return Task.CompletedTask;
    }
}
