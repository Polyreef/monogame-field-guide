using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ParticleExamples;

// [snippet:Settings]
/// <summary>Everything that makes one effect look different from another.</summary>
public class ParticleSettings
{
    // How many particles per second, while Emitting is on.
    public float Rate = 50f;

    // Each particle lives, moves and spins at a random value between min and max.
    public float LifetimeMin = 0.5f, LifetimeMax = 1f;     // seconds
    public float SpeedMin = 40f, SpeedMax = 120f;          // pixels per second
    public float SpinMax;                                  // radians per second

    // Particles fly out in a cone: Direction is its centre and Spread its width,
    // in radians. -PiOver2 is straight up; a Spread of TwoPi is every direction.
    public float Direction = -MathHelper.PiOver2;
    public float Spread = MathHelper.TwoPi;

    // Particles start anywhere within this distance of the emitter, in pixels.
    public float Radius;

    // Forces: Gravity in pixels per second per second; Drag 0 is none, 3 is a lot.
    public Vector2 Gravity;
    public float Drag;

    // Size (a scale of the texture) and colour go from Start to End over a lifetime.
    public float SizeStart = 1f, SizeEnd = 0f;
    public Color ColorStart = Color.White, ColorEnd = Color.Transparent;

    // Additive: colours add up and glow. AlignToVelocity: point and stretch along
    // the direction of travel, for sparks and streaks.
    public bool Additive;
    public bool AlignToVelocity;
}
// [/snippet:Settings]

// [snippet:Emitter]
/// <summary>
/// Spawns, moves and draws particles. A fixed array of structs: no garbage.
/// </summary>
public class ParticleEmitter
{
    private struct Particle
    {
        public Vector2 Position, Velocity;
        public float Age, Lifetime, Rotation, Spin;
    }

    private readonly Particle[] _particles;
    private readonly Texture2D _texture;
    private readonly Vector2 _origin;
    private int _count;
    // fractions of a particle carried between frames
    private float _toEmit;

    public ParticleSettings Settings;
    public Vector2 Position;
    public bool Emitting;                  // spawn Rate particles per second

    public int Count => _count;

    public ParticleEmitter(Texture2D texture, ParticleSettings settings,
        int capacity = 1000)
    {
        _texture = texture;
        _origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
        _particles = new Particle[capacity];
        Settings = settings;
    }

    /// <summary>
    /// Spawns a number of particles at once: explosions, impacts, pickups.
    /// </summary>
    public void Burst(int amount)
    {
        for (int i = 0; i < amount; i++)
            Spawn();
    }

    public void Update(float dt)
    {
        // At 50 per second and 60 frames per second, that's 0.83 particles a frame:
        // keep the fraction and spawn when it adds up to a whole one.
        if (Emitting)
        {
            _toEmit += Settings.Rate * dt;
            while (_toEmit >= 1f)
            {
                Spawn();
                _toEmit -= 1f;
            }
        }

        // Exp gives the same slowdown at any frame rate (see Following smoothly
        // in the Animation chapter).
        float drag = MathF.Exp(-Settings.Drag * dt);
        for (int i = _count - 1; i >= 0; i--)
        {
            ref Particle p = ref _particles[i];
            p.Age += dt;
            if (p.Age >= p.Lifetime)
            {
                _particles[i] = _particles[--_count];  // remove: move the last one here
                continue;
            }
            p.Velocity = (p.Velocity + Settings.Gravity * dt) * drag;
            p.Position += p.Velocity * dt;
            p.Rotation += p.Spin * dt;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        ParticleSettings s = Settings;
        for (int i = 0; i < _count; i++)
        {
            ref Particle p = ref _particles[i];
            float t = p.Age / p.Lifetime;                     // 0 at birth, 1 at death
            Color color = Color.Lerp(s.ColorStart, s.ColorEnd, t);
            // With premultiplied alpha, a colour with zero alpha is added, not blended.
            if (s.Additive)
                color.A = 0;
            float size = MathHelper.Lerp(s.SizeStart, s.SizeEnd, t);
            var scale = new Vector2(size);
            float rotation = p.Rotation;
            if (s.AlignToVelocity)
            {
                rotation = MathF.Atan2(p.Velocity.Y, p.Velocity.X);
                scale.X *= 1f + p.Velocity.Length() / 100f;    // faster = longer
            }
            spriteBatch.Draw(_texture, p.Position, null, color, rotation, _origin,
                scale, SpriteEffects.None, 0f);
        }
    }

    public void Clear() => _count = 0;

    private void Spawn()
    {
        if (_count == _particles.Length)
            return;                                    // full: skip this one
        ParticleSettings s = Settings;
        float angle = s.Direction + RandomBetween(-0.5f, 0.5f) * s.Spread;

        // A random point in a circle. The square root spreads the points evenly,
        // instead of bunching them up in the middle.
        float distance = s.Radius * MathF.Sqrt(Random.Shared.NextSingle());
        Vector2 offset = FromAngle(RandomBetween(0f, MathHelper.TwoPi)) * distance;

        _particles[_count++] = new Particle
        {
            Position = Position + offset,
            Velocity = FromAngle(angle) * RandomBetween(s.SpeedMin, s.SpeedMax),
            Lifetime = RandomBetween(s.LifetimeMin, s.LifetimeMax),
            Rotation = RandomBetween(0f, MathHelper.TwoPi),
            Spin = RandomBetween(-s.SpinMax, s.SpinMax),
        };
    }

    private static float RandomBetween(float min, float max) =>
        MathHelper.Lerp(min, max, Random.Shared.NextSingle());

    private static Vector2 FromAngle(float angle) =>
        new Vector2(MathF.Cos(angle), MathF.Sin(angle));
}
// [/snippet:Emitter]

// [snippet:Presets]
public static class Effects
{
    public static ParticleSettings Fire => new()
    {
        Rate = 120f, LifetimeMin = 0.5f, LifetimeMax = 1f, Radius = 10f,
        SpeedMin = 30f, SpeedMax = 90f, Spread = MathHelper.ToRadians(20),
        Gravity = new Vector2(0, -60), Drag = 0.5f, SizeStart = 0.5f, SizeEnd = 0.1f,
        ColorStart = new Color(200, 110, 40), ColorEnd = new Color(90, 15, 5),
        Additive = true,
    };

    public static ParticleSettings Smoke => new()
    {
        Rate = 30f, LifetimeMin = 2f, LifetimeMax = 3f, Radius = 6f,
        SpeedMin = 30f, SpeedMax = 60f, Spread = MathHelper.ToRadians(30),
        Drag = 0.3f, SizeStart = 0.5f, SizeEnd = 1.6f, SpinMax = 1f,
        ColorStart = new Color(150, 150, 160) * 0.45f, ColorEnd = Color.Transparent,
    };

    public static ParticleSettings Explosion => new()
    {
        LifetimeMin = 0.4f, LifetimeMax = 0.9f, SpeedMin = 60f, SpeedMax = 360f,
        Drag = 3f, SizeStart = 0.45f, SizeEnd = 0f,
        ColorStart = new Color(255, 190, 90), ColorEnd = new Color(200, 40, 10),
        Additive = true,
    };

    public static ParticleSettings Sparks => new()
    {
        LifetimeMin = 0.4f, LifetimeMax = 0.9f, SpeedMin = 150f, SpeedMax = 400f,
        Direction = -MathHelper.PiOver2, Spread = MathHelper.ToRadians(120),
        Gravity = new Vector2(0, 700), SizeStart = 0.15f, SizeEnd = 0.05f,
        ColorStart = new Color(255, 230, 140), ColorEnd = new Color(255, 120, 40),
        Additive = true, AlignToVelocity = true,
    };
}
// [/snippet:Presets]
