using Godot;

namespace CharacterVoiceLines;

internal static class AudioFileLoader
{
    public static AudioStream? Load(string path)
    {
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".wav" => WavLoader.Load(path),
            ".mp3" => Mp3Loader.Load(path),
            _ => Unsupported(path)
        };
    }

    private static AudioStream? Unsupported(string path)
    {
        VoiceLineLog.Warn($"Unsupported voice file type: {path}. Use .wav or .mp3.");
        return null;
    }
}
