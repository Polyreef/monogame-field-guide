using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace UI;

// [snippet:NineSlice]
/// <summary>
/// Draws a texture at any size without stretching its corners. The corners are
/// drawn as they are, the edges stretch in one direction, the middle in both.
/// </summary>
public static class NineSlice
{
    /// <param name="border">The size of the corners in the texture, in pixels.</param>
    /// <param name="scale">How much to enlarge corners and edges (pixel art).</param>
    public static void Draw(SpriteBatch spriteBatch, Texture2D texture,
        Rectangle destination, int border, Color color, int scale = 1)
    {
        var source = new Rectangle(0, 0, texture.Width, texture.Height);
        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 3; column++)
            {
                Rectangle from = Cell(source, border, column, row);
                Rectangle to = Cell(destination, border * scale, column, row);
                spriteBatch.Draw(texture, to, from, color);
            }
        }
    }

    // One of the nine pieces of a rectangle, cut 'border' pixels in from each edge.
    private static Rectangle Cell(Rectangle area, int border, int column, int row)
    {
        int x0 = area.Left, x1 = area.Left + border, x2 = area.Right - border;
        int y0 = area.Top, y1 = area.Top + border, y2 = area.Bottom - border;
        int left = column == 0 ? x0 : column == 1 ? x1 : x2;
        int right = column == 0 ? x1 : column == 1 ? x2 : area.Right;
        int top = row == 0 ? y0 : row == 1 ? y1 : y2;
        int bottom = row == 0 ? y1 : row == 1 ? y2 : area.Bottom;
        return new Rectangle(left, top, right - left, bottom - top);
    }
}
// [/snippet:NineSlice]
