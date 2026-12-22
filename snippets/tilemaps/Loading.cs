using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Tilemaps;

public static class Tiles
{
    // The starter pack's tiles.png: a 4x2 sheet of 16x16 tiles.
    public const int Grass = 0, Dirt = 1, Brick = 2, Stone = 3, Plank = 4, Crate = 5, Spikes = 6;
}

// [snippet:TextLevel]
public static class TextLevel
{
    // One character per tile. Anything not listed here is empty.
    private static readonly Dictionary<char, int> Legend = new()
    {
        ['G'] = Tiles.Grass, ['D'] = Tiles.Dirt, ['B'] = Tiles.Brick,
        ['S'] = Tiles.Stone, ['P'] = Tiles.Plank, ['C'] = Tiles.Crate,
        ['^'] = Tiles.Spikes,
    };

    public static TileMap Load(string path, Texture2D tileset, out Vector2 playerStart)
    {
        // Content files copied with IncludeCopy are read through TitleContainer,
        // which works on every platform, including phones.
        using Stream stream = TitleContainer.OpenStream(path);
        using var reader = new StreamReader(stream);
        var lines = new List<string>();
        while (reader.ReadLine() is string line)
            lines.Add(line);

        int columns = 0;
        foreach (string line in lines)
            columns = Math.Max(columns, line.Length);

        var map = new TileMap(tileset, columns, lines.Count);
        playerStart = Vector2.Zero;
        for (int row = 0; row < lines.Count; row++)
        {
            for (int column = 0; column < lines[row].Length; column++)
            {
                char c = lines[row][column];
                if (Legend.TryGetValue(c, out int tile))
                    map.SetTile(column, row, tile);
                else if (c == '@')
                    playerStart = new Vector2(column * TileMap.TileSize,
                        row * TileMap.TileSize);
            }
        }

        foreach (int solid in new[] { Tiles.Grass, Tiles.Dirt, Tiles.Brick,
            Tiles.Stone, Tiles.Crate })
            map.SetSolid(solid);
        return map;
    }
}
// [/snippet:TextLevel]

// [snippet:Tiled]
/// <summary>A spawn point, trigger or other object placed in Tiled.</summary>
public record MapObject(string Name, string Type, Rectangle Bounds);

/// <summary>Loads maps saved in Tiled's JSON format with CSV tile data.</summary>
public static class TiledLoader
{
    // Tiled stores flips and rotations in the top bits of each tile number.
    private const uint FlipFlags = 0x80000000 | 0x40000000 | 0x20000000 | 0x10000000;

    public static TileMap Load(Stream json, Texture2D tileset, List<MapObject> objects)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement map = document.RootElement;
        int width = map.GetProperty("width").GetInt32();
        int height = map.GetProperty("height").GetInt32();
        JsonElement firstTileset = map.GetProperty("tilesets")[0];
        int firstGid = firstTileset.GetProperty("firstgid").GetInt32();
        var tileMap = new TileMap(tileset, width, height);

        foreach (JsonElement layer in map.GetProperty("layers").EnumerateArray())
        {
            string type = layer.GetProperty("type").GetString();
            if (type == "tilelayer")
            {
                // Tile numbers, row by row from the top-left. 0 means no tile.
                int i = 0;
                JsonElement data = layer.GetProperty("data");
                foreach (JsonElement value in data.EnumerateArray())
                {
                    uint gid = value.GetUInt32() & ~FlipFlags;
                    if (gid != 0)
                        tileMap.SetTile(i % width, i / width, (int)gid - firstGid);
                    i++;
                }
            }
            else if (type == "objectgroup")
            {
                JsonElement list = layer.GetProperty("objects");
                foreach (JsonElement obj in list.EnumerateArray())
                {
                    var bounds = new Rectangle(Number(obj, "x"), Number(obj, "y"),
                        Number(obj, "width"), Number(obj, "height"));
                    string name = obj.GetProperty("name").GetString();
                    string objectType = obj.TryGetProperty("type", out JsonElement t)
                        ? t.GetString() : "";
                    objects.Add(new MapObject(name, objectType, bounds));
                }
            }
        }
        return tileMap;
    }

    private static int Number(JsonElement element, string name) =>
        (int)element.GetProperty(name).GetSingle();
}
// [/snippet:Tiled]
