using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Screens;

namespace LittleBlueHood;

// [snippet:PlayScreen]
/// <summary>The game, with nothing around it: part 2 has the finished one.</summary>
public class PlayScreen : GameScreen
{
    private readonly Level _level;
    private readonly LevelView _view;
    private Vector2 _focus;                   // where the camera looks
    private float _respawnTimer;

    public PlayScreen(LittleBlueHoodGame game, int number) : base(game)
    {
        _level = new Level(game.Assets.Levels[number], game.Assets);
        _view = new LevelView(game, _level);
        _focus = _level.Hero.Body.Position;

        _level.HeroDied += _ => _respawnTimer = 0.9f;
        _level.Finished += () => ScreenManager.ReplaceScreen(
            new PlayScreen(game, (number + 1) % game.Assets.Levels.Length));
    }

    public override void Update(GameTime gameTime)
    {
        if (Controls.Pause.Pressed())
            Game.Exit();

        float dt = gameTime.GetElapsedSeconds();
        _view.Update(gameTime);
        _level.Update(dt, new HeroInput(Controls.Movement(), Controls.Jump.Pressed(),
            Controls.Jump.Held()));

        if (!_level.Hero.IsAlive)
        {
            _respawnTimer -= dt;
            if (_respawnTimer <= 0f)
                _level.Respawn();
        }
        MoveCamera(dt);
    }

    public override void Draw(GameTime gameTime)
    {
        _focus = _view.LookAt(_focus);
        _view.Draw(effects: null);
    }
    // [/snippet:PlayScreen]

    // [snippet:MoveCamera]
    // The same as in the finished game: checkpoint.txt copies it from there.
    private void MoveCamera(float dt) { }
    // [/snippet:MoveCamera]
// [snippet:PlayScreen]
}
// [/snippet:PlayScreen]
