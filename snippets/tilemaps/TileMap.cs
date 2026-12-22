using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Tilemaps;

// [snippet:TileMap]
/// <summary>A grid of tiles drawn from one tileset texture.</summary>
public class TileMap
{
    public const int TileSize = 16;
    public const int Empty = -1;

    private readonly int[,] _tiles;          // [column, row] = tile number, or Empty
    // _solid[tile number] = can't walk through it
    private readonly bool[] _solid;
    private readonly Texture2D _tileset;
    private readonly int _tilesetColumns;

    public int Columns => _tiles.GetLength(0);
    public int Rows => _tiles.GetLength(1);
    public Rectangle Bounds => new Rectangle(0, 0, Columns * TileSize, Rows * TileSize);

    public TileMap(Texture2D tileset, int columns, int rows)
    {
        _tileset = tileset;
        _tilesetColumns = tileset.Width / TileSize;
        _solid = new bool[_tilesetColumns * (tileset.Height / TileSize)];
        _tiles = new int[columns, rows];
        for (int row = 0; row < rows; row++)
            for (int column = 0; column < columns; column++)
                _tiles[column, row] = Empty;
    }

    public int GetTile(int column, int row) =>
        column >= 0 && column < Columns && row >= 0 && row < Rows ? _tiles[column,
            row] : Empty;

    public void SetTile(int column, int row, int tile) => _tiles[column, row] = tile;

    public void SetSolid(int tile, bool solid = true) => _solid[tile] = solid;

    public bool IsSolid(int column, int row)
    {
        // The left and right edges of the map act as walls; above and below are open.
        if (column < 0 || column >= Columns)
            return true;
        int tile = GetTile(column, row);
        return tile != Empty && _solid[tile];
    }

    /// <summary>
    /// The tileset rectangle of a tile number: numbered left to right, top to bottom.
    /// </summary>
    public Rectangle SourceRectangle(int tile) =>
        new Rectangle(tile % _tilesetColumns * TileSize,
            tile / _tilesetColumns * TileSize,
            TileSize, TileSize);
    // [/snippet:TileMap]

    // [snippet:Coordinates]
    /// <summary>
    /// Which tile contains this world position. Floor, so -0.5 is tile -1, not 0.
    /// </summary>
    public static Point WorldToTile(Vector2 world) =>
        new Point((int)MathF.Floor(world.X / TileSize),
            (int)MathF.Floor(world.Y / TileSize));

    /// <summary>The world rectangle covered by a tile.</summary>
    public static Rectangle TileBounds(int column, int row) =>
        new Rectangle(column * TileSize, row * TileSize, TileSize, TileSize);

    // Division that rounds down, also for negative numbers: -1 / 16 is 0 in C#,
    // but FloorDiv(-1, 16) is -1.
    private static int FloorDiv(int value, int divisor) =>
        (int)MathF.Floor(value / (float)divisor);
    // [/snippet:Coordinates]

    // [snippet:Draw]
    /// <summary>Draws the tiles inside the visible area: pass camera.VisibleArea.</summary>
    public void Draw(SpriteBatch spriteBatch, Rectangle visibleArea)
    {
        int firstColumn = Math.Max(0, FloorDiv(visibleArea.Left, TileSize));
        int lastColumn = Math.Min(Columns - 1, FloorDiv(visibleArea.Right - 1, TileSize));
        int firstRow = Math.Max(0, FloorDiv(visibleArea.Top, TileSize));
        int lastRow = Math.Min(Rows - 1, FloorDiv(visibleArea.Bottom - 1, TileSize));

        for (int row = firstRow; row <= lastRow; row++)
        {
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                int tile = _tiles[column, row];
                if (tile == Empty)
                    continue;
                var position = new Vector2(column * TileSize, row * TileSize);
                spriteBatch.Draw(_tileset, position, SourceRectangle(tile), Color.White);
            }
        }
    }
    // [/snippet:Draw]

    // [snippet:Solids]
    /// <summary>
    /// Fills 'results' with the solid tiles that overlap an area of the world.
    /// </summary>
    public void GetSolidsAround(Rectangle area, List<Rectangle> results)
    {
        results.Clear();
        int firstColumn = FloorDiv(area.Left, TileSize);
        int lastColumn = FloorDiv(area.Right - 1, TileSize);
        int firstRow = FloorDiv(area.Top, TileSize);
        int lastRow = FloorDiv(area.Bottom - 1, TileSize);

        for (int row = firstRow; row <= lastRow; row++)
            for (int column = firstColumn; column <= lastColumn; column++)
                if (IsSolid(column, row))
                    results.Add(TileBounds(column, row));
    }
    // [/snippet:Solids]
}
