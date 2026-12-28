using Godot;

namespace MesugakiRegentVoicePack;

internal static class VoiceLinePlayer
{
    private static readonly StringName SfxBus = "SFX";
    private static AudioStreamPlayer? _preview;

    public static void PlayAudio(string path, bool preview = false)
    {
        if (VoiceVolume.IsMuted) return;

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

            Callable.From(() => SpawnPlayer(tree, stream, preview)).CallDeferred();
        }
        catch (Exception ex)
        {
            VoiceLineLog.Error($"Failed to play voice file {path}", ex);
        }
    }

    private static void SpawnPlayer(SceneTree tree, AudioStream stream, bool preview)
    {
        if (preview && GodotObject.IsInstanceValid(_preview))
        {
            _preview!.QueueFree();
        }

        var player = new AudioStreamPlayer
        {
            Stream = stream,
            // The SFX bus follows both the SFX and the master volume sliders.
            Bus = AudioServer.GetBusIndex(SfxBus) >= 0 ? SfxBus : "Master",
            VolumeDb = VoiceVolume.Db
        };
        player.Finished += player.QueueFree;
        tree.Root.AddChild(player);
        player.Play();
        if (preview) _preview = player;
    }
}
