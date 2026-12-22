// A short example from the camera chapter, compiled inside a method.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CameraExamples;

public static class MouseToWorldExample
{
    public static Vector2 UnderMouse(Camera2D camera)
    {
        // [snippet:MouseToWorld]
        Vector2 mouseWorld = camera.ScreenToWorld(Mouse.GetState().Position.ToVector2());
        // [/snippet:MouseToWorld]
        return mouseWorld;
    }
}
