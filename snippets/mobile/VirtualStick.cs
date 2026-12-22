using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

namespace Mobile;

// [snippet:VirtualStick]
/// <summary>An on-screen joystick. A thumb placed anywhere in its area
/// becomes the stick's centre; moving the thumb away from there steers.</summary>
public class VirtualStick
{
    public Rectangle Area;              // where a thumb can start the stick
    public Vector2 RestPosition;        // where it's drawn while unused
    public float Radius = 80f;          // how far the knob can move, in pixels
    public float DeadZone = 0.2f;       // ignore movements smaller than this

    /// <summary>The direction and strength, with a length from 0 to 1.</summary>
    public Vector2 Direction { get; private set; }
    public bool IsActive => _touchId != NoTouch;

    private const int NoTouch = -1;
    private int _touchId = NoTouch;     // the finger that owns the stick
    private Vector2 _center, _knob;

    public VirtualStick(Rectangle area, Vector2 restPosition)
    {
        Area = area;
        RestPosition = restPosition;
    }

    public void Update(TouchCollection touches)
    {
        Direction = Vector2.Zero;
        foreach (TouchLocation touch in touches)
        {
            // A new finger in the area takes the stick, if it's free.
            if (_touchId == NoTouch && touch.State == TouchLocationState.Pressed
                && Area.Contains(touch.Position))
            {
                _touchId = touch.Id;
                _center = touch.Position;
            }
            if (touch.Id != _touchId)
                continue;                   // other fingers belong to buttons

            if (touch.State == TouchLocationState.Released)
                break;                      // let go: give the stick up

            Vector2 offset = touch.Position - _center;
            if (offset.Length() > Radius)
                offset = Vector2.Normalize(offset) * Radius;
            _knob = _center + offset;

            Vector2 direction = offset / Radius;
            Direction = direction.Length() < DeadZone ? Vector2.Zero : direction;
            return;
        }
        _touchId = NoTouch;                 // released, or the finger is gone
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D circle)
    {
        Vector2 center = IsActive ? _center : RestPosition;
        Vector2 knob = IsActive ? _knob : RestPosition;
        float alpha = IsActive ? 0.5f : 0.25f;
        Color baseColor = Color.White * (alpha * 0.5f);
        DrawCircle(spriteBatch, circle, center, Radius * 1.25f, baseColor);
        DrawCircle(spriteBatch, circle, knob, Radius * 0.55f, Color.White * alpha);
    }

    internal static void DrawCircle(SpriteBatch spriteBatch, Texture2D circle,
        Vector2 center, float radius, Color color)
    {
        float scale = radius * 2 / circle.Width;
        Vector2 origin = new Vector2(circle.Width, circle.Height) / 2;
        spriteBatch.Draw(circle, center, null, color, 0f, origin, scale,
            SpriteEffects.None, 0f);
    }

    /// <summary>Makes a white circle with a soft edge, for drawing controls.</summary>
    public static Texture2D CreateCircle(GraphicsDevice device, int size = 128)
    {
        var pixels = new Color[size * size];
        float radius = size / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f),
                    new Vector2(radius));
                float alpha = Math.Clamp(radius - distance, 0f, 1.5f) / 1.5f;
                pixels[y * size + x] = Color.White * alpha;   // premultiplied
            }
        var texture = new Texture2D(device, size, size);
        texture.SetData(pixels);
        return texture;
    }
}
// [/snippet:VirtualStick]
