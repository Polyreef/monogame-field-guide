// Code shown in the C# primer chapter. Each [snippet:Name] region appears on the page.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Primer;

public static class Basics
{
    public static void Variables()
    {
        // [snippet:Variables]
        int lives = 3;                 // whole numbers
        float speed = 250.5f;          // decimals: note the f suffix
        double precise = 0.1;          // double precision (MonoGame mostly uses float)
        bool isJumping = false;        // true or false
        string name = "Ada";           // text
        char grade = 'A';              // a single character

        var score = 0;                 // var: the compiler works out the type (int)
        const int MaxLives = 5;        // a constant: can never change

        lives = lives - 1;             // assign a new value
        lives -= 1;                    // the same thing, shorter
        lives++;                       // add one
        // [/snippet:Variables]
        _ = speed + (float)precise + (isJumping ? 1 : 0) + name.Length + grade + score + MaxLives;
    }

    public static void Numbers(GameTime gameTime)
    {
        // [snippet:Numbers]
        int a = 7 / 2;                 // 3: integer division throws the remainder away
        float b = 7 / 2f;              // 3.5: one float operand makes it float division
        int c = 7 % 2;                 // 1: the remainder

        // GameTime gives you a double. Cast it to float to mix it with float maths.
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // Casting a float to int truncates toward zero.
        int tiles = (int)(1000f / 48f); // 20, not 20.83
        // [/snippet:Numbers]
        _ = a + b + c + dt + tiles;
    }

    public static string Strings(int score, float seconds)
    {
        // [snippet:Strings]
        string playerName = "Ada";
        string hud = $"Player {playerName}: {score} points"; // string interpolation
        string time = $"Time: {seconds:0.0}s";                // format to one decimal place
        bool same = playerName == "Ada";                      // compare with ==
        // [/snippet:Strings]
        return hud + time + same;
    }

    public static void Flow(int health, bool hasShield, int[] scores)
    {
        // [snippet:Flow]
        if (health <= 0)
        {
            Console.WriteLine("Game over");
        }
        else if (health < 20 && !hasShield)   // && is AND, || is OR, ! is NOT
        {
            Console.WriteLine("Danger!");
        }

        for (int i = 0; i < 3; i++)            // counts 0, 1, 2
            Console.WriteLine($"Countdown {3 - i}");

        foreach (int s in scores)              // visits every item
            Console.WriteLine(s);

        while (health < 100)                   // repeats while the condition holds
            health += 10;
        // [/snippet:Flow]
    }

    // [snippet:Methods]
    // A method with two parameters that returns a value.
    static int Damage(int attack, int armour)
    {
        int result = attack - armour;
        return Math.Max(result, 1);   // always do at least one point of damage
    }

    // A method with a default parameter value. "void" means it returns nothing.
    static void Log(string message, bool loud = false)
    {
        Console.WriteLine(loud ? message.ToUpper() : message);
    }

    // An expression-bodied method: a one-line shorthand.
    static float Half(float value) => value / 2f;
    // [/snippet:Methods]

    public static void UseMethods() { Log($"{Damage(10, 4)} {Half(3)}", loud: true); }
}

// [snippet:Class]
public class Player
{
    // Fields: data each Player object carries.
    private int _health = 100;

    // Properties: fields with controlled access.
    public string Name { get; }                  // read-only after construction
    public Vector2 Position { get; set; }        // anyone may read and change it
    public bool IsAlive => _health > 0;          // computed every time it's read

    // The constructor runs when you write "new Player(...)".
    public Player(string name, Vector2 start)
    {
        Name = name;
        Position = start;
    }

    // Methods: things a Player can do.
    public void TakeDamage(int amount)
    {
        _health = Math.Max(_health - amount, 0);
    }
}
// [/snippet:Class]

public static class ClassUse
{
    public static void Demo()
    {
        // [snippet:ClassUse]
        var ada = new Player("Ada", new Vector2(100, 200));
        ada.TakeDamage(30);
        ada.Position += new Vector2(5, 0);    // move right by 5 pixels

        Player same = ada;                    // classes are references:
        same.TakeDamage(80);                  // this damages ada too,
        Console.WriteLine(ada.IsAlive);       // so this prints False
        // [/snippet:ClassUse]
    }

    public static void Structs()
    {
        // [snippet:Structs]
        Vector2 a = new Vector2(1, 2);
        Vector2 b = a;     // structs are values: b is a copy
        b.X = 99;          // changing b...
        Console.WriteLine(a.X); // ...leaves a alone: prints 1
        // [/snippet:Structs]
    }
}

// [snippet:StructFix]
public class Bullet
{
    public Vector2 Position;   // a public field (not a property)
    public Vector2 Velocity;
}

public static class BulletDemo
{
    public static void Move(List<Bullet> bullets, float dt)
    {
        foreach (Bullet b in bullets)
            // fine: Bullet is a class, Position is a field
            b.Position.X += b.Velocity.X * dt;
    }

    public static void MovePoints(List<Vector2> points)
    {
        for (int i = 0; i < points.Count; i++)
        {
            Vector2 p = points[i];   // copy out
            p.X += 1;                // change the copy
            points[i] = p;           // write it back
        }
    }
}
// [/snippet:StructFix]

public static class Collections
{
    public static void Demo()
    {
        // [snippet:Collections]
        // Arrays have a fixed size.
        int[] highScores = new int[10];
        highScores[0] = 5000;
        int[,] tiles = new int[40, 23];        // a 2D grid: tiles[x, y]

        // List<T> grows and shrinks.
        var enemies = new List<string> { "slime", "bat" };
        enemies.Add("ghost");
        enemies.Remove("bat");
        Console.WriteLine(enemies.Count);      // 2

        // Dictionary<TKey, TValue> looks values up by key.
        var prices = new Dictionary<string, int>
        {
            ["sword"] = 120,
            ["shield"] = 80,
        };
        if (prices.TryGetValue("sword", out int cost))
            Console.WriteLine($"A sword costs {cost}");
        // [/snippet:Collections]
        _ = tiles;
    }

    // [snippet:RemoveBackwards]
    // Removing items while looping: walk the list backwards with a for loop.
    public static void RemoveDead(List<Enemy> enemies)
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i].Health <= 0)
                enemies.RemoveAt(i);
        }
    }

    // Or let List<T> do it in one call:
    public static void RemoveDeadShort(List<Enemy> enemies)
    {
        enemies.RemoveAll(e => e.Health <= 0);
    }
    // [/snippet:RemoveBackwards]
}

// [snippet:Enum]
public enum GameState
{
    Title,
    Playing,
    Paused,
    GameOver,
}
// [/snippet:Enum]

public static class EnumUse
{
    public static string Describe(GameState state)
    {
        // [snippet:Switch]
        // A switch statement runs different code for each value...
        switch (state)
        {
            case GameState.Title:
                Console.WriteLine("Press Enter");
                break;
            case GameState.Paused:
                Console.WriteLine("Paused");
                break;
            default:
                break;
        }

        // ...and a switch expression picks a value.
        string music = state switch
        {
            GameState.Title => "theme",
            GameState.Playing => "battle",
            GameState.GameOver => "sad-trombone",
            _ => "silence",   // _ matches anything else
        };
        // [/snippet:Switch]
        return music;
    }
}

// [snippet:Inheritance]
// An abstract base class: shared code, plus methods each kind must provide.
public abstract class Enemy
{
    public Vector2 Position;
    public int Health = 10;

    public abstract void Update(float dt);          // every enemy must implement this

    public virtual void Hit(int damage)             // enemies may replace this
    {
        Health -= damage;
    }
}

public class Slime : Enemy
{
    public override void Update(float dt)
    {
        Position.X += 20f * dt;                      // slimes ooze to the right
    }
}

public class ArmouredKnight : Enemy
{
    public override void Update(float dt) { }

    public override void Hit(int damage)
    {
        base.Hit(damage / 2);                        // armour halves damage
    }
}
// [/snippet:Inheritance]

// [snippet:Interface]
// An interface is a promise: "anything that implements me has these members".
public interface IDamageable
{
    void TakeDamage(int amount);
}

public class Crate : IDamageable
{
    public int Durability = 3;
    public void TakeDamage(int amount) => Durability -= 1;
}

public static class Combat
{
    // This works for crates, enemies, players: anything IDamageable.
    public static void Explode(List<IDamageable> things)
    {
        foreach (IDamageable thing in things)
            thing.TakeDamage(50);
    }
}
// [/snippet:Interface]

// [snippet:Static]
public static class Settings
{
    public static float MusicVolume = 0.8f;     // one value shared by the whole program
    public const int TileSize = 32;              // a compile-time constant
}
// Use it anywhere: Settings.MusicVolume, Settings.TileSize
// [/snippet:Static]

// [snippet:Extension]
public static class RectangleExtensions
{
    /// <summary>The rectangle with a border of some pixels added around it.</summary>
    public static Rectangle Grown(this Rectangle rectangle, int pixels)
    {
        rectangle.Inflate(pixels, pixels);   // changes our copy: Rectangle is a struct
        return rectangle;
    }
}
// Use it as if Rectangle had this method: Rectangle reach = hitbox.Grown(8);
// [/snippet:Extension]

public class Bomb
{
    // [snippet:Events]
    // An event other code can subscribe to.
    public event Action<Vector2> Exploded;

    public Vector2 Position;

    public void Detonate()
    {
        Exploded?.Invoke(Position);   // ?. means "only if someone subscribed"
    }
    // [/snippet:Events]
}

public static class LambdaDemo
{
    public static void Demo(List<Enemy> enemies, Bomb bomb)
    {
        // [snippet:Lambdas]
        // A lambda is a small unnamed function: parameters => result.
        Func<float, float> square = x => x * x;
        Action<string> shout = text => Console.WriteLine(text + "!");
        Console.WriteLine(square(4));            // 16
        shout("Boom");

        // Many methods take lambdas, like List<T>.Find and RemoveAll.
        Enemy firstWeak = enemies.Find(e => e.Health < 5);

        // Subscribe to an event with += (and unsubscribe with -=).
        bomb.Exploded += where => Console.WriteLine($"Boom at {where}");
        // [/snippet:Lambdas]
        _ = firstWeak;
    }

    public static void NullDemo(Player maybePlayer)
    {
        // [snippet:Null]
        Player target = null;                       // no object at all

        if (target != null)                         // check before use...
            target.TakeDamage(1);

        target?.TakeDamage(1);                      // ...or use ?. to skip when null
        string name = target?.Name ?? "nobody";     // ?? supplies a fallback value

        if (maybePlayer is { IsAlive: true } p)     // pattern matching: not null AND alive
            Console.WriteLine($"{p.Name} is still standing");
        // [/snippet:Null]
        _ = name;
    }
}

// [snippet:Generics]
// A generic class works with any type T you give it.
public class Pool<T> where T : new()
{
    private readonly Stack<T> _free = new();

    public T Get() => _free.Count > 0 ? _free.Pop() : new T();
    public void Return(T item) => _free.Push(item);
}
// Usage: var bulletPool = new Pool<Bullet>();
// [/snippet:Generics]

public static class TupleDemo
{
    // [snippet:Tuples]
    // Return two values at once with a tuple.
    static (int min, int max) Range(int[] values)
    {
        int min = int.MaxValue, max = int.MinValue;
        foreach (int v in values)
        {
            min = Math.Min(min, v);
            max = Math.Max(max, v);
        }
        return (min, max);
    }

    static void UseRange()
    {
        var (lowest, highest) = Range(new[] { 4, 8, 15, 16, 23, 42 });
        Console.WriteLine($"{lowest}..{highest}");   // 4..42
    }
    // [/snippet:Tuples]

    public static void Run() => UseRange();
}

// [snippet:Record]
// A record struct: a small value type with equality and ToString written for you.
public readonly record struct HighScore(string Name, int Points);
// var best = new HighScore("Ada", 9000);
// [/snippet:Record]
