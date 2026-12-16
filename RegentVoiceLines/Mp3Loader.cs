using Godot;

namespace MesugakiRegentVoicePack;

internal static class Mp3Loader
{
    public static AudioStreamMP3? Load(string name, byte[] data)
    {
        try
        {
            return new AudioStreamMP3
            {
                Data = data
            };
        }
        catch (Exception ex)
        {
            VoiceLineLog.Error($"Failed to load MP3 file {name}", ex);
            return null;
        }
    }
}
