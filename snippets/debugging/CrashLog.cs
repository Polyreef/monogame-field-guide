using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;

namespace Debugging;

// [snippet:CrashLog]
/// <summary>Writes a file describing a crash, for players to send you.</summary>
public static class CrashLog
{
    public static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PixelQuest", "Logs");

    public static string Write(Exception exception)
    {
        Directory.CreateDirectory(Folder);
        string name = $"crash-{DateTime.Now:yyyy-MM-dd-HHmmss}.txt";
        string path = Path.Combine(Folder, name);
        File.WriteAllText(path,
            $"Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n"
            + $"System: {RuntimeInformation.OSDescription}\n"
            + $".NET: {Environment.Version}\n"
            + $"MonoGame: {typeof(Game).Assembly.GetName().Version}\n\n"
            + exception);              // the type, message and full stack trace
        return path;
    }
}
// [/snippet:CrashLog]
