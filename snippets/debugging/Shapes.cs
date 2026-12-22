// A copy of the Drawing sprites chapter's shape helpers, used by DebugView.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Debugging;

public static class SpriteBatchShapes
{
    public static void FillRectangle(this SpriteBatch batch, Texture2D pixel,
        Rectangle area, Color color)
    {
        batch.Draw(pixel, area, color);
    }

    public static void DrawRectangle(this SpriteBatch batch, Texture2D pixel,
        Rectangle area, Color color, int thickness = 1)
    {
        int t = thickness;
        batch.Draw(pixel, new Rectangle(area.Left, area.Top, area.Width, t), color);
        batch.Draw(pixel, new Rectangle(area.Left, area.Bottom - t, area.Width, t), color);
        batch.Draw(pixel, new Rectangle(area.Left, area.Top, t, area.Height), color);
        batch.Draw(pixel, new Rectangle(area.Right - t, area.Top, t, area.Height), color);
    }

    public static void DrawLine(this SpriteBatch batch, Texture2D pixel,
        Vector2 from, Vector2 to, Color color, float thickness = 1f)
    {
        Vector2 delta = to - from;
        float angle = MathF.Atan2(delta.Y, delta.X);
        // Stretch the 1x1 pixel to the line's length and thickness, then rotate it.
        batch.Draw(pixel, from, null, color, angle, new Vector2(0f, 0.5f),
            new Vector2(delta.Length(), thickness), SpriteEffects.None, 0f);
    }
}
