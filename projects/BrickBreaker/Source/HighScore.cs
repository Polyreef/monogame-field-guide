using System;
using System.IO;

namespace BrickBreaker;

// [snippet:HighScore]
/// <summary>
/// Remembers the best score in a small text file in the player's app data folder.
/// </summary>
public static class HighScore
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BrickBreaker", "highscore.txt");

    public static int Load()
    {
        try
        {
            return File.Exists(FilePath) && int.TryParse(File.ReadAllText(FilePath),
                out int score)
                ? score
                : 0;
        }
        catch (IOException)
        {
            return 0;          // unreadable: start from zero rather than crash
        }
        catch (UnauthorizedAccessException)
        {
            return 0;
        }
    }

    public static void Save(int score)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllText(FilePath, score.ToString());
        }
        // a lost high score isn't worth a crash
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
// [/snippet:HighScore]
