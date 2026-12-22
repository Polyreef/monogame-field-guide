using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

// [snippet:GameOverScene]
/// <summary>The final score and the high score table.</summary>
public class GameOverScene : Scene
{
    private readonly NeonSwarmGame _game;
    private readonly Camera2D _camera = new(Tuning.ScreenWidth, Tuning.ScreenHeight);
    private readonly int _score, _wave;
    private readonly bool _recordScore;
    private int _place = -1;                  // the score's place in the table, or -1
    private string _summary;
    private float _time;

    public GameOverScene(NeonSwarmGame game, int score, int wave,
        bool recordScore = true)
    {
        _game = game;
        _score = score;
        _wave = wave;
        _recordScore = recordScore;
    }

    public override void LoadContent()
    {
        if (_recordScore)
            _place = _game.HighScores.Add(_score, _wave, System.DateTime.Now);
        if (_place >= 0)
            _game.HighScores.Save();
        if (_place == 0)
            _game.Sound.Play(_game.Assets.PowerUp);
        _summary = string.Create(CultureInfo.InvariantCulture,
            $"You scored {_score:N0} and reached wave {_wave}");
    }

    public override void Update(GameTime gameTime)
    {
        _time += (float)gameTime.ElapsedGameTime.TotalSeconds;
        _camera.Position = Arena.Bounds.Center.ToVector2()
            + new Vector2(_time * 20f, _time * 12f);       // drift slowly
        if (_time < 0.8f)
            return;                           // ignore buttons still held from playing
        if (MenuInput.Confirm)
        {
            _game.Sound.Play(_game.Assets.Select);
            Scenes.Change(new PlayScene(_game));
        }
        else if (MenuInput.Back)
        {
            Scenes.Change(new TitleScene(_game));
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
        Neon.DrawGlowingText(batch, _game.Assets.Title, "Game over",
            new Vector2(middle, 120f), Palette.Chaser);
        Neon.DrawCentered(batch, hud, _summary, new Vector2(middle, 200f),
            Palette.Text);
        if (_place == 0)
            Neon.DrawCentered(batch, hud, "A new high score!",
                new Vector2(middle, 236f), Palette.Highlight);

        // The table in three columns. The font isn't monospaced, so the scores
        // are right-aligned by measuring them.
        Neon.DrawCentered(batch, hud, "High scores", new Vector2(middle, 310f),
            Palette.TextDim);
        var entries = _game.HighScores.Entries;
        for (int i = 0; i < entries.Count; i++)
        {
            float y = 345f + i * 34f;
            Color color = i == _place ? Palette.Highlight : Palette.Text;
            HighScore entry = entries[i];
            CultureInfo invariant = CultureInfo.InvariantCulture;
            string score = entry.Score.ToString("N0", invariant);
            batch.DrawString(hud, score,
                new Vector2(middle - 40f - hud.MeasureString(score).X, y), color);
            batch.DrawString(hud, "wave " + entry.Wave.ToString(invariant),
                new Vector2(middle, y), color);
            batch.DrawString(hud, entry.Date.ToString("yyyy-MM-dd", invariant),
                new Vector2(middle + 120f, y), color);
        }

        if (_time >= 0.8f)
            Neon.DrawCentered(batch, hud, "Enter or A: play again     Esc or B: title",
                new Vector2(middle, 620f), Palette.TextDim);
        batch.End();
    }
}
// [/snippet:GameOverScene]
