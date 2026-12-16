using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace MesugakiRegentVoicePack.Patches;

[HarmonyPatch(typeof(CardModel), "OnPlayWrapper")]
internal static class AttackPatch
{
    internal static void Postfix(CardModel __instance)
    {
        VoiceLineRuntime.OnCardPlayed(__instance);
    }
}
