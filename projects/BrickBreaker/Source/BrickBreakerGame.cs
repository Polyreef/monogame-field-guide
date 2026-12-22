using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace BrickBreaker;

// [snippet:States]
public enum GameState { Title, Serving, Playing, Paused, LevelCleared, GameOver,
    Victory }
// [/snippet:States]

public class BrickBreakerGame : Game
{
    // [snippet:Constants]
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
    // [/snippet:Constants]

    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // [snippet:Assets]
    private Texture2D _pixel, _brickTexture, _heartTexture;
    private SpriteFont _hudFont, _titleFont;
    private SoundEffect _bounceSound, _paddleSound, _brickSound;
    private SoundEffect _loseSound, _winSound, _clickSound;
    private Song _music;
    // [/snippet:Assets]

    // [snippet:Fields]
    private Paddle _paddle;
    private Ball _ball;
    private List<Brick> _bricks = new();
    private readonly Particles _particles = new();

    private GameState _state = GameState.Title;
    private int _level, _score, _lives, _highScore;
    // bricks hit since the ball last touched the paddle
    private int _combo;
    private float _stateTimer;                         // seconds spent in the current state
    private float _shake;                              // screen shake strength, in pixels
    // [/snippet:Fields]

    private RenderTarget2D _screenshot;
    private string _screenshotPath;
    private int _screenshotDelay;

    public BrickBreakerGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = ScreenWidth,
            PreferredBackBufferHeight = ScreenHeight,
        };
        Content.RootDirectory = "Content";
        Window.Title = "Brick Breaker";
        IsMouseVisible = true;
    }

    // [snippet:Load]
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _pixel = Content.Load<Texture2D>("Sprites/pixel");
        _brickTexture = Content.Load<Texture2D>("Sprites/brick");
        _heartTexture = Content.Load<Texture2D>("Sprites/heart");
        _paddle = new Paddle(Content.Load<Texture2D>("Sprites/paddle"));
        _ball = new Ball(Content.Load<Texture2D>("Sprites/ball"));

        _hudFont = Content.Load<SpriteFont>("Fonts/Hud");
        _titleFont = Content.Load<SpriteFont>("Fonts/Title");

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
        _bricks = Levels.Build(0, _brickTexture.Width * Scale, _brickTexture.Height * Scale,
            BricksLeft, PlayfieldTop + 40);
    }
    // [/snippet:Load]

    private int BricksLeft => (ScreenWidth - 12 * _brickTexture.Width * Scale) / 2;

    // ---------------------------------------------------------------------
    // Update
    // ---------------------------------------------------------------------

    // [snippet:Update]
    protected override void Update(GameTime gameTime)
    {
        Input.Update();
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _stateTimer += dt;

        if (Input.WasPressed(Keys.M))
            MediaPlayer.IsMuted = !MediaPlayer.IsMuted;
        if (Input.WasPressed(Keys.F12))
            TakeScreenshot();

        switch (_state)
        {
            case GameState.Title:
            case GameState.GameOver:
            case GameState.Victory:
                if (_stateTimer > 0.5f && StartPressed())
                    StartGame();
                else if (Input.WasPressed(Keys.Escape) || Input.WasPressed(Buttons.Back))
                    Exit();
                break;

            case GameState.Serving:
            case GameState.Playing:
                if (!IsActive || PausePressed())
                {
                    SetState(GameState.Paused);
                    break;
                }
                UpdatePlay(dt);
                break;

            case GameState.Paused:
                if (PausePressed() || StartPressed())
                    SetState(_ball.OnPaddle ? GameState.Serving : GameState.Playing);
                break;

            case GameState.LevelCleared:
                if (_stateTimer > 1.5f)
                    NextLevel();
                break;
        }

        _particles.Update(dt);
        foreach (Brick brick in _bricks)
            brick.Flash = MathF.Max(0f, brick.Flash - dt);
        _shake = MathF.Max(0f, _shake - 40f * dt);    // the shake dies down quickly
        IsMouseVisible = _state != GameState.Playing && _state != GameState.Serving;

        SaveScreenshotWhenReady();
        base.Update(gameTime);
    }

    private static bool StartPressed() =>
        Input.WasPressed(Keys.Space) || Input.WasPressed(Keys.Enter) ||
        Input.WasPressed(Buttons.A) || Input.WasPressed(Buttons.Start) || Input.LeftClicked;

    private static bool PausePressed() =>
        Input.WasPressed(Keys.Escape) || Input.WasPressed(Keys.P) ||
        Input.WasPressed(Buttons.Start);
    // [/snippet:Update]

    // [snippet:UpdatePlay]
    private void UpdatePlay(float dt)
    {
        _paddle.Update(dt, mouseControl: true);

        if (_ball.OnPaddle)
        {
            // Ride on the paddle until launched.
            _ball.Position = new Vector2(_paddle.Position.X,
                _paddle.Position.Y - _ball.Radius);
            if (StartPressed())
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

    // [snippet:Walls]
    private void CollideWithWalls()
    {
        float r = _ball.Radius;
        if (_ball.Position.X - r < PlayfieldLeft)
        {
            _ball.Position.X = PlayfieldLeft + r;
            _ball.Velocity.X = MathF.Abs(_ball.Velocity.X);      // go right
            Play(_bounceSound);
        }
        else if (_ball.Position.X + r > PlayfieldRight)
        {
            _ball.Position.X = PlayfieldRight - r;
            _ball.Velocity.X = -MathF.Abs(_ball.Velocity.X);     // go left
            Play(_bounceSound);
        }

        if (_ball.Position.Y - r < PlayfieldTop)
        {
            _ball.Position.Y = PlayfieldTop + r;
            _ball.Velocity.Y = MathF.Abs(_ball.Velocity.Y);      // go down
            Play(_bounceSound);
        }
        else if (_ball.Position.Y - r > ScreenHeight)
        {
            LoseLife();                                          // fell off the bottom
        }
    }
    // [/snippet:Walls]

    // [snippet:PaddleBounce]
    private void CollideWithPaddle()
    {
        if (_ball.Velocity.Y <= 0f || !_ball.Bounds.Intersects(_paddle.Bounds))
            return;                       // only bounce while moving down onto the paddle

        // Where did it hit? -1 at the left end, 0 in the middle, 1 at the right end.
        float offset = (_ball.Position.X - _paddle.Position.X) / (_paddle.Width / 2f);
        offset = MathHelper.Clamp(offset, -1f, 1f);

        // The further from the middle, the steeper the angle: up to 60 degrees.
        float angle = offset * MathHelper.ToRadians(60f);
        float speed = _ball.Velocity.Length();
        _ball.Velocity = new Vector2(MathF.Sin(angle), -MathF.Cos(angle)) * speed;
        _ball.Position.Y = _paddle.Position.Y - _ball.Radius;

        _combo = 0;
        Play(_paddleSound);
    }
    // [/snippet:PaddleBounce]

    // [snippet:BrickHits]
    private void CollideWithBricks()
    {
        Rectangle ball = _ball.Bounds;
        foreach (Brick brick in _bricks)
        {
            if (!brick.IsAlive || !ball.Intersects(brick.Bounds))
                continue;

            // Bounce off the side we overlap least: that's the side we came in through.
            Rectangle overlap = Rectangle.Intersect(ball, brick.Bounds);
            if (overlap.Width < overlap.Height)
            {
                bool fromLeft = ball.Center.X < brick.Bounds.Center.X;
                float speedX = MathF.Abs(_ball.Velocity.X);
                _ball.Velocity.X = fromLeft ? -speedX : speedX;
                _ball.Position.X += fromLeft ? -overlap.Width : overlap.Width;
            }
            else
            {
                bool fromAbove = ball.Center.Y < brick.Bounds.Center.Y;
                float speedY = MathF.Abs(_ball.Velocity.Y);
                _ball.Velocity.Y = fromAbove ? -speedY : speedY;
                _ball.Position.Y += fromAbove ? -overlap.Height : overlap.Height;
            }

            HitBrick(brick);
            return;                       // one brick per step keeps bounces predictable
        }
    }

    private void HitBrick(Brick brick)
    {
        brick.HitPoints--;
        brick.Flash = 0.12f;
        _combo++;
        _ball.SpeedUp();

        // Each brick in a row without touching the paddle sounds a little higher.
        float pitch = MathF.Min(_combo * 0.07f, 0.8f);
        _brickSound.Play(0.7f, pitch, Pan(brick.Bounds.Center.X));

        if (brick.IsAlive)
            return;

        _score += brick.Points;
        _particles.Burst(brick.Bounds.Center.ToVector2(), brick.Color, 14);
        if (_bricks.TrueForAll(b => !b.IsAlive))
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
        _bricks = Levels.Build(_level, _brickTexture.Width * Scale,
            _brickTexture.Height * Scale,
            BricksLeft, PlayfieldTop + 40);
        _particles.Clear();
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

    // ---------------------------------------------------------------------
    // Draw
    // ---------------------------------------------------------------------

    protected override void Draw(GameTime gameTime)
    {
        if (_screenshotPath != null && _screenshot == null)
        {
            // Draw this frame a second time, into a texture we can save.
            _screenshot = new RenderTarget2D(GraphicsDevice, ScreenWidth, ScreenHeight);
            GraphicsDevice.SetRenderTarget(_screenshot);
            DrawScene();
            GraphicsDevice.SetRenderTarget(null);
            _screenshotDelay = 2;
        }

        DrawScene();
        base.Draw(gameTime);
    }

    // [snippet:DrawScene]
    private void DrawScene()
    {
        GraphicsDevice.Clear(Background);

        // Screen shake: offset everything by a small random amount.
        Vector2 shake = _shake > 0f
            ? new Vector2(Random.Shared.NextSingle() - 0.5f,
                Random.Shared.NextSingle() - 0.5f) * _shake
            : Vector2.Zero;

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: Matrix.CreateTranslation(MathF.Round(shake.X),
                MathF.Round(shake.Y), 0f));

        DrawPlayfield();
        foreach (Brick brick in _bricks)
            if (brick.IsAlive)
                brick.Draw(_spriteBatch, _brickTexture);
        _particles.Draw(_spriteBatch, _pixel);
        if (_state != GameState.Title)
        {
            _paddle.Draw(_spriteBatch);
            if (_state != GameState.GameOver && _state != GameState.Victory)
                _ball.Draw(_spriteBatch);
        }
        _spriteBatch.End();

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        DrawHud();
        DrawOverlay();
        _spriteBatch.End();
    }
    // [/snippet:DrawScene]

    private void DrawPlayfield()
    {
        var wall = new Color(44, 50, 84);
        _spriteBatch.Draw(_pixel, new Rectangle(0, PlayfieldTop - 8, ScreenWidth, 8), wall);
        _spriteBatch.Draw(_pixel, new Rectangle(0, PlayfieldTop, PlayfieldLeft, ScreenHeight), wall);
        _spriteBatch.Draw(_pixel, new Rectangle(PlayfieldRight, PlayfieldTop, ScreenWidth - PlayfieldRight, ScreenHeight), wall);
    }

    // [snippet:Hud]
    private void DrawHud()
    {
        DrawText(_hudFont, $"SCORE {_score:D6}", new Vector2(24, 14), Color.White);
        DrawText(_hudFont, $"BEST {_highScore:D6}", new Vector2(250, 14), new Color(150,
            160, 200));
        if (_state != GameState.Title)
            DrawCentered(_hudFont, $"LEVEL {_level + 1}",
                new Vector2(ScreenWidth / 2f + 120, 27), Color.White);

        // One heart per life, right-aligned.
        int heartSize = _heartTexture.Width * Scale;
        for (int i = 0; i < _lives; i++)
        {
            var at = new Vector2(ScreenWidth - 24 - (i + 1) * (heartSize + 6), 14);
            _spriteBatch.Draw(_heartTexture, at, null, Color.White, 0f, Vector2.Zero, Scale,
                SpriteEffects.None, 0f);
        }
    }
    // [/snippet:Hud]

    // [snippet:Overlay]
    private void DrawOverlay()
    {
        var center = new Vector2(ScreenWidth / 2f, ScreenHeight / 2f + 40);
        // on for half a second, off for half
        bool blink = (int)(_stateTimer * 2) % 2 == 0;

        switch (_state)
        {
            case GameState.Title:
                DrawCentered(_titleFont, "BRICK BREAKER", center + new Vector2(0, -30),
                    Color.White);
                if (blink)
                    DrawCentered(_hudFont, "PRESS SPACE OR CLICK TO START",
                        center + new Vector2(0, 40), Color.Gold);
                DrawCentered(_hudFont,
                    "MOVE: MOUSE, ARROWS OR STICK    PAUSE: P    MUSIC: M",
                    center + new Vector2(0, 90), new Color(150, 160, 200));
                break;
            case GameState.Serving:
                if (blink)
                    DrawCentered(_hudFont, "PRESS SPACE OR CLICK TO LAUNCH",
                        center + new Vector2(0, 40), Color.Gold);
                break;
            case GameState.Paused:
                DimScreen();
                DrawCentered(_titleFont, "PAUSED", center, Color.White);
                break;
            case GameState.LevelCleared:
                DrawCentered(_titleFont, "LEVEL CLEAR!", center, Color.Gold);
                break;
            case GameState.GameOver:
            case GameState.Victory:
                bool won = _state == GameState.Victory;
                DimScreen();
                DrawCentered(_titleFont, won ? "YOU WIN!" : "GAME OVER",
                    center + new Vector2(0, -30), won ? Color.Gold : Color.Tomato);
                DrawCentered(_hudFont, $"SCORE {_score}", center + new Vector2(0, 30),
                    Color.White);
                if (blink)
                    DrawCentered(_hudFont, "PRESS SPACE TO PLAY AGAIN",
                        center + new Vector2(0, 80), Color.Gold);
                break;
        }
    }

    private void DimScreen() =>
        _spriteBatch.Draw(_pixel, new Rectangle(0, 0, ScreenWidth, ScreenHeight),
            Color.Black * 0.55f);

    private void DrawText(SpriteFont font, string text, Vector2 position, Color color)
    {
        // A half-transparent black copy, 2 pixels down and right, works as a shadow.
        Color shadow = Color.Black * 0.5f;
        _spriteBatch.DrawString(font, text, position + new Vector2(2, 2), shadow);
        _spriteBatch.DrawString(font, text, position, color);
    }

    private void DrawCentered(SpriteFont font, string text, Vector2 center, Color color)
    {
        Vector2 size = font.MeasureString(text);
        DrawText(font, text, new Vector2(MathF.Round(center.X - size.X / 2),
            MathF.Round(center.Y - size.Y / 2)), color);
    }
    // [/snippet:Overlay]

    // ---------------------------------------------------------------------
    // Screenshots (F12)
    // ---------------------------------------------------------------------

    /// <summary>Saves the next frame as a PNG. With no path, it goes to the Pictures folder.</summary>
    public void TakeScreenshot(string path = null)
    {
        string folder = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        if (string.IsNullOrEmpty(folder))
            folder = AppContext.BaseDirectory;
        _screenshotPath = path ?? Path.Combine(folder, $"BrickBreaker-{DateTime.Now:yyyyMMdd-HHmmss}.png");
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
}
