using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace BrickBreaker;

// [snippet:Brick]
public class Brick
{
    public const float FlashTime = 0.12f;          // seconds

    public BoundingBox2D Bounds;
    public Color Color;
    public int HitPoints;                          // hits left before it breaks
    public int Points;                             // score for breaking it
    public float Flash;                            // seconds of white flash left
    public float Drop;                             // draws it this much higher

    public void Draw(SpriteBatch batch, Texture2D texture)
    {
        // Tougher bricks are darker; a hit brick flashes white for a moment.
        Color color = Color.Lerp(Color, Color.Black, (HitPoints - 1) * 0.28f);
        if (Flash > 0f)
            color = Color.Lerp(color, Color.White, Flash / FlashTime);
        batch.Draw(texture, Bounds.Min - new Vector2(0f, Drop), null, color, 0f,
            Vector2.Zero, BrickBreakerGame.Scale, SpriteEffects.None, 0f);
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

    /// <summary>Creates the bricks of a level, in the middle of the screen.</summary>
    public static List<Brick> Build(int level, Vector2 brickSize)
    {
        var bricks = new List<Brick>();
        string[] rows = Layouts[level];
        var topLeft = new Vector2(
            (BrickBreakerGame.ScreenWidth - rows[0].Length * brickSize.X) / 2f,
            BrickBreakerGame.PlayfieldTop + 40);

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
                    Bounds = BoundingBox2D.CreateFromPositionAndSize(
                        topLeft + new Vector2(column, row) * brickSize, brickSize),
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
