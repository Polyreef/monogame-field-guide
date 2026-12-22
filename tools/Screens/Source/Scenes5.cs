// The UI chapter: a logic test with simulated input, and the illustration.
using System;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using UI;

namespace Screens;

public partial class Game1
{
    private static void Feed(Point mouse, bool left, params Keys[] keys)
    {
        var t = typeof(UI.Input);
        const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Static;
        t.GetField("_previousKeys", F).SetValue(null, t.GetField("_keys", F).GetValue(null));
        t.GetField("_keys", F).SetValue(null, new KeyboardState(keys));
        t.GetField("_previousMouse", F).SetValue(null, t.GetField("_mouse", F).GetValue(null));
        t.GetField("_mouse", F).SetValue(null, new MouseState(mouse.X, mouse.Y, 0,
            left ? ButtonState.Pressed : ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released));
    }

    private void UiLogicTest()
    {
        int clicks = 0;
        var b = new Button("Play", new Rectangle(100, 100, 160, 32));
        b.Clicked += () => clicks++;
        Point on = new Point(180, 116), off = new Point(10, 10);
        Feed(on, false); b.Update(on);
        Feed(on, true); b.Update(on); int afterPress = clicks;
        Feed(on, false); b.Update(on);
        Console.WriteLine($"button: press -> {afterPress} clicks, release over it -> {clicks} click(s)");
        Feed(on, true); b.Update(on); Feed(off, true); b.Update(off); Feed(off, false); b.Update(off);
        Console.WriteLine($"button: press, drag away, release -> still {clicks}");
        Feed(off, true); b.Update(off); Feed(on, true); b.Update(on); Feed(on, false); b.Update(on);
        Console.WriteLine($"button: press elsewhere, drag onto it, release -> still {clicks}");

        var menu = new Menu();
        int[] hits = new int[3];
        for (int i = 0; i < 3; i++) { int k = i; var item = new Button($"Item {i}", new Rectangle(100, 100 + i * 44, 160, 32)); item.Clicked += () => hits[k]++; menu.Items.Add(item); }
        int Focus() => menu.Items.FindIndex(x => x.Focused);
        Point rest = new Point(500, 300);
        Feed(rest, false); menu.Update(rest);
        Feed(rest, false); menu.Update(rest); int f0 = Focus();
        Feed(rest, false, Keys.Down); menu.Update(rest); int f1 = Focus();
        Feed(rest, false); menu.Update(rest);
        Feed(rest, false, Keys.Up); menu.Update(rest); Feed(rest, false); menu.Update(rest);
        Feed(rest, false, Keys.Up); menu.Update(rest); int f2 = Focus();
        Feed(rest, false, Keys.Enter); menu.Update(rest);
        Console.WriteLine($"menu: focus starts at {f0}, Down -> {f1}, Up twice -> {f2} (wrapped), Enter clicks item {Array.IndexOf(hits, 1)}");
        Point overFirst = new Point(150, 110);
        Feed(overFirst, false); menu.Update(overFirst); int f3 = Focus();
        Feed(overFirst, false, Keys.Down); menu.Update(overFirst); int f4 = Focus();
        Feed(overFirst, false); menu.Update(overFirst); int f5 = Focus();
        Console.WriteLine($"menu: mouse moves onto item 0 -> focus {f3}; Down with the mouse resting there -> {f4}, next frame still {f5}");

        var box = new TextBox(Window, _hud, new Rectangle(0, 0, 160, 32)) { Focused = true };
        string submitted = null;
        box.Submitted += s => submitted = s;
        MethodInfo raise = typeof(GameWindow).GetMethod("OnTextInput", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
        void Type(char c, Keys k) => raise.Invoke(Window, new object[] { new TextInputEventArgs(c, k) });
        foreach (char c in "Ada") Type(c, Keys.None);
        Type('\u00e9', Keys.None); Type('\u4e2d', Keys.None);
        string typed = box.Text.ToString();
        Type('\b', Keys.Back);
        Type('\r', Keys.Enter);
        box.Focused = false; Type('x', Keys.X);
        Console.WriteLine($"textbox: typed 'Ada' + e-acute + a CJK character -> \"{typed}\" (font has e-acute: {_hud.Characters.Contains('\u00e9')}); Backspace, Enter -> submitted \"{submitted}\"; typing while unfocused -> \"{box.Text}\"");
        box.Dispose();
        Type('y', Keys.Y);
        Console.WriteLine($"textbox: after Dispose, typing -> \"{box.Text}\"");
        Console.WriteLine($"layout: 100x20 at TopRight in 640x360, margin 8 -> {Layout.Place(new Vector2(100, 20), Anchor.TopRight, new Rectangle(0, 0, 640, 360), 8)}; Bottom -> {Layout.Place(new Vector2(200, 12), Anchor.Bottom, new Rectangle(0, 0, 640, 360), 10)}; Center -> {Layout.Place(new Vector2(160, 32), Anchor.Center, new Rectangle(0, 0, 640, 360))}");
    }

    private void UiScene()
    {
        UiLogicTest();
        var panel = Content.Load<Texture2D>("Sprites/panel");
        var left = new RenderTarget2D(GraphicsDevice, 640, 360);
        var right = new RenderTarget2D(GraphicsDevice, 640, 360);
        var screen = new Rectangle(0, 0, 640, 360);

        // Left: the title menu with a name box.
        GraphicsDevice.SetRenderTarget(left);
        GraphicsDevice.Clear(new Color(40, 46, 80));
        var menu = new Menu();
        string[] labels = { "Play", "Options", "Quit" };
        var size = new Vector2(160, 32);
        for (int i = 0; i < labels.Length; i++)
        {
            Point p = Layout.Place(size, Anchor.Center, screen).ToPoint();
            p.Y += (i - 1) * 44 + 30;
            menu.Items.Add(new Button(labels[i], new Rectangle(p, size.ToPoint())));
        }
        menu.Items[1].Focused = true;
        var box = new TextBox(Window, _hud, new Rectangle(240, 98, 160, 32)) { Focused = true };
        box.Text.Append("Ada");
        _sb.Begin(samplerState: SamplerState.PointClamp);
        _sb.DrawString(_title, "Pixel Quest", Layout.Place(_title.MeasureString("Pixel Quest"), Anchor.Top, screen, 16), new Color(255, 214, 110));
        _sb.DrawString(_hud, "Your name", new Vector2(240, 74), new Color(200, 210, 240));
        box.Draw(_sb, panel, _pixel);
        menu.Draw(_sb, panel, _hud);
        // A big nine-slice panel, tinted dark, in the corner.
        NineSlice.Draw(_sb, panel, new Rectangle(16, 286, 190, 58), 3, new Color(70, 78, 120), scale: 2);
        _sb.DrawString(_hud, "Tinted panel", new Vector2(34, 304), Color.White);
        _sb.End();
        box.Dispose();

        // Right: the HUD over a game scene.
        var game = new RenderTarget2D(GraphicsDevice, 320, 180);
        GraphicsDevice.SetRenderTarget(game);
        DrawLevel(_sb);
        GraphicsDevice.SetRenderTarget(right);
        GraphicsDevice.Clear(Color.Black);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        _sb.Draw(game, new Rectangle(0, 0, 640, 360), Color.White);
        for (int i = 0; i < 3; i++)
            _sb.Draw(_heart, new Rectangle(8 + i * 18, 8, 14, 14), i < 2 ? Color.White : new Color(50, 55, 80));
        string score = "Score 2450";
        _sb.DrawString(_hud, score, Layout.Place(_hud.MeasureString(score), Anchor.TopRight, screen, 8) + Vector2.One, new Color(27, 31, 58));
        _sb.DrawString(_hud, score, Layout.Place(_hud.MeasureString(score), Anchor.TopRight, screen, 8), Color.White);
        var barSize = new Vector2(200, 12);
        var bar = new Rectangle(Layout.Place(barSize, Anchor.Bottom, screen, 10).ToPoint(), barSize.ToPoint());
        Rectangle Fill(float a) { var r = bar; r.Inflate(-2, -2); r.Width = (int)(r.Width * a); return r; }
        _sb.Draw(_pixel, bar, new Color(27, 31, 58));
        _sb.Draw(_pixel, Fill(0.85f), new Color(255, 236, 190));
        _sb.Draw(_pixel, Fill(0.6f), new Color(255, 99, 71));
        _sb.End();

        GraphicsDevice.SetRenderTarget(_rt);
        GraphicsDevice.Clear(Paper);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        _sb.Draw(left, new Vector2(10, 10), Color.White);
        _sb.Draw(right, new Vector2(660, 10), Color.White);
        _sb.End();
    }
}
