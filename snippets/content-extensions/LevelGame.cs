using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Tilemaps;

namespace PixelQuest;

public class LevelGame : Game
{
    private Tilemap _map;
    private Vector2 _playerStart;

    public Tilemap Map => _map;
    public Vector2 PlayerStart => _playerStart;

    public LevelGame()
    {
        _ = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        // [snippet:Register]
        // Trimmed and AOT-compiled builds, such as iOS, can't always find a reader
        // from its name. Registering it with the exact name the writer gives
        // removes the search.
        ContentTypeReaderManager.AddTypeCreator("PixelQuest.LevelReader, PixelQuest",
            () => new LevelReader());
        // [/snippet:Register]

        // [snippet:Usage]
        Level level = Content.Load<Level>("Levels/level1");
        var tiles = Content.Load<Texture2D>("Sprites/tiles");

        _map = TextLevel.CreateMap(level.Columns, level.Rows, tiles);
        var ground = _map.Layers.GetLayer<TilemapTileLayer>("Ground");
        for (int row = 0; row < level.Rows; row++)
            for (int column = 0; column < level.Columns; column++)
                if (level[column, row] >= 0)
                    ground.SetTile(column, row, new TilemapTile(
                        _map.Tilesets[0].FirstGlobalId + level[column, row]));
        _playerStart = level.PlayerStart.ToVector2() * 16f;
        // [/snippet:Usage]
    }
}
