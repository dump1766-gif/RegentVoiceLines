using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace MesugakiRegentVoicePack;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    private const string HarmonyId = "dump.sts2.mesugaki_regent_voice_pack";

    public static void Initialize()
    {
        ModFiles.Initialize();
        VoiceLineRuntime.Initialize();

        var harmony = new Harmony(HarmonyId);
        harmony.PatchAll(typeof(ModEntry).Assembly);

        VoiceLineLog.Info("Mesugaki Regent Voice Pack initialized.");
    }
}
