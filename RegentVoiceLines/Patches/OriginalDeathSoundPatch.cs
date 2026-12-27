using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;

namespace MesugakiRegentVoicePack.Patches;

// The game plays its own Regent death sound at the same moment as our death line.
[HarmonyPatch(typeof(SfxCmd), nameof(SfxCmd.PlayDeath), typeof(Player))]
internal static class OriginalDeathSoundPatch
{
    internal static bool Prefix(Player player)
    {
        return !VoiceLineRuntime.ShouldMuteOriginalDeathSound(player);
    }
}
