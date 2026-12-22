using System;
using Microsoft.Xna.Framework;

namespace UI;

// [snippet:Anchor]
public enum Anchor
{
    TopLeft, Top, TopRight,
    Left, Center, Right,
    BottomLeft, Bottom, BottomRight,
}

public static class Layout
{
    /// <summary>
    /// The top-left position for something of a given size, placed at an anchor
    /// inside an area, 'margin' pixels in from the edges. Rounded to whole pixels.
    /// </summary>
    public static Vector2 Place(Vector2 size, Anchor anchor, Rectangle area,
        int margin = 0)
    {
        int column = (int)anchor % 3;                  // 0 left, 1 centre, 2 right
        int row = (int)anchor / 3;                     // 0 top, 1 middle, 2 bottom
        float x = column switch
        {
            0 => area.Left + margin,
            1 => area.Center.X - size.X / 2f,
            _ => area.Right - margin - size.X,
        };
        float y = row switch
        {
            0 => area.Top + margin,
            1 => area.Center.Y - size.Y / 2f,
            _ => area.Bottom - margin - size.Y,
        };
        return new Vector2(MathF.Round(x), MathF.Round(y));
    }
}
// [/snippet:Anchor]
