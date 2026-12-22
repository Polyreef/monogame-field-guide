using System;
using System.Collections.Generic;
using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;
using MonoGame.Extended.Collisions.Layers;

namespace NeonSwarm;

// [snippet:Fields]
/// <summary>The game itself.</summary>
public class PlayScreen : UiScreen
{
    private readonly Ship _ship = new();
    private readonly Bullets _bullets = new();
    private readonly List<Enemy> _enemies = new();
    private readonly List<Enemy> _spawned = new();   // added during a frame (shards)
    private readonly Waves _waves = new();
    private readonly CollisionWorld2D _world = new();
    private readonly Effects _effects;
    private readonly ScorePopups _popups;
    private Hud _hud;

    private readonly OrthographicCamera _camera;
    private readonly ScreenShake _shake = new();

    private int _score, _multiplier = 1, _kills, _lives = Tuning.StartingLives;
    private int _nextExtraLife = Tuning.ExtraLifeEvery;
    private float _respawnTimer, _gameOverTimer, _slowMotion;
    private bool _isOver;
    protected bool UsingMouse = true;                // false while a gamepad aims
    // [/snippet:Fields]

    // [snippet:Subclasses]
    // For subclasses that fly the ship themselves, such as AutoPilotScreen.
    protected Ship Player => _ship;
    protected IReadOnlyList<Enemy> Enemies => _enemies;

    /// <summary>Whether a game over adds the score to the high score table.</summary>
    protected virtual bool RecordsHighScores => true;
    // [/snippet:Subclasses]

    // [snippet:Setup]
    public PlayScreen(NeonSwarmGame game) : base(game)
    {
        DrawWhenInactive = true;              // stays visible behind the pause menu
        _effects = new Effects(game.Assets);
        _popups = new ScorePopups(game.Assets.Font);

        // Cells about twice as big as an enemy.
        _world.AddLayer("enemies", new Layer(new SpatialHash(new SizeF(64, 64))));

        _ship.Position = Arena.Bounds.Center.ToVector2();
        _camera = new OrthographicCamera(game.View);
        Rectangle seen = Arena.Bounds;
        seen.Inflate(80, 80);                 // let the border come into view
        _camera.EnableWorldBounds(seen);
        _camera.LookAt(_ship.Position);
    }

    private new NeonSwarmGame Game => (NeonSwarmGame)base.Game;
    private Assets Assets => Game.Assets;

    public override void LoadContent()
    {
        base.LoadContent();
        _hud = new Hud(Ui, Assets);
        _popups.WarmUp(Game.SpriteBatch);
        Game.Sound.PlayMusic(Assets.Music);
    }

    public override void UnloadContent()
    {
        base.UnloadContent();
        _effects.Dispose();
    }

    // At the start, and whenever the player comes back from the pause menu.
    public override void OnActivated()
    {
        base.OnActivated();
        Game.IsMouseVisible = false;          // there's a crosshair instead
        _shake.Strength = Game.Settings.ShakeStrength;
    }
    // [/snippet:Setup]

    // [snippet:Update]
    public override void Update(GameTime gameTime)
    {
        PlayerInput input = ReadInput();
        if (input.Pause && !_isOver)
        {
            ScreenManager.ShowScreen(new PauseScreen(Game));
            return;
        }

        // After the ship is hit, the world runs at a third of its speed for a
        // moment. The camera keeps real time, so the shake stays lively.
        float realDt = gameTime.GetElapsedSeconds();
        _slowMotion = MathF.Max(0f, _slowMotion - realDt);
        float dt = _slowMotion > 0f ? realDt / 3f : realDt;

        UpdateShip(dt, input);
        _bullets.Update(dt, _effects);
        UpdateEnemies(dt);
        ShootEnemies();
        CheckShipHit();
        SeparateEnemies();
        RemoveDeadEnemies();

        if (_waves.Update(dt, _enemies.Count, out EnemyKind kind, out int count))
            SpawnGroup(kind, count);
        _effects.Update(dt);
        _popups.Update(dt);
        _hud.Update(_score, _multiplier, _lives, _waves);
        UpdateCamera(realDt);
        CheckGameOver(realDt);
    }
    // [/snippet:Update]

    // [snippet:ReadInput]
    /// <summary>
    /// Turns keys, mouse and gamepad into what the player wants. It's virtual so
    /// that a subclass can fly the ship instead: a demo mode, or an automated test.
    /// </summary>
    protected virtual PlayerInput ReadInput()
    {
        Controls controls = Game.Controls;
        bool pause = controls[GameAction.Pause].Pressed()
            || !Game.IsActive;                // the player switched to another window
        Vector2 move = controls.Movement();

        // Right stick: aim, and fire while it's pushed.
        GamePadState pad = InputHelper.NewGamePad[0];
        Vector2 stick = pad.ThumbSticks.Right;
        if (stick != Vector2.Zero)
        {
            UsingMouse = false;
            stick.Y = -stick.Y;               // a stick's +Y is up
            return new PlayerInput(move, Vector2.Normalize(stick), Fire: true, pause);
        }

        // The mouse takes over again as soon as it moves or clicks.
        if (MouseCondition.PointerDelta != Point.Zero
            || MouseCondition.Held(MouseButton.LeftButton))
            UsingMouse = true;
        Vector2 aim = _ship.Aim;
        if (UsingMouse)
        {
            Vector2 toMouse = MouseInWorld() - _ship.Position;
            if (toMouse.LengthSquared() > 1f)
                aim = Vector2.Normalize(toMouse);
        }
        bool fire = controls[GameAction.Fire].Held() || pad.Triggers.Right > 0.5f;
        return new PlayerInput(move, aim, fire, pause);
    }

    private Vector2 MouseInWorld() =>
        _camera.ScreenToWorld(InputHelper.NewMouse.Position.ToVector2());
    // [/snippet:ReadInput]

    // [snippet:UpdateShip]
    private void UpdateShip(float dt, PlayerInput input)
    {
        if (!_ship.IsAlive)
        {
            _respawnTimer -= dt;
            if (_lives > 0 && _respawnTimer <= 0f)
            {
                _ship.IsAlive = true;
                _ship.Shield = Tuning.RespawnShield;
            }
            return;
        }

        Vector2 engineBefore = _ship.Position - _ship.Velocity * 0.03f;
        if (_ship.Update(dt, input, _bullets))
            Game.Sound.Play(Assets.Shoot, volume: 0.25f, pitchVariation: 0.1f,
                maxOverlapping: 3);

        // The engine leaves a trail behind the ship while it moves.
        if (_ship.Velocity.Length() > 60f)
            _effects.Trail(engineBefore, _ship.Position - _ship.Velocity * 0.03f);
    }
    // [/snippet:UpdateShip]

    // [snippet:UpdateEnemies]
    private void UpdateEnemies(float dt)
    {
        foreach (Enemy enemy in _enemies)
        {
            bool wasArriving = enemy.Warning > 0f;
            enemy.Update(dt, _ship.Position);
            // From now on, it can hit and be hit.
            if (wasArriving && enemy.Warning <= 0f)
                _world.Insert(enemy, "enemies");
        }
        _world.RebuildDynamicLayers();        // they have all moved
    }
    // [/snippet:UpdateEnemies]

    // [snippet:Separate]
    /// <summary>
    /// Overlapping enemies push each other apart, half the way each, so a swarm
    /// spreads out instead of piling up on one spot.
    /// </summary>
    private void SeparateEnemies()
    {
        foreach (CollisionPair2D pair in
                 _world.QueryCollisionPairs("enemies", "enemies"))
        {
            Vector2 push = pair.FirstResult.MinimumTranslationVector / 2f;
            ((Enemy)pair.First).Position += push;
            ((Enemy)pair.Second).Position -= push;
        }
    }
    // [/snippet:Separate]

    // [snippet:Shoot]
    private void ShootEnemies()
    {
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            ref Bullets.Bullet bullet = ref _bullets[i];

            // A bullet moves 19 units a frame, more than a shard is wide. So check
            // everything it swept over in this frame: a circle that moves in a
            // straight line covers the shape of a capsule.
            Enemy enemy = FindHit(new CollisionShape2D(new BoundingCapsule2D(
                bullet.Previous, bullet.Position, Tuning.BulletRadius)));
            if (enemy == null)
                continue;

            Vector2 direction = Vector2.Normalize(bullet.Velocity);
            if (enemy.TakeHit(direction * Tuning.BulletPush))
            {
                Destroy(enemy, byPlayer: true);
            }
            else
            {
                _effects.Sparks(bullet.Position, -direction, 6);
                Game.Sound.Play(Assets.Hit, volume: 0.35f, maxOverlapping: 2);
            }
            _bullets.RemoveAt(i);             // this bullet is used up
        }
    }

    /// <summary>An enemy that a shape touches, or null.</summary>
    private Enemy FindHit(CollisionShape2D shape)
    {
        // The world finds the enemies near the shape; Intersects is exact.
        foreach (ICollisionActor actor in
                 _world.QueryCandidates(shape.BoundingBox, "enemies"))
        {
            if (actor is Enemy { IsDead: false } enemy && shape.Intersects(enemy.Shape))
                return enemy;
        }
        return null;
    }
    // [/snippet:Shoot]

    // [snippet:Destroy]
    private void Destroy(Enemy enemy, bool byPlayer)
    {
        enemy.IsDead = true;
        _effects.Explode(enemy.Position, enemy.Color, byPlayer ? 40 : 20);
        _shake.Add(0.12f);
        Game.Sound.Play(Assets.Explosion, volume: 0.5f, pitchVariation: 0.15f,
            pan: Pan(enemy.Position), maxOverlapping: 4);
        if (!byPlayer)
            return;
        enemy.OnDestroyed(_spawned);
        AddScore(enemy.Points, enemy.Position);
    }

    // Sounds come from the left or right, depending on where things are on screen.
    private float Pan(Vector2 position) => MathHelper.Clamp(
        (position.X - _camera.Center.X) / (Tuning.ViewWidth / 2f) * 0.7f, -1f, 1f);

    private void AddScore(int points, Vector2 position)
    {
        points *= _multiplier;
        _score += points;
        _popups.Add(position, points, _multiplier);

        // Every few kills without dying raise the multiplier.
        _kills++;
        if (_kills >= Tuning.KillsPerMultiplier && _multiplier < Tuning.MaxMultiplier)
        {
            _multiplier++;
            _kills = 0;
            Game.Sound.Play(Assets.PowerUp, volume: 0.5f);
        }
        if (_score >= _nextExtraLife)
        {
            _lives = Math.Min(_lives + 1, Tuning.MaxLives);
            _nextExtraLife += Tuning.ExtraLifeEvery;
            Game.Sound.Play(Assets.PowerUp);
        }
    }

    private void RemoveDeadEnemies()
    {
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            if (!_enemies[i].IsDead)
                continue;
            _world.Remove(_enemies[i]);
            _enemies.RemoveAt(i);
        }
        // Shards join after the loops are done. They're dangerous immediately.
        foreach (Enemy shard in _spawned)
        {
            _enemies.Add(shard);
            _world.Insert(shard, "enemies");
        }
        _spawned.Clear();
    }
    // [/snippet:Destroy]

    // [snippet:ShipHit]
    private void CheckShipHit()
    {
        if (_ship.CanBeHit && FindHit(new CollisionShape2D(
                new BoundingCircle2D(_ship.Position, Tuning.ShipRadius))) != null)
            LoseLife();
    }

    private void LoseLife()
    {
        _lives--;
        _ship.IsAlive = false;
        _respawnTimer = Tuning.RespawnDelay;
        _multiplier = 1;
        _kills = 0;

        _effects.Explode(_ship.Position, Palette.Ship, 150);
        _shake.Add(0.9f);
        _slowMotion = 1f;
        Game.Sound.Play(Assets.Lose);

        // Clear the space around the ship, so it doesn't respawn into the swarm.
        foreach (Enemy enemy in _enemies)
        {
            float distance = Vector2.Distance(enemy.Position, _ship.Position);
            if (!enemy.IsDead && distance < Tuning.ClearRadius)
                Destroy(enemy, byPlayer: false);
        }

        if (_lives == 0)
            _gameOverTimer = 2.5f;            // let the explosion play out first
    }

    private void CheckGameOver(float dt)
    {
        if (_lives > 0 || _isOver)
            return;
        _gameOverTimer -= dt;
        if (_gameOverTimer > 0f)
            return;
        _isOver = true;                       // this screen keeps running as it fades
        Game.Sound.FadeOutMusic(1f);
        ScreenManager.SwitchTo(new GameOverScreen(Game, _score, _waves.Number,
            RecordsHighScores), seconds: 1f);
    }
    // [/snippet:ShipHit]

    // [snippet:SpawnGroup]
    private void SpawnGroup(EnemyKind kind, int count)
    {
        // A random point that isn't too close to the ship. After 20 tries, settle
        // for the last one: the warning still gives the player time to react.
        var center = Vector2.Zero;
        for (int attempt = 0; attempt < 20; attempt++)
        {
            center = new Vector2(Random.Shared.Next(100, Tuning.ArenaWidth - 100),
                Random.Shared.Next(100, Tuning.ArenaHeight - 100));
            if (Vector2.Distance(center, _ship.Position) >= Tuning.SpawnDistance)
                break;
        }
        for (int i = 0; i < count; i++)
        {
            var offset = new Vector2(Random.Shared.Next(-60, 61),
                Random.Shared.Next(-60, 61));
            _enemies.Add(Enemy.Create(kind, Assets, center + offset,
                _waves.SpeedScale));
        }
    }
    // [/snippet:SpawnGroup]

    // [snippet:Camera]
    private void UpdateCamera(float dt)
    {
        // Look ahead in the aiming direction: you see more of what you shoot at.
        _camera.Follow(_ship.Position + _ship.Aim * 90f, dt, sharpness: 5f);
        _shake.Update(dt);
    }
    // [/snippet:Camera]

    // [snippet:Draw]
    public override void Draw(GameTime gameTime)
    {
        SpriteBatch batch = Game.SpriteBatch;
        Game.View.Reset();
        Matrix view = _camera.GetShakenViewMatrix(Game.View, _shake.Offset,
            _shake.Angle);

        // The arena first.
        batch.Begin(transformMatrix: view);
        Arena.Draw(batch, _camera, (float)gameTime.TotalGameTime.TotalSeconds);
        batch.End();

        // Everything else adds light, and adding gives the same result in any
        // order. So SpriteBatch may sort the sprites by texture: a few draw calls
        // instead of one for every switch between a glow and a shape.
        batch.Begin(SpriteSortMode.Texture, transformMatrix: view);
        foreach (Enemy enemy in _enemies)
            enemy.Draw(batch, Assets.Glow);
        _bullets.Draw(batch, Assets);
        _ship.Draw(batch, Assets);
        batch.End();

        _effects.Draw(batch, view);

        batch.Begin(transformMatrix: view);
        _popups.Draw(batch);
        batch.End();

        // The crosshair doesn't shake: it must be exactly where the mouse is.
        if (IsActive && UsingMouse && _ship.IsAlive)
        {
            batch.Begin(transformMatrix: _camera.GetViewMatrix());
            DrawCrosshair(batch, MouseInWorld());
            batch.End();
        }

        base.Draw(gameTime);                  // the HUD, on top
    }

    private static void DrawCrosshair(SpriteBatch batch, Vector2 at)
    {
        // Four short lines around the point, with a gap in the middle.
        for (int i = 0; i < 4; i++)
        {
            float angle = i * MathHelper.PiOver2;
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            batch.DrawLine(at + direction * 5f, at + direction * 13f,
                Neon.Glowing(Palette.Text, 0.9f), thickness: 2f);
        }
    }
    // [/snippet:Draw]
// [snippet:Fields]
}
// [/snippet:Fields]
