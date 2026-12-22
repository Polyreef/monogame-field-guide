// Frame animation for the animation chapter.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Animation;

// [snippet:Animation]
/// <summary>A named sequence of frames from one sprite sheet.</summary>
public class SpriteAnimation
{
    public Texture2D Texture { get; }
    public Rectangle[] Frames { get; }
    public float FrameDuration { get; }   // seconds per frame
    public bool Loop { get; }

    public SpriteAnimation(Texture2D texture, Rectangle[] frames,
        float frameDuration, bool loop = true)
    {
        Texture = texture;
        Frames = frames;
        FrameDuration = frameDuration;
        Loop = loop;
    }

    public float Duration => Frames.Length * FrameDuration;

    /// <summary>Cuts a horizontal strip of equally sized frames out of a texture.</summary>
    public static Rectangle[] Strip(int width, int height, int count, int row = 0)
    {
        var frames = new Rectangle[count];
        for (int i = 0; i < count; i++)
            frames[i] = new Rectangle(i * width, row * height, width, height);
        return frames;
    }
}
// [/snippet:Animation]

// [snippet:Player]
/// <summary>Plays one animation at a time and remembers where it is.</summary>
public class AnimationPlayer
{
    private float _time;

    public SpriteAnimation Current { get; private set; }
    public int FrameIndex { get; private set; }
    public bool IsFinished => Current != null && !Current.Loop && _time >= Current.Duration;

    /// <summary>Switches animation. Calling it again with the same one does nothing.</summary>
    public void Play(SpriteAnimation animation, bool restart = false)
    {
        if (animation == Current && !restart)
            return;
        Current = animation;
        _time = 0f;
        FrameIndex = 0;
    }

    /// <summary>Raised when a new frame starts: use it for footstep sounds, hit frames and so on.</summary>
    public event Action<int> FrameChanged;

    public void Update(GameTime gameTime)
    {
        if (Current == null)
            return;

        _time += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (Current.Loop)
            _time %= Current.Duration;                          // wrap around
        else
            _time = MathF.Min(_time, Current.Duration);         // stop at the end

        int frame = Math.Min((int)(_time / Current.FrameDuration),
            Current.Frames.Length - 1);
        if (frame != FrameIndex)
        {
            FrameIndex = frame;
            FrameChanged?.Invoke(frame);
        }
    }

    public void Draw(SpriteBatch batch, Vector2 position, Vector2 origin, float scale = 1f,
        SpriteEffects effects = SpriteEffects.None, Color? color = null)
    {
        if (Current == null)
            return;
        batch.Draw(Current.Texture, position, Current.Frames[FrameIndex],
            color ?? Color.White, 0f, origin, scale, effects, 0f);
    }
}
// [/snippet:Player]

public class AnimationGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _coinSheet;

    // [snippet:SimpleFields]
    private int _coinFrame;
    private float _coinTimer;
    private const float CoinFrameTime = 0.1f;   // ten frames per second
    // [/snippet:SimpleFields]

    // [snippet:HeroFields]
    private SpriteAnimation _idle, _run, _jump;
    private readonly AnimationPlayer _hero = new AnimationPlayer();
    private Vector2 _heroPosition = new Vector2(200, 300), _heroVelocity;
    private bool _onGround = true, _facingLeft;
    // [/snippet:HeroFields]

    public AnimationGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:HeroLoad]
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _coinSheet = Content.Load<Texture2D>("Sprites/coin");

        Texture2D idle = Content.Load<Texture2D>("Sprites/hero");
        Texture2D run = Content.Load<Texture2D>("Sprites/hero-run");
        Texture2D jump = Content.Load<Texture2D>("Sprites/hero-jump");

        _idle = new SpriteAnimation(idle, SpriteAnimation.Strip(16, 16, 1), 1f);
        _run = new SpriteAnimation(run, SpriteAnimation.Strip(16, 16, 4), 0.1f);
        _jump = new SpriteAnimation(jump, SpriteAnimation.Strip(16, 16, 1), 1f, loop: false);
        _hero.Play(_idle);
    }
    // [/snippet:HeroLoad]

    private void UpdateCoin(GameTime gameTime)
    {
        // [snippet:SimpleUpdate]
        _coinTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        // "while", in case a slow frame skipped several
        while (_coinTimer >= CoinFrameTime)
        {
            _coinTimer -= CoinFrameTime;
            _coinFrame = (_coinFrame + 1) % 6;   // six frames, then back to 0
        }
        // [/snippet:SimpleUpdate]
    }

    private void DrawCoin()
    {
        // [snippet:SimpleDraw]
        var source = new Rectangle(_coinFrame * 8, 0, 8, 8);
        _spriteBatch.Draw(_coinSheet, new Vector2(300, 200), source, Color.White, 0f,
            Vector2.Zero, 4f, SpriteEffects.None, 0f);
        // [/snippet:SimpleDraw]
    }

    // [snippet:HeroUpdate]
    private void UpdateHeroAnimation(GameTime gameTime)
    {
        // Pick the animation from what the hero is doing...
        if (!_onGround)
            _hero.Play(_jump);
        else if (MathF.Abs(_heroVelocity.X) > 1f)
            _hero.Play(_run);
        else
            _hero.Play(_idle);

        // ...face the direction of movement...
        if (_heroVelocity.X < -1f) _facingLeft = true;
        else if (_heroVelocity.X > 1f) _facingLeft = false;

        // ...and advance the current animation.
        _hero.Update(gameTime);
    }

    private void DrawHero()
    {
        // Bottom-centre origin: the position is where the feet touch the ground.
        var feet = new Vector2(8, 16);
        var flip = _facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        _hero.Draw(_spriteBatch, _heroPosition, feet, 4f, flip);
    }
    // [/snippet:HeroUpdate]
}
