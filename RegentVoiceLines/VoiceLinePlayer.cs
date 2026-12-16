using Godot;

namespace MesugakiRegentVoicePack;

internal static class VoiceLinePlayer
{
    public static void PlayAudio(string path)
    {
        try
        {
            var data = ModFiles.ReadBytes(path);
            if (data == null)
            {
                VoiceLineLog.Warn($"Missing voice file: {path}");
                return;
            }

            var stream = AudioFileLoader.Load(path, data);
            if (stream == null)
            {
                return;
            }

            if (Engine.GetMainLoop() is not SceneTree tree)
            {
                VoiceLineLog.Warn("SceneTree not available; cannot play voice line.");
                return;
            }

            Callable.From(() => SpawnPlayer(tree, stream)).CallDeferred();
        }
        catch (Exception ex)
        {
            VoiceLineLog.Error($"Failed to play voice file {path}", ex);
        }
    }

    private static void SpawnPlayer(SceneTree tree, AudioStream stream)
    {
        var player = new AudioStreamPlayer
        {
            Stream = stream,
            Bus = "Master",
            VolumeDb = (float)VoiceLineRuntime.Config.VolumeDb
        };
        player.Finished += player.QueueFree;
        tree.Root.AddChild(player);
        player.Play();
    }
}
