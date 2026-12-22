using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

// [snippet:Effects]
/// <summary>
/// The game's particle effects, built on the emitter from the Particles chapter.
/// An emitter's colours apply to all its particles, so each explosion colour
/// gets its own emitter.
/// </summary>
public class Effects
{
    private readonly Texture2D _particle;
    private readonly Dictionary<Color, ParticleEmitter> _explosions = new();
    private readonly ParticleEmitter _flashes, _sparks;

    /// <summary>The ship's engine trail. The ship scene moves and aims it.</summary>
    public readonly ParticleEmitter Trail;

    public Effects(Assets assets)
    {
        _particle = assets.Particle;

        // A bright, short flash at the centre of each explosion.
        _flashes = new ParticleEmitter(assets.Glow, new ParticleSettings
        {
            LifetimeMin = 0.12f, LifetimeMax = 0.2f, SpeedMin = 0f, SpeedMax = 0f,
            SizeStart = 2.5f, SizeEnd = 0.5f, ColorStart = Color.White * 0.7f,
            ColorEnd = Color.Transparent, Additive = true,
        }, capacity: 64);

        // Sparks from bullets hitting things, stretched along their direction.
        _sparks = new ParticleEmitter(assets.Particle, new ParticleSettings
        {
            LifetimeMin = 0.15f, LifetimeMax = 0.35f, SpeedMin = 150f, SpeedMax = 420f,
            Spread = 1.2f, Drag = 4f, SizeStart = 0.8f, SizeEnd = 0.2f,
            ColorStart = Palette.Bullet, ColorEnd = Color.Transparent,
            Additive = true, AlignToVelocity = true,
        }, capacity: 600);

        Trail = new ParticleEmitter(assets.Glow, new ParticleSettings
        {
            Rate = 70f, LifetimeMin = 0.25f, LifetimeMax = 0.45f, SpeedMin = 30f,
            SpeedMax = 80f, Spread = 0.5f, Drag = 2f, SizeStart = 0.22f, SizeEnd = 0f,
            ColorStart = Palette.Ship * 0.6f, ColorEnd = Color.Transparent,
            Additive = true,
        }, capacity: 200);
    }

    /// <summary>Streaks flying out in every direction, and a flash.</summary>
    public void Explode(Vector2 position, Color color, int amount)
    {
        if (!_explosions.TryGetValue(color, out ParticleEmitter emitter))
        {
            emitter = new ParticleEmitter(_particle, new ParticleSettings
            {
                LifetimeMin = 0.5f, LifetimeMax = 1.1f, SpeedMin = 80f, SpeedMax = 520f,
                Drag = 2.5f, SizeStart = 1.1f, SizeEnd = 0.2f,
                ColorStart = Color.Lerp(color, Color.White, 0.4f),
                ColorEnd = Color.Transparent, Additive = true, AlignToVelocity = true,
            }, capacity: 3000);
            _explosions[color] = emitter;
        }
        emitter.Position = position;
        emitter.Burst(amount);
        _flashes.Position = position;
        _flashes.Burst(1);
    }

    /// <summary>A few sparks flying in a direction.</summary>
    public void Sparks(Vector2 position, Vector2 direction, int amount)
    {
        _sparks.Position = position;
        // The direction only matters when particles are created, so one emitter
        // can send each burst a different way.
        _sparks.Settings.Direction = MathF.Atan2(direction.Y, direction.X);
        _sparks.Burst(amount);
    }

    /// <summary>How many particles are alive, for the statistics overlay.</summary>
    public int Count
    {
        get
        {
            int count = _flashes.Count + _sparks.Count + Trail.Count;
            foreach (ParticleEmitter emitter in _explosions.Values)
                count += emitter.Count;
            return count;
        }
    }

    public void Update(float dt)
    {
        foreach (ParticleEmitter emitter in _explosions.Values)
            emitter.Update(dt);
        _flashes.Update(dt);
        _sparks.Update(dt);
        Trail.Update(dt);
    }

    public void Draw(SpriteBatch batch)
    {
        Trail.Draw(batch);
        foreach (ParticleEmitter emitter in _explosions.Values)
            emitter.Draw(batch);
        _sparks.Draw(batch);
        _flashes.Draw(batch);
    }
}
// [/snippet:Effects]
