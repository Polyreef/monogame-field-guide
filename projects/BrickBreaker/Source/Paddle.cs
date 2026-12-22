using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BrickBreaker;

// [snippet:Paddle]
/// <summary>
/// The player's paddle. Moves left and right with the keyboard, a gamepad or the mouse.
/// </summary>
public class Paddle
{
    public const float Speed = 720f;              // pixels per second

    private readonly Texture2D _texture;
    // the centre of the paddle's top edge
    public Vector2 Position;
    public int Width => _texture.Width * BrickBreakerGame.Scale;
    public int Height => _texture.Height * BrickBreakerGame.Scale;

    public Paddle(Texture2D texture) => _texture = texture;

    public Rectangle Bounds =>
        new Rectangle((int)(Position.X - Width / 2f), (int)Position.Y, Width, Height);

    public void Update(float dt, bool mouseControl)
    {
        // Keyboard and gamepad: move at a fixed speed.
        Position.X += Input.Movement().X * Speed * dt;

        // Mouse: follow the pointer, but only when it actually moves,
        // so a mouse resting on the desk doesn't fight the keyboard.
        if (mouseControl && Input.MouseDelta.X != 0)
            Position.X = Input.MousePosition.X;

        // Keep the paddle inside the playfield.
        float half = Width / 2f;
        Position.X = MathHelper.Clamp(Position.X, BrickBreakerGame.PlayfieldLeft + half,
            BrickBreakerGame.PlayfieldRight - half);
    }

    public void Draw(SpriteBatch batch)
    {
        batch.Draw(_texture, Bounds, Color.White);
    }
}
// [/snippet:Paddle]
