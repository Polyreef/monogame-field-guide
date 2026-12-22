// [snippet:Steam]
using System;
using Steamworks;

/// <summary>Achievements on Steam. Without Steam, the game works as usual.</summary>
public static class Steam
{
    public static bool IsRunning { get; private set; }

    public static void Start()          // before the game starts, in Program.cs
    {
        ESteamAPIInitResult result = SteamAPI.InitEx(out string message);
        IsRunning = result == ESteamAPIInitResult.k_ESteamAPIInitResult_OK;
        if (!IsRunning)
            Console.Error.WriteLine($"Playing without Steam: {message}");
    }

    public static void Update()         // in every frame
    {
        if (IsRunning)
            SteamAPI.RunCallbacks();    // delivers Steam's answers and events
    }

    public static void Unlock(string achievement)
    {
        if (!IsRunning)
            return;
        SteamUserStats.SetAchievement(achievement);
        SteamUserStats.StoreStats();    // sends it, and shows the pop-up
    }

    public static void Stop()           // after the game has ended
    {
        if (IsRunning)
            SteamAPI.Shutdown();
    }
}
// [/snippet:Steam]
