using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace NeonSwarm;

// [snippet:Arena]
/// <summary>The play area: a rectangle with a grid and a glowing border.</summary>
public static class Arena
{
    public static readonly Rectangle Bounds =
        new(0, 0, Tuning.ArenaWidth, Tuning.ArenaHeight);

    private const int Spacing = 50;           // between grid lines

    /// <summary>Draws the part of the arena that a camera sees.</summary>
    public static void Draw(SpriteBatch batch, OrthographicCamera camera, float time)
    {
        // A little more than the camera sees, because it may be shaking.
        RectangleF area = camera.BoundingRectangle;
        area.Inflate(50f, 50f);
        area = area.Intersect(Bounds);
        batch.FillRectangle(area, Palette.Space);

        // Every fourth line is brighter, which helps the eye judge distances.
        for (int x = FirstLine(area.Left); x <= area.Right; x += Spacing)
            batch.FillRectangle(x, area.Top, 1f, area.Height,
                x % (Spacing * 4) == 0 ? Palette.GridBright : Palette.Grid);
        for (int y = FirstLine(area.Top); y <= area.Bottom; y += Spacing)
            batch.FillRectangle(area.Left, y, area.Width, 1f,
                y % (Spacing * 4) == 0 ? Palette.GridBright : Palette.Grid);

        // The border: a sharp line inside wider, fainter ones, gently pulsing.
        float pulse = 0.85f + 0.15f * MathF.Sin(time * 2f);
        DrawBorder(batch, 12f, 0.12f * pulse);
        DrawBorder(batch, 6f, 0.25f * pulse);
        DrawBorder(batch, 2f, pulse);
    }

    // The first multiple of Spacing at or after 'start'.
    private static int FirstLine(float start) =>
        (int)MathF.Ceiling(start / Spacing) * Spacing;

    // DrawRectangle draws its lines inside the rectangle, so make that bigger to
    // get lines that are centred on the arena's edges.
    private static void DrawBorder(SpriteBatch batch, float thickness, float brightness)
    {
        RectangleF outline = Bounds;
        outline.Inflate(thickness / 2f, thickness / 2f);
        batch.DrawRectangle(outline, Neon.Glowing(Palette.Border, brightness),
            thickness);
    }
}
// [/snippet:Arena]
