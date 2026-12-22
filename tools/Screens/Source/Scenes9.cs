// Illustration and checks for the "Mobile, consoles and the web" chapter.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;
using Mobile;

namespace Screens;

public partial class Game1
{
    private static TouchCollection Touches(params TouchLocation[] t) => new TouchCollection(t);

    private void TouchControls()
    {
        const int W = 960, H = 540;
        float unit = H / 10f;
        var stick = new VirtualStick(new Rectangle(0, H / 3, W / 2, H * 2 / 3),
            new Vector2(unit * 2.2f, H - unit * 2.2f)) { Radius = unit * 1.3f };
        var jump = new TouchButton(new Vector2(W - unit * 1.8f, H - unit * 2.4f), unit * 0.95f, "A");
        var fire = new TouchButton(new Vector2(W - unit * 4.1f, H - unit * 1.5f), unit * 0.8f, "B");

        // ---- logic checks ----
        void Report(string what) => Console.WriteLine($"{what}: active={stick.IsActive} direction=({stick.Direction.X:0.000}, {stick.Direction.Y:0.000}) length={stick.Direction.Length():0.000}");
        Console.WriteLine($"radius {stick.Radius}");
        stick.Update(Touches(new TouchLocation(1, TouchLocationState.Pressed, new Vector2(200, 450))));
        Report("press at (200,450)");
        stick.Update(Touches(new TouchLocation(1, TouchLocationState.Moved, new Vector2(260, 420))));
        Report("move to (260,420)");
        stick.Update(Touches(new TouchLocation(1, TouchLocationState.Moved, new Vector2(400, 450))));
        Report("move to (400,450)");
        stick.Update(Touches(new TouchLocation(1, TouchLocationState.Moved, new Vector2(205, 452))));
        Report("move to (205,452), tiny");
        stick.Update(Touches(new TouchLocation(1, TouchLocationState.Moved, new Vector2(150, 450)),
                             new TouchLocation(2, TouchLocationState.Pressed, new Vector2(300, 300))));
        Report("second finger pressed in area, first at (150,450)");
        stick.Update(Touches(new TouchLocation(1, TouchLocationState.Released, new Vector2(150, 450)),
                             new TouchLocation(2, TouchLocationState.Moved, new Vector2(320, 300))));
        Report("first finger released, second still down");
        stick.Update(Touches(new TouchLocation(2, TouchLocationState.Moved, new Vector2(330, 300))));
        Report("next frame: only second finger (it never took the stick)");
        stick.Update(Touches());
        Report("no fingers");
        stick.Update(Touches(new TouchLocation(3, TouchLocationState.Pressed, new Vector2(700, 450))));
        Report("press in the right half");
        stick.Update(Touches(new TouchLocation(4, TouchLocationState.Pressed, new Vector2(200, 100))));
        Report("press in the left half but above the area");

        void Btn(string what) => Console.WriteLine($"{what}: down={jump.IsDown} pressed={jump.WasPressed}");
        jump.Update(Touches(new TouchLocation(5, TouchLocationState.Pressed, jump.Center)));
        Btn("press on A");
        jump.Update(Touches(new TouchLocation(5, TouchLocationState.Moved, jump.Center)));
        Btn("held");
        jump.Update(Touches(new TouchLocation(5, TouchLocationState.Released, jump.Center)));
        Btn("released");
        jump.Update(Touches(new TouchLocation(6, TouchLocationState.Pressed, jump.Center + new Vector2(jump.Radius * 1.2f, 0))));
        Btn("press 1.2 radii from the centre");
        jump.Update(Touches());
        jump.Update(Touches(new TouchLocation(7, TouchLocationState.Pressed, jump.Center + new Vector2(jump.Radius * 1.3f, 0))));
        Btn("press 1.3 radii from the centre");

        // ---- the picture: the stick pushed right and up a little, A held ----
        stick.Update(Touches(new TouchLocation(1, TouchLocationState.Pressed, new Vector2(170, 420))));
        stick.Update(Touches(new TouchLocation(1, TouchLocationState.Moved, new Vector2(225, 400))));
        jump.Update(Touches(new TouchLocation(5, TouchLocationState.Pressed, jump.Center)));
        fire.Update(Touches());

        var level = new RenderTarget2D(GraphicsDevice, 320, 180);
        GraphicsDevice.SetRenderTarget(level);
        DrawLevel(_sb);
        GraphicsDevice.SetRenderTarget(_rt);
        GraphicsDevice.Clear(Color.Black);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        _sb.Draw(level, new Rectangle(0, 0, W, H), Color.White);
        _sb.End();
        var circle = VirtualStick.CreateCircle(GraphicsDevice);
        _sb.Begin();
        stick.Draw(_sb, circle);
        jump.Draw(_sb, circle, _title);
        fire.Draw(_sb, circle, _title);
        // a pause button in the corner
        Rect(new Rectangle(W - 58, 22, 10, 32), Color.White * 0.7f);
        Rect(new Rectangle(W - 40, 22, 10, 32), Color.White * 0.7f);
        _sb.End();
    }
}
