// The example of the game feel chapter: run, jump, and hit the slime with H.
using System;
using System.Collections.Generic;
using CollisionChapter;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;

namespace GameFeel;

public class FeelGame : Game
{
    // [snippet:Rest]
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private BoxingViewportAdapter _viewport;
    private OrthographicCamera _camera;
    private Texture2D _hero, _enemy, _enemyWhite;

    private readonly PlatformerController _player = new();
    private readonly Player _body = new() { Position = new Vector2(80f, 100f) };
    private readonly List<Rectangle> _solids = new()
    {
        new Rectangle(0, 230, 480, 40),       // the floor
        new Rectangle(180, 190, 80, 12),      // a platform
    };
    private readonly ScreenShake _shake = new();
    private readonly Squash _squash = new();
    private float _flash;                     // 1 when the enemy is hit, fading to 0
    private bool _wasOnGround;
    private KeyboardState _previousKeys;

    public FeelGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 960;
        _graphics.PreferredBackBufferHeight = 540;
        Content.RootDirectory = "Content";
    }

    protected override void Initialize()
    {
        base.Initialize();
        _viewport = new BoxingViewportAdapter(Window, GraphicsDevice, 480, 270);
        _camera = new OrthographicCamera(_viewport);
        _player.Jumped += _squash.Jump;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");
        // [snippet:LoadSilhouette]
        _enemy = Content.Load<Texture2D>("Sprites/slime");
        _enemyWhite = Silhouette.Create(GraphicsDevice, _enemy);
        // [/snippet:LoadSilhouette]
    }
    // [/snippet:Rest]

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

    // [snippet:Rest]
    private void UpdateWorld(float dt)
    {
        KeyboardState keys = Keyboard.GetState();
        float move = 0f;
        if (keys.IsKeyDown(Keys.Left)) move -= 1f;
        if (keys.IsKeyDown(Keys.Right)) move += 1f;
        bool jumpHeld = keys.IsKeyDown(Keys.Space);
        bool jumpPressed = jumpHeld && _previousKeys.IsKeyUp(Keys.Space);
        UpdatePlayer(dt, move, jumpPressed, jumpHeld);

        // H hits the slime, wherever the hero is. A real game would check a sword.
        if (keys.IsKeyDown(Keys.H) && _previousKeys.IsKeyUp(Keys.H))
            OnEnemyHit();
        _previousKeys = keys;

        // [snippet:Landing]
        if (_body.OnGround && !_wasOnGround)
            _squash.Land();                   // also a good moment for dust and a sound
        _wasOnGround = _body.OnGround;
        _squash.Update(dt);
        _flash = MathF.Max(0f, _flash - dt / 0.15f);   // fades out over 0.15 seconds
        // [/snippet:Landing]
    }

    protected override void Draw(GameTime gameTime)
    {
        _viewport.Reset();
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // [snippet:ApplyShake]
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: _camera.GetShakenViewMatrix(_viewport, _shake.Offset,
                _shake.Angle));
        // [/snippet:ApplyShake]
        foreach (Rectangle solid in _solids)
            _spriteBatch.FillRectangle(solid, Color.DarkOliveGreen);

        // The position is the top-left corner of the 16 x 16 sprite. Whole pixels,
        // like the hitbox, so the hero doesn't bob while standing.
        var feet = new Vector2((int)_body.Position.X + 8, (int)_body.Position.Y + 16);
        _squash.Draw(_spriteBatch, _hero, feet, Color.White);

        var position = new Vector2(360f, 218f);
        // [snippet:Flash]
        var frame = new Rectangle(0, 0, 16, 12);      // the sheet's first frame
        _spriteBatch.Draw(_enemy, position, frame, Color.White);
        if (_flash > 0f)                              // 1 when hit, fading to 0
            _spriteBatch.Draw(_enemyWhite, position, frame, Color.White * _flash);
        // [/snippet:Flash]
        _spriteBatch.End();

        base.Draw(gameTime);
    }
    // [/snippet:Rest]
}
