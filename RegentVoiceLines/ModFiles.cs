using MegaCrit.Sts2.Core.Modding;

namespace MesugakiRegentVoicePack;

internal static class ModFiles
{
    // Must match "id" in MesugakiRegentVoicePack.json.
    public const string ModId = "MesugakiRegentVoicePack";

    private static ModStorage? _storage;

    // ModStorage.For only works once the mod is in the mod list, i.e. from the initializer onward.
    public static void Initialize()
    {
        _storage = ModStorage.For(ModId);
    }

    public static byte[]? ReadBytes(string name)
    {
        return _storage?.ReadModFolderBytes(Normalize(name));
    }

    public static string? ReadText(string name)
    {
        return _storage?.ReadModFolderText(Normalize(name));
    }

    private static string Normalize(string name)
    {
        return name.Replace('\\', '/').TrimStart('/');
    }
}
