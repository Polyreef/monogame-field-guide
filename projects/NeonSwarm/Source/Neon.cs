using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

// [snippet:Palette]
/// <summary>The game's colours.</summary>
public static class Palette
{
    public static readonly Color Space = new(6, 8, 18);        // inside the arena
    public static readonly Color Grid = new(20, 28, 64);
    public static readonly Color GridBright = new(32, 46, 104);
    public static readonly Color Border = new(70, 190, 255);
    public static readonly Color Ship = new(120, 245, 255);
    public static readonly Color Bullet = new(255, 228, 120);
    public static readonly Color Wanderer = new(120, 140, 255);
    public static readonly Color Chaser = new(255, 80, 170);
    public static readonly Color Splitter = new(110, 255, 140);
    public static readonly Color Text = new(225, 238, 255);
    public static readonly Color TextDim = new(130, 150, 195);
    public static readonly Color Highlight = new(255, 220, 110);
}
// [/snippet:Palette]

/// <summary>Drawing helpers for the game's glowing look.</summary>
public static class Neon
{
    // [snippet:Glowing]
    /// <summary>
    /// A colour that adds light instead of covering what's behind it. With
    /// premultiplied alpha, a colour whose alpha is zero is added by the normal
    /// AlphaBlend state (see the Particles chapter), so glowing and ordinary
    /// sprites can share one SpriteBatch.Begin.
    /// </summary>
    public static Color Glowing(Color color, float brightness = 1f)
    {
        Color result = color * brightness;
        result.A = 0;
        return result;
    }

    /// <summary>
    /// Draws a sprite centred on a position, with a soft glow of the same colour
    /// behind it.
    /// </summary>
    public static void DrawGlowing(SpriteBatch batch, Texture2D texture, Texture2D glow,
        Vector2 position, float rotation, float scale, Color color,
        float glowSize = 2.8f, float glowBrightness = 0.6f)
    {
        // glowSize is relative to the sprite: 2.8 = a glow 2.8 times as wide.
        float glowScale = MathF.Max(texture.Width, texture.Height) * scale * glowSize
            / glow.Width;
        batch.Draw(glow, position, null, Glowing(color, glowBrightness), 0f,
            new Vector2(glow.Width / 2f, glow.Height / 2f), glowScale,
            SpriteEffects.None, 0f);
        batch.Draw(texture, position, null, Glowing(color), rotation,
            new Vector2(texture.Width / 2f, texture.Height / 2f), scale,
            SpriteEffects.None, 0f);
    }
    // [/snippet:Glowing]

    /// <summary>A line made by stretching a one-pixel texture.</summary>
    public static void DrawLine(SpriteBatch batch, Texture2D pixel, Vector2 from,
        Vector2 to, Color color, float thickness = 1f)
    {
        Vector2 line = to - from;
        batch.Draw(pixel, from, null, color, MathF.Atan2(line.Y, line.X),
            new Vector2(0f, 0.5f), new Vector2(line.Length(), thickness),
            SpriteEffects.None, 0f);
    }

    /// <summary>Text centred on a point, on whole pixels so it stays sharp.</summary>
    public static void DrawCentered(SpriteBatch batch, SpriteFont font, string text,
        Vector2 center, Color color, float scale = 1f)
    {
        Vector2 size = font.MeasureString(text) * scale;
        var position = new Vector2(MathF.Round(center.X - size.X / 2f),
            MathF.Round(center.Y - size.Y / 2f));
        batch.DrawString(font, text, position, color, 0f, Vector2.Zero, scale,
            SpriteEffects.None, 0f);
    }

    /// <summary>
    /// Centred text with a glow: faint copies around it add light, then the text
    /// itself is drawn on top.
    /// </summary>
    public static void DrawGlowingText(SpriteBatch batch, SpriteFont font, string text,
        Vector2 center, Color color, float scale = 1f)
    {
        Color halo = Glowing(color, 0.22f);
        for (int i = 0; i < 8; i++)
        {
            float angle = i * MathHelper.TwoPi / 8f;
            var offset = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 3f * scale;
            DrawCentered(batch, font, text, center + offset, halo, scale);
        }
        DrawCentered(batch, font, text, center, color, scale);
    }
}
