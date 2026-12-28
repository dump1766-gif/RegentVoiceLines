using System.Text.Json;
using Godot;

namespace MesugakiRegentVoicePack;

// The voice volume chosen on the game's sound settings page. Until the player moves that slider,
// volumeDb from voice_lines.json5 applies.
internal static class VoiceVolume
{
    private sealed class Saved
    {
        public int? VoiceVolumePercent { get; set; }
    }

    private static int? _percent;
    private static bool _loaded;
    private static bool _dirty;

    public static int Percent
    {
        get
        {
            Load();
            return _percent
                ?? Math.Clamp((int)Math.Round(Mathf.DbToLinear(VoiceLineRuntime.Config.VolumeDb) * 100), 0, 100);
        }
    }

    public static bool IsMuted => Percent == 0;

    public static float Db
    {
        get
        {
            Load();
            return _percent is { } percent
                ? (float)Mathf.LinearToDb(percent / 100.0)
                : (float)VoiceLineRuntime.Config.VolumeDb;
        }
    }

    public static void Set(int percent)
    {
        percent = Math.Clamp(percent, 0, 100);
        if (percent == Percent) return;
        _percent = percent;
        _dirty = true;
    }

    public static void Save()
    {
        if (!_dirty) return;
        _dirty = false;
        ModSettingsStore.Write(JsonSerializer.Serialize(new Saved { VoiceVolumePercent = _percent }));
        VoiceLineLog.Info($"Saved voice volume: {_percent}%.");
    }

    private static void Load()
    {
        if (_loaded) return;
        _loaded = true;

        try
        {
            var text = ModSettingsStore.Read();
            if (string.IsNullOrWhiteSpace(text)) return;
            if (JsonSerializer.Deserialize<Saved>(text)?.VoiceVolumePercent is { } percent)
            {
                _percent = Math.Clamp(percent, 0, 100);
                VoiceLineLog.Info($"Loaded voice volume: {_percent}%.");
            }
        }
        catch (Exception ex)
        {
            VoiceLineLog.Warn($"Saved settings are unreadable; using the default volume. {ex.Message}");
        }
    }
}
