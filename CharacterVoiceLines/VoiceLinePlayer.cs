using Godot;

namespace CharacterVoiceLines;

internal static class VoiceLinePlayer
{
    public static void PlayAudio(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                VoiceLineLog.Warn($"Missing voice file: {path}");
                return;
            }

            var stream = AudioFileLoader.Load(path);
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
