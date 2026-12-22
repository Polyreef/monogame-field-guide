// Code for the collision chapter.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CollisionChapter;

public class Player
{
    public Vector2 Position;
    public Vector2 Velocity;
    public bool OnGround;

    // [snippet:Hitbox]
    // The sprite is 16x16, but the visible body is narrower. A hitbox a little
    // smaller than the art feels fairer: near misses don't count as hits.
    public Rectangle Hitbox =>
        new Rectangle((int)Position.X + 3, (int)Position.Y + 2, 10, 14);
    // [/snippet:Hitbox]

    // [snippet:MoveAndCollide]
    /// <summary>
    /// Moves by Velocity * dt, stopping at solid rectangles. X and Y are handled
    /// separately, so the player slides along walls and lands on floors.
    /// </summary>
    public void MoveAndCollide(float dt, IReadOnlyList<Rectangle> solids)
    {
        // Horizontal: move, then push out of anything we now overlap.
        Position.X += Velocity.X * dt;
        foreach (Rectangle solid in solids)
        {
            Rectangle box = Hitbox;
            if (!box.Intersects(solid)) continue;
            if (Velocity.X > 0f)
                Position.X -= box.Right - solid.Left;     // hit a wall on the right
            else if (Velocity.X < 0f)
                Position.X += solid.Right - box.Left;     // hit a wall on the left
            Velocity.X = 0f;
        }

        // Vertical: the same.
        Position.Y += Velocity.Y * dt;
        foreach (Rectangle solid in solids)
        {
            Rectangle box = Hitbox;
            if (!box.Intersects(solid)) continue;
            if (Velocity.Y > 0f)
                Position.Y -= box.Bottom - solid.Top;     // landed on top of it
            else if (Velocity.Y < 0f)
                Position.Y += solid.Bottom - box.Top;     // bumped our head
            Velocity.Y = 0f;
        }

        // We're on the ground if something solid is right under our feet. Checking a
        // 1-pixel strip is steadier than remembering that we just landed: standing
        // still, gravity needs a few frames to push us a whole pixel down again.
        Rectangle body = Hitbox;
        var feet = new Rectangle(body.X, body.Bottom, body.Width, 1);
        OnGround = false;
        foreach (Rectangle solid in solids)
        {
            if (feet.Intersects(solid))
                OnGround = true;
        }
    }
    // [/snippet:MoveAndCollide]
}

public static class Shapes
{
    public static void RectangleBasics(Rectangle player, Rectangle coin, Rectangle wall)
    {
        // [snippet:Rectangles]
        bool touching = player.Intersects(coin);                  // do they overlap at all?
        Rectangle overlap = Rectangle.Intersect(player, wall);    // the overlapping area
        bool inside = wall.Contains(new Point(120, 40));          // is a point inside?
        bool fullyInside = wall.Contains(player);                 // a whole rectangle inside?
        // [/snippet:Rectangles]
    }

    // [snippet:Circles]
    public static bool CirclesOverlap(Vector2 centerA, float radiusA,
        Vector2 centerB, float radiusB)
    {
        float radii = radiusA + radiusB;
        return Vector2.DistanceSquared(centerA, centerB) < radii * radii;
    }
    // [/snippet:Circles]

    // [snippet:CircleRect]
    public static bool CircleIntersectsRectangle(Vector2 center, float radius,
        Rectangle rect)
    {
        // The point of the rectangle closest to the circle's centre...
        Vector2 closest = new Vector2(
            MathHelper.Clamp(center.X, rect.Left, rect.Right),
            MathHelper.Clamp(center.Y, rect.Top, rect.Bottom));
        // ...is inside the circle if they touch.
        return Vector2.DistanceSquared(center, closest) < radius * radius;
    }
    // [/snippet:CircleRect]

    // [snippet:PushOut]
    /// <summary>
    /// The smallest move that separates rectangle a from rectangle b
    /// (zero if they don't overlap). Add it to a's position.
    /// </summary>
    public static Vector2 PushOut(Rectangle a, Rectangle b)
    {
        Rectangle overlap = Rectangle.Intersect(a, b);
        if (overlap.IsEmpty)
            return Vector2.Zero;

        // Push along the axis where the overlap is smallest, away from b's centre.
        if (overlap.Width < overlap.Height)
            return new Vector2(a.Center.X < b.Center.X ? -overlap.Width : overlap.Width, 0);
        return new Vector2(0, a.Center.Y < b.Center.Y ? -overlap.Height : overlap.Height);
    }
    // [/snippet:PushOut]
}

// [snippet:Box]
/// <summary>An axis-aligned box with float coordinates, for smooth movement.</summary>
public readonly struct Box
{
    public readonly Vector2 Min, Max;

    public Box(Vector2 position, Vector2 size)
    {
        Min = position;
        Max = position + size;
    }

    public Vector2 Center => (Min + Max) / 2f;
    public Vector2 Size => Max - Min;

    // Strict < and >: boxes that only touch edges don't count as overlapping.
    public bool Intersects(Box other) =>
        Min.X < other.Max.X && Max.X > other.Min.X &&
        Min.Y < other.Max.Y && Max.Y > other.Min.Y;
}
// [/snippet:Box]

// [snippet:Layers]
[Flags]
public enum Layer
{
    None = 0,
    Player = 1 << 0,
    Enemy = 1 << 1,
    PlayerBullet = 1 << 2,
    EnemyBullet = 1 << 3,
    Wall = 1 << 4,
    Pickup = 1 << 5,
}

public class Collider
{
    public Layer Layer;             // what this object is
    public Layer CollidesWith;      // what it reacts to
    public Rectangle Bounds;

    public bool CanHit(Collider other) => (CollidesWith & other.Layer) != 0;
}

public static class LayerSetup
{
    public static void Example()
    {
        var bullet = new Collider
        {
            Layer = Layer.PlayerBullet,
            CollidesWith = Layer.Enemy | Layer.Wall,
        };
        var enemy = new Collider
        {
            Layer = Layer.Enemy,
            CollidesWith = Layer.Player | Layer.PlayerBullet,
        };
        // Player bullets hit enemies and walls, but never the player or other bullets.
    }
}
// [/snippet:Layers]

// [snippet:SpatialHash]
/// <summary>
/// Sorts objects into a grid of cells, so you only test objects that share a cell
/// instead of every pair. Clear and re-insert every frame for moving objects.
/// </summary>
public class SpatialHash<T>
{
    private readonly int _cellSize;
    private readonly Dictionary<Point, List<T>> _cells = new();
    // reused: no garbage per frame
    private readonly Stack<List<T>> _spareLists = new();
    private readonly HashSet<T> _seen = new();

    public SpatialHash(int cellSize) => _cellSize = cellSize;

    public void Clear()
    {
        foreach (List<T> list in _cells.Values)
        {
            list.Clear();
            _spareLists.Push(list);
        }
        _cells.Clear();
    }

    public void Insert(T item, Rectangle bounds)
    {
        var (left, top, right, bottom) = CellRange(bounds);
        for (int y = top; y <= bottom; y++)
        {
            for (int x = left; x <= right; x++)
            {
                var cell = new Point(x, y);
                if (!_cells.TryGetValue(cell, out List<T> list))
                {
                    list = _spareLists.Count > 0 ? _spareLists.Pop() : new List<T>();
                    _cells[cell] = list;
                }
                list.Add(item);
            }
        }
    }

    /// <summary>
    /// Adds the items in every cell 'area' touches to 'results', once each.
    /// </summary>
    public void Query(Rectangle area, List<T> results)
    {
        _seen.Clear();
        var (left, top, right, bottom) = CellRange(area);
        for (int y = top; y <= bottom; y++)
            for (int x = left; x <= right; x++)
                if (_cells.TryGetValue(new Point(x, y), out List<T> list))
                    foreach (T item in list)
                        if (_seen.Add(item))
                            results.Add(item);
    }

    private (int left, int top, int right, int bottom) CellRange(Rectangle r) =>
        (FloorDiv(r.Left), FloorDiv(r.Top),
         FloorDiv(r.Right - 1), FloorDiv(r.Bottom - 1));

    // Division that rounds down for negative numbers too: cell -1, not 0, for x = -1.
    private int FloorDiv(int value) => (int)MathF.Floor(value / (float)_cellSize);
}
// [/snippet:SpatialHash]

public class Bullets
{
    public Vector2 Position, Velocity;

    public bool Substeps(float dt, IReadOnlyList<Rectangle> walls)
    {
        // [snippet:Substeps]
        // A fast bullet can jump over a thin wall in one frame ("tunnelling").
        // Move it in steps no longer than its own size, checking each step.
        const float BulletSize = 4f;
        Vector2 move = Velocity * dt;
        int steps = Math.Max(1, (int)MathF.Ceiling(move.Length() / BulletSize));
        Vector2 step = move / steps;

        for (int i = 0; i < steps; i++)
        {
            Position += step;
            var box = new Rectangle((int)Position.X, (int)Position.Y, 4, 4);
            foreach (Rectangle wall in walls)
                if (box.Intersects(wall))
                    return true;          // hit: stop here
        }
        return false;
        // [/snippet:Substeps]
    }
}

public static class PixelPerfect
{
    // [snippet:PixelPerfect]
    /// <summary>
    /// True if two sprites have opaque pixels in the same place. Get each texture's pixels
    /// once with texture.GetData(colors) and keep them; reading them is slow.
    /// </summary>
    public static bool PixelsOverlap(Rectangle boundsA, Color[] pixelsA,
        Rectangle boundsB, Color[] pixelsB)
    {
        Rectangle overlap = Rectangle.Intersect(boundsA, boundsB);
        for (int y = overlap.Top; y < overlap.Bottom; y++)
        {
            for (int x = overlap.Left; x < overlap.Right; x++)
            {
                Color a = pixelsA[(x - boundsA.Left) + (y - boundsA.Top) * boundsA.Width];
                Color b = pixelsB[(x - boundsB.Left) + (y - boundsB.Top) * boundsB.Width];
                if (a.A > 0 && b.A > 0)
                    return true;
            }
        }
        return false;
    }
    // [/snippet:PixelPerfect]
}
