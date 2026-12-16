using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;

namespace MesugakiRegentVoicePack.Patches;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterDamageReceived))]
internal static class DamagePatch
{
    internal static void Postfix(Creature target, DamageResult result)
    {
        VoiceLineRuntime.OnDamageReceived(target, result);
    }
}
