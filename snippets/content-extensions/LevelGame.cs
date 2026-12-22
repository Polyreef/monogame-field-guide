using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace PixelQuest;

public class LevelGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private TileMap _map;
    private Texture2D _tileset;
    private Vector2 _playerStart;

    public LevelGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        _tileset = Content.Load<Texture2D>("Sprites/tiles");

        // [snippet:Register]
        // Trimmed and AOT-compiled builds, such as iOS, can't always find a reader
        // from its name. Registering it with the exact name the writer gives
        // removes the search.
        ContentTypeReaderManager.AddTypeCreator("PixelQuest.LevelReader, PixelQuest",
            () => new LevelReader());
        // [/snippet:Register]

        // [snippet:Usage]
        Level level = Content.Load<Level>("Levels/level1");

        _map = new TileMap(_tileset, level.Columns, level.Rows);
        for (int row = 0; row < level.Rows; row++)
            for (int column = 0; column < level.Columns; column++)
                if (level[column, row] >= 0)
                    _map.SetTile(column, row, level[column, row]);
        _playerStart = level.PlayerStart.ToVector2() * TileMap.TileSize;
        // [/snippet:Usage]
    }
}

/// <summary>Stands in for the Tilemaps chapter's TileMap class.</summary>
public class TileMap
{
    public const int TileSize = 16;
    public TileMap(Texture2D tileset, int columns, int rows) { }
    public void SetTile(int column, int row, int tile) { }
}
