// The Game feel chapter: squash and stretch, and the hit flash.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using GameFeel;

namespace Screens;

public partial class Game1
{
    private void FeelScene()
    {
        GraphicsDevice.Clear(new Color(92, 116, 178));
        var white = Silhouette.Create(GraphicsDevice, _slime);
        const float S = 7f;
        var squash = new Squash();
        float ground = 190;
        _sb.Begin(samplerState: SamplerState.PointClamp);
        Rect(new Rectangle(0, (int)ground, 1100, 4), new Color(27, 31, 58));
        void Hero(float x, Vector2 scale, string label)
        {
            squash.Scale = scale * S;
            squash.Draw(_sb, _hero, new Vector2(x, ground), Color.White);
            Label(label, new Vector2(x, ground + 16), Color.White, center: true);
        }
        Hero(90, Vector2.One, "Normal");
        Hero(270, new Vector2(0.75f, 1.25f), "Stretch (jump)");
        Hero(460, new Vector2(1.3f, 0.7f), "Squash (land)");
        var frame = new Rectangle(0, 0, 16, 12);
        void Slime(float x, float flash, string label)
        {
            var pos = new Vector2(x - 8 * S, ground - 12 * S);
            _sb.Draw(_slime, pos, frame, Color.White, 0f, Vector2.Zero, S, SpriteEffects.None, 0f);
            if (flash > 0f)
                _sb.Draw(white, pos, frame, Color.White * flash, 0f, Vector2.Zero, S, SpriteEffects.None, 0f);
            Label(label, new Vector2(x, ground + 16), Color.White, center: true);
        }
        Slime(660, 0f, "Enemy");
        Slime(840, 1f, "Hit: flash 1");
        Slime(1010, 0.5f, "Fading: 0.5");
        _sb.End();
    }
}
