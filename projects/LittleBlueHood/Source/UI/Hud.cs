using System;
using System.Globalization;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;

namespace LittleBlueHood;

// [snippet:Hud]
/// <summary>The coins, the clock, and at the start, the level's name.</summary>
public class Hud
{
    private readonly TextRuntime _coins = Theme.Text("", 30, Theme.Gold, bold: true);
    private readonly TextRuntime _time = Theme.Text("", 30, Color.White, bold: true);
    private readonly TextRuntime _title;
    private int _shownCoins = -1, _shownTenths = -1;

    public Hud(Panel ui, Level level)
    {
        Place(ui, _coins, Anchor.TopLeft, 24f, 14f);
        Place(ui, _time, Anchor.TopRight, -24f, 14f);
        _title = Theme.Text(level.Map.Properties.GetString("Title"), 56, Color.White,
            bold: true);
        Place(ui, _title, Anchor.Top, 0f, 110f);
    }

    public void Update(Level level)
    {
        // A new text only when it's a different one.
        if (level.CoinsFound != _shownCoins)
        {
            _shownCoins = level.CoinsFound;
            _coins.Text = $"{_shownCoins} of {level.CoinCount} coins";
        }
        int tenths = (int)(level.Time * 10f);
        if (tenths != _shownTenths)
        {
            _shownTenths = tenths;
            _time.Text = Format(level.Time);
        }
        if (_title.Visible && level.Time > 2f)
            _title.Visible = false;
    }

    /// <summary>Seconds as minutes, seconds and tenths: 1:07.3</summary>
    public static string Format(float seconds) => TimeSpan.FromSeconds(seconds)
        .ToString(@"m\:ss\.f", CultureInfo.InvariantCulture);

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
