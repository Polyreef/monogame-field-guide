using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Debugging;

// [snippet:DebugView]
/// <summary>Draws what the game knows but doesn't show: hitboxes, velocities,
/// targets. Any code can add shapes while it updates; they are drawn and
/// forgotten once per frame.</summary>
public class DebugView
{
    public bool Enabled;

    private readonly Texture2D _pixel;
    private readonly List<(Rectangle Area, Color Color)> _boxes = new();
    private readonly List<(Vector2 From, Vector2 To, Color Color)> _lines = new();

    public DebugView(GraphicsDevice device)
    {
        _pixel = new Texture2D(device, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    public void Box(Rectangle area, Color color)
    {
        if (Enabled)
            _boxes.Add((area, color));
    }

    public void Line(Vector2 from, Vector2 to, Color color)
    {
        if (Enabled)
            _lines.Add((from, to, color));
    }

    /// <summary>Draws everything added since the last call, in world
    /// coordinates: pass the same camera matrix the game uses.</summary>
    public void Draw(SpriteBatch spriteBatch, Matrix camera)
    {
        if (Enabled)
        {
            spriteBatch.Begin(transformMatrix: camera);
            foreach (var (area, color) in _boxes)
                spriteBatch.DrawRectangle(_pixel, area, color);
            foreach (var (from, to, color) in _lines)
                spriteBatch.DrawLine(_pixel, from, to, color);
            spriteBatch.End();
        }
        _boxes.Clear();
        _lines.Clear();
    }
}
// [/snippet:DebugView]
