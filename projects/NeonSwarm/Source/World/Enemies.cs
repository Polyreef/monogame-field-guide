using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;

namespace NeonSwarm;

// [snippet:Enemy]
public enum EnemyKind { Wanderer, Chaser, Splitter }

/// <summary>
/// What every enemy has in common. Each kind only decides how it moves (Steer)
/// and, optionally, what happens when it's destroyed (OnDestroyed).
/// </summary>
public abstract class Enemy : ICollisionActor
{
    public Vector2 Position, Velocity;
    public float Rotation;
    public readonly float Scale, Radius;
    public readonly Color Color;
    public readonly int Points;
    public int Health;
    public bool IsDead;

    /// <summary>
    /// Seconds until the enemy arrives. Until then it's only a warning: it can't
    /// move, hit or be hit.
    /// </summary>
    public float Warning = Tuning.SpawnWarning;

    private static int _lastId;
    private readonly Texture2D _texture;
    private float _flash;                     // seconds of white flash after a hit

    protected Enemy(Texture2D texture, Vector2 position, Color color, int health,
        int points, float scale = 1f)
    {
        _texture = texture;
        Position = position;
        Color = color;
        Health = health;
        Points = points;
        Scale = scale;
        Radius = texture.Width * 0.42f * scale;  // a little smaller than the sprite
    }

    // The collision world tells its objects apart by their number, and asks for
    // their shape whenever it needs it.
    public int Id { get; } = ++_lastId;
    public CollisionShape2D Shape => new(new BoundingCircle2D(Position, Radius));

    public bool IsActive => Warning <= 0f && !IsDead;

    public static Enemy Create(EnemyKind kind, Assets assets, Vector2 position,
        float speedScale) => kind switch
    {
        EnemyKind.Wanderer => new Wanderer(assets, position, speedScale),
        EnemyKind.Chaser => new Chaser(assets, position, speedScale),
        _ => new Splitter(assets, position, speedScale),
    };

    public void Update(float dt, Vector2 target)
    {
        if (Warning > 0f)
        {
            Warning -= dt;
            return;
        }
        _flash = MathF.Max(0f, _flash - dt);
        Steer(dt, target);
        Position += Velocity * dt;
        BounceOffWalls();
    }

    /// <summary>Sets Velocity (and Rotation) to move like this kind of enemy.</summary>
    protected abstract void Steer(float dt, Vector2 target);

    /// <summary>
    /// Called when the player destroys it. New enemies go in the list.
    /// </summary>
    public virtual void OnDestroyed(List<Enemy> spawned) { }

    /// <summary>Takes a hit and a push. Returns true if it was destroyed.</summary>
    public bool TakeHit(Vector2 push)
    {
        Health--;
        _flash = 0.08f;
        Velocity += push;
        IsDead = Health <= 0;
        return IsDead;
    }

    private void BounceOffWalls()
    {
        Rectangle arena = Arena.Bounds;
        if (Position.X < arena.Left + Radius || Position.X > arena.Right - Radius)
        {
            Velocity.X = Position.X < arena.Center.X ? MathF.Abs(Velocity.X)
                : -MathF.Abs(Velocity.X);
            Position.X = MathHelper.Clamp(Position.X, arena.Left + Radius,
                arena.Right - Radius);
        }
        if (Position.Y < arena.Top + Radius || Position.Y > arena.Bottom - Radius)
        {
            Velocity.Y = Position.Y < arena.Center.Y ? MathF.Abs(Velocity.Y)
                : -MathF.Abs(Velocity.Y);
            Position.Y = MathHelper.Clamp(Position.Y, arena.Top + Radius,
                arena.Bottom - Radius);
        }
    }

    public void Draw(SpriteBatch batch, Texture2D glow)
    {
        var origin = new Vector2(_texture.Width / 2f, _texture.Height / 2f);
        if (Warning > 0f)
        {
            // Arriving: it shrinks from three times its size and blinks, so the
            // player can see where it will appear.
            float t = 1f - Warning / Tuning.SpawnWarning;          // 0 to 1
            float blink = (int)(Warning * 12f) % 2 == 0 ? 1f : 0.45f;
            batch.Draw(_texture, Position, null,
                Neon.Glowing(Color, (0.25f + 0.5f * t) * blink), Rotation, origin,
                Scale * (3f - 2f * t), SpriteEffects.None, 0f);
            return;
        }
        Neon.DrawGlowing(batch, _texture, glow, Position, Rotation, Scale, Color);
        if (_flash > 0f)
            batch.Draw(_texture, Position, null, Neon.Glowing(Color.White), Rotation,
                origin, Scale, SpriteEffects.None, 0f);
    }

    protected static Vector2 DirectionTo(Vector2 from, Vector2 to)
    {
        Vector2 direction = to - from;
        return direction == Vector2.Zero ? Vector2.Zero : Vector2.Normalize(direction);
    }

    protected static Vector2 FromAngle(float angle) =>
        new(MathF.Cos(angle), MathF.Sin(angle));
}
// [/snippet:Enemy]

// [snippet:Wanderer]
/// <summary>Drifts around, swinging slowly from side to side. Easy points.</summary>
public class Wanderer : Enemy
{
    private readonly float _speed;
    private float _time;

    public Wanderer(Assets assets, Vector2 position, float speedScale)
        : base(assets.Wanderer, position, Palette.Wanderer, health: 1,
            Tuning.WandererPoints)
    {
        _speed = Tuning.WandererSpeed * speedScale;
        Velocity = FromAngle(Random.Shared.NextSingle() * MathHelper.TwoPi) * _speed;
        _time = Random.Shared.NextSingle() * 10f;   // so they don't all swing together
    }

    protected override void Steer(float dt, Vector2 target)
    {
        // The heading comes from Velocity, so bouncing off a wall turns it too.
        _time += dt;
        float heading = MathF.Atan2(Velocity.Y, Velocity.X)
            + MathF.Sin(_time * 1.3f) * 1.4f * dt;
        Velocity = FromAngle(heading) * _speed;
        Rotation += 1.5f * dt;
    }
}
// [/snippet:Wanderer]

// [snippet:Chaser]
/// <summary>Hunts the ship. It turns slowly, so a quick dodge makes it miss.</summary>
public class Chaser : Enemy
{
    private readonly float _speed;

    public Chaser(Assets assets, Vector2 position, float speedScale)
        : base(assets.Chaser, position, Palette.Chaser, health: 2, Tuning.ChaserPoints)
    {
        _speed = Tuning.ChaserSpeed * speedScale;
    }

    protected override void Steer(float dt, Vector2 target)
    {
        // Move the velocity part of the way towards "straight at the ship" every
        // frame, the same way at any frame rate (see the Animation chapter).
        Vector2 wanted = DirectionTo(Position, target) * _speed;
        float turn = 1f - MathF.Exp(-Tuning.ChaserTurn * dt);
        Velocity = Vector2.Lerp(Velocity, wanted, turn);
        Rotation = MathF.Atan2(Velocity.Y, Velocity.X);
    }
}
// [/snippet:Chaser]

// [snippet:Splitter]
/// <summary>Slow and tough. When destroyed, it breaks into three fast shards.</summary>
public class Splitter : Enemy
{
    private readonly Assets _assets;
    private readonly float _speed, _speedScale;
    private float _time;

    public Splitter(Assets assets, Vector2 position, float speedScale)
        : base(assets.Splitter, position, Palette.Splitter, health: 5,
            Tuning.SplitterPoints)
    {
        _assets = assets;
        _speedScale = speedScale;
        _speed = Tuning.SplitterSpeed * speedScale;
    }

    protected override void Steer(float dt, Vector2 target)
    {
        // Head for the ship while weaving from side to side.
        _time += dt;
        Vector2 ahead = DirectionTo(Position, target);
        Vector2 side = new(-ahead.Y, ahead.X);
        Velocity = (ahead + side * MathF.Sin(_time * 2.5f) * 0.8f) * _speed;
        Rotation += 2f * dt;
    }

    public override void OnDestroyed(List<Enemy> spawned)
    {
        float start = Random.Shared.NextSingle() * MathHelper.TwoPi;
        for (int i = 0; i < 3; i++)
        {
            float angle = start + i * MathHelper.TwoPi / 3f;       // evenly spaced
            spawned.Add(new Shard(_assets, Position, angle, _speedScale));
        }
    }
}

/// <summary>A piece of a splitter: small, fast and dangerous straight away.</summary>
public class Shard : Enemy
{
    private readonly float _speed;

    public Shard(Assets assets, Vector2 position, float angle, float speedScale)
        : base(assets.Splitter, position, Palette.Splitter, health: 1,
            Tuning.ShardPoints, scale: 0.5f)
    {
        Warning = 0f;                         // no warning: it's already here
        _speed = Tuning.ShardSpeed * speedScale;
        Velocity = FromAngle(angle) * _speed * 1.5f;        // burst outwards first
    }

    protected override void Steer(float dt, Vector2 target)
    {
        Vector2 wanted = DirectionTo(Position, target) * _speed;
        Velocity = Vector2.Lerp(Velocity, wanted, 1f - MathF.Exp(-1.6f * dt));
        Rotation += 6f * dt;
    }
}
// [/snippet:Splitter]
