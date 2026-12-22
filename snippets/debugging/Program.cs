using System;
using Debugging;

// [snippet:Program]
// Runs when an exception isn't caught anywhere, in any thread. The game
// still ends afterwards, as it would have without this.
AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
{
    string path = CrashLog.Write((Exception)e.ExceptionObject);
    Console.Error.WriteLine($"The game crashed. Details are in {path}");
};

using var game = new DebugGame();
game.Run();
// [/snippet:Program]
