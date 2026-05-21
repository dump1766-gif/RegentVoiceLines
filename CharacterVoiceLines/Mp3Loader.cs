using Godot;

namespace CharacterVoiceLines;

internal static class Mp3Loader
{
    public static AudioStreamMP3? Load(string path)
    {
        try
        {
            return new AudioStreamMP3
            {
                Data = File.ReadAllBytes(path)
            };
        }
        catch (Exception ex)
        {
            VoiceLineLog.Error($"Failed to load MP3 file {path}", ex);
            return null;
        }
    }
}
