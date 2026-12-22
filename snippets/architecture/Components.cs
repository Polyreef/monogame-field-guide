using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Architecture.Composition;

// [snippet:Components]
/// <summary>
/// A piece of behaviour or data that can be attached to any game object.
/// </summary>
public abstract class Component
{
    public GameObject Owner { get; internal set; }
    public virtual void Update(float dt) { }
    public virtual void Draw(SpriteBatch spriteBatch) { }
}

/// <summary>A game object is just a position plus a list of components.</summary>
public class GameObject
{
    private readonly List<Component> _components = new();
    public Vector2 Position;

    public T Add<T>(T component) where T : Component
    {
        component.Owner = this;
        _components.Add(component);
        return component;
    }

    /// <summary>The first component of type T, or null.</summary>
    public T Get<T>() where T : Component
    {
        foreach (Component component in _components)
        {
            if (component is T match)
                return match;
        }
        return null;
    }

    public void Update(float dt)
    {
        foreach (Component component in _components)
            component.Update(dt);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (Component component in _components)
            component.Draw(spriteBatch);
    }
}
// [/snippet:Components]

// [snippet:ComponentExamples]
public class SpriteRenderer : Component
{
    public Texture2D Texture;
    public Color Color = Color.White;

    public override void Draw(SpriteBatch spriteBatch) =>
        spriteBatch.Draw(Texture, Owner.Position, Color);
}

public class Velocity : Component
{
    public Vector2 Value;
    public override void Update(float dt) => Owner.Position += Value * dt;
}

public class Health : Component
{
    public int Current = 3;
    public event Action Died;

    public void Damage(int amount)
    {
        Current -= amount;
        if (Current <= 0)
            Died?.Invoke();
    }
}

public static class Prefabs
{
    // Different objects are different combinations of the same parts.
    public static GameObject Asteroid(Texture2D texture, Vector2 position,
        Vector2 drift)
    {
        var asteroid = new GameObject { Position = position };
        asteroid.Add(new SpriteRenderer { Texture = texture, Color = Color.Gray });
        asteroid.Add(new Velocity { Value = drift });
        return asteroid;
    }

    public static GameObject Crate(Texture2D texture, Vector2 position)
    {
        var crate = new GameObject { Position = position };
        crate.Add(new SpriteRenderer { Texture = texture });
        crate.Add(new Health { Current = 2 });          // breakable, but doesn't move
        return crate;
    }
}
// [/snippet:ComponentExamples]
