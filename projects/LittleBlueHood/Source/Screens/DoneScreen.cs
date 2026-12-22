using Microsoft.Xna.Framework;

namespace LittleBlueHood;

// [snippet:DoneScreen]
/// <summary>Over the game, when the hero has reached the door.</summary>
public class DoneScreen : MenuScreen
{
    private readonly int _level;
    private readonly string _result;
    private readonly bool _isBest;

    public DoneScreen(LittleBlueHoodGame game, int level, string result, bool isBest)
        : base(game, level == game.Assets.Levels.Length - 1
            ? "Grandmother is glad to see you" : "Well done!", 64)
    {
        _level = level;
        _result = result;
        _isBest = isBest;
    }

    public override void LoadContent()
    {
        AddShade();
        base.LoadContent();
        Add(Theme.Text(_result, 28, Color.White));
        if (_isBest)
            Add(Theme.Text("Your best time so far!", 28, Theme.Gold));

        if (_level + 1 < Game.Assets.Levels.Length)
            AddButton("Next level", () => Play(_level + 1)).IsFocused = true;
        AddButton("Play this level again", () => Play(_level));
        var title = AddButton("Back to the title", GoBack);
        if (_level + 1 == Game.Assets.Levels.Length)
            title.IsFocused = true;
    }

    private void Play(int level) =>
        ScreenManager.SwitchTo(new PlayScreen(Game, level));

    protected override void GoBack() => ScreenManager.SwitchTo(new TitleScreen(Game));
}
// [/snippet:DoneScreen]
