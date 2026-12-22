using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace BrickBreaker;

// [snippet:Paddle]
/// <summary>The player's paddle, for the keyboard, a gamepad or the mouse.</summary>
public class Paddle
{
    private const float Speed = 720f;              // pixels per second

    private readonly Texture2D _texture;
    public Vector2 Position;                       // the middle of its top edge
    public float Dip;                              // draws it this much lower

    public Paddle(Texture2D texture) => _texture = texture;

    public float Width => _texture.Width * BrickBreakerGame.Scale;
    public float Height => _texture.Height * BrickBreakerGame.Scale;

    public BoundingBox2D Bounds => BoundingBox2D.CreateFromPositionAndSize(
        new Vector2(Position.X - Width / 2f, Position.Y), new Vector2(Width, Height));

    public void Update(float dt, float mouseX)
    {
        // Keyboard and gamepad: move at a certain speed.
        Position.X += Controls.Movement() * Speed * dt;

        // Mouse: go where the pointer is, but only when it moves, so that a mouse
        // lying on the desk doesn't hold the paddle in place.
        if (MouseCondition.PointerDelta.X != 0)
            Position.X = mouseX;

        // Stay between the walls.
        float half = Width / 2f;
        Position.X = MathHelper.Clamp(Position.X, BrickBreakerGame.PlayfieldLeft + half,
            BrickBreakerGame.PlayfieldRight - half);
    }

    public void Draw(SpriteBatch batch)
    {
        batch.Draw(_texture, Bounds.Min + new Vector2(0f, Dip), null, Color.White, 0f,
            Vector2.Zero, BrickBreakerGame.Scale, SpriteEffects.None, 0f);
    }
}
// [/snippet:Paddle]
