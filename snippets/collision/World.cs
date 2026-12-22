// The collision world, for the collision chapter.
using System.Collections.Generic;
using Microsoft.Xna.Framework;
// [snippet:Usings]
using MonoGame.Extended;
using MonoGame.Extended.Collisions;
using MonoGame.Extended.Collisions.Layers;
// [/snippet:Usings]

namespace CollisionChapter;

// [snippet:Enemy]
public class Enemy : ICollisionActor
{
    public Vector2 Position;
    public int Health = 3;

    public int Id { get; init; }

    // The world asks for this whenever it needs it, so it's always up to date.
    public CollisionShape2D Shape => new(new BoundingCircle2D(Position, 12f));
}
// [/snippet:Enemy]

// [snippet:Bullet]
public class Bullet
{
    public Vector2 Position;
    public bool Alive = true;
}
// [/snippet:Bullet]

// [snippet:World]
public class Swarm
{
// [/snippet:World]
    public CollisionWorld2D World => _world;
    public List<Enemy> Enemies => _enemies;
    public List<Bullet> Bullets => _bullets;

    // [snippet:World]
    private readonly CollisionWorld2D _world = new();
    private readonly List<Enemy> _enemies = new();
    private readonly List<Bullet> _bullets = new();
    private int _nextId;

    public Swarm()
    {
        // Cells about twice as big as a typical object.
        _world.AddLayer("enemies", new Layer(new SpatialHash(new SizeF(48, 48))));
    }

    public void AddEnemy(Vector2 position)
    {
        var enemy = new Enemy { Id = _nextId++, Position = position };
        _enemies.Add(enemy);
        _world.Insert(enemy, "enemies");
    }
    // [/snippet:World]

    // [snippet:Collide]
    public void Collide()
    {
        // Everything has moved since the last frame.
        _world.RebuildDynamicLayers();

        foreach (Bullet bullet in _bullets)
        {
            var shape = new CollisionShape2D(new BoundingCircle2D(bullet.Position, 4f));
            // Only the enemies near the bullet.
            foreach (ICollisionActor actor in
                     _world.QueryCandidates(shape.BoundingBox, "enemies"))
            {
                if (!shape.Intersects(actor.Shape))
                    continue;
                ((Enemy)actor).Health--;
                bullet.Alive = false;
                break;                         // a bullet hits only one enemy
            }
        }

        // Enemies that overlap push each other apart, half the way each.
        foreach (CollisionPair2D pair in _world.QueryCollisionPairs("enemies", "enemies"))
        {
            Vector2 push = pair.FirstResult.MinimumTranslationVector / 2f;
            ((Enemy)pair.First).Position += push;
            ((Enemy)pair.Second).Position -= push;
        }

        _bullets.RemoveAll(bullet => !bullet.Alive);
        foreach (Enemy enemy in _enemies)
        {
            if (enemy.Health <= 0)
                _world.Remove(enemy);          // after the loops above, not inside
        }
        _enemies.RemoveAll(enemy => enemy.Health <= 0);
    }
    // [/snippet:Collide]

    private void Layers(CollisionWorld2D world)
    {
        // [snippet:Layers]
        world.AddLayer("players", new Layer(new SpatialHash(new SizeF(48, 48))));
        // Walls never move, so this layer isn't rebuilt in every frame.
        world.AddLayer("walls",
            new Layer(new SpatialHash(new SizeF(64, 64))) { IsDynamic = false });

        world.EnableCollisionBetweenLayers("players", "enemies");
        world.EnableCollisionBetweenLayers("players", "walls");
        world.DisableCollisionBetweenLayers("walls", "walls");
        // [/snippet:Layers]
    }

    // [snippet:Query]
    private void PushOutOfWalls(Enemy player)
    {
        foreach (CollisionEvent2D collision in _world.QueryCollisions(player, "walls"))
            player.Position += collision.Result.MinimumTranslationVector;
    }
    // [/snippet:Query]
// [snippet:World]
}
// [/snippet:World]
