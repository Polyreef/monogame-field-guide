using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Performance;

// [snippet:Pool]
/// <summary>Keeps objects that are no longer needed, so they can be used
/// again instead of creating new ones.</summary>
public class Pool<T> where T : class, new()
{
    private readonly Stack<T> _free;

    public Pool(int prepare)
    {
        // Create them all at the start, while a pause doesn't matter.
        _free = new Stack<T>(prepare);
        for (int i = 0; i < prepare; i++)
            _free.Push(new T());
    }

    public T Get() => _free.Count > 0 ? _free.Pop() : new T();

    public void Return(T item) => _free.Push(item);
}
// [/snippet:Pool]

public class Bullet
{
    public Vector2 Position, Velocity;
    public float Life;
}

public class Shooter
{
    // [snippet:PoolUsage]
    private readonly Pool<Bullet> _pool = new(prepare: 500);
    private readonly List<Bullet> _bullets = new(500);

    public void Fire(Vector2 position, Vector2 velocity)
    {
        Bullet bullet = _pool.Get();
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
                _pool.Return(bullet);
            }
        }
    }
    // [/snippet:PoolUsage]
}
