using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace LittleBlueHood;

// [snippet:Fields]
/// <summary>The game: input, camera, sounds and effects around a level.</summary>
public class PlayScreen : UiScreen
{
    private readonly int _number;
    private readonly Level _level;
    private readonly LevelView _view;
    private readonly Effects _effects;
    private readonly ScreenShake _shake = new() { MaxOffset = 6f, Recovery = 2.5f };
    private Hud _hud;

    private Vector2 _focus;                   // where the camera looks
    private bool _jumpPressed;
    private float _freeze, _respawnTimer;
    // [/snippet:Fields]

    // [snippet:Setup]
    public PlayScreen(LittleBlueHoodGame game, int number) : base(game)
    {
        DrawWhenInactive = true;              // stays visible behind the menus
        _number = number;
        _level = new Level(game.Assets.Levels[number], game.Assets);
        _view = new LevelView(game, _level);
        _effects = new Effects(game.Assets);
        _focus = _level.Hero.Body.Position;
        React();
    }

    private new LittleBlueHoodGame Game => (LittleBlueHoodGame)base.Game;

    public override void LoadContent()
    {
        base.LoadContent();
        _hud = new Hud(Ui, _level);
    }

    public override void UnloadContent()
    {
        base.UnloadContent();
        _view.Dispose();
        _effects.Dispose();
    }

    public override void OnActivated()
    {
        base.OnActivated();
        Game.IsMouseVisible = false;
    }
    // [/snippet:Setup]

    // [snippet:React]
    /// <summary>Adds sounds and effects to everything that happens in the level.</summary>
    private void React()
    {
        Assets assets = Game.Assets;
        SoundManager sound = Game.Sound;
        _level.Hero.Jumped += feet =>
        {
            sound.Play(assets.Jump, volume: 0.35f);
            _effects.Dust(feet);
        };
        _level.Hero.Landed += feet => _effects.Dust(feet);
        _level.CoinTaken += coin =>
        {
            sound.Play(assets.CoinSound, volume: 0.5f);
            _effects.Burst(coin, Theme.Gold, amount: 8, speed: 80f);
        };
        _level.SlimeSquashed += slime =>
        {
            sound.Play(assets.Hit, volume: 0.6f);
            _effects.Burst(slime, new Color(155, 107, 214), amount: 14, speed: 120f);
            _shake.Add(0.35f);
            _freeze = 0.06f;
        };
        _level.CheckpointReached += flag =>
        {
            sound.Play(assets.PowerUp, volume: 0.6f);
            _effects.Burst(flag - new Vector2(0f, 14f), new Color(255, 99, 71), 12, 90f);
        };
        _level.HeroDied += _ =>
        {
            sound.Play(assets.Lose, volume: 0.6f);
            _shake.Add(0.6f);
            _freeze = 0.1f;
            _respawnTimer = 0.9f;
        };
        _level.Finished += Finish;
    }

    private void Finish()
    {
        Game.Sound.Play(Game.Assets.Win, volume: 0.7f);
        float best = Game.Progress.ResultOf(_number)?.Time ?? float.MaxValue;
        Game.Progress.Add(_number, _level.Time, _level.CoinsFound);
        string result = $"{Hud.Format(_level.Time)}, "
            + $"{_level.CoinsFound} of {_level.CoinCount} coins";
        ScreenManager.ShowScreen(
            new DoneScreen(Game, _number, result, _level.Time < best));
    }
    // [/snippet:React]

    // [snippet:Update]
    public override void Update(GameTime gameTime)
    {
        if (Controls.Pause.Pressed() || !Game.IsActive)
        {
            ScreenManager.ShowScreen(new PauseScreen(Game, _number));
            return;
        }

        float dt = gameTime.GetElapsedSeconds();
        _shake.Update(dt);
        _view.Update(gameTime);
        _effects.Update(gameTime);

        // Everything stands still for a few frames after a hit. Don't lose a jump that
        // the player asks for in that time.
        _jumpPressed |= Controls.Jump.Pressed();
        _freeze -= dt;
        if (_freeze > 0f)
            return;

        _level.Update(dt, new HeroInput(Controls.Movement(), _jumpPressed,
            Controls.Jump.Held()));
        _jumpPressed = false;

        if (!_level.Hero.IsAlive)
        {
            _respawnTimer -= dt;
            if (_respawnTimer <= 0f)
                _level.Respawn();
        }
        MoveCamera(dt);
        _hud.Update(_level);
    }
    // [/snippet:Update]

    // [snippet:MoveCamera]
    private void MoveCamera(float dt)
    {
        if (!_level.Hero.IsAlive)
            return;                           // don't follow the fall
        Body hero = _level.Hero.Body;

        // Look ahead in the direction of the run. Up and down, follow at once when the
        // hero stands on something, but not during a normal jump: that would make the
        // whole picture bob.
        float x = hero.Position.X + hero.Velocity.X * 0.35f;
        float y = hero.OnGround
            ? hero.Position.Y - 24f
            : MathHelper.Clamp(_focus.Y, hero.Position.Y - 60f, hero.Position.Y + 20f);

        // A share of the way that's the same at every frame rate.
        float share = 1f - MathF.Exp(-5f * dt);
        _focus = Vector2.Lerp(_focus, new Vector2(x, y), share);
    }
    // [/snippet:MoveCamera]

    // [snippet:Draw]
    public override void Draw(GameTime gameTime)
    {
        _focus = _view.LookAt(_focus, _shake.Offset);
        _view.Draw(_effects);
        base.Draw(gameTime);                  // the HUD, on top
    }
    // [/snippet:Draw]
// [snippet:Fields]
}
// [/snippet:Fields]
