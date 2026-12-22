using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Aseprite;

namespace LittleBlueHood;

// [snippet:Slime]
/// <summary>Walks back and forth, and turns around at walls and ledges.</summary>
public class Slime
{
    private readonly AnimatedSprite _walk, _squash;
    private float _speed;                     // below 0: to the left
    private float _timeLeft = 0.5f;           // after it was squashed

    public Slime(SpriteSheet sheet, Vector2 position, float speed)
    {
        Body = new Body(position, width: 12f, height: 9f);
        _speed = -speed;
        _walk = sheet.CreateAnimatedSprite("Walk");
        _squash = sheet.CreateAnimatedSprite("Squash");
        _walk.Origin = _squash.Origin = new Vector2(8f, 12f);
        _walk.Play();
    }

    public Body Body { get; }
    public bool IsSquashed { get; private set; }
    public bool IsGone => _timeLeft <= 0f;

    public void Update(Level level, float dt)
    {
        if (IsSquashed)
        {
            _timeLeft -= dt;
            _squash.Update(dt);
            return;
        }

        float fall = MathF.Min(Body.Velocity.Y + 850f * dt, 300f);
        Body.Velocity = new Vector2(_speed, fall);
        Body.Move(level, dt);
        if (Body.HitWall || (Body.OnGround && !HasGroundAhead(level)))
            _speed = -_speed;
        _walk.Update(dt);
    }

    private bool HasGroundAhead(Level level)
    {
        float x = Body.Position.X + 6f * MathF.Sign(_speed);
        int column = (int)MathF.Floor(x / LevelTiles.Size);
        int row = (int)MathF.Floor((Body.Position.Y + 1f) / LevelTiles.Size);
        return level.Tiles[column, row] is TileKind.Solid or TileKind.OneWay;
    }

    public void Squash()
    {
        IsSquashed = true;
        _squash.Play();
    }

    public void Draw(SpriteBatch batch)
    {
        AnimatedSprite sprite = IsSquashed ? _squash : _walk;
        sprite.Draw(batch, Vector2.Round(Body.Position));
    }
}
// [/snippet:Slime]
