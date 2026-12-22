using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

// [snippet:Arena]
/// <summary>The play area: a rectangle with a grid and a glowing border.</summary>
public static class Arena
{
    public static readonly Rectangle Bounds =
        new(0, 0, Tuning.ArenaWidth, Tuning.ArenaHeight);

    private const int Spacing = 50;           // between grid lines

    /// <summary>
    /// Draws the part of the arena inside 'visible' (the camera's view): lines
    /// outside it would be thrown away by the graphics card anyway.
    /// </summary>
    public static void Draw(SpriteBatch batch, Texture2D pixel, Rectangle visible,
        float time)
    {
        Rectangle area = Rectangle.Intersect(visible, Bounds);
        batch.Draw(pixel, area, Palette.Space);

        // Every fourth line is brighter, which helps the eye judge distances.
        for (int x = FirstLine(area.Left); x <= area.Right; x += Spacing)
            batch.Draw(pixel, new Rectangle(x, area.Top, 1, area.Height),
                x % (Spacing * 4) == 0 ? Palette.GridBright : Palette.Grid);
        for (int y = FirstLine(area.Top); y <= area.Bottom; y += Spacing)
            batch.Draw(pixel, new Rectangle(area.Left, y, area.Width, 1),
                y % (Spacing * 4) == 0 ? Palette.GridBright : Palette.Grid);

        // The border: a sharp line inside wider, fainter ones, gently pulsing.
        float pulse = 0.85f + 0.15f * MathF.Sin(time * 2f);
        Color border = Palette.Border;
        DrawOutline(batch, pixel, Bounds, 12, Neon.Glowing(border, 0.12f * pulse));
        DrawOutline(batch, pixel, Bounds, 6, Neon.Glowing(border, 0.25f * pulse));
        DrawOutline(batch, pixel, Bounds, 2, Neon.Glowing(border, pulse));
    }

    // The first multiple of Spacing at or after 'start'.
    private static int FirstLine(int start) =>
        (int)MathF.Ceiling(start / (float)Spacing) * Spacing;

    /// <summary>A rectangle's outline, centred on its edges.</summary>
    private static void DrawOutline(SpriteBatch batch, Texture2D pixel, Rectangle r,
        int thickness, Color color)
    {
        int half = thickness / 2;
        batch.Draw(pixel, new Rectangle(r.Left - half, r.Top - half,
            r.Width + thickness, thickness), color);                      // top
        batch.Draw(pixel, new Rectangle(r.Left - half, r.Bottom - half,
            r.Width + thickness, thickness), color);                      // bottom
        batch.Draw(pixel, new Rectangle(r.Left - half, r.Top + half,
            thickness, r.Height - thickness), color);                     // left
        batch.Draw(pixel, new Rectangle(r.Right - half, r.Top + half,
            thickness, r.Height - thickness), color);                     // right
    }
}
// [/snippet:Arena]
