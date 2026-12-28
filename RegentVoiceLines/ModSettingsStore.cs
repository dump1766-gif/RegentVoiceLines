using System.Runtime.CompilerServices;
using Godot;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Saves;

namespace MesugakiRegentVoicePack;

// Keeps the player's own settings outside the mod folder, so Workshop updates do not reset them.
//
// Uses the game's ModStorage where it exists (v0.115.0). Older versions (v0.111.1) lack it, so there we
// write the one file ModStorage would use; the setting then carries over when the game updates.
internal static class ModSettingsStore
{
    private const string ModId = "MesugakiRegentVoicePack";
    private const string FileName = "settings.json";

    // ModStorage's folder name for this mod id.
    private const string LegacyFolder = "mod_data/mesugakiregentvoicepack-bde069d9423dd306/data";

    private static readonly bool HasModStorage =
        typeof(SaveManager).Assembly.GetType("MegaCrit.Sts2.Core.Modding.ModStorage") != null;

    public static string? Read()
    {
        try
        {
            return HasModStorage ? ReadModStorage() : ReadLegacy();
        }
        catch (Exception ex)
        {
            VoiceLineLog.Warn($"Could not read saved settings: {ex.Message}");
            return null;
        }
    }

    public static void Write(string text)
    {
        try
        {
            if (!HasModStorage)
            {
                WriteLegacy(text);
            }
            else if (!WriteModStorage(text))
            {
                VoiceLineLog.Warn("The game refused to save the settings.");
            }
        }
        catch (Exception ex)
        {
            VoiceLineLog.Warn($"Could not save settings: {ex.Message}");
        }
    }

    // ModStorage may only be touched inside these two methods: running any method that mentions a missing
    // type fails, and NoInlining keeps them separate from their callers.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string? ReadModStorage()
    {
        var storage = ModStorage.For(ModId);
        return storage.Exists(FileName) ? storage.ReadText(FileName) : null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool WriteModStorage(string text) => ModStorage.For(ModId).WriteText(FileName, text);

    private static string? ReadLegacy()
    {
        var path = LegacyPath();
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }

    private static void WriteLegacy(string text)
    {
        var path = LegacyPath();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    private static string LegacyPath() =>
        ProjectSettings.GlobalizePath($"{UserDataPathProvider.GetAccountScopedBasePath(LegacyFolder)}/{FileName}");
}
