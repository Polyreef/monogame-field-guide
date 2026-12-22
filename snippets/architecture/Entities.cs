using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Architecture;

// [snippet:Entity]
/// <summary>Anything that lives in the game world and updates itself.</summary>
public abstract class Entity
{
    public Vector2 Position;
    public World World { get; internal set; }
    public bool IsRemoved { get; private set; }

    /// <summary>Marks the entity for removal at the end of this update.</summary>
    public void Remove() => IsRemoved = true;

    public virtual void Update(float dt) { }
    public virtual void Draw(SpriteBatch spriteBatch) { }
}
// [/snippet:Entity]

// [snippet:World]
/// <summary>
/// Owns the entities. Adding and removing is safe at any time, even during Update.
/// </summary>
public class World
{
    private readonly List<Entity> _entities = new();
    private readonly List<Entity> _toAdd = new();

    public int Count => _entities.Count;

    public T Add<T>(T entity) where T : Entity
    {
        entity.World = this;
        _toAdd.Add(entity);         // joins the world after this update
        return entity;
    }

    public void Update(float dt)
    {
        // A for loop over a list that nobody changes while we loop.
        for (int i = 0; i < _entities.Count; i++)
        {
            if (!_entities[i].IsRemoved)
                _entities[i].Update(dt);
        }

        _entities.RemoveAll(e => e.IsRemoved);
        _entities.AddRange(_toAdd);
        _toAdd.Clear();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (Entity entity in _entities)
            entity.Draw(spriteBatch);
    }

    /// <summary>
    /// Fills a list with every entity of one type, without allocating a new list.
    /// </summary>
    public void FindAll<T>(List<T> results) where T : Entity
    {
        results.Clear();
        foreach (Entity entity in _entities)
        {
            if (entity is T match && !entity.IsRemoved)
                results.Add(match);
        }
    }
}
// [/snippet:World]

// [snippet:EntityExamples]
public class Coin : Entity
{
    private readonly Texture2D _texture;
    public Coin(Texture2D texture, Vector2 position)
    {
        _texture = texture;
        Position = position;
    }

    public override void Draw(SpriteBatch spriteBatch) =>
        spriteBatch.Draw(_texture, Position, Color.Gold);
}

public class Rocket : Entity
{
    private readonly Texture2D _texture;
    private Vector2 _velocity = new Vector2(0, -300);
    private float _fuse = 1.5f;                       // seconds until it bursts

    public Rocket(Texture2D texture, Vector2 position)
    {
        _texture = texture;
        Position = position;
    }

    public override void Update(float dt)
    {
        Position += _velocity * dt;
        _fuse -= dt;
        if (_fuse <= 0f)
        {
            // Safe: the coins join the world after this update, and the rocket
            // is removed then too. Nothing changes while World is looping.
            for (int i = 0; i < 5; i++)
                World.Add(new Coin(_texture, Position + new Vector2(i * 12 - 24, 0)));
            Remove();
        }
    }

    public override void Draw(SpriteBatch spriteBatch) =>
        spriteBatch.Draw(_texture, Position, Color.OrangeRed);
}
// [/snippet:EntityExamples]
