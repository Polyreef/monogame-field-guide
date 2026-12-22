using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BrickBreaker;

// [snippet:Particles]
/// <summary>
/// Small square sparks that fly out, fall and fade. A fixed-size array: no garbage.
/// </summary>
public class Particles
{
    private struct Particle
    {
        public Vector2 Position, Velocity;
        public Color Color;
        public float Age, Lifetime, Size;
    }

    private readonly Particle[] _particles = new Particle[600];
    private int _count;

    public void Burst(Vector2 position, Color color, int amount)
    {
        for (int i = 0; i < amount && _count < _particles.Length; i++)
        {
            float angle = Random.Shared.NextSingle() * MathHelper.TwoPi;
            float speed = 60f + Random.Shared.NextSingle() * 240f;
            _particles[_count++] = new Particle
            {
                Position = position,
                Velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * speed,
                Color = color,
                Lifetime = 0.4f + Random.Shared.NextSingle() * 0.5f,
                Size = Random.Shared.Next(1, 3) * BrickBreakerGame.Scale,
            };
        }
    }

    public void Update(float dt)
    {
        for (int i = _count - 1; i >= 0; i--)
        {
            ref Particle p = ref _particles[i];
            p.Age += dt;
            if (p.Age >= p.Lifetime)
            {
                // remove: move the last one into this slot
                _particles[i] = _particles[--_count];
                continue;
            }
            p.Velocity.Y += 900f * dt;                  // gravity
            p.Position += p.Velocity * dt;
        }
    }

    public void Draw(SpriteBatch batch, Texture2D pixel)
    {
        for (int i = 0; i < _count; i++)
        {
            ref Particle p = ref _particles[i];
            float fade = 1f - p.Age / p.Lifetime;
            var rect = new Rectangle((int)p.Position.X, (int)p.Position.Y,
                (int)p.Size, (int)p.Size);
            batch.Draw(pixel, rect, p.Color * fade);
        }
    }

    public void Clear() => _count = 0;
}
// [/snippet:Particles]
