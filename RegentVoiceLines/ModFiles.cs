namespace MesugakiRegentVoicePack;

// Reads files shipped with this mod, and nothing outside the mod's own folder.
//
// The game's ModStorage API would do this for us, but it only exists in newer game versions
// (present in v0.115.0, missing in v0.111.1). Switch to ModStorage.ReadModFolderBytes/Text
// once the default Steam branch has it.
internal static class ModFiles
{
    private static readonly string? Root = FindRoot();

    public static byte[]? ReadBytes(string name)
    {
        var path = Resolve(name);
        return path == null ? null : File.ReadAllBytes(path);
    }

    public static string? ReadText(string name)
    {
        var path = Resolve(name);
        return path == null ? null : File.ReadAllText(path);
    }

    private static string? Resolve(string name)
    {
        if (Root == null) return null;

        var path = Path.GetFullPath(Path.Combine(Root, name.Replace('\\', '/').TrimStart('/')));
        if (!path.StartsWith(Root, StringComparison.OrdinalIgnoreCase))
        {
            VoiceLineLog.Warn($"Ignored a path outside the mod folder: {name}");
            return null;
        }

        return File.Exists(path) ? path : null;
    }

    private static string? FindRoot()
    {
        var folder = Path.GetDirectoryName(typeof(ModFiles).Assembly.Location);
        return string.IsNullOrEmpty(folder) ? null : Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
    }
}
