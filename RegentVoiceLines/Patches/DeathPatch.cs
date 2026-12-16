using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;

namespace MesugakiRegentVoicePack.Patches;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterDeath))]
internal static class DeathPatch
{
    internal static void Postfix(Creature creature)
    {
        VoiceLineRuntime.OnDeath(creature);
    }
}
