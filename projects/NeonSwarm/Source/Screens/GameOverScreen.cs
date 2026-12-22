using System;
using System.Globalization;
using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using RenderingLibrary.Graphics;

namespace NeonSwarm;

// [snippet:GameOverScreen]
/// <summary>The final score and the high score table.</summary>
public class GameOverScreen : MenuScreen
{
    private readonly OrthographicCamera _camera;
    private readonly int _score, _wave;
    private readonly bool _recordScore;
    private bool _hasButtons;

    public GameOverScreen(NeonSwarmGame game, int score, int wave,
        bool recordScore = true)
        : base(game, Theme.GlowingText("Game over", Theme.HeadingSize, Palette.Chaser))
    {
        _score = score;
        _wave = wave;
        _recordScore = recordScore;
        _camera = new OrthographicCamera(game.View);
    }

    public override void LoadContent()
    {
        base.LoadContent();
        Column.Y = 230f;

        int place = -1;                       // in the table, 0 for the best
        if (_recordScore)
            place = Game.HighScores.Add(_score, _wave, DateTime.Now);
        if (place >= 0)
            Game.HighScores.Save();
        if (place == 0)
            Game.Sound.Play(Game.Assets.PowerUp);

        string result = string.Create(CultureInfo.InvariantCulture,
            $"You scored {_score:N0} and reached wave {_wave}.");
        Add(Theme.Text(result, Theme.TextSize, Palette.Text));
        Add(place == 0
            ? Theme.Text("A new high score!", Theme.TextSize, Palette.Highlight)
            : Theme.Text("High scores", Theme.TextSize, Palette.TextDim));

        var table = new StackPanel { Spacing = 2 };
        for (int i = 0; i < Game.HighScores.Entries.Count; i++)
            table.AddChild(Row(Game.HighScores.Entries[i],
                i == place ? Palette.Highlight : Palette.Text));
        Add(table.Visual);
    }

    private static StackPanel Row(HighScore entry, Color color)
    {
        CultureInfo invariant = CultureInfo.InvariantCulture;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 24 };
        AddCell(entry.Score.ToString("N0", invariant), 120f, HorizontalAlignment.Right);
        AddCell("wave " + entry.Wave.ToString(invariant), 90f,
            HorizontalAlignment.Left);
        AddCell(entry.Date.ToString("yyyy-MM-dd", invariant), 140f,
            HorizontalAlignment.Left);
        return row;

        void AddCell(string text, float width, HorizontalAlignment alignment)
        {
            TextRuntime cell = Theme.Text(text, Theme.TextSize, color);
            cell.WidthUnits = DimensionUnitType.Absolute;
            cell.Width = width;
            cell.HorizontalAlignment = alignment;
            row.AddChild(cell);
        }
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        // The buttons come a moment later, so that a player who's still firing
        // doesn't press one by accident.
        if (_hasButtons || Time < 0.8f)
            return;
        _hasButtons = true;
        AddButton("Play again", () => ScreenManager.SwitchTo(new PlayScreen(Game)))
            .IsFocused = true;
        AddButton("Title screen", GoBack);
    }

    protected override void GoBack() => ScreenManager.SwitchTo(new TitleScreen(Game));

    public override void Draw(GameTime gameTime)
    {
        // Drift slowly away from the middle of the arena.
        _camera.LookAt(Arena.Bounds.Center.ToVector2() + new Vector2(20f, 12f) * Time);
        Game.View.Reset();
        Game.SpriteBatch.Begin(transformMatrix: _camera.GetViewMatrix());
        Arena.Draw(Game.SpriteBatch, _camera, Time);
        Game.SpriteBatch.End();
        base.Draw(gameTime);
    }
}
// [/snippet:GameOverScreen]
