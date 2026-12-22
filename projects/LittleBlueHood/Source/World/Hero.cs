using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Aseprite;

namespace LittleBlueHood;

// [snippet:HeroInput]
/// <summary>What the player wants the hero to do in this frame.</summary>
public readonly record struct HeroInput(float Move, bool JumpPressed, bool JumpHeld);
// [/snippet:HeroInput]

// [snippet:Hero]
public class Hero
{
    private readonly PlatformerController _controller = new()
    {
        // With these numbers, a jump is 54 pixels high, which is a little more than
        // three tiles, and about four and a half tiles wide at full speed.
        Settings = new MoveSettings
        {
            RunSpeed = 110f, Acceleration = 900f, Deceleration = 1200f,
            JumpSpeed = 310f, Gravity = 850f, FallGravityMultiplier = 1.5f,
            MaxFallSpeed = 300f,
        },
    };
    private readonly AnimatedSprite _idle, _run, _jump, _fall, _hurt;
    private AnimatedSprite _sprite;
    private bool _facesLeft;
    private float _stretch;                   // above 0: tall and thin, below 0: flat

    public Hero(SpriteSheet sheet, Vector2 position)
    {
        Body = new Body(position, width: 10f, height: 14f);
        _idle = sheet.CreateAnimatedSprite("Idle");
        _run = sheet.CreateAnimatedSprite("Run");
        _jump = sheet.CreateAnimatedSprite("Jump");
        _fall = sheet.CreateAnimatedSprite("Fall");
        _hurt = sheet.CreateAnimatedSprite("Hurt");
        foreach (AnimatedSprite sprite in new[] { _idle, _run, _jump, _fall, _hurt })
            sprite.Origin = new Vector2(8f, 16f);         // the middle of the feet
        Show(_idle);

        _controller.Jumped += () =>
        {
            _stretch = 0.25f;
            Jumped?.Invoke(Body.Position);
        };
    }

    public Body Body { get; }
    public bool IsAlive { get; private set; } = true;

    // For sounds and dust.
    public event Action<Vector2> Jumped, Landed;
    // [/snippet:Hero]

    // [snippet:HeroUpdate]
    public void Update(Level level, float dt, HeroInput input)
    {
        if (!IsAlive)
        {
            // Tumbles out of the picture, through everything.
            Body.Velocity.Y += _controller.Settings.Gravity * dt;
            Body.Position += Body.Velocity * dt;
            return;
        }

        // The controller decides the speed, and the body moves and collides.
        bool wasOnGround = Body.OnGround;
        _controller.OnGround = wasOnGround;
        _controller.Velocity = Body.Velocity;
        _controller.Update(dt, input.Move, input.JumpPressed, input.JumpHeld);
        Body.Velocity = _controller.Velocity;
        float fallSpeed = Body.Velocity.Y;
        Body.Move(level, dt);

        if (Body.OnGround && !wasOnGround && fallSpeed > 100f)
        {
            _stretch = -0.25f;
            Landed?.Invoke(Body.Position);
        }
        Animate(dt, input.Move);
    }

    private void Animate(float dt, float move)
    {
        if (!Body.OnGround) Show(Body.Velocity.Y < 0f ? _jump : _fall);
        else if (MathF.Abs(Body.Velocity.X) > 10f) Show(_run);
        else Show(_idle);
        _sprite.Update(dt);

        if (move != 0f)
            _facesLeft = move < 0f;
        _stretch *= MathF.Exp(-12f * dt);     // back to normal, quickly
    }

    private void Show(AnimatedSprite sprite)
    {
        if (_sprite == sprite)
            return;
        _sprite?.Stop();
        _sprite = sprite;
        _sprite.Play();
    }
    // [/snippet:HeroUpdate]

    // [snippet:HeroDeath]
    /// <summary>Jumps off something, like a slime. Higher with the button held.</summary>
    public void Bounce(bool jumpHeld)
    {
        Body.Velocity.Y = jumpHeld ? -_controller.Settings.JumpSpeed : -200f;
        _stretch = 0.25f;
    }

    public void Die()
    {
        IsAlive = false;
        Body.Velocity = new Vector2(0f, -240f);
        _stretch = 0f;
        Show(_hurt);
    }

    public void Respawn(Vector2 position)
    {
        IsAlive = true;
        Body.Position = position;
        Body.Velocity = Vector2.Zero;
        Show(_idle);
    }
    // [/snippet:HeroDeath]

    // [snippet:HeroDraw]
    public void Draw(SpriteBatch batch)
    {
        _sprite.FlipHorizontally = _facesLeft;
        _sprite.Scale = new Vector2(1f - _stretch, 1f + _stretch);
        _sprite.Draw(batch, Vector2.Round(Body.Position));
    }
    // [/snippet:HeroDraw]
// [snippet:Hero]
}
// [/snippet:Hero]
