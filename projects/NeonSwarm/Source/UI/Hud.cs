using System;
using System.Globalization;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using RenderingLibrary.Graphics;

namespace NeonSwarm;

// [snippet:Hud]
/// <summary>The score, multiplier, wave and lives at the top of the screen.</summary>
public class Hud
{
    private readonly TextRuntime _score = Theme.Text("0", Theme.ScoreSize,
        Palette.Text);
    private readonly TextRuntime _multiplier = Theme.Text("x1", Theme.TextSize,
        Palette.Highlight);
    private readonly TextRuntime _wave = Theme.Text("", Theme.TextSize,
        Palette.TextDim);
    private readonly TextRuntime _banner = Theme.GlowingText("", Theme.HeadingSize,
        Palette.Text);
    private readonly SpriteRuntime[] _lives = new SpriteRuntime[Tuning.MaxLives];
    private int _shownScore, _shownMultiplier = 1, _shownWave, _shownLives = -1;

    public Hud(Panel ui, Assets assets)
    {
        Place(ui, _score, Anchor.TopLeft, 24f, 14f);
        Place(ui, _multiplier, Anchor.TopLeft, 24f, 44f);
        Place(ui, _wave, Anchor.Top, 0f, 16f);
        Place(ui, _banner, Anchor.Center, 0f, -140f);

        // A small ship for each life, from right to left.
        for (int i = 0; i < _lives.Length; i++)
        {
            _lives[i] = new SpriteRuntime
            {
                Texture = assets.Ship, Color = Palette.Ship,
                Width = 70f, Height = 70f,             // percent of the texture
                Rotation = 90f,                        // counterclockwise: nose up
            };
            Place(ui, _lives[i], Anchor.TopRight, -36f - 30f * i, 30f);
            // Turn it around its centre, which is then also what X and Y mean.
            _lives[i].XOrigin = HorizontalAlignment.Center;
            _lives[i].YOrigin = VerticalAlignment.Center;
        }
    }

    public void Update(int score, int multiplier, int lives, Waves waves)
    {
        // Only touch what has changed. Everything else costs nothing that way: no new
        // strings and no new layout.
        CultureInfo invariant = CultureInfo.InvariantCulture;
        if (score != _shownScore)
            _score.Text = score.ToString("N0", invariant);
        if (multiplier != _shownMultiplier)
            _multiplier.Text = "x" + multiplier.ToString(invariant);
        if (waves.Number != _shownWave)
            _wave.Text = _banner.Text = "Wave " + waves.Number.ToString(invariant);
        for (int i = 0; i < _lives.Length && lives != _shownLives; i++)
            _lives[i].Visible = i < lives;
        (_shownScore, _shownMultiplier) = (score, multiplier);
        (_shownWave, _shownLives) = (waves.Number, lives);

        // "Wave 3" in the middle of the screen, for a moment.
        _banner.Visible = waves.Banner > 0f;
        if (_banner.Visible)
        {
            float opacity = MathF.Min(1f, waves.Banner);
            _banner.Alpha = (int)(255f * opacity);
            _banner.DropshadowAlpha = (int)(200f * opacity);
        }
    }

    private static void Place(Panel ui, GraphicalUiElement element, Anchor anchor,
        float x, float y)
    {
        ui.AddChild(element);
        element.Anchor(anchor);
        element.X = x;
        element.Y = y;
    }
}
// [/snippet:Hud]
