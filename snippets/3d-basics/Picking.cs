using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Basics3D;

// [snippet:MouseRay]
public static class Picking
{
    /// <summary>The ray from the camera through a point on the screen, such
    /// as the mouse position. It starts just in front of the camera, on the
    /// near plane.</summary>
    public static Ray ScreenRay(Point screen, Viewport viewport,
        Matrix view, Matrix projection)
    {
        // Unproject turns a screen position plus a depth (0 = the near plane,
        // 1 = the far plane) back into a position in the world.
        var near = viewport.Unproject(new Vector3(screen.X, screen.Y, 0f),
            projection, view, Matrix.Identity);
        var far = viewport.Unproject(new Vector3(screen.X, screen.Y, 1f),
            projection, view, Matrix.Identity);
        return new Ray(near, Vector3.Normalize(far - near));
    }
    // [/snippet:MouseRay]

    // [snippet:GroundPoint]
    /// <summary>Where a ray meets the ground (Y = 0), or null if it never
    /// does, such as when the mouse points at the sky.</summary>
    public static Vector3? GroundPoint(Ray ray)
    {
        var ground = new Plane(Vector3.Up, 0f);       // every point with Y = 0
        float? distance = ray.Intersects(ground);
        return distance is float d ? ray.Position + ray.Direction * d : null;
    }
    // [/snippet:GroundPoint]
// [snippet:MouseRay]
}
// [/snippet:MouseRay]
