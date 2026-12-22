using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace PixelQuest;

// [snippet:Level]
/// <summary>A level, as the game uses it.</summary>
public class Level
{
    public int Columns { get; init; }
    public int Rows { get; init; }
    public Point PlayerStart { get; init; }   // in tiles
    public short[] Tiles { get; init; }       // -1 means empty

    public int this[int column, int row] => Tiles[row * Columns + column];
}

/// <summary>Reads what LevelWriter wrote. It must be in the game's assembly,
/// with the name that LevelWriter.GetRuntimeReader gives.</summary>
public class LevelReader : ContentTypeReader<Level>
{
    protected override Level Read(ContentReader input, Level existingInstance)
    {
        // Read everything in exactly the order it was written.
        int columns = input.ReadInt32();
        int rows = input.ReadInt32();
        var start = new Point(input.ReadInt32(), input.ReadInt32());
        var tiles = new short[columns * rows];
        for (int i = 0; i < tiles.Length; i++)
            tiles[i] = input.ReadInt16();

        return new Level
        {
            Columns = columns, Rows = rows, PlayerStart = start, Tiles = tiles,
        };
    }
}
// [/snippet:Level]
