using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;

namespace MesugakiRegentVoicePack.Patches;

// Adds a voice volume row under the game's own SFX volume, by copying that row. If the settings page
// ever changes, the row is simply left out and the voice lines keep working.
[HarmonyPatch(typeof(NSettingsPanel), nameof(NSettingsPanel._Ready))]
internal static class VolumeRowPatch
{
    internal const string SliderName = "MesugakiVoiceVolumeSlider";
    private const string RowName = "MesugakiVoiceVolume";

    // Runs before the panel measures itself and links its rows for controller navigation.
    internal static void Prefix(NSettingsPanel __instance)
    {
        if (__instance.Name != "SoundSettings") return;

        Node? row = null;
        try
        {
            var content = __instance.GetNode("VBoxContainer");
            if (content.HasNode(RowName)) return;

            // Signals are not copied: the copy must not drive the SFX volume.
            const int flags = (int)(Node.DuplicateFlags.Groups | Node.DuplicateFlags.Scripts
                | Node.DuplicateFlags.UseInstantiation);
            var sfxRow = content.GetNode("SfxVolume");
            row = sfxRow.Duplicate(flags);
            row.Name = RowName;
            row.GetNode("SfxSlider").Name = SliderName;
            row.GetNode<RichTextLabel>("Label").Text = Label();

            var divider = content.GetChild(sfxRow.GetIndex() + 1) as ColorRect;

            content.AddChild(row);
            content.MoveChild(row, sfxRow.GetIndex() + 1);
            if (divider?.Duplicate(flags) is { } line)
            {
                line.Name = RowName + "Divider";
                content.AddChild(line);
                content.MoveChild(line, sfxRow.GetIndex() + 1);
            }

            VoiceLineLog.Info("Added the voice volume slider to the sound settings.");
        }
        catch (Exception ex)
        {
            row?.QueueFree();
            VoiceLineLog.Warn($"Could not add the voice volume slider: {ex.Message}");
        }
    }

    private static string Label() => LocManager.Instance?.Language switch
    {
        "zht" => "儲君語音音量",
        "zhs" => "储君语音音量",
        "jpn" => "リージェント ボイス音量",
        _ => "Regent Voice Volume"
    };
}

// The copied row still carries the game's SFX slider script. Give our copy its own behavior instead.
[HarmonyPatch(typeof(NSfxVolumeSlider), nameof(NSfxVolumeSlider._Ready))]
internal static class VolumeSliderPatch
{
    private static readonly System.Reflection.MethodInfo ConnectSignals =
        AccessTools.Method(typeof(NSettingsSlider), "ConnectSignals");

    internal static bool Prefix(NSfxVolumeSlider __instance)
    {
        if (__instance.Name != VolumeRowPatch.SliderName) return true;

        try
        {
            ConnectSignals.Invoke(__instance, null);

            var slider = __instance.GetNode<NSlider>("Slider");
            slider.SetValueWithoutAnimation(VoiceVolume.Percent);
            slider.ValueChanged += value => VoiceVolume.Set((int)Math.Round(value));
            slider.MouseReleased += _ =>
            {
                VoiceVolume.Save();
                VoiceLineRuntime.PlayPreview();
            };

            // Controller and keyboard changes have no release event; save when the page goes away.
            __instance.VisibilityChanged += VoiceVolume.Save;
            __instance.TreeExiting += VoiceVolume.Save;
        }
        catch (Exception ex)
        {
            VoiceLineLog.Warn($"Could not set up the voice volume slider: {ex.Message}");
            __instance.GetParent<Control>().Visible = false;
        }

        return false;
    }
}
