using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace NeonSwarm;

/// <summary>The game itself.</summary>
public class PlayScene : Scene
{
    // [snippet:Fields]
    private readonly NeonSwarmGame _game;
    private readonly Assets _assets;

    private readonly Ship _ship = new();
    private readonly Bullets _bullets = new();
    private readonly List<Enemy> _enemies = new();
    private readonly List<Enemy> _spawned = new();   // added during a frame (shards)
    private readonly List<Enemy> _nearby = new();    // reused by every hash query
    private readonly SpatialHash<Enemy> _hash = new(cellSize: 64);
    private readonly Waves _waves = new();
    private Effects _effects;

    private readonly Camera2D _camera = new(Tuning.ScreenWidth, Tuning.ScreenHeight);
    private readonly ScreenShake _shake = new();

    private int _score, _multiplier = 1, _kills, _lives = Tuning.StartingLives;
    private int _nextExtraLife = Tuning.ExtraLifeEvery;
    private float _respawnTimer, _gameOverTimer, _slowMotion;
    protected bool UsingMouse = true;                // false while a gamepad aims

    // The HUD's strings, rebuilt only when their values change.
    private string _scoreText = "0", _multiplierText = "x1", _waveText = "";
    private int _shownWave;
    // [/snippet:Fields]

    // [snippet:Subclasses]
    // For subclasses that fly the ship themselves, such as AutoPilotScene.
    protected Ship Player => _ship;
    protected IReadOnlyList<Enemy> Enemies => _enemies;

    /// <summary>Whether a game over adds the score to the high score table.</summary>
    protected virtual bool RecordsHighScores => true;
    // [/snippet:Subclasses]

    public PlayScene(NeonSwarmGame game)
    {
        _game = game;
        _assets = game.Assets;
    }

    // [snippet:LoadContent]
    public override void LoadContent()
    {
        _effects = new Effects(_assets);
        _ship.Position = Arena.Bounds.Center.ToVector2();
        _camera.Position = _ship.Position;
        _game.Sound.PlayMusic(_assets.Music);
    }
    // [/snippet:LoadContent]

    // [snippet:Update]
    public override void Update(GameTime gameTime)
    {
        PlayerInput input = ReadInput();
        if (input.Pause)
        {
            Scenes.Push(new PauseScene(_game));
            return;
        }

        // After the ship is hit, the world runs at a third of its speed for a
        // moment. The camera keeps real time, so the shake stays lively.
        float realDt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _slowMotion = MathF.Max(0f, _slowMotion - realDt);
        float dt = _slowMotion > 0f ? realDt / 3f : realDt;

        UpdateShip(dt, input);
        _bullets.Update(dt, _effects);
        foreach (Enemy enemy in _enemies)
            enemy.Update(dt, _ship.Position);

        FillHash();
        SeparateEnemies();
        ShootEnemies();
        CheckShipHit();
        RemoveDeadEnemies();

        if (_waves.Update(dt, _enemies.Count, out EnemyKind kind, out int count))
            SpawnGroup(kind, count);
        if (_waves.Number != _shownWave)
        {
            _shownWave = _waves.Number;
            _waveText = "Wave " + _shownWave.ToString(CultureInfo.InvariantCulture);
        }
        _effects.Update(dt);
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
        bool pause = Input.WasPressed(Keys.Escape) || Input.WasPressed(Keys.P)
            || Input.WasPressed(Buttons.Start)
            || !Game.IsActive;                // the player switched to another window
        Vector2 move = Input.Movement();

        // Right stick: aim, and fire while it's pushed.
        Vector2 stick = Input.Pad().ThumbSticks.Right;
        stick.Y = -stick.Y;
        if (stick.Length() > 0.3f)
        {
            UsingMouse = false;
            return new PlayerInput(move, Vector2.Normalize(stick), Fire: true, pause);
        }

        // The mouse takes over again as soon as it moves or clicks.
        if (Input.MouseDelta != Point.Zero || Input.LeftDown)
            UsingMouse = true;
        Vector2 aim = _ship.Aim;
        if (UsingMouse)
        {
            Vector2 toMouse = MouseInWorld() - _ship.Position;
            if (toMouse.LengthSquared() > 1f)
                aim = Vector2.Normalize(toMouse);
        }
        bool fire = Input.LeftDown || Input.IsDown(Keys.Space)
            || Input.Pad().Triggers.Right > 0.5f;
        return new PlayerInput(move, aim, fire, pause);
    }

    // The mouse, converted from window pixels to the virtual screen, then to the world.
    private Vector2 MouseOnScreen() => _game.Screen.WindowToGame(Input.MousePosition);
    private Vector2 MouseInWorld() => _camera.ScreenToWorld(MouseOnScreen());
    // [/snippet:ReadInput]

    // [snippet:UpdateShip]
    private void UpdateShip(float dt, PlayerInput input)
    {
        if (!_ship.IsAlive)
        {
            _effects.Trail.Emitting = false;
            _respawnTimer -= dt;
            if (_lives > 0 && _respawnTimer <= 0f)
            {
                _ship.IsAlive = true;
                _ship.Shield = Tuning.RespawnShield;
            }
            return;
        }

        if (_ship.Update(dt, input, _bullets))
            _game.Sound.Play(_assets.Shoot, volume: 0.25f, pitchVariation: 0.1f,
                maxOverlapping: 3);

        // The engine trail streams out behind the ship while it moves.
        float speed = _ship.Velocity.Length();
        _effects.Trail.Emitting = speed > 60f;
        if (speed > 60f)
        {
            Vector2 backwards = -_ship.Velocity / speed;
            _effects.Trail.Position = _ship.Position + backwards * 12f;
            _effects.Trail.Settings.Direction = MathF.Atan2(backwards.Y, backwards.X);
        }
    }
    // [/snippet:UpdateShip]

    // [snippet:Hash]
    /// <summary>
    /// Sorts the enemies into the spatial hash (see the Collision chapter), so
    /// each check only looks at enemies nearby instead of all of them.
    /// </summary>
    private void FillHash()
    {
        _hash.Clear();
        foreach (Enemy enemy in _enemies)
            if (enemy.IsActive)
                _hash.Insert(enemy, Bounds(enemy.Position, enemy.Radius));
    }

    private static Rectangle Bounds(Vector2 center, float radius)
    {
        int size = (int)MathF.Ceiling(radius * 2f);
        return new Rectangle((int)MathF.Floor(center.X - radius),
            (int)MathF.Floor(center.Y - radius), size + 1, size + 1);
    }

    /// <summary>
    /// Overlapping enemies push each other apart, so a swarm spreads out instead
    /// of piling up on one spot.
    /// </summary>
    private void SeparateEnemies()
    {
        foreach (Enemy enemy in _enemies)
        {
            if (!enemy.IsActive)
                continue;
            _nearby.Clear();
            _hash.Query(Bounds(enemy.Position, enemy.Radius), _nearby);
            foreach (Enemy other in _nearby)
            {
                if (other == enemy)
                    continue;
                Vector2 apart = enemy.Position - other.Position;
                float distance = apart.Length();
                float overlap = enemy.Radius + other.Radius - distance;
                // Each of the pair moves half the overlap: the other half is done
                // when the loop reaches the other enemy.
                if (overlap > 0f && distance > 0.001f)
                    enemy.Position += apart / distance * (overlap * 0.5f);
            }
        }
    }
    // [/snippet:Hash]

    // [snippet:Shoot]
    private void ShootEnemies()
    {
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            ref Bullets.Bullet bullet = ref _bullets[i];

            // A bullet moves 19 pixels a frame, more than a shard is wide, so
            // check the whole line it travelled this frame, not just where it is.
            Rectangle path = Rectangle.Union(
                Bounds(bullet.Previous, Tuning.BulletRadius),
                Bounds(bullet.Position, Tuning.BulletRadius));
            _nearby.Clear();
            _hash.Query(path, _nearby);

            foreach (Enemy enemy in _nearby)
            {
                if (enemy.IsDead || !LineHitsCircle(bullet.Previous, bullet.Position,
                        enemy.Position, enemy.Radius + Tuning.BulletRadius))
                    continue;

                Vector2 direction = Vector2.Normalize(bullet.Velocity);
                if (enemy.TakeHit(direction * Tuning.BulletPush))
                {
                    Destroy(enemy, byPlayer: true);
                }
                else
                {
                    _effects.Sparks(bullet.Position, -direction, 6);
                    _game.Sound.Play(_assets.Hit, volume: 0.35f, maxOverlapping: 2);
                }
                _bullets.RemoveAt(i);
                break;                        // this bullet is used up
            }
        }
    }

    /// <summary>Does the line from a to b pass within 'radius' of 'center'?</summary>
    private static bool LineHitsCircle(Vector2 a, Vector2 b, Vector2 center,
        float radius)
    {
        Vector2 line = b - a;
        float lengthSquared = line.LengthSquared();
        // How far along the line the closest point to the centre is: 0 at a, 1 at b.
        float t = lengthSquared > 0f
            ? MathHelper.Clamp(Vector2.Dot(center - a, line) / lengthSquared, 0f, 1f)
            : 0f;
        Vector2 closest = a + line * t;
        return Vector2.DistanceSquared(closest, center) <= radius * radius;
    }
    // [/snippet:Shoot]

    // [snippet:Destroy]
    private void Destroy(Enemy enemy, bool byPlayer)
    {
        enemy.IsDead = true;
        _effects.Explode(enemy.Position, enemy.Color, byPlayer ? 40 : 20);
        _shake.Add(0.12f);
        _game.Sound.Play(_assets.Explosion, volume: 0.5f, pitchVariation: 0.15f,
            pan: Pan(enemy.Position), maxOverlapping: 4);
        if (!byPlayer)
            return;
        enemy.OnDestroyed(_spawned);
        AddScore(enemy.Points);
    }

    // Sounds come from the left or right, depending on where things are on screen.
    private float Pan(Vector2 position) => MathHelper.Clamp(
        (position.X - _camera.Position.X) / (Tuning.ScreenWidth / 2f) * 0.7f, -1f, 1f);

    private void AddScore(int points)
    {
        _score += points * _multiplier;

        // Every few kills without dying raise the multiplier.
        _kills++;
        if (_kills >= Tuning.KillsPerMultiplier && _multiplier < Tuning.MaxMultiplier)
        {
            _multiplier++;
            _kills = 0;
            _game.Sound.Play(_assets.PowerUp, volume: 0.5f);
        }
        if (_score >= _nextExtraLife)
        {
            _lives = Math.Min(_lives + 1, Tuning.MaxLives);
            _nextExtraLife += Tuning.ExtraLifeEvery;
            _game.Sound.Play(_assets.PowerUp);
        }
        UpdateHudText();
    }

    private void UpdateHudText()
    {
        // The invariant culture always uses a comma, which the font has (see the
        // Text chapter for what French or German formatting would do).
        _scoreText = _score.ToString("N0", CultureInfo.InvariantCulture);
        _multiplierText = "x" + _multiplier.ToString(CultureInfo.InvariantCulture);
    }

    private void RemoveDeadEnemies()
    {
        _enemies.RemoveAll(enemy => enemy.IsDead);
        _enemies.AddRange(_spawned);          // shards join after the loops are done
        _spawned.Clear();
    }
    // [/snippet:Destroy]

    // [snippet:ShipHit]
    private void CheckShipHit()
    {
        if (!_ship.CanBeHit)
            return;
        _nearby.Clear();
        _hash.Query(Bounds(_ship.Position, Tuning.ShipRadius), _nearby);
        foreach (Enemy enemy in _nearby)
        {
            float reach = enemy.Radius + Tuning.ShipRadius;
            float squared = Vector2.DistanceSquared(enemy.Position, _ship.Position);
            if (!enemy.IsDead && squared < reach * reach)
            {
                LoseLife();
                return;
            }
        }
    }

    private void LoseLife()
    {
        _lives--;
        _ship.IsAlive = false;
        _respawnTimer = Tuning.RespawnDelay;
        _multiplier = 1;
        _kills = 0;
        UpdateHudText();

        _effects.Explode(_ship.Position, Palette.Ship, 150);
        _shake.Add(0.9f);
        _slowMotion = 1f;
        _game.Sound.Play(_assets.Lose);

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
        if (_lives > 0)
            return;
        _gameOverTimer -= dt;
        if (_gameOverTimer > 0f)
            return;
        _game.Sound.FadeOutMusic(1f);
        Scenes.Change(new GameOverScene(_game, _score, _waves.Number,
            RecordsHighScores), fadeSeconds: 0.6f);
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
            _enemies.Add(Enemy.Create(kind, _assets, center + offset,
                _waves.SpeedScale));
        }
    }
    // [/snippet:SpawnGroup]

    // [snippet:Camera]
    private void UpdateCamera(float dt)
    {
        // Look ahead in the aiming direction: you see more of what you shoot at.
        _camera.Follow(_ship.Position + _ship.Aim * 90f, dt, sharpness: 5f);
        Rectangle view = Arena.Bounds;
        view.Inflate(80, 80);                 // let the border come into view
        _camera.ClampTo(view);

        _shake.Update(dt);
        _camera.Offset = _shake.Offset;
        _camera.Rotation = _shake.Angle;
    }
    // [/snippet:Camera]

    // [snippet:Draw]
    public override void Draw(GameTime gameTime, SpriteBatch batch)
    {
        GraphicsDevice.Clear(Color.Black);
        float time = (float)gameTime.TotalGameTime.TotalSeconds;

        // The arena first, through the camera.
        batch.Begin(transformMatrix: _camera.Transform,
            samplerState: SamplerState.LinearClamp);
        Arena.Draw(batch, _assets.Pixel, _camera.VisibleArea, time);
        batch.End();

        // Everything else adds light, and adding gives the same result in any
        // order. So SpriteBatch may sort the sprites by texture: a few draw calls
        // instead of one for every switch between a glow and a shape.
        batch.Begin(SpriteSortMode.Texture, transformMatrix: _camera.Transform,
            samplerState: SamplerState.LinearClamp);
        foreach (Enemy enemy in _enemies)
            enemy.Draw(batch, _assets.Glow);
        _bullets.Draw(batch, _assets);
        _ship.Draw(batch, _assets);
        _effects.Draw(batch);
        batch.End();

        // The HUD on top, in screen coordinates. Point sampling keeps the pixel
        // font sharp.
        batch.Begin(samplerState: SamplerState.PointClamp);
        DrawHud(batch);
        batch.End();
    }

    private void DrawHud(SpriteBatch batch)
    {
        SpriteFont font = _assets.Hud;
        batch.DrawString(font, _scoreText, new Vector2(24, 16), Palette.Text);
        batch.DrawString(font, _multiplierText, new Vector2(24, 42), Palette.Highlight);
        Neon.DrawCentered(batch, font, _waveText,
            new Vector2(Tuning.ScreenWidth / 2f, 28), Palette.TextDim);

        // A small ship for each life.
        var origin = new Vector2(_assets.Ship.Width / 2f, _assets.Ship.Height / 2f);
        for (int i = 0; i < _lives; i++)
            batch.Draw(_assets.Ship, new Vector2(Tuning.ScreenWidth - 36 - i * 30, 30),
                null, Neon.Glowing(Palette.Ship), -MathHelper.PiOver2, origin, 0.7f,
                SpriteEffects.None, 0f);

        // "Wave 3" in the middle of the screen, fading out.
        if (_waves.Banner > 0f)
            Neon.DrawGlowingText(batch, _assets.Title, _waveText,
                new Vector2(Tuning.ScreenWidth / 2f, Tuning.ScreenHeight / 2f - 140f),
                Palette.Text * MathF.Min(1f, _waves.Banner));

        if (UsingMouse && _ship.IsAlive)
            DrawCrosshair(batch, MouseOnScreen());
    }

    private void DrawCrosshair(SpriteBatch batch, Vector2 at)
    {
        // Four short lines around the point, with a gap in the middle.
        Color color = Neon.Glowing(Palette.Text, 0.9f);
        for (int i = 0; i < 4; i++)
        {
            float angle = i * MathHelper.PiOver2;
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            Neon.DrawLine(batch, _assets.Pixel, at + direction * 5f,
                at + direction * 13f, color, 2f);
        }
    }
    // [/snippet:Draw]
}
