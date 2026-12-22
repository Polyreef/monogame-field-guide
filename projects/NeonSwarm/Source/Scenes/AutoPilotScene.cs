using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace NeonSwarm;

// [snippet:AutoPilot]
/// <summary>
/// The game playing itself. Useful for testing long games without playing them
/// by hand, and as a demo. Esc pauses, and Q in the pause menu quits.
/// </summary>
public class AutoPilotScene : PlayScene
{
    private PlayerInput _decision;
    private float _thinkTimer, _time;

    public AutoPilotScene(NeonSwarmGame game) : base(game) => UsingMouse = false;

    // A robot's scores don't belong in the player's high score table.
    protected override bool RecordsHighScores => false;

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _time += dt;
        _thinkTimer -= dt;
        base.Update(gameTime);
    }

    protected override PlayerInput ReadInput()
    {
        // Like a person, it decides about five times a second, not every frame.
        if (_thinkTimer <= 0f)
        {
            _thinkTimer = 0.2f;
            _decision = Decide();
        }
        bool pause = Input.WasPressed(Keys.Escape) || Input.WasPressed(Buttons.Start);
        return _decision with { Pause = pause };
    }

    private PlayerInput Decide()
    {
        Vector2 ship = Player.Position;

        // Circle around the middle of the arena, so it doesn't get cornered...
        Vector2 orbit = Arena.Bounds.Center.ToVector2() + new Vector2(
            MathF.Cos(_time * 0.35f) * 500f, MathF.Sin(_time * 0.35f) * 300f);
        Vector2 move = orbit - ship;
        move = move.Length() > 120f ? Vector2.Normalize(move) : move / 120f;

        // ...but get away from enemies that come close, and find the nearest.
        Enemy target = null;
        float nearest = float.MaxValue;
        foreach (Enemy enemy in Enemies)
        {
            if (!enemy.IsActive)
                continue;
            Vector2 away = ship - enemy.Position;
            float distance = away.Length();
            if (distance < 150f && distance > 0f)
                move += away / distance * (150f - distance) / 150f * 2f;
            if (distance < nearest)
            {
                nearest = distance;
                target = enemy;
            }
        }
        if (move.Length() > 1f)
            move.Normalize();

        // Aim at it, missing by up to 14 degrees: perfect aim would test nothing.
        Vector2 aim = Player.Aim;
        if (target != null)
        {
            Vector2 toTarget = target.Position - ship;
            float angle = MathF.Atan2(toTarget.Y, toTarget.X)
                + (Random.Shared.NextSingle() * 2f - 1f) * 0.25f;
            aim = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        }
        return new PlayerInput(move, aim, Fire: true, Pause: false);
    }
}
// [/snippet:AutoPilot]
