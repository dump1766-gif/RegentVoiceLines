using System.Text.Json;

namespace MesugakiRegentVoicePack;

internal sealed class VoiceLineConfig
{
    public bool Enabled { get; set; } = true;

    public List<string> TargetCharacterIds { get; set; } = ["REGENT"];

    public double NearDeathHpRatio { get; set; } = 0.25;

    public double GlobalCooldownSeconds { get; set; } = 0.45;

    public double VolumeDb { get; set; } = -1.94;

    public bool MuteOriginalDeathSound { get; set; } = true;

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

    public const string FileName = "voice_lines.json5";

    public static VoiceLineConfig Load()
    {
        var text = ModFiles.ReadText(FileName);

        VoiceLineConfig config;
        if (text != null)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            config = JsonSerializer.Deserialize<VoiceLineConfig>(text, options) ?? new VoiceLineConfig();
        }
        else
        {
            config = new VoiceLineConfig();
            VoiceLineLog.Warn($"{FileName} was not found in the mod folder; using defaults.");
        }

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
