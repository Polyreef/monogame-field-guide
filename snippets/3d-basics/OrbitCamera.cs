using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Basics3D;

// [snippet:OrbitCamera]
/// <summary>A camera that circles around a point, like in a strategy game
/// or a 3D modelling program.</summary>
public class OrbitCamera
{
    public Vector3 Target = Vector3.Zero;     // the point it looks at
    public float Yaw;                         // how far it has circled, in radians
    public float Pitch = 0.5f;                // how far it looks down, in radians
    public float Distance = 12f;              // from the target, in world units
    public float FieldOfView = MathHelper.PiOver4;      // 45 degrees, top to bottom
    public float NearPlane = 0.1f, FarPlane = 200f;     // what is drawn: from, to

    public Vector3 Position
    {
        get
        {
            // Start in front of the target (+Z points out of the screen),
            // tilt up by Pitch, then circle around by Yaw.
            var offset = Vector3.Transform(new Vector3(0, 0, Distance),
                Matrix.CreateRotationX(-Pitch) * Matrix.CreateRotationY(Yaw));
            return Target + offset;
        }
    }

    public Matrix View => Matrix.CreateLookAt(Position, Target, Vector3.Up);

    public Matrix GetProjection(Viewport viewport) =>
        Matrix.CreatePerspectiveFieldOfView(
            FieldOfView, viewport.AspectRatio, NearPlane, FarPlane);

    public void Update(float deltaTime, KeyboardState keys,
        MouseState mouse, MouseState previousMouse)
    {
        // Drag with the right mouse button, or use the arrow keys, to turn.
        if (mouse.RightButton == ButtonState.Pressed)
        {
            Yaw -= (mouse.X - previousMouse.X) * 0.01f;
            Pitch += (mouse.Y - previousMouse.Y) * 0.01f;
        }
        if (keys.IsKeyDown(Keys.Left)) Yaw -= 1.5f * deltaTime;
        if (keys.IsKeyDown(Keys.Right)) Yaw += 1.5f * deltaTime;
        if (keys.IsKeyDown(Keys.Up)) Pitch += 1f * deltaTime;
        if (keys.IsKeyDown(Keys.Down)) Pitch -= 1f * deltaTime;
        // Never look straight down or up: CreateLookAt needs Up to differ
        // from the viewing direction.
        Pitch = MathHelper.Clamp(Pitch, -1.4f, 1.4f);

        // The mouse wheel zooms: each notch (120 units) moves 10% closer or away.
        int wheel = mouse.ScrollWheelValue - previousMouse.ScrollWheelValue;
        Distance = MathHelper.Clamp(Distance * MathF.Pow(0.9f, wheel / 120f), 3f, 60f);
    }
}
// [/snippet:OrbitCamera]
