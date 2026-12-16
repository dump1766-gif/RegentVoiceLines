using Godot;

namespace MesugakiRegentVoicePack;

internal static class AudioFileLoader
{
    public static AudioStream? Load(string name, byte[] data)
    {
        return Path.GetExtension(name).ToLowerInvariant() switch
        {
            ".wav" => WavLoader.Load(name, data),
            ".mp3" => Mp3Loader.Load(name, data),
            _ => Unsupported(name)
        };
    }

    private static AudioStream? Unsupported(string name)
    {
        VoiceLineLog.Warn($"Unsupported voice file type: {name}. Use .wav or .mp3.");
        return null;
    }
}
