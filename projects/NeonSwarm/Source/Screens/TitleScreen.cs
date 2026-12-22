using System;
using System.Globalization;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace NeonSwarm;

// [snippet:TitleScreen]
/// <summary>The title, over a slowly drifting view of the arena.</summary>
public class TitleScreen : MenuScreen
{
    private readonly OrthographicCamera _camera;

    public TitleScreen(NeonSwarmGame game)
        : base(game, Theme.GlowingText("Neon Swarm", 96, Palette.Ship))
    {
        _camera = new OrthographicCamera(game.View);
        DrawWhenInactive = true;              // the arena stays behind the options
    }

    public override void LoadContent()
    {
        base.LoadContent();
        AddButton("Play", () => ScreenManager.SwitchTo(new PlayScreen(Game)))
            .IsFocused = true;                // where keyboard and gamepad start
        AddButton("Options", () => ScreenManager.ShowScreen(new OptionsScreen(Game)));
        AddButton("Quit", GoBack);

        string best = Game.HighScores.Best.ToString("N0", CultureInfo.InvariantCulture);
        if (Game.HighScores.Best > 0)
            AddLine("Best score: " + best, Palette.Highlight, y: 510f);
        AddLine("Move with WASD or the left stick. Aim and fire with the mouse or "
            + "the right stick.", Palette.TextDim, y: 610f);

        Game.Sound.PlayMusic(Game.Assets.Music);
    }

    private void AddLine(string text, Color color, float y)
    {
        TextRuntime line = Theme.Text(text, Theme.TextSize, color);
        Ui.AddChild(line);
        line.Anchor(Anchor.Top);
        line.Y = y;
    }

    protected override void GoBack() => Game.Exit();

    public override void Draw(GameTime gameTime)
    {
        // Drift slowly around the middle of the arena.
        float time = (float)gameTime.TotalGameTime.TotalSeconds;
        _camera.LookAt(Arena.Bounds.Center.ToVector2() + new Vector2(
            MathF.Cos(time * 0.15f) * 300f, MathF.Sin(time * 0.11f) * 200f));

        Game.View.Reset();
        Game.SpriteBatch.Begin(transformMatrix: _camera.GetViewMatrix());
        Arena.Draw(Game.SpriteBatch, _camera, time);
        Game.SpriteBatch.End();
        base.Draw(gameTime);                  // the controls, on top
    }
}
// [/snippet:TitleScreen]
