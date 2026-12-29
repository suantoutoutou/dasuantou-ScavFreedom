using SPTarkov.Server.Core.Models.Spt.Mod;

namespace Suantou.ScavFreedom;

public record Metadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.suantou.scavfreedom";
    public string Name { get; init; } = "Suantou.ScavFreedom";
    public string Author { get; init; } = "suantoutoutou";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public bool HasPrepatcher { get; init; }
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "Suantou.ScavFreedom License 1.0";
}


