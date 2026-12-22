using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;

namespace NeonSwarm;

// [snippet:PauseScreen]
/// <summary>
/// Appears over the game, which stops as long as another screen is on top of it.
/// </summary>
public class PauseScreen : MenuScreen
{
    public PauseScreen(NeonSwarmGame game)
        : base(game, Theme.GlowingText("Paused", Theme.HeadingSize, Palette.Text)) { }

    public override void LoadContent()
    {
        AddShade();
        base.LoadContent();
        AddButton("Resume", GoBack).IsFocused = true;
        AddButton("Options", () => ScreenManager.ShowScreen(new OptionsScreen(Game)));
        AddButton("Quit to the title", () =>
        {
            MediaPlayer.Stop();
            ScreenManager.SwitchTo(new TitleScreen(Game));
        });
        MediaPlayer.Pause();
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        // The gamepad's Start button opened this menu, so it closes it too.
        if (IsActive && Game.Controls[GameAction.Pause].Pressed())
            GoBack();
    }

    protected override void GoBack()
    {
        MediaPlayer.Resume();
        ScreenManager.CloseScreen();
    }
}
// [/snippet:PauseScreen]
