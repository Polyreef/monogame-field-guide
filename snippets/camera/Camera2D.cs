using System;
using Microsoft.Xna.Framework;

namespace CameraExamples;

// [snippet:Camera2D]
/// <summary>A 2D camera: which part of the world is on screen, and how big.</summary>
public class Camera2D
{
    /// <summary>The world position at the centre of the screen.</summary>
    public Vector2 Position;

    /// <summary>2 = everything twice as big. Always greater than zero.</summary>
    public float Zoom = 1f;

    /// <summary>In radians. The world appears to turn the other way.</summary>
    public float Rotation;

    /// <summary>
    /// An extra offset in world units, for effects such as screen shake.
    /// </summary>
    public Vector2 Offset;

    /// <summary>
    /// Round to whole screen pixels, so pixel art doesn't shimmer while scrolling.
    /// </summary>
    public bool PixelSnap = true;

    /// <summary>The size of the area the camera draws into, in pixels.</summary>
    public Vector2 ViewSize;

    public Camera2D(int viewWidth, int viewHeight) =>
        ViewSize = new Vector2(viewWidth, viewHeight);

    /// <summary>Pass this to SpriteBatch.Begin(transformMatrix: ...).</summary>
    public Matrix Transform => GetTransform(1f);

    /// <summary>
    /// A transform for a parallax layer: 0 = fixed to the screen, 1 = moves with the
    /// world.
    /// </summary>
    public Matrix GetTransform(float parallax)
    {
        Vector2 position = (Position + Offset) * parallax;
        if (PixelSnap)
            position = new Vector2(MathF.Round(position.X * Zoom),
                MathF.Round(position.Y * Zoom)) / Zoom;

        // 1. camera to the origin
        return Matrix.CreateTranslation(-position.X, -position.Y, 0f) *
               // 2. turn the world
               Matrix.CreateRotationZ(-Rotation) *
               Matrix.CreateScale(Zoom, Zoom, 1f) *                        // 3. zoom
               // 4. origin to screen centre
               Matrix.CreateTranslation(ViewSize.X / 2f, ViewSize.Y / 2f, 0f);
    }

    public Vector2 WorldToScreen(Vector2 world) => Vector2.Transform(world, Transform);

    public Vector2 ScreenToWorld(Vector2 screen) =>
        Vector2.Transform(screen, Matrix.Invert(Transform));

    /// <summary>
    /// The part of the world that's on screen (bigger than the screen when rotated).
    /// </summary>
    public Rectangle VisibleArea
    {
        get
        {
            Matrix inverse = Matrix.Invert(Transform);
            Vector2 a = Vector2.Transform(Vector2.Zero, inverse);
            Vector2 b = Vector2.Transform(new Vector2(ViewSize.X, 0), inverse);
            Vector2 c = Vector2.Transform(new Vector2(0, ViewSize.Y), inverse);
            Vector2 d = Vector2.Transform(ViewSize, inverse);
            Vector2 min = Vector2.Min(Vector2.Min(a, b), Vector2.Min(c, d));
            Vector2 max = Vector2.Max(Vector2.Max(a, b), Vector2.Max(c, d));
            return new Rectangle((int)MathF.Floor(min.X), (int)MathF.Floor(min.Y),
                (int)MathF.Ceiling(max.X - min.X), (int)MathF.Ceiling(max.Y - min.Y));
        }
    }
    // [/snippet:Camera2D]

    // [snippet:Follow]
    /// <summary>
    /// Glides towards the target. Higher sharpness = tighter. Same feel at any frame rate.
    /// </summary>
    public void Follow(Vector2 target, float dt, float sharpness = 8f)
    {
        Position = Vector2.Lerp(Position, target, 1f - MathF.Exp(-sharpness * dt));
    }

    /// <summary>
    /// Only moves when the target leaves a box around the centre of the screen.
    /// </summary>
    public void FollowDeadZone(Vector2 target, Vector2 deadZoneSize)
    {
        Vector2 half = deadZoneSize / 2f;
        Vector2 offset = target - Position;

        if (offset.X > half.X) Position.X += offset.X - half.X;
        else if (offset.X < -half.X) Position.X += offset.X + half.X;

        if (offset.Y > half.Y) Position.Y += offset.Y - half.Y;
        else if (offset.Y < -half.Y) Position.Y += offset.Y + half.Y;
    }
    // [/snippet:Follow]

    // [snippet:Clamp]
    /// <summary>
    /// Keeps the view inside the world. A world smaller than the view is centred.
    /// </summary>
    public void ClampTo(Rectangle world)
    {
        Vector2 halfView = ViewSize / (2f * Zoom);

        Position.X = world.Width <= halfView.X * 2f
            ? world.Center.X
            : MathHelper.Clamp(Position.X, world.Left + halfView.X,
                world.Right - halfView.X);

        Position.Y = world.Height <= halfView.Y * 2f
            ? world.Center.Y
            : MathHelper.Clamp(Position.Y, world.Top + halfView.Y,
                world.Bottom - halfView.Y);
    }
    // [/snippet:Clamp]

    // [snippet:ZoomAt]
    /// <summary>
    /// Zooms while keeping the world point under screenPoint (e.g. the mouse) in place.
    /// </summary>
    public void ZoomAt(Vector2 screenPoint, float newZoom)
    {
        Vector2 before = ScreenToWorld(screenPoint);
        Zoom = newZoom;
        Vector2 after = ScreenToWorld(screenPoint);
        Position += before - after;
    }
    // [/snippet:ZoomAt]
}
