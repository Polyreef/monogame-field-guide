using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Particles;
using MonoGame.Extended.Particles.Data;
using MonoGame.Extended.Particles.Modifiers;
using MonoGame.Extended.Particles.Modifiers.Interpolators;
using MonoGame.Extended.Particles.Primitives;
using MonoGame.Extended.Particles.Profiles;

namespace NeonSwarm;

// [snippet:Effects]
/// <summary>The game's particle effects.</summary>
public class Effects : IDisposable
{
    private readonly ParticleEffect _explosion, _sparks, _trail;
    private readonly ParticleEmitter _explosionStreaks, _sparkStreaks;
    private readonly SprayProfile _sparkDirection = new() { Spread = 1.2f };

    public Effects(Assets assets)
    {
        var glow = new Texture2DRegion(assets.Glow);
        var dot = new Texture2DRegion(assets.Particle);

        // Streaks that fly out in every direction, and one bright, short flash.
        _explosionStreaks = Emitter(dot, Profile.Point(), lifeSpan: 0.9f,
            minSpeed: 80f, maxSpeed: 520f, drag: 2.5f, startScale: 1.1f,
            endScale: 0.2f, opacity: 1f, Color.White);
        _explosionStreaks.Modifiers.Add(new StreakModifier());
        _explosion = Effect("explosion", _explosionStreaks,
            Emitter(glow, Profile.Point(), lifeSpan: 0.18f, minSpeed: 0f,
                maxSpeed: 0f, drag: 0f, startScale: 3f, endScale: 0.6f, opacity: 0.8f,
                Color.White));

        // Bullets that hit something.
        _sparkStreaks = Emitter(dot, _sparkDirection, lifeSpan: 0.3f, minSpeed: 150f,
            maxSpeed: 420f, drag: 4f, startScale: 0.8f, endScale: 0.2f, opacity: 1f,
            Palette.Bullet);
        _sparkStreaks.Modifiers.Add(new StreakModifier());
        _sparks = Effect("sparks", _sparkStreaks);

        // The ship's engine.
        _trail = Effect("trail", Emitter(glow, Profile.Circle(3f, CircleRadiation.None),
            lifeSpan: 0.4f, minSpeed: 0f, maxSpeed: 0f, drag: 0f, startScale: 0.3f,
            endScale: 0f, opacity: 0.7f, Palette.Ship));
    }

    public int Count => _explosion.ActiveParticles + _sparks.ActiveParticles
        + _trail.ActiveParticles;

    /// <summary>An explosion with some streaks in a colour.</summary>
    public void Explode(Vector2 position, Color color, int streaks)
    {
        // The parameters are only read when particles are created, so one effect
        // can make explosions of every colour and size.
        _explosionStreaks.Parameters.Color = Hsl(Color.Lerp(color, Color.White, 0.4f));
        _explosionStreaks.Parameters.Quantity = new ParticleInt32Parameter(streaks);
        _explosion.Trigger(position);
    }

    /// <summary>A few sparks that fly in a direction.</summary>
    public void Sparks(Vector2 position, Vector2 direction, int amount)
    {
        _sparkDirection.Direction = direction;
        _sparkStreaks.Parameters.Quantity = new ParticleInt32Parameter(amount);
        _sparks.Trigger(position);
    }

    /// <summary>Glowing dots along the way from one point to another.</summary>
    public void Trail(Vector2 from, Vector2 to) =>
        _trail.Trigger(new LineSegment(from, to), 0f);

    public void Update(float dt)
    {
        _trail.Update(dt);
        _explosion.Update(dt);
        _sparks.Update(dt);
    }

    public void Draw(SpriteBatch batch, Matrix view)
    {
        // The library looks here to decide how to fade particles.
        batch.GraphicsDevice.BlendState = BlendState.Additive;
        batch.Begin(blendState: BlendState.Additive, transformMatrix: view);
        batch.Draw(_trail);
        batch.Draw(_explosion);
        batch.Draw(_sparks);
        batch.End();
    }

    /// <summary>Frees the particles: the garbage collector doesn't see them.</summary>
    public void Dispose()
    {
        _trail.Dispose();
        _explosion.Dispose();
        _sparks.Dispose();
    }

    private static ParticleEffect Effect(string name, params ParticleEmitter[] emitters)
    {
        // It only makes particles when Trigger is called.
        var effect = new ParticleEffect(name) { AutoTrigger = false };
        effect.Emitters.AddRange(emitters);
        return effect;
    }

    // An emitter whose particles shrink and fade out as they get older.
    private static ParticleEmitter Emitter(Texture2DRegion texture, Profile profile,
        float lifeSpan, float minSpeed, float maxSpeed, float drag, float startScale,
        float endScale, float opacity, Color color) => new(initialCapacity: 4000)
    {
        TextureRegion = texture,
        Profile = profile,
        LifeSpan = lifeSpan,
        RenderingOrder = ParticleRenderingOrder.BackToFront,
        Parameters = new ParticleReleaseParameters
        {
            Quantity = new ParticleInt32Parameter(1),
            Speed = new ParticleFloatParameter(minSpeed, maxSpeed),
            Color = Hsl(color),
        },
        Modifiers =
        {
            new DragModifier { DragCoefficient = drag, Density = 1f },
            new AgeModifier
            {
                Interpolators =
                {
                    new ScaleInterpolator
                    {
                        StartValue = new Vector2(startScale),
                        EndValue = new Vector2(endScale),
                    },
                    new OpacityInterpolator { StartValue = opacity, EndValue = 0f },
                },
            },
        },
    };

    private static ParticleColorParameter Hsl(Color color)
    {
        HslColor hsl = HslColor.FromRgb(color);
        return new ParticleColorParameter(new Vector3(hsl.H, hsl.S, hsl.L));
    }
}
// [/snippet:Effects]

// [snippet:Streak]
/// <summary>
/// Turns particles to face the way they fly, and stretches them: the faster, the
/// longer. Add it after the modifier that sets their size.
/// </summary>
public class StreakModifier : Modifier
{
    public float LengthPerSpeed = 0.012f;

    protected override unsafe void Update(float elapsedSeconds,
        ParticleIterator iterator, int particleCount)
    {
        for (int i = 0; i < particleCount && iterator.HasNext; i++)
        {
            Particle* particle = iterator.Next();
            var velocity = new Vector2(particle->Velocity[0], particle->Velocity[1]);
            particle->Rotation = MathF.Atan2(velocity.Y, velocity.X);
            particle->Scale[0] = particle->Scale[1]
                * (1f + velocity.Length() * LengthPerSpeed);
        }
    }
}
// [/snippet:Streak]
