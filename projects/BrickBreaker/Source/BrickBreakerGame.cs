// [snippet:Usings]
using System;
using System.Collections.Generic;
using System.IO;
using Apos.Input;
using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using MonoGame.Extended;
using MonoGame.Extended.Tweening;
using MonoGame.Extended.ViewportAdapters;

namespace BrickBreaker;
// [/snippet:Usings]

// [snippet:States]
public enum GameState { Title, Serving, Playing, Paused, LevelCleared, GameOver,
    Victory }
// [/snippet:States]

// [snippet:Class]
public class BrickBreakerGame : Game
{
    // The game is made for this size, and then scaled to fit the window.
    public const int ScreenWidth = 960;
    public const int ScreenHeight = 540;
    // every sprite is drawn 3x its pixel size
    public const int Scale = 3;
    public const int PlayfieldLeft = 24;
    public const int PlayfieldRight = ScreenWidth - 24;
    public const int PlayfieldTop = 56;                // below the score bar
    private const int PaddleY = 488;
    private const int StartingLives = 3;
    private static readonly Color Background = new Color(22, 26, 48);
    private static readonly Color WallColor = new Color(44, 50, 84);

    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private BoxingViewportAdapter _viewport;           // fits the picture to the window
    // [/snippet:Class]

    // [snippet:Assets]
    private Texture2D _brickTexture, _heartTexture;
    private FontSystem _fonts;
    private SoundEffect _bounceSound, _paddleSound, _brickSound;
    private SoundEffect _loseSound, _winSound, _clickSound;
    private Song _music;
    // [/snippet:Assets]

    // [snippet:Fields]
    private readonly Tweener _tweener = new();
    private Paddle _paddle;
    private Ball _ball;
    private List<Brick> _bricks = new();
    private Sparks _sparks;

    private GameState _state = GameState.Title;
    private int _level, _score, _lives, _highScore;
    // bricks hit since the ball last touched the paddle
    private int _combo;
    private float _stateTimer;                         // seconds spent in the current state
    private float _shake;                              // screen shake strength, in pixels
    public float MessageScale = 1f;                    // public, for the tweener
    // [/snippet:Fields]

    // [snippet:Setup]
    public BrickBreakerGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = ScreenWidth,
            PreferredBackBufferHeight = ScreenHeight,
        };
        Content.RootDirectory = "Content";
        Window.Title = "Brick Breaker";
        Window.AllowUserResizing = true;
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();                             // calls LoadContent
        _viewport = new BoxingViewportAdapter(Window, GraphicsDevice, ScreenWidth,
            ScreenHeight);
        InputHelper.Setup(this);
        for (int i = 0; i < InputHelper.GamePadDeadZone.Length; i++)
            InputHelper.GamePadDeadZone[i] = GamePadDeadZone.Circular;
    }
    // [/snippet:Setup]

    // [snippet:Load]
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _brickTexture = Content.Load<Texture2D>("Sprites/brick");
        _heartTexture = Content.Load<Texture2D>("Sprites/heart");
        _paddle = new Paddle(Content.Load<Texture2D>("Sprites/paddle"));
        _ball = new Ball(Content.Load<Texture2D>("Sprites/ball"));
        _sparks = new Sparks(Content.Load<Texture2D>("Sprites/pixel"));

        // Letters are made at twice their size, so they're still sharp in a big window.
        _fonts = new FontSystem(new FontSystemSettings { FontResolutionFactor = 2f });
        using (Stream file = TitleContainer.OpenStream(
                   "Content/Fonts/SpaceGrotesk-Bold.ttf"))
            _fonts.AddFont(file);

        _bounceSound = Content.Load<SoundEffect>("Sounds/bounce");
        _paddleSound = Content.Load<SoundEffect>("Sounds/paddle");
        _brickSound = Content.Load<SoundEffect>("Sounds/brick");
        _loseSound = Content.Load<SoundEffect>("Sounds/lose");
        _winSound = Content.Load<SoundEffect>("Sounds/win");
        _clickSound = Content.Load<SoundEffect>("Sounds/click");

        _music = Content.Load<Song>("Music/theme");
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.35f;
        MediaPlayer.Play(_music);

        _highScore = HighScore.Load();
        _paddle.Position = new Vector2(ScreenWidth / 2f, PaddleY);
        _bricks = Levels.Build(0, BrickSize);          // behind the title
    }

    private Vector2 BrickSize =>
        new Vector2(_brickTexture.Width, _brickTexture.Height) * Scale;
    // [/snippet:Load]

    // ---------------------------------------------------------------------
    // Update
    // ---------------------------------------------------------------------

    // [snippet:Update]
    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);
        _viewport.Reset();
        float dt = gameTime.GetElapsedSeconds();
        _stateTimer += dt;

        if (KeyboardCondition.Pressed(Keys.M))
            MediaPlayer.IsMuted = !MediaPlayer.IsMuted;
        if (KeyboardCondition.Pressed(Keys.F11))
            ToggleFullscreen();
        if (KeyboardCondition.Pressed(Keys.F12))
            TakeScreenshot();

        switch (_state)
        {
            case GameState.Title:
            case GameState.GameOver:
            case GameState.Victory:
                if (_stateTimer > 0.5f && Controls.Start.Pressed())
                    StartGame();
                else if (KeyboardCondition.Pressed(Keys.Escape))
                    Exit();
                break;

            case GameState.Serving:
            case GameState.Playing:
                if (!IsActive || Controls.Pause.Pressed())
                    SetState(GameState.Paused);
                else
                    UpdatePlay(dt);
                break;

            case GameState.Paused:
                if (Controls.Pause.Pressed() || Controls.Start.Pressed())
                    SetState(_ball.OnPaddle ? GameState.Serving : GameState.Playing);
                break;

            case GameState.LevelCleared:
                if (_stateTimer > 1.5f)
                    NextLevel();
                break;
        }

        _tweener.Update(dt);
        _sparks.Update(gameTime);
        foreach (Brick brick in _bricks)
            brick.Flash = MathF.Max(0f, brick.Flash - dt);
        _shake = MathF.Max(0f, _shake - 40f * dt);    // the shake dies down quickly
        IsMouseVisible = _state != GameState.Playing && _state != GameState.Serving;

        SaveScreenshotWhenReady();
        InputHelper.UpdateCleanup();
        base.Update(gameTime);
    }
    // [/snippet:Update]

    // [snippet:UpdatePlay]
    private void UpdatePlay(float dt)
    {
        _paddle.Update(dt, _viewport.PointToScreen(InputHelper.NewMouse.Position).X);

        if (_ball.OnPaddle)
        {
            // Ride on the paddle until launched.
            _ball.Position = new Vector2(_paddle.Position.X,
                _paddle.Position.Y - _ball.Radius);
            if (Controls.Start.Pressed())
            {
                _ball.Launch();
                SetState(GameState.Playing);
            }
            return;
        }

        // Move in several small steps, so a fast ball can't skip through a brick.
        const int Steps = 4;
        for (int i = 0; i < Steps && _state == GameState.Playing; i++)
        {
            _ball.Position += _ball.Velocity * (dt / Steps);
            CollideWithWalls();
            CollideWithPaddle();
            CollideWithBricks();
        }
    }
    // [/snippet:UpdatePlay]

    // [snippet:WallBoxes]
    // The left, right and top wall. They reach far beyond the edges of the screen, so
    // the ball can't get past them.
    private static readonly BoundingBox2D[] Walls =
    {
        new(new Vector2(-500, -500), new Vector2(PlayfieldLeft, 1000)),
        new(new Vector2(PlayfieldRight, -500), new Vector2(ScreenWidth + 500, 1000)),
        new(new Vector2(-500, -500), new Vector2(ScreenWidth + 500, PlayfieldTop)),
    };
    // [/snippet:WallBoxes]

    // [snippet:Walls]
    private void CollideWithWalls()
    {
        foreach (BoundingBox2D wall in Walls)
        {
            if (_ball.Shape.TryGetCollision(wall, out CollisionResult2D hit))
            {
                _ball.BounceOff(hit);
                Play(_bounceSound);
            }
        }

        if (_ball.Position.Y - _ball.Radius > ScreenHeight)
            LoseLife();                                // fell off the bottom
    }
    // [/snippet:Walls]

    // [snippet:PaddleBounce]
    private void CollideWithPaddle()
    {
        if (_ball.Velocity.Y <= 0f || !_ball.Shape.Intersects(_paddle.Bounds))
            return;                       // only bounce while moving down onto the paddle

        // Where did it hit? -1 at the left end, 0 in the middle, 1 at the right end.
        float offset = (_ball.Position.X - _paddle.Position.X) / (_paddle.Width / 2f);
        offset = MathHelper.Clamp(offset, -1f, 1f);

        // The further from the middle, the more sideways: up to 60 degrees from up.
        float angle = offset * MathHelper.ToRadians(60f);
        float speed = _ball.Velocity.Length();
        _ball.Velocity = new Vector2(MathF.Sin(angle), -MathF.Cos(angle)) * speed;
        _ball.Position.Y = _paddle.Position.Y - _ball.Radius;

        _combo = 0;
        Play(_paddleSound);

        // The paddle gives way a little and comes back up.
        _paddle.Dip = 6f;
        _tweener.TweenTo(_paddle, paddle => paddle.Dip, 0f, duration: 0.2f)
            .Easing(EasingFunctions.QuadraticOut);
    }
    // [/snippet:PaddleBounce]

    // [snippet:BrickHits]
    private void CollideWithBricks()
    {
        // The ball can touch several bricks at once. Bounce off the one it's deepest
        // in: that's the one it really flew into.
        Brick hitBrick = null;
        CollisionResult2D deepest = default;
        foreach (Brick brick in _bricks)
        {
            if (_ball.Shape.TryGetCollision(brick.Bounds, out CollisionResult2D hit)
                && hit.PenetrationDepth > deepest.PenetrationDepth)
            {
                hitBrick = brick;
                deepest = hit;
            }
        }

        if (hitBrick != null)
        {
            _ball.BounceOff(deepest);
            HitBrick(hitBrick);
        }
    }

    private void HitBrick(Brick brick)
    {
        brick.HitPoints--;
        brick.Flash = Brick.FlashTime;
        _combo++;
        _ball.SpeedUp();

        // Each brick in a row without touching the paddle sounds a little higher.
        float pitch = MathF.Min(_combo * 0.07f, 0.8f);
        _brickSound.Play(0.7f, pitch, Pan(brick.Bounds.Center.X));

        if (brick.HitPoints > 0)
            return;

        _bricks.Remove(brick);
        _score += brick.Points;
        _sparks.Burst(brick.Bounds.Center, brick.Color);
        if (_bricks.Count == 0)
        {
            _winSound.Play(0.8f, 0f, 0f);
            bool lastLevel = _level + 1 >= Levels.Count;
            SetState(lastLevel ? GameState.Victory : GameState.LevelCleared);
            if (lastLevel)
                SaveHighScore();
        }
    }
    // [/snippet:BrickHits]

    // [snippet:Flow]
    private void SetState(GameState state)
    {
        _state = state;
        _stateTimer = 0f;

        // The message of the new state pops up.
        MessageScale = 0.6f;
        _tweener.TweenTo(this, game => game.MessageScale, 1f, duration: 0.3f)
            .Easing(EasingFunctions.BackOut);
    }

    private void StartGame()
    {
        _clickSound.Play();
        _score = 0;
        _lives = StartingLives;
        _level = -1;
        NextLevel();
    }

    private void NextLevel()
    {
        _level++;
        _bricks = Levels.Build(_level, BrickSize);
        DropBricks();
        ServeBall();
    }

    private void ServeBall()
    {
        _ball.OnPaddle = true;
        _ball.Velocity = Vector2.Zero;
        _combo = 0;
        SetState(GameState.Serving);
    }

    private void LoseLife()
    {
        _lives--;
        _shake = 10f;
        _loseSound.Play(0.8f, 0f, 0f);
        if (_lives > 0)
        {
            ServeBall();
        }
        else
        {
            SetState(GameState.GameOver);
            SaveHighScore();
        }
    }

    private void SaveHighScore()
    {
        if (_score <= _highScore)
            return;
        _highScore = _score;
        HighScore.Save(_highScore);
    }
    // [/snippet:Flow]

    // [snippet:DropBricks]
    /// <summary>Lets the bricks of a new level fall into place, left to right.</summary>
    private void DropBricks()
    {
        foreach (Brick brick in _bricks)
        {
            brick.Drop = 300f;
            _tweener.TweenTo(brick, b => b.Drop, 0f, duration: 0.4f,
                    delay: 0.3f * brick.Bounds.Min.X / ScreenWidth)
                .Easing(EasingFunctions.CubicOut);
        }
    }
    // [/snippet:DropBricks]

    // [snippet:Sound]
    private void Play(SoundEffect sound)
    {
        // A little pitch variation keeps repeated sounds from getting tiresome.
        float pitch = (Random.Shared.NextSingle() - 0.5f) * 0.1f;
        sound.Play(0.6f, pitch, Pan(_ball.Position.X));
    }

    // -1 (left) to 1 (right), softened so sounds never come from one speaker only.
    private static float Pan(float x) =>
        MathHelper.Clamp((x / ScreenWidth * 2f - 1f) * 0.6f, -1f, 1f);
    // [/snippet:Sound]

    // [snippet:Fullscreen]
    private Point _windowedSize = new Point(ScreenWidth, ScreenHeight);

    private void ToggleFullscreen()
    {
        bool fullscreen = !_graphics.IsFullScreen;
        if (fullscreen)
            _windowedSize = Window.ClientBounds.Size;
        DisplayMode display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
        Point size = fullscreen ? new Point(display.Width, display.Height) : _windowedSize;

        _graphics.PreferredBackBufferWidth = size.X;
        _graphics.PreferredBackBufferHeight = size.Y;
        _graphics.HardwareModeSwitch = false;          // borderless fullscreen
        _graphics.IsFullScreen = fullscreen;
        _graphics.ApplyChanges();
    }
    // [/snippet:Fullscreen]

    // ---------------------------------------------------------------------
    // Draw
    // ---------------------------------------------------------------------

    // [snippet:Draw]
    protected override void Draw(GameTime gameTime)
    {
        DrawScreenshotIfRequested();
        GraphicsDevice.Clear(Color.Black);             // the bars, if there are any
        _viewport.Reset();
        DrawScene(_viewport.GetScaleMatrix());
        base.Draw(gameTime);
    }

    private void DrawScene(Matrix scale)
    {
        // Screen shake: move the whole world by a small random amount.
        Vector2 shake = _shake * new Vector2(Random.Shared.NextSingle() - 0.5f,
            Random.Shared.NextSingle() - 0.5f);

        // The world, in crisp pixel art.
        GraphicsDevice.BlendState = BlendState.AlphaBlend;     // tells the sparks
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: Matrix.CreateTranslation(shake.X, shake.Y, 0f) * scale);
        var everything = new RectangleF(-20, -20, ScreenWidth + 40, ScreenHeight + 40);
        _spriteBatch.FillRectangle(everything, Background);
        foreach (Brick brick in _bricks)
            brick.Draw(_spriteBatch, _brickTexture);
        DrawWalls();
        _sparks.Draw(_spriteBatch);
        if (_state != GameState.Title)
        {
            DrawLives();
            _paddle.Draw(_spriteBatch);
            if (_state != GameState.GameOver && _state != GameState.Victory)
                _ball.Draw(_spriteBatch);
        }
        _spriteBatch.End();

        // Text on top, with smooth edges. It doesn't shake.
        _spriteBatch.Begin(samplerState: SamplerState.LinearClamp, transformMatrix: scale);
        DrawScores();
        DrawMessage();
        _spriteBatch.End();
    }
    // [/snippet:Draw]

    // [snippet:DrawWalls]
    private void DrawWalls()
    {
        // The score bar hides new bricks until they fall out from behind it.
        const int Thickness = 8;
        _spriteBatch.FillRectangle(0, -20, ScreenWidth, PlayfieldTop + 20, Background);
        _spriteBatch.FillRectangle(0, PlayfieldTop - Thickness, ScreenWidth, Thickness,
            WallColor);
        _spriteBatch.FillRectangle(0, PlayfieldTop, PlayfieldLeft, ScreenHeight, WallColor);
        _spriteBatch.FillRectangle(PlayfieldRight, PlayfieldTop,
            ScreenWidth - PlayfieldRight, ScreenHeight, WallColor);
    }
    // [/snippet:DrawWalls]

    // [snippet:Hud]
    private void DrawLives()
    {
        // One heart per life, right-aligned.
        float step = (_heartTexture.Width + 2) * Scale;
        for (int i = 1; i <= _lives; i++)
        {
            var at = new Vector2(ScreenWidth - 18 - i * step, 14);
            _spriteBatch.Draw(_heartTexture, at, null, Color.White, 0f, Vector2.Zero, Scale,
                SpriteEffects.None, 0f);
        }
    }

    private void DrawScores()
    {
        var quiet = new Color(150, 160, 200);
        DrawText($"SCORE {_score:D6}", 24, new Vector2(24, 23), Color.White, align: 0f);
        DrawText($"BEST {_highScore:D6}", 24, new Vector2(250, 23), quiet, align: 0f);
        if (_state != GameState.Title)
            DrawText($"LEVEL {_level + 1}", 24, new Vector2(600, 23), Color.White);
    }

    /// <summary>
    /// Draws text with a shadow. The position is its centre, or with align: 0 the
    /// middle of its left edge.
    /// </summary>
    private void DrawText(string text, float size, Vector2 position, Color color,
        float align = 0.5f, float scale = 1f)
    {
        SpriteFontBase font = _fonts.GetFont(size);
        Vector2 origin = font.MeasureString(text) * new Vector2(align, 0.5f);
        // A half-transparent black copy, 2 pixels down and right, works as a shadow.
        _spriteBatch.DrawString(font, text, position + new Vector2(2, 2),
            Color.Black * 0.5f, origin: origin, scale: new Vector2(scale));
        _spriteBatch.DrawString(font, text, position, color, origin: origin,
            scale: new Vector2(scale));
    }
    // [/snippet:Hud]

    // [snippet:Overlay]
    private void DrawMessage()
    {
        var center = new Vector2(ScreenWidth / 2f, ScreenHeight / 2f + 40);
        // on for half a second, off for half
        bool blink = (int)(_stateTimer * 2) % 2 == 0;

        switch (_state)
        {
            case GameState.Title:
                DrawTitle("BRICK BREAKER", center + new Vector2(0, -30), Color.White);
                if (blink)
                    DrawText("PRESS SPACE OR CLICK TO START", 24,
                        center + new Vector2(0, 40), Color.Gold);
                DrawText("MOVE: MOUSE, ARROWS OR STICK    PAUSE: P    MUSIC: M", 24,
                    center + new Vector2(0, 90), new Color(150, 160, 200));
                break;
            case GameState.Serving:
                if (blink)
                    DrawText("PRESS SPACE OR CLICK TO LAUNCH", 24,
                        center + new Vector2(0, 40), Color.Gold);
                break;
            case GameState.Paused:
                DimScreen();
                DrawTitle("PAUSED", center, Color.White);
                break;
            case GameState.LevelCleared:
                DrawTitle("LEVEL CLEAR!", center, Color.Gold);
                break;
            case GameState.GameOver:
            case GameState.Victory:
                bool won = _state == GameState.Victory;
                DimScreen();
                DrawTitle(won ? "YOU WIN!" : "GAME OVER", center + new Vector2(0, -30),
                    won ? Color.Gold : Color.Tomato);
                DrawText($"SCORE {_score}", 24, center + new Vector2(0, 30), Color.White);
                if (blink)
                    DrawText("PRESS SPACE TO PLAY AGAIN", 24,
                        center + new Vector2(0, 80), Color.Gold);
                break;
        }
    }

    // MessageScale makes big messages pop up: see SetState.
    private void DrawTitle(string text, Vector2 center, Color color) =>
        DrawText(text, 60, center, color, scale: MessageScale);

    private void DimScreen() =>
        _spriteBatch.FillRectangle(0, 0, ScreenWidth, ScreenHeight, Color.Black * 0.55f);
    // [/snippet:Overlay]

    // ---------------------------------------------------------------------
    // Screenshots (F12)
    // ---------------------------------------------------------------------

    // [snippet:Screenshots]
    private RenderTarget2D _screenshot;
    private string _screenshotPath;
    private int _screenshotDelay;

    /// <summary>Saves the next frame as a PNG; by default in Pictures.</summary>
    public void TakeScreenshot(string path = null)
    {
        string folder = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        if (string.IsNullOrEmpty(folder))
            folder = AppContext.BaseDirectory;
        _screenshotPath = path
            ?? Path.Combine(folder, $"BrickBreaker-{DateTime.Now:yyyyMMdd-HHmmss}.png");
    }

    private void DrawScreenshotIfRequested()
    {
        if (_screenshotPath == null || _screenshot != null)
            return;
        // Draw this frame a second time, into a texture that can be saved.
        _screenshot = new RenderTarget2D(GraphicsDevice, ScreenWidth, ScreenHeight);
        GraphicsDevice.SetRenderTarget(_screenshot);
        DrawScene(Matrix.Identity);
        GraphicsDevice.SetRenderTarget(null);
        _screenshotDelay = 2;
    }

    private void SaveScreenshotWhenReady()
    {
        // Reading the texture back a couple of frames after drawing it avoids
        // getting an empty image on some graphics backends.
        if (_screenshot == null || --_screenshotDelay > 0)
            return;
        try
        {
            using FileStream file = File.Create(_screenshotPath);
            _screenshot.SaveAsPng(file, ScreenWidth, ScreenHeight);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        _screenshot.Dispose();
        _screenshot = null;
        _screenshotPath = null;
    }
    // [/snippet:Screenshots]
}
