using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

// [snippet:Bullets]
/// <summary>
/// The player's bullets. They live in an array of structs that's reused, so
/// more than twenty bullets a second create no garbage (see Performance).
/// </summary>
public class Bullets
{
    public struct Bullet
    {
        public Vector2 Position;
        public Vector2 Previous;              // where it was last frame
        public Vector2 Velocity;
    }

    private readonly Bullet[] _bullets = new Bullet[256];

    public int Count { get; private set; }

    /// <summary>The bullet at an index, by reference, so it can be changed.</summary>
    public ref Bullet this[int index] => ref _bullets[index];

    public void Fire(Vector2 position, Vector2 direction)
    {
        if (Count == _bullets.Length)
            return;                           // full: skip this shot
        _bullets[Count++] = new Bullet
        {
            Position = position,
            Previous = position,
            Velocity = direction * Tuning.BulletSpeed,
        };
    }

    /// <summary>
    /// Removes a bullet by moving the last one into its place. Loop backwards
    /// when removing, so the moved bullet isn't skipped.
    /// </summary>
    public void RemoveAt(int index) => _bullets[index] = _bullets[--Count];

    public void Update(float dt, Effects effects)
    {
        Rectangle arena = Arena.Bounds;
        for (int i = Count - 1; i >= 0; i--)
        {
            ref Bullet bullet = ref _bullets[i];
            bullet.Previous = bullet.Position;
            bullet.Position += bullet.Velocity * dt;
            if (!arena.Contains(bullet.Position))
            {
                // Hit the wall: a few sparks bounce back from where it left.
                Vector2 edge = Vector2.Clamp(bullet.Position,
                    new Vector2(arena.Left, arena.Top),
                    new Vector2(arena.Right, arena.Bottom));
                effects.Sparks(edge, -bullet.Velocity, 4);
                RemoveAt(i);
            }
        }
    }

    public void Draw(SpriteBatch batch, Assets assets)
    {
        for (int i = 0; i < Count; i++)
        {
            ref Bullet bullet = ref _bullets[i];
            float rotation = MathF.Atan2(bullet.Velocity.Y, bullet.Velocity.X);
            Neon.DrawGlowing(batch, assets.Bullet, assets.Glow, bullet.Position,
                rotation, 1f, Palette.Bullet, glowSize: 1.6f, glowBrightness: 0.35f);
        }
    }
}
// [/snippet:Bullets]
