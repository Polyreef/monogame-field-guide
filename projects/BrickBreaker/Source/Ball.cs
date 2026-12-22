using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace BrickBreaker;

// [snippet:Ball]
public class Ball
{
    private const float StartSpeed = 380f;         // pixels per second
    private const float MaxSpeed = 760f;
    private const float SpeedUpPerBrick = 6f;

    private readonly Texture2D _texture;
    public Vector2 Position;                       // the centre
    public Vector2 Velocity;
    public bool OnPaddle = true;                   // waiting to be launched

    public Ball(Texture2D texture) => _texture = texture;

    public float Radius => _texture.Width * BrickBreakerGame.Scale / 2f;
    public BoundingCircle2D Shape => new BoundingCircle2D(Position, Radius);

    /// <summary>Sends the ball upwards at a slight random angle.</summary>
    public void Launch()
    {
        OnPaddle = false;
        float angle = MathHelper.ToRadians(Random.Shared.Next(-25, 26));
        Velocity = new Vector2(MathF.Sin(angle), -MathF.Cos(angle)) * StartSpeed;
    }

    /// <summary>Speeds up a little, up to MaxSpeed, keeping the direction.</summary>
    public void SpeedUp()
    {
        float speed = MathF.Min(Velocity.Length() + SpeedUpPerBrick, MaxSpeed);
        Velocity = Vector2.Normalize(Velocity) * speed;
    }

    // [snippet:Bounce]
    /// <summary>Moves the ball out of what it hit, and sends it away from it.</summary>
    public void BounceOff(CollisionResult2D hit)
    {
        Position += hit.MinimumTranslationVector;
        // If it's on its way out already, reflecting would send it back in.
        if (Vector2.Dot(Velocity, hit.Normal) < 0f)
            Velocity = Vector2.Reflect(Velocity, hit.Normal);

        // A ball that flies almost sideways takes forever to come back down, so
        // keep about a third of its speed for going up or down.
        float speed = Velocity.Length();
        if (MathF.Abs(Velocity.Y) < speed * 0.3f)
        {
            Velocity.Y = Velocity.Y < 0f ? -speed * 0.3f : speed * 0.3f;
            Velocity = Vector2.Normalize(Velocity) * speed;
        }
    }
    // [/snippet:Bounce]

    public void Draw(SpriteBatch batch)
    {
        batch.Draw(_texture, Position - new Vector2(Radius), null, Color.White, 0f,
            Vector2.Zero, BrickBreakerGame.Scale, SpriteEffects.None, 0f);
    }
}
// [/snippet:Ball]
