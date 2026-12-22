// Scenes for the 2D chapters.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Screens;

public partial class Game1
{
    private void Fonts()
    {
        GraphicsDevice.Clear(Paper);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        Label("Hud.spritefont (16 pt): The quick brown fox jumps over the lazy dog.", new Vector2(24, 24), Ink);
        Label("Áccénts: Árvíztűrő tükörfúrógép · Ça va? Größe · Łódź", new Vector2(24, 60), Ink);
        Label("Score 012345  Lives 3  Wave 7/10", new Vector2(24, 96), Ink);
        Label("Title (36 pt)", new Vector2(24, 140), Ink, font: _title);
        Label("GAME OVER", new Vector2(24, 210), new Color(255, 99, 71), font: _title);
        _sb.DrawString(_hud, "Scaled x2 (blocky)", new Vector2(24, 300), Ink, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
        _sb.End();
    }

    private void Sampling()
    {
        GraphicsDevice.Clear(Paper);
        var src = new Rectangle(0, 0, 16, 16);
        _sb.Begin(samplerState: SamplerState.LinearClamp);
        _sb.Draw(_hero, new Vector2(110, 40), null, Color.White, 0f, Vector2.Zero, 12f, SpriteEffects.None, 0f);
        _sb.End();
        _sb.Begin(samplerState: SamplerState.PointClamp);
        _sb.Draw(_hero, new Vector2(590, 40), null, Color.White, 0f, Vector2.Zero, 12f, SpriteEffects.None, 0f);
        Label("SamplerState.LinearClamp (default)", new Vector2(206, 248), Ink, center: true);
        Label("SamplerState.PointClamp", new Vector2(686, 248), Ink, center: true);
        _sb.End();
    }

    private void SpriteParams()
    {
        GraphicsDevice.Clear(Paper);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        float s = 5f;
        Vector2 center = new Vector2(8, 8);
        int y = 120;

        // 1. position only
        _sb.Draw(_hero, new Vector2(40, y), null, Color.White, 0f, Vector2.Zero, s, SpriteEffects.None, 0f);
        Dot(new Vector2(40, y), Color.Tomato);
        Label("position", new Vector2(80, 270), Ink, center: true);

        // 2. rotation around the top-left corner
        _sb.Draw(_hero, new Vector2(230, y), null, Color.White, MathHelper.ToRadians(30), Vector2.Zero, s, SpriteEffects.None, 0f);
        Dot(new Vector2(230, y), Color.Tomato);
        Label("rotation 30°", new Vector2(240, 270), Ink, center: true);
        Label("origin (0, 0)", new Vector2(240, 296), Ink, center: true);

        // 3. rotation around the centre
        Vector2 p3 = new Vector2(420, y + 40);
        _sb.Draw(_hero, p3, null, Color.White, MathHelper.ToRadians(30), center, s, SpriteEffects.None, 0f);
        Dot(p3, Color.Tomato);
        Label("rotation 30°", new Vector2(420, 270), Ink, center: true);
        Label("origin (8, 8)", new Vector2(420, 296), Ink, center: true);

        // 4. tint
        _sb.Draw(_hero, new Vector2(540, y), null, new Color(255, 160, 140), 0f, Vector2.Zero, s, SpriteEffects.None, 0f);
        _sb.Draw(_hero, new Vector2(630, y), null, new Color(140, 230, 150), 0f, Vector2.Zero, s, SpriteEffects.None, 0f);
        Label("color tint", new Vector2(625, 270), Ink, center: true);

        // 5. flip
        _sb.Draw(_hero, new Vector2(790, y), null, Color.White, 0f, Vector2.Zero, s, SpriteEffects.FlipHorizontally, 0f);
        Label("flipped", new Vector2(830, 270), Ink, center: true);

        // 6. fade
        _sb.Draw(_hero, new Vector2(960, y), null, Color.White * 0.4f, 0f, Vector2.Zero, s, SpriteEffects.None, 0f);
        Label("faded", new Vector2(1000, 270), Ink, center: true);
        _sb.End();
    }

    private static readonly BlendState AddPremultiplied = new BlendState
    {
        ColorSourceBlend = Microsoft.Xna.Framework.Graphics.Blend.One, AlphaSourceBlend = Microsoft.Xna.Framework.Graphics.Blend.One,
        ColorDestinationBlend = Microsoft.Xna.Framework.Graphics.Blend.One, AlphaDestinationBlend = Microsoft.Xna.Framework.Graphics.Blend.One,
    };

    private void Blend()
    {
        GraphicsDevice.Clear(Night);
        Color[] colors = { new Color(100, 149, 237), new Color(255, 99, 71), new Color(120, 220, 140) };
        Vector2[] offsets = { new Vector2(-34, 18), new Vector2(34, 18), new Vector2(0, -26) };
        BlendState[] states = { BlendState.AlphaBlend, BlendState.Additive, AddPremultiplied };
        string[] names = { "BlendState.AlphaBlend", "BlendState.Additive", "One + One (additive)" };
        for (int p = 0; p < 3; p++)
        {
            Vector2 c = new Vector2(200 + p * 400, 150);
            _sb.Begin(blendState: states[p]);
            for (int i = 0; i < 3; i++)
                _sb.Draw(_glow, c + offsets[i], null, colors[i], 0f, new Vector2(32, 32), 2.6f, SpriteEffects.None, 0f);
            _sb.End();
            _sb.Begin(samplerState: SamplerState.PointClamp);
            Label(names[p], new Vector2(c.X, 270), Color.White, center: true);
            _sb.End();
        }
    }

    private void Atlas()
    {
        GraphicsDevice.Clear(Paper);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        float s = 10f;
        Vector2 at = new Vector2(150, 50);
        _sb.Draw(_coin, at, null, Color.White, 0f, Vector2.Zero, s, SpriteEffects.None, 0f);
        for (int i = 0; i < 6; i++)
        {
            var r = new Rectangle((int)(at.X + i * 8 * s), (int)at.Y, (int)(8 * s), (int)(8 * s));
            Frame(r, i == 2 ? Color.Tomato : new Color(100, 149, 237), i == 2 ? 3 : 2);
            Label($"{i}", new Vector2(r.Center.X, r.Bottom + 10), Ink, center: true);
        }
        Label("new Rectangle(16, 0, 8, 8)  is frame 2", new Vector2(450, 200), new Color(200, 70, 50), center: true);
        _sb.End();
    }

    private void RunCycle()
    {
        GraphicsDevice.Clear(Paper);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        float s = 9f;
        Vector2 at = new Vector2(162, 40);
        _sb.Draw(_heroRun, at, null, Color.White, 0f, Vector2.Zero, s, SpriteEffects.None, 0f);
        for (int i = 0; i < 4; i++)
        {
            var r = new Rectangle((int)(at.X + i * 16 * s), (int)at.Y, (int)(16 * s), (int)(16 * s));
            Frame(r, new Color(100, 149, 237), 2);
            Label($"frame {i}", new Vector2(r.Center.X, r.Bottom + 12), Ink, center: true);
            Label($"{i * 0.1f:0.0} s", new Vector2(r.Center.X, r.Bottom + 40), new Color(90, 96, 120), center: true);
        }
        _sb.End();
    }

    private void TextEffects()
    {
        GraphicsDevice.Clear(Paper);
        var sky = new Color(100, 149, 237);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        // left column: plain, shadow, outline on a coloured panel
        Rect(new Rectangle(30, 30, 450, 250), sky);
        _sb.DrawString(_title, "Plain", new Vector2(60, 50), Color.White);
        Text.TextHelpers.DrawShadowed(_sb, _title, "Shadow", new Vector2(60, 120), Color.White, Ink * 0.6f, 4);
        Text.TextHelpers.DrawOutlined(_sb, _title, "Outline", new Vector2(60, 190), new Color(255, 214, 90), Ink, 3);
        Label("DrawString", new Vector2(285, 66), Color.White);
        Label("DrawShadowed", new Vector2(285, 136), Color.White);
        Label("DrawOutlined", new Vector2(285, 206), Color.White);

        // middle: centred text with its measured box and the origin
        string word = "Centred";
        Vector2 center = new Vector2(620, 150);
        Vector2 size = _title.MeasureString(word);
        var box = new Rectangle((int)(center.X - MathF.Round(size.X / 2)), (int)(center.Y - MathF.Round(size.Y / 2)), (int)size.X, (int)size.Y);
        Frame(box, sky, 2);
        Text.TextHelpers.DrawCentered(_sb, _title, word, center, Ink);
        Dot(center, Color.Tomato, 8);
        Label("origin = size / 2", new Vector2(620, 296), Ink, center: true);

        // right: wrapped paragraph in a fixed width box
        var wrapBox = new Rectangle(820, 30, 250, 250);
        Rect(wrapBox, Color.White);
        Frame(wrapBox, new Color(200, 205, 225), 2);
        string para = Text.TextHelpers.Wrap(_hud, "Wrap() breaks this sentence into lines that fit inside the box, measuring each word with MeasureString.", wrapBox.Width - 24);
        _sb.DrawString(_hud, para, new Vector2(wrapBox.X + 12, wrapBox.Y + 12), Ink);
        Label("Wrap(font, text, 226)", new Vector2(wrapBox.Center.X, 296), Ink, center: true);
        _sb.End();
    }
}
