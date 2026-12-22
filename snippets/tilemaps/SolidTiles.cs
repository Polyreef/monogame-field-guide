// [snippet:SolidTiles]
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Tilemaps;

/// <summary>Knows which cells of a map are solid, for collisions.</summary>
public class SolidTiles
{
    private readonly bool[,] _solid;
    private readonly int _tileWidth, _tileHeight;

    /// <summary>
    /// Reads a tile layer. A tile is solid if it has a Solid property in the tileset.
    /// </summary>
    public SolidTiles(Tilemap map, string layerName)
    {
        _solid = new bool[map.Width, map.Height];
        _tileWidth = map.TileWidth;
        _tileHeight = map.TileHeight;

        var layer = map.Layers.GetLayer<TilemapTileLayer>(layerName);
        foreach (TilemapTileEntry entry in layer.GetTiles())
        {
            TilemapTileData data = entry.Tile.GetTileData(map.Tilesets);
            _solid[entry.X, entry.Y] = data != null && data.Properties.GetBool("Solid");
        }
    }

    public bool IsSolid(int column, int row)
    {
        if (column < 0 || column >= _solid.GetLength(0))
            return true;                      // walls at the map's sides
        if (row < 0 || row >= _solid.GetLength(1))
            return false;                     // open above, and pits below
        return _solid[column, row];
    }

    /// <summary>Fills a list with the solid tiles that touch an area.</summary>
    public void GetSolidsAround(Rectangle area, List<Rectangle> results)
    {
        results.Clear();
        int firstColumn = (int)MathF.Floor((float)area.Left / _tileWidth);
        int lastColumn = (int)MathF.Floor((area.Right - 1f) / _tileWidth);
        int firstRow = (int)MathF.Floor((float)area.Top / _tileHeight);
        int lastRow = (int)MathF.Floor((area.Bottom - 1f) / _tileHeight);

        for (int row = firstRow; row <= lastRow; row++)
            for (int column = firstColumn; column <= lastColumn; column++)
                if (IsSolid(column, row))
                    results.Add(new Rectangle(column * _tileWidth, row * _tileHeight,
                        _tileWidth, _tileHeight));
    }
}
// [/snippet:SolidTiles]
