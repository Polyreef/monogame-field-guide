using Screens;

string scene = args.Length > 0 ? args[0] : "fonts";
string output = args.Length > 1 ? args[1] : "out.png";
using Microsoft.Xna.Framework.Game game =
    Pictures.Create(scene, output) ?? new Game1(scene, output);
game.Run();
