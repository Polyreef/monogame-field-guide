// [snippet:Follow]
using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;

/// <summary>Ways to follow a target, added to MonoGame.Extended's camera.</summary>
public static class CameraExtensions
{
    /// <summary>
    /// Glides towards a world position, equally fast at every frame rate.
    /// </summary>
    public static void Follow(this OrthographicCamera camera, Vector2 target,
        float dt, float sharpness = 6f)
    {
        float share = 1f - MathF.Exp(-sharpness * dt);
        camera.LookAt(Vector2.Lerp(camera.Center, target, share));
    }

    /// <summary>
    /// Moves only when the target leaves a box in the middle of the view.
    /// </summary>
    public static void FollowDeadZone(this OrthographicCamera camera, Vector2 target,
        Vector2 boxSize)
    {
        Vector2 offset = target - camera.Center;
        Vector2 inside = Vector2.Clamp(offset, -boxSize / 2f, boxSize / 2f);
        camera.LookAt(camera.Center + offset - inside);
    }
    // [/snippet:Follow]

    // [snippet:Shake]
    /// <summary>
    /// The view matrix, shaken: moved by an offset, in units of the view, and turned by
    /// an angle, in radians, around the middle of the screen. Both come after the
    /// camera's own work, so they look the same at any zoom and in any window.
    /// </summary>
    public static Matrix GetShakenViewMatrix(this OrthographicCamera camera,
        ViewportAdapter viewport, Vector2 offset, float angle = 0f)
    {
        var center = new Vector2(viewport.ViewportWidth, viewport.ViewportHeight) / 2f;
        offset *= viewport.ViewportWidth / (float)viewport.VirtualWidth;
        return camera.GetViewMatrix()
            * Matrix.CreateTranslation(-center.X, -center.Y, 0f)
            * Matrix.CreateRotationZ(angle)
            * Matrix.CreateTranslation(center.X + offset.X, center.Y + offset.Y, 0f);
    }
    // [/snippet:Shake]
// [snippet:Follow]
}
// [/snippet:Follow]
