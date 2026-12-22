using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace LittleBlueHood;

// [snippet:Platform]
/// <summary>A platform that goes back and forth between two places.</summary>
public class Platform
{
    private readonly Texture2D _texture;
    private readonly Vector2 _start, _way;
    private readonly float _seconds;          // for one way
    private float _time;

    public Platform(Texture2D texture, Vector2 start, Vector2 way, float seconds)
    {
        _texture = texture;
        _start = start;
        _way = way;
        _seconds = seconds;
        Bounds = new RectangleF(start.X, start.Y, texture.Width, texture.Height);
        TopBefore = Bounds.Top;
    }

    public RectangleF Bounds { get; private set; }
    public float TopBefore { get; private set; }

    /// <summary>How far it has moved in this frame.</summary>
    public Vector2 Step { get; private set; }

    public void Update(float dt)
    {
        // The cosine makes it slow down before it turns around. Whole pixels, because
        // that's how it's drawn, and then whoever stands on it doesn't shiver.
        _time += dt;
        float share = (1f - MathF.Cos(_time / _seconds * MathF.PI)) / 2f;
        Vector2 position = Vector2.Round(_start + _way * share);

        Step = position - Bounds.Position;
        TopBefore = Bounds.Top;
        Bounds = new RectangleF(position, Bounds.Size);
    }

    public void Draw(SpriteBatch batch) =>
        batch.Draw(_texture, Bounds.Position, Color.White);
}
// [/snippet:Platform]
