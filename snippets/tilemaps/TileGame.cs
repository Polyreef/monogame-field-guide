using System;
using System.Collections.Generic;
using System.Linq;
using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Tilemaps;
using MonoGame.Extended.Tilemaps.Rendering;
using MonoGame.Extended.Tilemaps.Tiled;
using MonoGame.Extended.ViewportAdapters;

namespace Tilemaps;

// [snippet:Player]
public class Player
{
    public Vector2 Position;                  // the middle of the feet
    public Vector2 Velocity;
    public bool OnGround;

    public Rectangle Hitbox =>
        new Rectangle((int)Position.X - 5, (int)Position.Y - 14, 10, 14);

    // MoveAndCollide from the Collision chapter goes here, unchanged.
    // [/snippet:Player]
    public void MoveAndCollide(float dt, IReadOnlyList<Rectangle> solids)
    {
        Position.X += Velocity.X * dt;
        foreach (Rectangle solid in solids)
        {
            Rectangle box = Hitbox;
            if (!box.Intersects(solid)) continue;
            if (Velocity.X > 0f) Position.X -= box.Right - solid.Left;
            else if (Velocity.X < 0f) Position.X += solid.Right - box.Left;
            Velocity.X = 0f;
        }
        Position.Y += Velocity.Y * dt;
        foreach (Rectangle solid in solids)
        {
            Rectangle box = Hitbox;
            if (!box.Intersects(solid)) continue;
            if (Velocity.Y > 0f) Position.Y -= box.Bottom - solid.Top;
            else if (Velocity.Y < 0f) Position.Y += solid.Bottom - box.Top;
            Velocity.Y = 0f;
        }
        Rectangle body = Hitbox;
        var feet = new Rectangle(body.X, body.Bottom, body.Width, 1);
        OnGround = false;
        foreach (Rectangle solid in solids)
            if (feet.Intersects(solid)) OnGround = true;
    }
    // [snippet:Player]
}
// [/snippet:Player]

public class TileGame : Game
{
    // [snippet:Rest]
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _hero, _coin;
    private ViewportAdapter _viewport;
    private OrthographicCamera _camera;
    // [/snippet:Rest]

    public Player Player => _player;
    public Tilemap Map => _map;
    public SolidTiles SolidTiles => _solidTiles;
    public List<Vector2> Coins => _coins;
    public OrthographicCamera Camera => _camera;

    // [snippet:Rest]
    public TileGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 960, PreferredBackBufferHeight = 540,
        };
        Content.RootDirectory = "Content";
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        base.Initialize();
        _viewport = new BoxingViewportAdapter(Window, GraphicsDevice, 480, 270);
        _camera = new OrthographicCamera(_viewport);
        _camera.EnableWorldBounds(_map.WorldBounds);
        InputHelper.Setup(this);
    }
    // [/snippet:Rest]

    // [snippet:LoadMap]
    private Tilemap _map;
    private readonly TilemapSpriteBatchRenderer _mapRenderer = new()
    {
        BlendState = BlendState.AlphaBlend,   // for textures built by the pipeline
    };

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");
        _coin = Content.Load<Texture2D>("Sprites/coin");

        _map = Content.Load<Tilemap>("Maps/level1");
        _mapRenderer.LoadTilemap(_map);
        PlaceObjects();
    }
    // [/snippet:LoadMap]

    // [snippet:Objects]
    private readonly Player _player = new();
    private readonly List<Vector2> _coins = new();
    private RectangleF _exit;
    private string _nextLevel;
    private SolidTiles _solidTiles;

    private void PlaceObjects()
    {
        _solidTiles = new SolidTiles(_map, "Ground");

        var layer = _map.Layers.GetLayer<TilemapObjectLayer>("Objects");
        foreach (TilemapObject thing in layer.Objects)
        {
            switch (thing.Class)
            {
                case "PlayerStart":
                    _player.Position = thing.Position;
                    break;
                case "Coin":
                    _coins.Add(thing.Position);
                    break;
                case "Exit" when thing is TilemapRectangleObject door:
                    _exit = new RectangleF(door.Position, door.Size);
                    _nextLevel = door.Properties.GetString("NextLevel");
                    break;
            }
        }
    }
    // [/snippet:Objects]

    // [snippet:Update]
    private readonly List<Rectangle> _solids = new();

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);
        float dt = gameTime.GetElapsedSeconds();
        _mapRenderer.Update(gameTime);        // plays animated tiles

        float move = 0f;
        if (KeyboardCondition.Held(Keys.Left)) move -= 1f;
        if (KeyboardCondition.Held(Keys.Right)) move += 1f;
        _player.Velocity.X = move * 120f;
        _player.Velocity.Y = Math.Min(_player.Velocity.Y + 900f * dt, 400f);   // gravity
        if (_player.OnGround && KeyboardCondition.Pressed(Keys.Space))
            _player.Velocity.Y = -330f;                                        // jump

        // Only the tiles around the player can be hit this frame: where it is now,
        // where it would be after moving, and a tile of margin.
        Rectangle now = _player.Hitbox;
        Rectangle next = now;
        next.Offset((int)(_player.Velocity.X * dt), (int)(_player.Velocity.Y * dt));
        Rectangle area = Rectangle.Union(now, next);
        area.Inflate(_map.TileWidth, _map.TileHeight);

        _solidTiles.GetSolidsAround(area, _solids);
        _player.MoveAndCollide(dt, _solids);

        _camera.LookAt(_player.Position);
        InputHelper.UpdateCleanup();
        base.Update(gameTime);
    }
    // [/snippet:Update]

    // [snippet:Draw]
    protected override void Draw(GameTime gameTime)
    {
        _viewport.Reset();
        GraphicsDevice.Clear(_map.BackgroundColor ?? Color.CornflowerBlue);

        // The renderer makes its own Begin and End for each call.
        _mapRenderer.DrawLayers(_spriteBatch, _camera, "Background", "Ground");

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: _camera.GetViewMatrix());
        foreach (Vector2 coin in _coins)
            _spriteBatch.Draw(_coin, coin, new Rectangle(0, 0, 8, 8), Color.White, 0f,
                new Vector2(4), 1f, SpriteEffects.None, 0f);
        // Whole pixels, like the hitbox, so the sprite doesn't bob while standing.
        var feet = new Vector2((int)_player.Position.X, (int)_player.Position.Y);
        _spriteBatch.Draw(_hero, feet, null, Color.White, 0f, new Vector2(8, 16), 1f,
            SpriteEffects.None, 0f);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
    // [/snippet:Draw]

    private void LoadWithoutPipeline()
    {
        // [snippet:Runtime]
        // Reads the .tmx file, its .tsx tileset and the image while the game runs.
        var parser = new TiledTmxParser();
        Tilemap map = parser.ParseFromFile("Mods/my-level.tmx", GraphicsDevice);
        var renderer = new TilemapSpriteBatchRenderer();   // keep its BlendState
        renderer.LoadTilemap(map);
        // [/snippet:Runtime]
    }

    private void LoadWorld()
    {
        // [snippet:World]
        TilemapWorld world = Content.Load<TilemapWorld>("Maps/world");
        Tilemap cave = world.Levels.First(level => level.Name == "Cave");
        // [/snippet:World]

        // [snippet:IntGrid]
        // LDtk keeps walls in an IntGrid layer: one number per cell, row by row.
        var walls = cave.Layers.GetLayer<TilemapDataLayer>("Collisions");
        string[] cells = walls.Properties.GetString("LDtk_IntGridCsv").Split(',');
        bool IsWall(int column, int row) => cells[row * walls.Width + column] == "1";
        // [/snippet:IntGrid]
    }

    private void ChangeTile()
    {
        // [snippet:SetTile]
        var ground = _map.Layers.GetLayer<TilemapTileLayer>("Ground");
        Point cell = _map.WorldToTilePosition(new Vector2(500, 200));
        TilemapTile? tile = ground.GetTile(cell.X, cell.Y);     // null if it's empty
        if (tile?.GetTileData(_map.Tilesets)?.Class == "Crate")
            ground.SetTile(cell.X, cell.Y, null);               // break the crate
        // [/snippet:SetTile]
    }
}
