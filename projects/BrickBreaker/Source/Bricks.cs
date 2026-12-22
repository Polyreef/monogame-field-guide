using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BrickBreaker;

// [snippet:Brick]
public class Brick
{
    public Rectangle Bounds;
    public Color Color;
    public int HitPoints;           // hits left before it breaks
    public int Points;              // score for breaking it
    public float Flash;             // seconds of white flash left after a hit

    public bool IsAlive => HitPoints > 0;

    public void Draw(SpriteBatch batch, Texture2D texture)
    {
        // Tougher bricks are darker; a hit brick flashes white for a moment.
        Color color = Color.Lerp(Color, Color.Black, (HitPoints - 1) * 0.28f);
        if (Flash > 0f)
            color = Color.Lerp(color, Color.White, Flash / 0.12f);
        batch.Draw(texture, Bounds, color);
    }
}
// [/snippet:Brick]

// [snippet:Levels]
public static class Levels
{
    // One string per row. '.' is empty, a digit is a brick with that many hit points.
    private static readonly string[][] Layouts =
    {
        new[]
        {
            "222222222222",
            "111111111111",
            "111111111111",
            "111111111111",
            "111111111111",
        },
        new[]
        {
            ".....22.....",
            "....2112....",
            "...211112...",
            "..21111112..",
            ".2111111112.",
            "211111111112",
        },
        new[]
        {
            "3.3.3.3.3.3.",
            ".2.2.2.2.2.2",
            "1.1.1.1.1.1.",
            ".1.1.1.1.1.1",
            "222222222222",
            "111111111111",
        },
    };

    // A colour per row, top to bottom.
    private static readonly Color[] RowColors =
    {
        new Color(255, 99, 71), new Color(255, 165, 79), new Color(255, 214, 90),
        new Color(124, 214, 120), new Color(100, 149, 237), new Color(160, 120, 230),
    };

    public static int Count => Layouts.Length;

    public static List<Brick> Build(int level, int brickWidth, int brickHeight,
        int left, int top)
    {
        var bricks = new List<Brick>();
        string[] rows = Layouts[level % Layouts.Length];
        for (int row = 0; row < rows.Length; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                char c = rows[row][column];
                if (c == '.')
                    continue;
                int hitPoints = c - '0';
                bricks.Add(new Brick
                {
                    Bounds = new Rectangle(left + column * brickWidth,
                        top + row * brickHeight,
                        brickWidth, brickHeight),
                    Color = RowColors[row % RowColors.Length],
                    HitPoints = hitPoints,
                    // higher rows are worth more
                    Points = 10 * hitPoints * (rows.Length - row),
                });
            }
        }
        return bricks;
    }
}
// [/snippet:Levels]
