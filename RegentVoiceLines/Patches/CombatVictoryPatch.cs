using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;

namespace MesugakiRegentVoicePack.Patches;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCombatVictory))]
internal static class CombatVictoryPatch
{
    internal static void Postfix(IRunState runState)
    {
        VoiceLineRuntime.OnCombatVictory(runState);
    }
}
