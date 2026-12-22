using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Screens;

public partial class Game1
{
    private void Tileset()
    {
        GraphicsDevice.Clear(Paper);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        float s = 6f;
        var at = new Vector2(30, 20);
        _sb.Draw(_tiles, at, null, Color.White, 0f, Vector2.Zero, s, SpriteEffects.None, 0f);
        string[] names = { "grass", "dirt", "brick", "stone", "plank", "crate", "spikes", "(empty)" };
        for (int i = 0; i < 8; i++)
        {
            var r = new Rectangle((int)(at.X + (i % 4) * 16 * s), (int)(at.Y + (i / 4) * 16 * s), (int)(16 * s), (int)(16 * s));
            Frame(r, new Color(100, 149, 237), 2);
            Rect(new Rectangle(r.X + 4, r.Y + 4, 22, 26), Ink);
            Label($"{i}", new Vector2(r.X + 9, r.Y + 6), Color.White);
            Label(names[i], new Vector2(470, 22 + i * 28), Ink);
            Label($"{i}", new Vector2(440, 22 + i * 28), new Color(200, 70, 50));
        }
        _sb.End();
    }
}
