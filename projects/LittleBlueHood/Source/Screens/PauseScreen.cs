using Microsoft.Xna.Framework.Media;

namespace LittleBlueHood;

// [snippet:PauseScreen]
/// <summary>Over the game, which stops as long as another screen is on top.</summary>
public class PauseScreen : MenuScreen
{
    private readonly int _level;

    public PauseScreen(LittleBlueHoodGame game, int level) : base(game, "Paused", 64) =>
        _level = level;

    public override void LoadContent()
    {
        AddShade();
        base.LoadContent();
        AddButton("Resume", GoBack).IsFocused = true;
        AddButton("Start the level again",
            () => ScreenManager.SwitchTo(new PlayScreen(Game, _level)));
        AddButton("Back to the title",
            () => ScreenManager.SwitchTo(new TitleScreen(Game)));
        MediaPlayer.Pause();
    }

    public override void UnloadContent()
    {
        base.UnloadContent();
        MediaPlayer.Resume();
    }

    protected override void GoBack() => ScreenManager.CloseScreen();
}
// [/snippet:PauseScreen]
