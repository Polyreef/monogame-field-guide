namespace NeonSwarm;

// A placeholder: part 2 replaces this file.
public class PlayScreen : MenuScreen
{
    public PlayScreen(NeonSwarmGame game)
        : base(game, Theme.GlowingText("Coming in part 2", Theme.HeadingSize,
            Palette.Text)) { }

    // Escape opens the pause menu, so that you can try it.
    protected override void GoBack() => ScreenManager.ShowScreen(new PauseScreen(Game));
}
