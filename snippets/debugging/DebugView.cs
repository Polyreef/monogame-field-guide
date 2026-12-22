using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace Debugging;

// [snippet:DebugView]
/// <summary>Draws what the game knows but doesn't show: hitboxes, velocities,
/// targets. Any code can add shapes while it updates.</summary>
public class DebugView
{
    public bool Enabled;

    private readonly List<(RectangleF Area, Color Color)> _boxes = new();
    private readonly List<(Vector2 From, Vector2 To, Color Color)> _lines = new();

    public void Box(RectangleF area, Color color) => _boxes.Add((area, color));

    public void Line(Vector2 from, Vector2 to, Color color) =>
        _lines.Add((from, to, color));

    /// <summary>Forgets the shapes. Call it before each update of the game.</summary>
    public void Clear()
    {
        _boxes.Clear();
        _lines.Clear();
    }

    /// <summary>Draws the shapes in world coordinates: pass the matrix that the
    /// game is drawn with.</summary>
    public void Draw(SpriteBatch spriteBatch, Matrix view)
    {
        if (!Enabled)
            return;
        spriteBatch.Begin(transformMatrix: view);
        foreach (var (area, color) in _boxes)
            spriteBatch.DrawRectangle(area, color);
        foreach (var (from, to, color) in _lines)
            spriteBatch.DrawLine(from, to, color);
        spriteBatch.End();
    }
}
// [/snippet:DebugView]
