using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;

namespace MesugakiRegentVoicePack.Patches;

[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCombatStart))]
internal static class CombatStartPatch
{
    internal static void Postfix(IRunState runState)
    {
        VoiceLineRuntime.OnCombatStart(runState);
    }
}
