using System;
using System.Diagnostics;
using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;

namespace Debugging;

public class DebugGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private BoxingViewportAdapter _viewport;
    private OrthographicCamera _camera;
    private Rectangle _playerHitbox = new(100, 100, 12, 16);
    private Vector2 _playerVelocity = new(60, -20);

    public DebugGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void Initialize()
    {
        base.Initialize();
        _viewport = new BoxingViewportAdapter(Window, GraphicsDevice, 480, 270);
        _camera = new OrthographicCamera(_viewport);
        InputHelper.Setup(this);
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    // [snippet:FrameStep]
    private readonly DebugView _debug = new();
    private bool _frozen;

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);

        if (KeyboardCondition.Pressed(Keys.F1))
            _debug.Enabled = !_debug.Enabled;
        if (KeyboardCondition.Pressed(Keys.F2))
            _frozen = !_frozen;
        bool step = _frozen && KeyboardCondition.Pressed(Keys.F4);  // one frame forward

        if (!_frozen || step)
        {
            _debug.Clear();              // a frozen game keeps its shapes on the screen
            UpdateGame(gameTime);
        }

        base.Update(gameTime);
        InputHelper.UpdateCleanup();
    }
    // [/snippet:FrameStep]

    private void UpdateGame(GameTime gameTime)
    {
        _playerHitbox.X += 1;
        // [snippet:DebugUse]
        // Anywhere in the game's update: show what the code is working with.
        _debug.Box(_playerHitbox, Color.Lime);
        Vector2 center = _playerHitbox.Center.ToVector2();
        _debug.Line(center, center + _playerVelocity * 0.25f, Color.Yellow);
        // [/snippet:DebugUse]
        Log($"Player at {_playerHitbox.Location}");
    }

    // [snippet:Conditional]
    // Calls to this method disappear completely from Release builds,
    // including the work of building the message.
    [Conditional("DEBUG")]
    private static void Log(string message)
    {
        Console.WriteLine(message);
    }
    // [/snippet:Conditional]

    protected override void Draw(GameTime gameTime)
    {
        _viewport.Reset();
        GraphicsDevice.Clear(Color.CornflowerBlue);
        // ... draw the game with _camera.GetViewMatrix() ...
        // [snippet:DebugDraw]
        _debug.Draw(_spriteBatch, _camera.GetViewMatrix());
        // [/snippet:DebugDraw]
        base.Draw(gameTime);
    }
}
