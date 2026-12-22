// Code for the game math chapter.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameMath;

public class Mover
{
    public Vector2 Position, Velocity;
    public float Rotation;

    public void Basics(float dt)
    {
        // [snippet:Vectors]
        Vector2 position = new Vector2(100, 200);
        Vector2 velocity = new Vector2(150, -50);       // pixels per second: right and a bit up

        position += velocity * dt;                       // move: add velocity scaled by time

        Vector2 a = new Vector2(3, 4), b = new Vector2(1, 1);
        Vector2 sum = a + b;                             // (4, 5)
        Vector2 difference = a - b;                      // (2, 3): the arrow from b to a
        Vector2 doubled = a * 2f;                        // (6, 8)
        float length = a.Length();                       // 5
        float distance = Vector2.Distance(a, b);         // length of (a - b)
        // [/snippet:Vectors]
    }

    // [snippet:Direction]
    /// <summary>
    /// Unit vector from one point towards another, or zero if they're the same point.
    /// </summary>
    public static Vector2 DirectionTo(Vector2 from, Vector2 to)
    {
        Vector2 direction = to - from;
        if (direction == Vector2.Zero)
            // normalizing zero gives (NaN, NaN)!
            return Vector2.Zero;
        direction.Normalize();                           // same direction, length 1
        return direction;
    }
    // [/snippet:Direction]

    // [snippet:MoveTowards]
    /// <summary>Moves at a fixed speed towards a target, stopping exactly on it.</summary>
    public static Vector2 MoveTowards(Vector2 current, Vector2 target, float maxDistance)
    {
        Vector2 toTarget = target - current;
        float distance = toTarget.Length();
        if (distance <= maxDistance || distance == 0f)
            // close enough: arrive without overshooting
            return target;
        return current + toTarget / distance * maxDistance;
    }
    // [/snippet:MoveTowards]

    public void Chase(Vector2 target, float dt)
    {
        // [snippet:Chase]
        const float Speed = 120f;
        Position = MoveTowards(Position, target, Speed * dt);
        // [/snippet:Chase]
    }

    public void Squared(Vector2 enemy)
    {
        // [snippet:Squared]
        // Comparing distances? Compare squared distances and skip the square root.
        const float Range = 200f;
        if (Vector2.DistanceSquared(Position, enemy) < Range * Range)
            Alert();
        // [/snippet:Squared]
    }

    public void Angles(Vector2 target)
    {
        // [snippet:Angles]
        // Vector to angle: which way is the target?
        Vector2 toTarget = target - Position;
        float angle = MathF.Atan2(toTarget.Y, toTarget.X);   // radians; 0 = right, Pi/2 = down

        // Angle to vector: a unit vector pointing that way.
        Vector2 direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));

        // Degrees and radians
        float radians = MathHelper.ToRadians(90f);            // Pi/2
        float degrees = MathHelper.ToDegrees(MathHelper.Pi);  // 180
        // [/snippet:Angles]
    }

    public void Facing(Vector2 mouse)
    {
        // [snippet:Facing]
        // Point a sprite at the mouse. The sprite's artwork should face RIGHT (angle 0).
        Vector2 toMouse = mouse - Position;
        Rotation = MathF.Atan2(toMouse.Y, toMouse.X);
        // Then draw it with this rotation, and its centre as the origin.
        // [/snippet:Facing]
    }

    // [snippet:Turn]
    /// <summary>
    /// Turns from one angle towards another, the short way round, by at most maxTurn
    /// radians.
    /// </summary>
    public static float TurnTowards(float current, float target, float maxTurn)
    {
        // -Pi to Pi: the shortest turn
        float difference = MathHelper.WrapAngle(target - current);
        return current + MathHelper.Clamp(difference, -maxTurn, maxTurn);
    }
    // [/snippet:Turn]

    public void Steering(Vector2 target, float dt)
    {
        // [snippet:Steering]
        // A homing missile: turn towards the target, at most 3 radians per second,
        // then fly forward.
        float wanted = MathF.Atan2(target.Y - Position.Y, target.X - Position.X);
        Rotation = TurnTowards(Rotation, wanted, 3f * dt);
        Velocity = new Vector2(MathF.Cos(Rotation), MathF.Sin(Rotation)) * 250f;
        Position += Velocity * dt;
        // [/snippet:Steering]
    }

    public void Rotating()
    {
        // [snippet:Rotate]
        Vector2 arm = new Vector2(20, 0);
        // (0, 20): a quarter turn clockwise on screen
        Vector2 rotated = Vector2.Rotate(arm, MathHelper.PiOver2);
        // (90, 100)
        Vector2 around = Vector2.RotateAround(new Vector2(110, 100), new Vector2(100, 100),
            MathHelper.Pi);
        // [/snippet:Rotate]
    }

    public bool InFront(Vector2 facing, Vector2 target)
    {
        // [snippet:Dot]
        // Dot product of two unit vectors = cosine of the angle between them:
        // 1 = same direction, 0 = at right angles, -1 = opposite.
        Vector2 toTarget = DirectionTo(Position, target);
        float dot = Vector2.Dot(facing, toTarget);

        // within 90 degrees either side
        bool inFront = dot > 0f;
        // within 30 degrees either side
        bool inViewCone = dot > MathF.Cos(MathHelper.ToRadians(30f));
        // [/snippet:Dot]
        return inFront && inViewCone;
    }

    public void Bounce()
    {
        // [snippet:Reflect]
        // Bounce off a surface: reflect the velocity around the surface's normal
        // (the unit vector pointing straight out of it).
        Vector2 floorNormal = new Vector2(0, -1);                      // the floor faces up
        // (150, 80) becomes (150, -80)
        Velocity = Vector2.Reflect(Velocity, floorNormal);
        // [/snippet:Reflect]
    }

    public void Physics(float dt, bool jumpPressed, float moveInput)
    {
        // [snippet:Physics]
        const float Gravity = 1200f;          // pixels per second per second
        const float JumpSpeed = 520f;
        const float Acceleration = 2000f;
        const float MaxSpeed = 220f;

        // Acceleration changes velocity...
        Velocity.Y += Gravity * dt;
        Velocity.X += moveInput * Acceleration * dt;
        Velocity.X = MathHelper.Clamp(Velocity.X, -MaxSpeed, MaxSpeed);
        if (jumpPressed)
            Velocity.Y = -JumpSpeed;          // negative = up

        // ...and velocity changes position.
        Position += Velocity * dt;
        // [/snippet:Physics]
    }

    public void Friction(float dt)
    {
        // [snippet:Friction]
        // Keep 10% of the speed per second: the same slowdown at any frame rate.
        Velocity *= MathF.Pow(0.1f, dt);

        // Not this: "lose 5% per frame" slows down faster at higher frame rates.
        // Velocity *= 0.95f;
        // [/snippet:Friction]
    }

    public void Orbit(Vector2 center, float time)
    {
        // [snippet:Orbit]
        // Circle around a point: radius 80, one lap every 2 seconds.
        float angle = time * MathHelper.TwoPi / 2f;
        Position = center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 80f;
        // [/snippet:Orbit]
    }

    private void Alert() { }
}

// [snippet:RandomHelpers]
public static class RandomExtensions
{
    public static float Range(this Random random, float min, float max) =>
        min + random.NextSingle() * (max - min);

    /// <summary>A random unit vector: a direction, all angles equally likely.</summary>
    public static Vector2 Direction(this Random random)
    {
        float angle = random.NextSingle() * MathHelper.TwoPi;
        return new Vector2(MathF.Cos(angle), MathF.Sin(angle));
    }

    /// <summary>A random point inside a circle, spread evenly over its area.</summary>
    public static Vector2 InCircle(this Random random, float radius) =>
        // sqrt: no clumping at the centre
        random.Direction() * radius * MathF.Sqrt(random.NextSingle());

    /// <summary>Picks an index with probability proportional to its weight.</summary>
    public static int Weighted(this Random random, IReadOnlyList<float> weights)
    {
        float total = 0f;
        foreach (float w in weights) total += w;
        float roll = random.NextSingle() * total;
        for (int i = 0; i < weights.Count; i++)
        {
            roll -= weights[i];
            if (roll < 0f) return i;
        }
        return weights.Count - 1;
    }
}
// [/snippet:RandomHelpers]

public static class RandomExamples
{
    public static void Basics()
    {
        // [snippet:Random]
        Random random = Random.Shared;                 // one shared generator, ready to use

        int die = random.Next(1, 7);                   // 1 to 6: the maximum is EXCLUDED
        int index = random.Next(items.Count);          // a valid index: 0 to Count - 1
        float t = random.NextSingle();                 // 0 (included) to 1 (excluded)
        float speed = 100f + random.NextSingle() * 50f;   // 100 to 150
        bool coinFlip = random.Next(2) == 0;
        // [/snippet:Random]
    }

    private static readonly List<string> items = new() { "sword", "shield", "potion" };

    public static void Use()
    {
        // [snippet:RandomUse]
        // particle velocity
        Vector2 spark = Random.Shared.Direction() * Random.Shared.Range(50f, 200f);

        // Loot: common 70%, rare 25%, legendary 5%.
        float[] weights = { 70f, 25f, 5f };
        int rarity = Random.Shared.Weighted(weights);

        // Shuffle a deck in place (.NET 8 and later).
        int[] deck = { 1, 2, 3, 4, 5, 6, 7, 8 };
        Random.Shared.Shuffle(deck);
        // [/snippet:RandomUse]
    }

    public static void Seeds(int levelNumber)
    {
        // [snippet:Seeds]
        // The same seed always gives the same sequence: perfect for generated levels,
        // daily challenges and replays. It's only certain within one .NET version, so
        // don't build save files on it.
        var levelRandom = new Random(levelNumber);
        int width = levelRandom.Next(20, 40);

        // MonoGame's own generator. CAREFUL: the constructor without arguments always
        // starts from the same state, so every run produces the same numbers.
        var sameEveryRun = new MathHelper.Random();
        var seeded = new MathHelper.Random((ulong)Environment.TickCount64, 1);
        float f = seeded.NextFloat();
        // [/snippet:Seeds]
    }
}

public static class Helpers
{
    public static void Interpolation(float health, float maxHealth)
    {
        // [snippet:MathHelper]
        float clamped = MathHelper.Clamp(health, 0f, maxHealth);        // keep in range
        float halfway = MathHelper.Lerp(10f, 20f, 0.5f);               // 15
        // 0.156: eased, not linear
        float smooth = MathHelper.SmoothStep(0f, 1f, 0.25f);
        // -2.28: same direction, in -Pi..Pi
        float wrapped = MathHelper.WrapAngle(4f);
        // 0 to 1, for a health bar
        float fraction = health / maxHealth;
        // Pi, TwoPi, PiOver2, PiOver4 are constants: MathHelper.PiOver2 == 90 degrees.
        // [/snippet:MathHelper]
    }

    public static void Wrapping(int index, int count)
    {
        // [snippet:Wrap]
        // C#'s % keeps the sign: -1 % 5 == -1. To wrap an index both ways:
        int next = (index + 1) % count;
        int previous = ((index - 1) % count + count) % count;           // -1 becomes count - 1
        // [/snippet:Wrap]
    }

    public static void Division(int coins, int total)
    {
        // [snippet:Division]
        // integer division happens FIRST: 3 / 4 == 0
        float wrong = coins / total;
        float right = (float)coins / total;         // 0.75
        // [/snippet:Division]
    }

    public static bool Floats(float a, float b)
    {
        // [snippet:Floats]
        float sum = 0f;
        for (int i = 0; i < 10; i++) sum += 0.1f;
        bool equal = sum == 1f;                     // false! sum is 1.0000001

        bool closeEnough = MathF.Abs(sum - 1f) < 0.0001f;   // compare with a tolerance
        // [/snippet:Floats]
        return equal || closeEnough;
    }

    public static void Matrices(Vector2 point, Vector2 origin, float rotation)
    {
        // [snippet:Matrix]
        // A matrix stores a combination of moves, rotations and scales.
        // Multiplied left to right, they apply in that order: scale, then rotate, then move.
        Matrix transform = Matrix.CreateScale(2f)
                         * Matrix.CreateRotationZ(MathHelper.PiOver2)
                         * Matrix.CreateTranslation(10f, 0f, 0f);

        Vector2 result = Vector2.Transform(new Vector2(1, 0), transform);   // (10, 2)

        // The inverse undoes it. That's how a screen position becomes a world position.
        Vector2 back = Vector2.Transform(result, Matrix.Invert(transform)); // (1, 0)
        // [/snippet:Matrix]
    }

    public static void Colors(float t)
    {
        // [snippet:Colors]
        Color mixed = Color.Lerp(Color.Red, Color.Blue, 0.5f);       // purple: (127, 0, 127)
        // hue 0-360, saturation and value 0-1
        Color rainbow = Color.FromHSV(t * 360f, 0.8f, 1f);
        Color faded = Color.White * 0.5f;                             // see Drawing sprites
        Color custom = new Color(255, 128, 0);                        // bytes 0-255
        // or floats 0-1: (255, 127, 0)
        Color fromFloats = new Color(1f, 0.5f, 0f);
        // [/snippet:Colors]
    }

    public static void Conversions()
    {
        // [snippet:Conversions]
        // integers: pixels, tiles, mouse positions
        Point p = new Point(3, 4);
        Vector2 v = p.ToVector2();                     // (3, 4)
        // (3, -2): cut towards zero, not rounded
        Point truncated = new Vector2(3.7f, -2.7f).ToPoint();
        Point rounded = Vector2.Round(new Vector2(3.7f, -2.7f)).ToPoint();   // (4, -3)
        // [/snippet:Conversions]
    }
}
