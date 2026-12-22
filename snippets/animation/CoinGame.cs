// The simplest frame animation, in plain MonoGame.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Animation;

public class CoinGame : Game
{
    private SpriteBatch _spriteBatch;
    private Texture2D _coinSheet;

    // [snippet:SimpleFields]
    private int _coinFrame;
    private float _coinTimer;
    private const float CoinFrameTime = 0.1f;   // ten frames per second
    // [/snippet:SimpleFields]

    private void UpdateCoin(GameTime gameTime)
    {
        // [snippet:SimpleUpdate]
        _coinTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        // "while", in case a slow frame skipped several
        while (_coinTimer >= CoinFrameTime)
        {
            _coinTimer -= CoinFrameTime;
            _coinFrame = (_coinFrame + 1) % 6;   // six frames, then back to 0
        }
        // [/snippet:SimpleUpdate]
    }

    private void DrawCoin()
    {
        // [snippet:SimpleDraw]
        var source = new Rectangle(_coinFrame * 8, 0, 8, 8);
        _spriteBatch.Draw(_coinSheet, new Vector2(300, 200), source, Color.White, 0f,
            Vector2.Zero, 4f, SpriteEffects.None, 0f);
        // [/snippet:SimpleDraw]
    }
}
