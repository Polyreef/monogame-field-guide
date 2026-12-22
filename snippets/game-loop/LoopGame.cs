// Code for the game loop chapter.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GameLoop;

public class LoopGame : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // [snippet:Fields]
    private Texture2D _pixel;
    private Vector2 _position = new Vector2(100, 200);
    private const float Speed = 300f;          // pixels per second
    // [/snippet:Fields]

    // [snippet:CooldownFields]
    private float _shotCooldown;               // seconds until the next shot is allowed
    private const float ShotInterval = 0.25f;  // four shots per second
    // [/snippet:CooldownFields]

    private bool _paused;

    public LoopGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        // [snippet:TimingSettings]
        // The defaults: Update runs exactly 60 times a second, and frames are
        // presented in step with the monitor's refresh (vsync).
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1.0 / 60.0);
        _graphics.SynchronizeWithVerticalRetrace = true;
        // [/snippet:TimingSettings]

        // [snippet:Variable]
        // A variable time step: one Update per Draw, as fast as vsync allows.
        IsFixedTimeStep = false;
        // [/snippet:Variable]
        IsFixedTimeStep = true;

        // [snippet:Events]
        Activated += (sender, args) => Console.WriteLine("Window gained focus");
        // auto-pause when the player tabs away
        Deactivated += (sender, args) => _paused = true;
        Exiting += (sender, args) => Console.WriteLine("Saving before exit...");
        // [/snippet:Events]
    }

    // [snippet:Load]
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // A white picture of 1 x 1 pixel, made in code. Stretch it, give it a
        // colour, and you have any rectangle you like.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }
    // [/snippet:Load]

    // [snippet:Update]
    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // How long the last frame took, in seconds (1/60 = 0.0167 by default).
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        var keyboard = Keyboard.GetState();
        Vector2 direction = Vector2.Zero;
        if (keyboard.IsKeyDown(Keys.Left)) direction.X -= 1;
        if (keyboard.IsKeyDown(Keys.Right)) direction.X += 1;
        if (keyboard.IsKeyDown(Keys.Up)) direction.Y -= 1;
        if (keyboard.IsKeyDown(Keys.Down)) direction.Y += 1;

        // Speed (pixels per second) x time (seconds) = distance (pixels) this frame.
        _position += direction * Speed * dt;

        base.Update(gameTime);
    }
    // [/snippet:Update]

    private void UpdateCooldown(GameTime gameTime)
    {
        // [snippet:Cooldown]
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _shotCooldown -= dt;

        if (Keyboard.GetState().IsKeyDown(Keys.Space) && _shotCooldown <= 0f)
        {
            Shoot();
            _shotCooldown = ShotInterval;
        }
        // [/snippet:Cooldown]
    }

    private void Shoot() { }

    private void UpdateWithPause(GameTime gameTime)
    {
        // [snippet:Pause]
        // Update keeps running while the window is in the background.
        // Skip gameplay when it isn't active (or when the player paused).
        if (!IsActive || _paused)
            return;
        // [/snippet:Pause]
    }

    // [snippet:Draw]
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();
        // Draw a 32x32 square at the current position, using a 1x1 white texture.
        var square = new Rectangle((int)_position.X, (int)_position.Y, 32, 32);
        _spriteBatch.Draw(_pixel, square, Color.Tomato);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
    // [/snippet:Draw]

    // [snippet:Exiting]
    protected override void OnExiting(object sender, ExitingEventArgs args)
    {
        // Last chance to save settings or progress.
        base.OnExiting(sender, args);
    }

    protected override void UnloadContent()
    {
        // Dispose anything you created yourself (not things loaded with Content.Load).
        _pixel?.Dispose();
        base.UnloadContent();
    }
    // [/snippet:Exiting]

    private void AfterLoading()
    {
        // [snippet:Reset]
        // After a long blocking operation (loading a level synchronously, say),
        // tell MonoGame not to try to "catch up" on the time that passed.
        ResetElapsedTime();
        // [/snippet:Reset]
    }

    private void UseUpdateUntilDrawn(GameTime gameTime)
    {
        // [snippet:Slow]
        if (gameTime.IsRunningSlowly)
        {
            // MonoGame is skipping Draw calls to keep Update at 60 per second.
            // A good moment to skip optional work, such as extra particle effects.
        }
        // [/snippet:Slow]
    }
}
