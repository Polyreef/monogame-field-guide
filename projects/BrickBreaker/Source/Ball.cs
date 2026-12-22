using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BrickBreaker;

// [snippet:Ball]
/// <summary>The ball. Its position is its centre.</summary>
public class Ball
{
    public const float StartSpeed = 380f;          // pixels per second
    public const float MaxSpeed = 760f;
    public const float SpeedUpPerBrick = 6f;

    private readonly Texture2D _texture;
    public Vector2 Position;
    public Vector2 Velocity;
    public bool OnPaddle = true;                   // waiting to be launched

    public Ball(Texture2D texture) => _texture = texture;

    public float Radius => _texture.Width * BrickBreakerGame.Scale / 2f;

    public Rectangle Bounds
    {
        get
        {
            int size = (int)(Radius * 2);
            int left = (int)(Position.X - Radius), top = (int)(Position.Y - Radius);
            return new Rectangle(left, top, size, size);
        }
    }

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

    public void Draw(SpriteBatch batch)
    {
        batch.Draw(_texture, Bounds, Color.White);
    }
}
// [/snippet:Ball]
