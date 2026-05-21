using System.Text.Json;
using System.Text.Json.Serialization;

namespace CharacterVoiceLines;

internal sealed class VoiceLineConfig
{
    public bool Enabled { get; set; } = true;

    public List<string> TargetCharacterIds { get; set; } = ["REGENT"];

    public double NearDeathHpRatio { get; set; } = 0.25;

    public double GlobalCooldownSeconds { get; set; } = 0.45;

    public double VolumeDb { get; set; } = 0.0;

    public Dictionary<string, double> EventCooldownSeconds { get; set; } = new(StringComparer.OrdinalIgnoreCase)
    {
        ["attack"] = 0.7,
        ["hurt"] = 0.9,
        ["nearDeath"] = 6.0,
        ["death"] = 0.0,
        ["enterBattle"] = 5.0,
        ["winBattle"] = 5.0
    };

    public Dictionary<string, List<string>> Lines { get; set; } = new(StringComparer.OrdinalIgnoreCase)
    {
        ["attack"] = [],
        ["hurt"] = [],
        ["nearDeath"] = [],
        ["death"] = [],
        ["enterBattle"] = [],
        ["winBattle"] = []
    };

    [JsonIgnore]
    public string ConfigPath { get; private set; } = string.Empty;

    [JsonIgnore]
    public string ModDirectory { get; private set; } = string.Empty;

    public static VoiceLineConfig Load()
    {
        var modDirectory = ResolveModDirectory();
        var configPath = Path.Combine(modDirectory, "voice_lines.json5");
        if (!File.Exists(configPath))
        {
            var legacyPath = Path.Combine(modDirectory, "voice_lines.json");
            if (File.Exists(legacyPath))
            {
                configPath = legacyPath;
            }
        }

        VoiceLineConfig config;
        if (File.Exists(configPath))
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            config = JsonSerializer.Deserialize<VoiceLineConfig>(File.ReadAllText(configPath), options) ?? new VoiceLineConfig();
        }
        else
        {
            config = new VoiceLineConfig();
            VoiceLineLog.Warn($"voice_lines.json5 was not found at {configPath}; using defaults.");
        }

        config.ConfigPath = configPath;
        config.ModDirectory = modDirectory;
        config.Normalize();
        return config;
    }

    public IReadOnlyList<string> LinesFor(string eventName)
    {
        return Lines.TryGetValue(eventName, out var lines) ? lines : [];
    }

    public double CooldownFor(string eventName)
    {
        return EventCooldownSeconds.TryGetValue(eventName, out var cooldown) ? cooldown : 0;
    }

    private static string ResolveModDirectory()
    {
        var assemblyPath = typeof(VoiceLineConfig).Assembly.Location;
        if (!string.IsNullOrWhiteSpace(assemblyPath))
        {
            var assemblyDirectory = Path.GetDirectoryName(assemblyPath);
            if (!string.IsNullOrWhiteSpace(assemblyDirectory))
            {
                return assemblyDirectory;
            }
        }

        return AppContext.BaseDirectory;
    }

    private void Normalize()
    {
        TargetCharacterIds = TargetCharacterIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id.Trim())
            .ToList();

        NearDeathHpRatio = Math.Clamp(NearDeathHpRatio, 0.01, 0.99);
        GlobalCooldownSeconds = Math.Max(0, GlobalCooldownSeconds);
        VolumeDb = Math.Clamp(VolumeDb, -60.0, 24.0);
    }
}
