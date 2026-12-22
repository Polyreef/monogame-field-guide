using System;
using System.IO;
// [snippet:Usings]
using FontStashSharp;
using FontStashSharp.RichText;
// [/snippet:Usings]
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Text;

public class FontStashGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private int _score = 1250;

    public FontStashGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:Load]
    private FontSystem _fonts;

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _fonts = new FontSystem();
        using Stream file = TitleContainer.OpenStream(
            "Content/Fonts/SpaceGrotesk-Bold.ttf");
        _fonts.AddFont(file);
    }
    // [/snippet:Load]

    private void Sizes()
    {
        // [snippet:Sizes]
        _spriteBatch.Begin();
        _spriteBatch.DrawString(_fonts.GetFont(24), $"Score: {_score}",
            new Vector2(20, 20), Color.White);
        _spriteBatch.DrawString(_fonts.GetFont(80), "GAME OVER",
            new Vector2(20, 60), Color.Tomato);
        _spriteBatch.End();
        // [/snippet:Sizes]
    }

    private void Centered(Vector2 center)
    {
        // [snippet:Centered]
        SpriteFontBase font = _fonts.GetFont(48);
        Vector2 size = font.MeasureString("PAUSED");
        _spriteBatch.DrawString(font, "PAUSED", center, Color.White, origin: size / 2f);
        // [/snippet:Centered]
    }

    private void Outline(Vector2 position)
    {
        // [snippet:Outline]
        _spriteBatch.DrawString(_fonts.GetFont(40), "+100", position, Color.Gold,
            effect: FontSystemEffect.Stroked, effectAmount: 3);
        // [/snippet:Outline]
    }

    private void Glow(Vector2 position)
    {
        // [snippet:Glow]
        // A blurred copy first, then the normal text on top.
        SpriteFontBase font = _fonts.GetFont(40);
        _spriteBatch.DrawString(font, "MAGIC", position - new Vector2(6), Color.Violet,
            effect: FontSystemEffect.Blurry, effectAmount: 6);
        _spriteBatch.DrawString(font, "MAGIC", position, Color.White);
        // [/snippet:Glow]
    }

    // [snippet:RichText]
    private RichTextLayout _hint;

    private void CreateHint(Texture2D crate)
    {
        RichTextDefaults.ImageResolver = name => new TextureFragment(crate);

        _hint = new RichTextLayout
        {
            Font = _fonts.GetFont(24),
            Width = 360,                    // wraps between words
            Text = "Bring me /c[gold]ten crates/cd /v[5]/i[crate]/v[0] and I'll " +
                   "open the /c[lightgreen]garden gate/cd for you.",
        };
    }
    // [/snippet:RichText]

    private void DrawHint(Vector2 position)
    {
        // [snippet:DrawRichText]
        _hint.Draw(_spriteBatch, position, Color.White);
        // [/snippet:DrawRichText]
    }

    // [snippet:Typewriter]
    private const float CharactersPerSecond = 40f;
    private readonly string _dialog = "Who goes there?\nSpeak, or taste my spear!";
    private float _typeTime;

    private void UpdateDialog(float dt) => _typeTime += dt;

    private void DrawDialog(Vector2 position)
    {
        int shown = Math.Min(_dialog.Length, (int)(_typeTime * CharactersPerSecond));
        // A part of the string, without creating a new one.
        var part = new StringSegment(_dialog, 0, shown);
        _spriteBatch.DrawString(_fonts.GetFont(24), part, position, Color.White);
    }
    // [/snippet:Typewriter]

    private void Fallback(byte[] japanese)
    {
        // [snippet:Fallback]
        _fonts.AddFont(japanese);           // used for what the first font doesn't have
        // [/snippet:Fallback]
    }

    protected override void UnloadContent() => _fonts.Dispose();
}
