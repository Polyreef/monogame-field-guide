using System;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Tilemaps;
using Button = Gum.Forms.Controls.Button;

namespace LittleBlueHood;

// [snippet:TitleScreen]
/// <summary>The title and the levels, in front of a slow trip through the first.</summary>
public class TitleScreen : MenuScreen
{
    private readonly Level _level;
    private readonly LevelView _view;

    public TitleScreen(LittleBlueHoodGame game) : base(game, "Little Blue Hood", 92)
    {
        _level = new Level(game.Assets.Levels[0], game.Assets);
        _view = new LevelView(game, _level);
    }

    public override void LoadContent()
    {
        base.LoadContent();
        for (int i = 0; i < Game.Assets.Levels.Length; i++)
        {
            int number = i;                   // each button remembers its own number
            Button button = AddButton(Describe(i),
                () => ScreenManager.SwitchTo(new PlayScreen(Game, number)));
            button.IsEnabled = Game.Progress.IsOpen(i);
            if (button.IsEnabled)
                button.IsFocused = true;      // the last one that's open keeps it
        }
        AddButton("Quit", GoBack);

        TextRuntime help = Theme.Text("Run with the arrow keys, A and D or the stick. "
            + "Jump with Space, W or A on the gamepad.", 20, Color.White);
        Ui.AddChild(help);
        help.Anchor(Anchor.Bottom);
        help.Y = -24f;
    }

    public override void UnloadContent()
    {
        base.UnloadContent();
        _view.Dispose();
    }

    /// <summary>The level's name, and under it what the player has done.</summary>
    private string Describe(int number)
    {
        Tilemap map = Game.Assets.Levels[number];
        LevelResult best = Game.Progress.ResultOf(number);
        string title = map.Properties.GetString("Title");
        if (best != null)
            return $"{title}\n{Hud.Format(best.Time)}, {best.Coins} coins";
        return Game.Progress.IsOpen(number) ? title : $"{title}\n(closed)";
    }

    protected override void GoBack() => Game.Exit();

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        _level.Update(gameTime.GetElapsedSeconds(), default);     // slimes walk about
        _view.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        // From one end of the level to the other and back, in two minutes.
        float share = (1f - MathF.Cos(_level.Time * MathHelper.TwoPi / 120f)) / 2f;
        Rectangle world = _level.Map.WorldBounds;
        _view.LookAt(new Vector2(world.Width * share, world.Height));
        _view.Draw(effects: null);
        base.Draw(gameTime);                  // the buttons, on top
    }
}
// [/snippet:TitleScreen]
