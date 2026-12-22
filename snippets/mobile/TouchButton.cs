using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

namespace Mobile;

// [snippet:TouchButton]
/// <summary>A round on-screen button that any finger can press.</summary>
public class TouchButton
{
    public Vector2 Center;
    public float Radius;
    public string Label;

    public bool IsDown { get; private set; }
    public bool WasPressed { get; private set; }    // went down this frame

    public TouchButton(Vector2 center, float radius, string label)
    {
        Center = center;
        Radius = radius;
        Label = label;
    }

    public void Update(TouchCollection touches)
    {
        // Fingers are imprecise: accept touches a little outside the circle.
        float reach = Radius * 1.25f;
        bool down = false;
        foreach (TouchLocation touch in touches)
        {
            if (touch.State != TouchLocationState.Released
                && Vector2.DistanceSquared(touch.Position, Center) <= reach * reach)
                down = true;
        }
        WasPressed = down && !IsDown;
        IsDown = down;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D circle, SpriteFont font)
    {
        float alpha = IsDown ? 0.6f : 0.3f;
        Color color = Color.White * alpha;
        VirtualStick.DrawCircle(spriteBatch, circle, Center, Radius, color);
        Vector2 size = font.MeasureString(Label);
        spriteBatch.DrawString(font, Label, Center - size / 2, Color.White * 0.9f);
    }
}
// [/snippet:TouchButton]
