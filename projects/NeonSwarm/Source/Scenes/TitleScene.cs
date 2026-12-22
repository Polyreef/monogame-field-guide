using System;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

// [snippet:TitleScene]
/// <summary>The title screen, over a slowly drifting view of the arena.</summary>
public class TitleScene : Scene
{
    private readonly NeonSwarmGame _game;
    private readonly Camera2D _camera = new(Tuning.ScreenWidth, Tuning.ScreenHeight);
    private string _bestText = "";
    private float _time;

    public TitleScene(NeonSwarmGame game) => _game = game;

    public override void LoadContent()
    {
        _game.Sound.PlayMusic(_game.Assets.Music);
        int best = _game.HighScores.Best;
        if (best > 0)
            _bestText = "Best " + best.ToString("N0", CultureInfo.InvariantCulture);
    }

    public override void Update(GameTime gameTime)
    {
        _time += (float)gameTime.ElapsedGameTime.TotalSeconds;
        // Drift slowly around the middle of the arena.
        _camera.Position = Arena.Bounds.Center.ToVector2() + new Vector2(
            MathF.Cos(_time * 0.15f) * 300f, MathF.Sin(_time * 0.11f) * 200f);

        if (MenuInput.Confirm)
        {
            _game.Sound.Play(_game.Assets.Select);
            Scenes.Change(new PlayScene(_game));
        }
        else if (MenuInput.Back)
        {
            Game.Exit();
        }
    }

    public override void Draw(GameTime gameTime, SpriteBatch batch)
    {
        GraphicsDevice.Clear(Color.Black);
        batch.Begin(transformMatrix: _camera.Transform,
            samplerState: SamplerState.LinearClamp);
        Arena.Draw(batch, _game.Assets.Pixel, _camera.VisibleArea, _time);
        batch.End();

        SpriteFont hud = _game.Assets.Hud;
        float middle = Tuning.ScreenWidth / 2f;
        batch.Begin(samplerState: SamplerState.PointClamp);
        Neon.DrawGlowingText(batch, _game.Assets.Title, "Neon Swarm",
            new Vector2(middle, 210f), Palette.Ship, scale: 2f);
        // Blinks once a second: slow enough to be comfortable to look at.
        if (_time % 1f < 0.6f)
            Neon.DrawCentered(batch, hud, "Press Enter or A to play",
                new Vector2(middle, 400f), Palette.Highlight);
        Neon.DrawCentered(batch, hud, _bestText, new Vector2(middle, 450f),
            Palette.Text);
        Neon.DrawCentered(batch, hud, "Move: WASD or left stick     "
            + "Aim and fire: mouse or right stick", new Vector2(middle, 590f),
            Palette.TextDim);
        Neon.DrawCentered(batch, hud, "Pause: Esc or Start     Fullscreen: F11     "
            + "Quit: Esc", new Vector2(middle, 625f), Palette.TextDim);
        batch.End();
    }
}
// [/snippet:TitleScene]
