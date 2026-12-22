using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

// [snippet:PlayerInput]
/// <summary>What the player wants to do this frame, from any device.</summary>
public readonly record struct PlayerInput(Vector2 Move, Vector2 Aim, bool Fire,
    bool Pause);
// [/snippet:PlayerInput]

// [snippet:Ship]
/// <summary>The player's ship.</summary>
public class Ship
{
    public Vector2 Position;
    public Vector2 Velocity;
    /// <summary>The direction the guns point. Always one unit long.</summary>
    public Vector2 Aim = Vector2.UnitX;
    public bool IsAlive = true;
    /// <summary>Seconds of protection left after respawning. The ship blinks.</summary>
    public float Shield;

    private float _reload;                    // seconds until the guns can fire

    public bool CanBeHit => IsAlive && Shield <= 0f;

    /// <summary>Moves the ship and fires. Returns true if it fired.</summary>
    public bool Update(float dt, PlayerInput input, Bullets bullets)
    {
        Shield = MathF.Max(0f, Shield - dt);

        // Glide towards the velocity the player asks for: quick to start and
        // stop, but not instant, which feels heavy and smooth at the same time.
        Vector2 wanted = input.Move * Tuning.ShipSpeed;
        Velocity = Vector2.Lerp(Velocity, wanted,
            1f - MathF.Exp(-Tuning.ShipAcceleration * dt));
        Position += Velocity * dt;

        // Stay inside the arena.
        Rectangle arena = Arena.Bounds;
        float r = Tuning.ShipRadius;
        Position = Vector2.Clamp(Position, new Vector2(arena.Left + r, arena.Top + r),
            new Vector2(arena.Right - r, arena.Bottom - r));

        Aim = input.Aim;
        _reload -= dt;
        if (!input.Fire || _reload > 0f)
        {
            _reload = MathF.Max(_reload, 0f);
            return false;
        }
        // Keep the leftover time, so the rate of fire doesn't depend on the frame rate.
        _reload += Tuning.FireInterval;

        // Two guns, side by side, each with a little random spread.
        Vector2 side = new Vector2(-Aim.Y, Aim.X) * 6f;
        Vector2 nose = Position + Aim * 14f;
        float angle = MathF.Atan2(Aim.Y, Aim.X);
        bullets.Fire(nose + side, Direction(angle + Wobble()));
        bullets.Fire(nose - side, Direction(angle + Wobble()));
        return true;
    }

    public void Draw(SpriteBatch batch, Assets assets)
    {
        if (!IsAlive)
            return;
        // While the shield is up, hide the ship every other tenth of a second.
        if (Shield > 0f && (int)(Shield * 10f) % 2 == 1)
            return;
        Neon.DrawGlowing(batch, assets.Ship, assets.Glow, Position,
            MathF.Atan2(Aim.Y, Aim.X), 1f, Palette.Ship);
    }

    private static float Wobble() =>
        (Random.Shared.NextSingle() * 2f - 1f) * Tuning.BulletSpread;

    private static Vector2 Direction(float angle) =>
        new(MathF.Cos(angle), MathF.Sin(angle));
}
// [/snippet:Ship]
