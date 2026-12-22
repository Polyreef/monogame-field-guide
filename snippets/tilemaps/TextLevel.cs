using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Tilemaps;

// [snippet:TextLevel]
/// <summary>Builds a tilemap from a text file, one character per tile.</summary>
public static class TextLevel
{
    // Which tile of tiles.png each character stands for.
    private static readonly Dictionary<char, int> Legend = new()
    {
        ['G'] = 0, ['D'] = 1, ['B'] = 2, ['S'] = 3, ['P'] = 4, ['C'] = 5, ['^'] = 6,
    };

    public static Tilemap Load(string path, Texture2D tiles, out Vector2 start)
    {
        var lines = new List<string>();
        using (Stream stream = TitleContainer.OpenStream(path))
        using (var reader = new StreamReader(stream))
        {
            while (reader.ReadLine() is { } line)
                if (line.Length > 0)
                    lines.Add(line);
        }

        Tilemap map = CreateMap(lines[0].Length, lines.Count, tiles);
        var ground = map.Layers.GetLayer<TilemapTileLayer>("Ground");
        start = Vector2.Zero;
        for (int row = 0; row < map.Height; row++)
        {
            for (int column = 0; column < map.Width; column++)
            {
                char c = lines[row][column];
                if (c == '@')
                    start = new Vector2(column * 16, row * 16);
                else if (Legend.TryGetValue(c, out int tile))
                    ground.SetTile(column, row,
                        new TilemapTile(map.Tilesets[0].FirstGlobalId + tile));
            }
        }
        return map;
    }

    /// <summary>An empty map, with the tiles of tiles.png and one layer.</summary>
    public static Tilemap CreateMap(int columns, int rows, Texture2D tiles)
    {
        var tileset = new TilemapTileset("tiles", tiles, tileWidth: 16, tileHeight: 16,
            tileCount: 8, columns: 4) { FirstGlobalId = 1 };
        foreach (int solid in new[] { 0, 1, 2, 3, 5 })
        {
            var data = new TilemapTileData(solid);
            data.Properties.SetBool("Solid", true);
            tileset.AddTileData(data);
        }

        var map = new Tilemap("level", columns, rows, 16, 16,
            TilemapOrientation.Orthogonal);
        map.Tilesets.Add(tileset);
        map.Layers.Add(new TilemapTileLayer("Ground", columns, rows, 16, 16));
        return map;
    }
}
// [/snippet:TextLevel]
