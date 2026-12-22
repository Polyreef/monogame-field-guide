using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace NeonSwarm;

// [snippet:PauseScene]
/// <summary>
/// Drawn over the game, which stops updating while this is on top of it.
/// </summary>
public class PauseScene : Scene
{
    private readonly NeonSwarmGame _game;

    public PauseScene(NeonSwarmGame game) => _game = game;

    public override bool IsOverlay => true;

    public override void LoadContent() => MediaPlayer.Pause();

    public override void Update(GameTime gameTime)
    {
        if (!Game.IsActive)
            return;                           // stay paused while in the background
        if (MenuInput.Confirm || Input.WasPressed(Keys.Escape)
            || Input.WasPressed(Keys.P))
        {
            _game.Sound.Play(_game.Assets.Click);
            MediaPlayer.Resume();
            Scenes.Pop();
        }
        else if (Input.WasPressed(Keys.Q) || Input.WasPressed(Buttons.Back))
        {
            MediaPlayer.Stop();
            Scenes.Change(new TitleScene(_game));
        }
    }

    public override void Draw(GameTime gameTime, SpriteBatch batch)
    {
        float middle = Tuning.ScreenWidth / 2f;
        batch.Begin(samplerState: SamplerState.PointClamp);
        var screen = new Rectangle(0, 0, Tuning.ScreenWidth, Tuning.ScreenHeight);
        batch.Draw(_game.Assets.Pixel, screen, Color.Black * 0.6f);
        Neon.DrawGlowingText(batch, _game.Assets.Title, "Paused",
            new Vector2(middle, 300f), Palette.Text);
        Neon.DrawCentered(batch, _game.Assets.Hud,
            "Esc or Start: resume     Q or Back: quit to the title",
            new Vector2(middle, 380f), Palette.TextDim);
        batch.End();
    }
}
// [/snippet:PauseScene]
