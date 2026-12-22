using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GameFeel;

public class Camera2D
{
    public Vector2 Position, Offset;
    public float Rotation;
}

/// <summary>The Collision chapter's player, reduced to what this example needs.</summary>
public class Body
{
    public Vector2 Position, Velocity;
    public bool OnGround;

    public Rectangle Hitbox =>
        new Rectangle((int)Position.X + 3, (int)Position.Y + 2, 10, 14);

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

public class FeelGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _enemy, _enemyWhite, _hero;
    private readonly PlatformerController _player = new();
    private readonly Squash _squash = new();
    private readonly ScreenShake _shake = new();
    private readonly Camera2D _camera = new();
    private Vector2 _feet;
    private float _flash;
    private bool _wasOnGround;
    private KeyboardState _keys, _previousKeys;
    private readonly Body _body = new();
    private readonly List<Rectangle> _solids = new();

    public FeelGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");
        // [snippet:LoadSilhouette]
        _enemy = Content.Load<Texture2D>("Sprites/slime");
        _enemyWhite = Silhouette.Create(GraphicsDevice, _enemy);
        // [/snippet:LoadSilhouette]
        _player.Jumped += _squash.Jump;
    }

    // [snippet:TimeControl]
    private float _hitstop;                   // seconds left to freeze the action
    private float _timeScale = 1f;            // below 1 for slow motion

    protected override void Update(GameTime gameTime)
    {
        float realDt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        float dt = realDt * _timeScale;
        if (_hitstop > 0f)
        {
            _hitstop -= realDt;
            dt = 0f;                          // the game world stands still...
        }

        UpdateWorld(dt);
        _shake.Update(realDt);                // ...but the shake and the UI keep going
        _camera.Offset = _shake.Offset;
        _camera.Rotation = _shake.Angle;

        base.Update(gameTime);
    }

    private void OnEnemyHit()
    {
        _hitstop = 0.06f;                     // about four frames at 60 fps
        _shake.Add(0.3f);
        _flash = 1f;
    }
    // [/snippet:TimeControl]

    // [snippet:WithCollision]
    private void UpdatePlayer(float dt, float move, bool jumpPressed, bool jumpHeld)
    {
        // _player is the controller; _body is the Collision chapter's player.
        _player.OnGround = _body.OnGround;
        _player.Update(dt, move, jumpPressed, jumpHeld);
        _body.Velocity = _player.Velocity;
        _body.MoveAndCollide(dt, _solids);
        _player.Velocity = _body.Velocity;    // walls and floors stop the movement
    }
    // [/snippet:WithCollision]

    private void UpdateWorld(float dt)
    {
        _previousKeys = _keys;
        _keys = Keyboard.GetState();
        float move = 0f;
        if (_keys.IsKeyDown(Keys.Left)) move -= 1f;
        if (_keys.IsKeyDown(Keys.Right)) move += 1f;
        bool jumpPressed = _keys.IsKeyDown(Keys.Space) && _previousKeys.IsKeyUp(Keys.Space);
        _player.Update(dt, move, jumpPressed, _keys.IsKeyDown(Keys.Space));

        // A flat floor at y = 300 instead of MoveAndCollide, to keep this short.
        _feet += _player.Velocity * dt;
        _player.OnGround = _feet.Y >= 300f;
        if (_player.OnGround)
        {
            _feet.Y = 300f;
            _player.Velocity.Y = MathF.Min(_player.Velocity.Y, 0f);
        }

        // [snippet:Landing]
        if (_player.OnGround && !_wasOnGround)
            _squash.Land();                   // also a good moment for dust and a sound
        _wasOnGround = _player.OnGround;
        _squash.Update(dt);
        _flash = MathF.Max(0f, _flash - dt / 0.15f);   // fades out over 0.15 seconds
        // [/snippet:Landing]
        if (_keys.IsKeyDown(Keys.H) && _previousKeys.IsKeyUp(Keys.H))
            OnEnemyHit();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _squash.Draw(_spriteBatch, _hero, _feet, Color.White);
        Vector2 position = new Vector2(200, 288);
        // [snippet:Flash]
        _spriteBatch.Draw(_enemy, position, Color.White);
        if (_flash > 0f)                      // 1 when hit, fading to 0
            _spriteBatch.Draw(_enemyWhite, position, Color.White * _flash);
        // [/snippet:Flash]
        _spriteBatch.End();
        base.Draw(gameTime);
    }
}
