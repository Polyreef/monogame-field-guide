using System;
using System.Collections.Generic;
using System.Globalization;
using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

// [snippet:ScorePopups]
/// <summary>The points that float up from every enemy the player destroys.</summary>
public class ScorePopups
{
    private const float Lifetime = 0.8f;
    private readonly record struct Popup(string Text, Vector2 Position, int Size,
        float Age);

    private readonly FontSystem _font;
    private readonly List<Popup> _popups = new();

    public ScorePopups(FontSystem font) => _font = font;

    /// <summary>Shows some points. A higher multiplier makes them bigger.</summary>
    public void Add(Vector2 position, int points, int multiplier)
    {
        string text = "+" + points.ToString(CultureInfo.InvariantCulture);
        _popups.Add(new Popup(text, position, SizeFor(multiplier), Age: 0f));
    }

    private static int SizeFor(int multiplier) => 14 + multiplier * 2;

    /// <summary>
    /// Draws all digits in all sizes once, invisibly. FontStashSharp makes a letter
    /// when it's first drawn, and in the middle of a fight that could cost a frame.
    /// </summary>
    public void WarmUp(SpriteBatch batch)
    {
        batch.Begin();
        for (int multiplier = 1; multiplier <= Tuning.MaxMultiplier; multiplier++)
            batch.DrawString(_font.GetFont(SizeFor(multiplier)), "+0123456789",
                Vector2.Zero, Color.Transparent);
        batch.End();
    }

    public void Update(float dt)
    {
        for (int i = _popups.Count - 1; i >= 0; i--)
        {
            Popup popup = _popups[i];
            if (popup.Age + dt > Lifetime)
                _popups.RemoveAt(i);
            else
                _popups[i] = popup with { Age = popup.Age + dt };
        }
    }

    public void Draw(SpriteBatch batch)
    {
        foreach (Popup popup in _popups)
        {
            float t = popup.Age / Lifetime;                    // 0 to 1
            SpriteFontBase font = _font.GetFont(popup.Size);
            Vector2 origin = font.MeasureString(popup.Text) / 2f;
            // Fast at first, then slower, and fading out in the second half.
            Vector2 up = new(0f, -40f * (1f - (1f - t) * (1f - t)));
            Color color = Palette.Highlight * MathF.Min(1f, 2f - 2f * t);
            batch.DrawString(font, popup.Text, popup.Position + up, color,
                origin: origin);
        }
    }
}
// [/snippet:ScorePopups]
