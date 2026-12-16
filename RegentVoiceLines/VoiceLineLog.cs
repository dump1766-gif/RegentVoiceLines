using Godot;

namespace MesugakiRegentVoicePack;

internal static class VoiceLineLog
{
    private const string Prefix = "[MesugakiRegentVoicePack] ";

    public static void Info(string message) => GD.Print(Prefix + message);

    public static void Warn(string message) => GD.PushWarning(Prefix + message);

    public static void Error(string message, Exception? exception = null)
    {
        var fullMessage = exception == null ? message : $"{message}: {exception}";
        GD.PushError(Prefix + fullMessage);
    }
}
