using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Tilemaps;

public class Player
{
    public Vector2 Position;
    public Vector2 Velocity;
    public bool OnGround;

    public Rectangle Hitbox =>
        new Rectangle((int)Position.X + 3, (int)Position.Y + 2, 10, 14);

    // MoveAndCollide from the Collision chapter goes here, unchanged.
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
}

public class TileGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private TileMap _map;
    private Texture2D _hero;
    private readonly Player _player = new();
    private readonly List<Rectangle> _solids = new();

    public TileGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:LoadLevel]
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");
        Texture2D tiles = Content.Load<Texture2D>("Sprites/tiles");

        _map = TextLevel.Load("Content/Levels/level1.txt", tiles, out Vector2 start);
        _player.Position = start;
    }
    // [/snippet:LoadLevel]

    // [snippet:Update]
    protected override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        KeyboardState keys = Keyboard.GetState();

        float move = 0f;
        if (keys.IsKeyDown(Keys.Left)) move -= 1f;
        if (keys.IsKeyDown(Keys.Right)) move += 1f;
        _player.Velocity.X = move * 120f;
        _player.Velocity.Y = Math.Min(_player.Velocity.Y + 900f * dt, 400f);   // gravity
        if (_player.OnGround && keys.IsKeyDown(Keys.Space))
            _player.Velocity.Y = -330f;                                        // jump

        // Only the tiles around the player can be hit this frame: where it is now,
        // where it would be after moving, and a tile of margin.
        Rectangle now = _player.Hitbox;
        Rectangle next = now;
        next.Offset((int)(_player.Velocity.X * dt), (int)(_player.Velocity.Y * dt));
        Rectangle area = Rectangle.Union(now, next);
        area.Inflate(TileMap.TileSize, TileMap.TileSize);

        _map.GetSolidsAround(area, _solids);
        _player.MoveAndCollide(dt, _solids);

        base.Update(gameTime);
    }
    // [/snippet:Update]

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: Matrix.CreateScale(3f));
        _map.Draw(_spriteBatch, _map.Bounds);
        // Whole pixels, like the hitbox, so the sprite doesn't bob while standing.
        var heroPosition = new Vector2((int)_player.Position.X, (int)_player.Position.Y);
        _spriteBatch.Draw(_hero, heroPosition, Color.White);
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
