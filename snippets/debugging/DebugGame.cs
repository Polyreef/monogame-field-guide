using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Debugging;

public class DebugGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private DebugView _debug;
    private KeyboardState _keys, _previousKeys;
    private Rectangle _playerHitbox = new(100, 100, 12, 16);
    private Vector2 _playerVelocity = new(60, -20);
    private Matrix _camera = Matrix.Identity;

    public DebugGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _debug = new DebugView(GraphicsDevice);
    }

    private bool Pressed(Keys key) => _keys.IsKeyDown(key) && _previousKeys.IsKeyUp(key);

    // [snippet:FrameStep]
    private bool _paused;

    protected override void Update(GameTime gameTime)
    {
        _previousKeys = _keys;
        _keys = Keyboard.GetState();

        if (Pressed(Keys.F1))
            _debug.Enabled = !_debug.Enabled;
        if (Pressed(Keys.F2))
            _paused = !_paused;                          // freeze the game
        bool step = _paused && Pressed(Keys.F4);         // one frame forward

        if (!_paused || step)
            UpdateGame(gameTime);
        base.Update(gameTime);
    }
    // [/snippet:FrameStep]

    private void UpdateGame(GameTime gameTime)
    {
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
        GraphicsDevice.Clear(Color.CornflowerBlue);
        // ... draw the game with _camera ...
        // [snippet:DebugDraw]
        _debug.Draw(_spriteBatch, _camera);      // after the game, before the HUD
        // [/snippet:DebugDraw]
        base.Draw(gameTime);
    }
}
