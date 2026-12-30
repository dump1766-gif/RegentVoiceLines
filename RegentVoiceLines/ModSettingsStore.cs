using Godot;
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

    // Looked up by name, so the mod builds and runs on game versions with and without it.
    private static readonly Type? ModStorageType =
        typeof(SaveManager).Assembly.GetType("MegaCrit.Sts2.Core.Modding.ModStorage");

    public static string? Read()
    {
        try
        {
            return ModStorageType != null ? ReadModStorage() : ReadLegacy();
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
            if (ModStorageType == null)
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

    private static string? ReadModStorage() =>
        (bool)CallModStorage("Exists", FileName)! ? (string?)CallModStorage("ReadText", FileName) : null;

    private static bool WriteModStorage(string text) => (bool)CallModStorage("WriteText", FileName, text)!;

    // Every ModStorage method used here takes only strings.
    private static object? CallModStorage(string method, params object[] args)
    {
        var storage = FindMethod("For", 1).Invoke(null, [ModId]);
        return FindMethod(method, args.Length).Invoke(storage, args);
    }

    private static System.Reflection.MethodInfo FindMethod(string name, int argCount) =>
        ModStorageType!.GetMethod(name, Enumerable.Repeat(typeof(string), argCount).ToArray())
        ?? throw new MissingMethodException(ModStorageType.FullName, name);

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
