// [snippet:Arch]
using Arch.Core;
using Microsoft.Xna.Framework;

// Components are plain data, without any behaviour.
public record struct Position(Vector2 Value);
public record struct Velocity(Vector2 Value);
public record struct Lifetime(float SecondsLeft);

public class Simulation
{
    private readonly World _world = World.Create();
    private readonly QueryDescription _moving =
        new QueryDescription().WithAll<Position, Velocity>();
    private readonly QueryDescription _aging =
        new QueryDescription().WithAll<Lifetime>();

    public Simulation()
    {
        // An entity is a combination of components.
        _world.Create(new Position(new Vector2(100, 100)));                 // a rock
        for (int i = 0; i < 1000; i++)                                      // bullets
            _world.Create(new Position(Vector2.Zero),
                new Velocity(new Vector2(200, i)), new Lifetime(2f));
    }

    public void Update(float dt)
    {
        // The movement system: everything that has a position and a velocity.
        _world.Query(in _moving, (ref Position position, ref Velocity velocity) =>
            position.Value += velocity.Value * dt);

        // The lifetime system: anything that has run out of time disappears.
        _world.Query(in _aging, (Entity entity, ref Lifetime lifetime) =>
        {
            lifetime.SecondsLeft -= dt;
            if (lifetime.SecondsLeft <= 0f)
                _world.Destroy(entity);
        });
    }
    // [/snippet:Arch]

    public World World => _world;
// [snippet:Arch]
}
// [/snippet:Arch]
