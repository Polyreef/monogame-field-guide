using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace LittleBlueHood;

// [snippet:Body]
/// <summary>Something that runs, falls and lands: the hero and the slimes.</summary>
public class Body
{
    private readonly float _width, _height;
    private Platform _carrier;                // the moving platform it stands on

    public Vector2 Position;                  // the middle of the feet
    public Vector2 Velocity;

    public Body(Vector2 position, float width, float height)
    {
        Position = position;
        _width = width;
        _height = height;
    }

    public bool OnGround { get; private set; }
    public bool HitWall { get; private set; }

    public RectangleF Bounds => new(Position.X - _width / 2f, Position.Y - _height,
        _width, _height);
    // [/snippet:Body]

    // [snippet:Move]
    /// <summary>
    /// Moves for one frame. Sideways first, then up or down: that way, a wall
    /// doesn't stop a fall, and the ground doesn't stop a run.
    /// </summary>
    public void Move(Level level, float dt)
    {
        Vector2 move = Velocity * dt;
        if (_carrier != null)
            move += _carrier.Step;            // a platform takes along who's on it

        Position.X += move.X;
        HitWall = false;
        if (level.Tiles.Find(TileKind.Solid, Bounds) is { } wall)
        {
            Position.X = move.X > 0f ? wall.Left - _width / 2f
                                     : wall.Right + _width / 2f;
            Velocity.X = 0f;
            HitWall = true;
        }

        float feetBefore = Position.Y;
        Position.Y += move.Y;
        OnGround = false;
        _carrier = null;
        if (level.Tiles.Find(TileKind.Solid, Bounds) is { } block)
        {
            if (move.Y > 0f)
            {
                Land(block.Top);
            }
            else
            {
                Position.Y = block.Bottom + _height;      // bumped its head
                Velocity.Y = 0f;
            }
        }
        else if (Velocity.Y >= 0f)
        {
            LandOnPlanks(level, feetBefore);
        }
    }

    private void Land(float height)
    {
        Position.Y = height;
        Velocity.Y = 0f;
        OnGround = true;
    }
    // [/snippet:Move]

    // [snippet:Planks]
    /// <summary>
    /// Planks and moving platforms are only solid from above: they catch a body
    /// whose feet were above them before this frame and are below them now.
    /// </summary>
    private void LandOnPlanks(Level level, float feetBefore)
    {
        // Only the row of tiles that the feet are in now.
        var feet = new RectangleF(Bounds.Left, Position.Y - 0.1f, _width, 0.1f);
        if (level.Tiles.Find(TileKind.OneWay, feet) is { } plank
            && feetBefore <= plank.Top)
            Land(plank.Top);

        foreach (Platform platform in level.Platforms)
        {
            // It has moved in this frame too, so compare the feet before with where
            // the platform was before.
            if (feetBefore <= platform.TopBefore && Position.Y >= platform.Bounds.Top
                && Bounds.Right > platform.Bounds.Left
                && Bounds.Left < platform.Bounds.Right)
            {
                Land(platform.Bounds.Top);
                _carrier = platform;
            }
        }
    }
    // [/snippet:Planks]
// [snippet:Body]
}
// [/snippet:Body]
