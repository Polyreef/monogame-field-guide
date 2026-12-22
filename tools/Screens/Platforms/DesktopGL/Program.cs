using Screens;

using var game = new Game1(args.Length > 0 ? args[0] : "fonts", args.Length > 1 ? args[1] : "out.png");
game.Run();
