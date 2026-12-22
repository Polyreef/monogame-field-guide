using System;
using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace UI;

// [snippet:Hud]
public class Hud
{
    private readonly Panel _panel = new();
    private readonly SpriteRuntime[] _hearts = new SpriteRuntime[3];
    private readonly Label _score = new();
    private readonly RectangleRuntime _health = Bar(new Color(255, 99, 71));
    private readonly RectangleRuntime _trail = Bar(new Color(255, 236, 190));
    private int _shownScore = -1;

    public Hud(Texture2D heart)
    {
        _panel.AddToRoot();
        _panel.Dock(Dock.Fill);                     // as big as the screen

        // Lives: a row of hearts in the top-left corner.
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        _panel.AddChild(row);
        row.Anchor(Anchor.TopLeft);
        row.X = row.Y = 16;                         // away from the edges
        for (int i = 0; i < _hearts.Length; i++)
        {
            _hearts[i] = new SpriteRuntime { Texture = heart };
            _hearts[i].Width = _hearts[i].Height = 300;     // percent of the texture
            row.AddChild(_hearts[i]);
        }

        // Score: anchored by its right edge, so it grows to the left.
        _panel.AddChild(_score);
        _score.Anchor(Anchor.TopRight);
        _score.X = -16;
        _score.Y = 16;

        // Health bar: a dark box with two bars in it, bottom centre.
        RectangleRuntime box = Rectangle(new Color(20, 24, 46));
        box.Width = 400;
        box.Height = 24;
        _panel.AddChild(box);
        box.Anchor(Anchor.Bottom);
        box.Y = -16;
        box.Children.Add(_trail);                   // drawn first, so it's behind
        box.Children.Add(_health);
    }

    public void Update(int lives, int score, float health, float dt)
    {
        for (int i = 0; i < _hearts.Length; i++)
            _hearts[i].Color = i < lives ? Color.White : new Color(50, 55, 80);

        if (score != _shownScore)                   // a new string only when needed
        {
            _shownScore = score;
            _score.Text = $"Score {score}";
        }

        // The light bar follows slowly, and shows how much was just lost.
        _health.Width = health * 100f;
        _trail.Width = Math.Max(_health.Width, _trail.Width - 40f * dt);
    }

    public void Remove() => _panel.RemoveFromRoot();

    private static RectangleRuntime Rectangle(Color color) =>
        new RectangleRuntime { IsFilled = true, FillColor = color, StrokeWidth = 0 };

    private static RectangleRuntime Bar(Color color)
    {
        RectangleRuntime bar = Rectangle(color);
        bar.Dock(Dock.Left);                        // as high as the box
        bar.Width = 100f;                           // and as wide, in percent
        bar.WidthUnits = DimensionUnitType.PercentageOfParent;
        return bar;
    }
}
// [/snippet:Hud]
