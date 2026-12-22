// Can every level of Little Blue Hood be finished? Can every coin be reached, and all of
// them in one go? Is there a place from which the hero can't go on?
//
//     dotnet build projects/LittleBlueHood             # once, to get the content ready
//     dotnet run --project tools/LevelCheck            # all levels
//     dotnet run --project tools/LevelCheck -- mine    # one level
//
// It opens a small window, because the levels are loaded like in the game, and takes
// about a minute.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using LevelCheck;
using LittleBlueHood;
using Microsoft.Xna.Framework;

using var game = new CheckGame(args.FirstOrDefault());
game.Run();
return game.Problems == 0 ? 0 : 1;

internal class CheckGame : Game
{
    private readonly string _only;

    public CheckGame(string only)
    {
        _only = only;
        _ = new GraphicsDeviceManager(this)
            { PreferredBackBufferWidth = 320, PreferredBackBufferHeight = 180 };
        Content.RootDirectory = "Content";
        Window.Title = "Checking the levels...";
    }

    public int Problems { get; private set; }

    protected override void LoadContent()
    {
        var assets = new Assets(Content, GraphicsDevice);
        for (int i = 0; i < assets.Levels.Length; i++)
        {
            int number = i;
            if (_only == null || _only == Assets.LevelNames[i])
                Check(Assets.LevelNames[i], () => new Level(assets.Levels[number], assets));
        }
        Exit();
    }

    private void Check(string name, Func<Level> create)
    {
        var watch = Stopwatch.StartNew();
        // Tall levels have more places to go, so look at them a little less closely.
        float cell = create().Map.WorldBounds.Height > 600 ? 9f : 6f;

        Explorer all = new(create, cell);
        all.Explore();
        Console.WriteLine($"{name}: {all.Count:N0} situations in "
            + $"{watch.Elapsed.TotalSeconds:0} s, {all.Deaths:N0} of the moves were deadly");
        if (all.GaveUp)
            Problem("the level is too big to see everything, so the rest isn't certain");
        if (all.FirstExit < 0)
            Problem("the door can't be reached");
        else
            Console.WriteLine($"  the door can be reached in {all.FirstExit / 60f:0.0} s");
        foreach (string place in all.DeadEnds())
            Problem($"no way on from {place}");
        if (all.TimesInsideWalls > 0)
            Problem($"the hero was inside a wall {all.TimesInsideWalls} times");

        byte[] moves = new Explorer(create, cell).CollectEverything();
        if (moves != null)
        {
            Console.WriteLine("  all coins and the door in one go: "
                + $"{moves.Length / 60f:0.0} s");
            return;
        }
        Problem("found no way to get all the coins in one go");
        foreach (Vector2 coin in all.UnreachedCoins())
            Problem($"no way to the coin in {Explorer.Tile(coin)}");
    }

    private void Problem(string text)
    {
        Problems++;
        Console.WriteLine($"  PROBLEM: {text}");
    }
}
