using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Collections;

namespace Performance;

// [snippet:PoolUsage]
public class Bullet
{
    public Vector2 Position, Velocity;
    public float Life;
}
// [/snippet:PoolUsage]

// [snippet:PoolUsage]
public class Shooter
{
    // The function creates a new bullet when the pool has none to reuse.
    private readonly Pool<Bullet> _pool = new(() => new Bullet());
    private readonly List<Bullet> _bullets = new(500);

    public Shooter()
    {
        // Create them all at the start, while a pause doesn't matter.
        for (int i = 0; i < 500; i++)
            _pool.Free(new Bullet());
    }

    public void Fire(Vector2 position, Vector2 velocity)
    {
        Bullet bullet = _pool.Obtain();
        // A reused object still has its old values: set every field.
        bullet.Position = position;
        bullet.Velocity = velocity;
        bullet.Life = 2f;
        _bullets.Add(bullet);
    }

    public void Update(float deltaTime)
    {
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            Bullet bullet = _bullets[i];
            bullet.Position += bullet.Velocity * deltaTime;
            bullet.Life -= deltaTime;
            if (bullet.Life <= 0)
            {
                // Remove by moving the last bullet into this slot: no shifting.
                _bullets[i] = _bullets[^1];
                _bullets.RemoveAt(_bullets.Count - 1);
                _pool.Free(bullet);
            }
        }
    }
    // [/snippet:PoolUsage]

    public int Flying => _bullets.Count;
// [snippet:PoolUsage]
}
// [/snippet:PoolUsage]
