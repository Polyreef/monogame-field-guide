using System;
using MonoGame.Extended;
using MonoGame.Extended.Tilemaps;

namespace LittleBlueHood;

// [snippet:Kinds]
/// <summary>What a tile does. The names are the names of the properties in Tiled.</summary>
public enum TileKind : byte { Empty, Solid, OneWay, Deadly }
// [/snippet:Kinds]

// [snippet:LevelTiles]
/// <summary>Knows what each cell of the Ground layer does, for collisions.</summary>
public class LevelTiles
{
    public const int Size = 16;
    private readonly TileKind[,] _kinds;

    public LevelTiles(Tilemap map)
    {
        _kinds = new TileKind[map.Width, map.Height];
        var ground = map.Layers.GetLayer<TilemapTileLayer>("Ground");
        foreach (TilemapTileEntry entry in ground.GetTiles())
            _kinds[entry.X, entry.Y] = KindOf(entry.Tile.GetTileData(map.Tilesets));
    }

    private static TileKind KindOf(TilemapTileData data)
    {
        foreach (TileKind kind in Enum.GetValues<TileKind>())
            if (data != null && data.Properties.GetBool(kind.ToString()))
                return kind;
        return TileKind.Empty;
    }

    public TileKind this[int column, int row]
    {
        get
        {
            if (column < 0 || column >= _kinds.GetLength(0))
                return TileKind.Solid;        // walls at the level's sides
            if (row < 0 || row >= _kinds.GetLength(1))
                return TileKind.Empty;        // open above, and pits below
            return _kinds[column, row];
        }
    }

    /// <summary>A tile of this kind that overlaps the area, or null.</summary>
    public RectangleF? Find(TileKind kind, RectangleF area)
    {
        // An area from x = 0 to x = 16 covers one column: touching isn't overlapping.
        int left = (int)MathF.Floor(area.Left / Size);
        int right = (int)MathF.Ceiling(area.Right / Size) - 1;
        int top = (int)MathF.Floor(area.Top / Size);
        int bottom = (int)MathF.Ceiling(area.Bottom / Size) - 1;

        for (int row = top; row <= bottom; row++)
            for (int column = left; column <= right; column++)
                if (this[column, row] == kind)
                    return new RectangleF(column * Size, row * Size, Size, Size);
        return null;
    }
}
// [/snippet:LevelTiles]
