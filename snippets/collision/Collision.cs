// Code for the collision chapter.
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace CollisionChapter;

// [snippet:Player]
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
}
// [/snippet:Player]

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

    public static void Kinds(Vector2 player, Vector2 ball, Vector2 ship, float shipAngle,
        Vector2 hilt, Vector2 tip, Vector2 mouse)
    {
        // [snippet:Kinds]
        // A box, from its top-left corner and its size.
        var body = BoundingBox2D.CreateFromPositionAndSize(player, new Vector2(10, 14));
        // A circle, from its centre and radius.
        var circle = new BoundingCircle2D(ball, 8f);
        // A rotated box: centre, angle, and half of its width and height.
        var hull = OrientedBoundingBox2D.CreateFromRotation(ship, shipAngle,
            new Vector2(20, 8));
        // A capsule is a line with a thickness, such as a sword or a laser beam.
        var sword = new BoundingCapsule2D(hilt, tip, 3f);

        bool hurt = sword.Intersects(body);
        bool crashed = hull.Intersects(circle);
        bool mouseOver = hull.Contains(mouse) == ContainmentType.Contains;
        // [/snippet:Kinds]
    }

    public static void PushOut(ref Vector2 position, BoundingBox2D player,
        BoundingBox2D crate)
    {
        // [snippet:PushOut]
        if (player.TryGetCollision(crate, out CollisionResult2D hit))
            position += hit.MinimumTranslationVector;
        // [/snippet:PushOut]
    }
}

public class FastBullet
{
    public Vector2 Position, Velocity;

    // [snippet:Sweep]
    /// <summary>Moves the bullet, or stops it at the first wall it hits.</summary>
    public bool MoveOrHit(float dt, IReadOnlyList<BoundingBox2D> walls)
    {
        // Everything the bullet passes in this frame is on this line.
        var path = new LineSegment2D(Position, Position + Velocity * dt);

        float nearest = 1f;                    // 0 is the line's start, 1 its end
        bool hit = false;
        foreach (BoundingBox2D wall in walls)
        {
            if (path.Intersects(wall, out float? enter, out _) && enter <= nearest)
            {
                nearest = enter.Value;
                hit = true;
            }
        }
        Position = path.GetPoint(nearest);
        return hit;
    }
    // [/snippet:Sweep]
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
