// Code for the text chapter.
using System;
using System.Globalization;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Text;

public class TextGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // [snippet:Fields]
    private SpriteFont _hud, _title;
    private int _score = 1250;
    // [/snippet:Fields]

    public TextGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        // [snippet:Load]
        _hud = Content.Load<SpriteFont>("Fonts/Hud");
        _title = Content.Load<SpriteFont>("Fonts/Title");
        // [/snippet:Load]
    }

    private void Basic()
    {
        // [snippet:Basic]
        _spriteBatch.Begin();
        _spriteBatch.DrawString(_hud, "Hello, MonoGame!", new Vector2(20, 20), Color.White);
        _spriteBatch.DrawString(_hud, $"Score: {_score}", new Vector2(20, 50), Color.Gold);
        _spriteBatch.End();
        // [/snippet:Basic]
    }

    private void Full()
    {
        // [snippet:Full]
        _spriteBatch.DrawString(_title, "PAUSED", new Vector2(400, 240), Color.White,
            0f,                    // rotation
            Vector2.Zero,          // origin
            1f,                    // scale (a float or a Vector2)
            SpriteEffects.None,
            0f);                   // layerDepth
        // [/snippet:Full]
    }

    private void RightAligned()
    {
        // [snippet:Right]
        string text = $"Score: {_score}";
        float width = _hud.MeasureString(text).X;
        int screenWidth = GraphicsDevice.Viewport.Width;
        _spriteBatch.DrawString(_hud, text, new Vector2(screenWidth - 20 - width, 20),
            Color.White);
        // [/snippet:Right]
    }

    // [snippet:CachedFields]
    private readonly StringBuilder _scoreText = new StringBuilder();
    private int _shownScore = -1;
    // [/snippet:CachedFields]

    private void Cached()
    {
        // [snippet:Cached]
        if (_score != _shownScore)            // rebuild the text only when the number changes
        {
            _shownScore = _score;
            _scoreText.Clear().Append("Score: ").Append(_score);
        }
        _spriteBatch.DrawString(_hud, _scoreText, new Vector2(20, 20), Color.White);
        // [/snippet:Cached]
    }

    private void Spacing()
    {
        // [snippet:Spacing]
        _hud.LineSpacing = 30;     // pixels from one line to the next
        _hud.Spacing = 1f;         // extra pixels between characters
        // [/snippet:Spacing]
    }

    private static void Formats()
    {
        int score = 1234567;
        float time = 83.456f;
        // [snippet:Formats]
        var inv = CultureInfo.InvariantCulture;
        string a = score.ToString("N0", inv);                    // "1,234,567"
        string b = score.ToString("D8");                         // "01234567"
        string c = time.ToString("0.0", inv) + "s";              // "83.5s"
        string d = $"{(int)time / 60}:{(int)time % 60:00}";      // "1:23"
        string e = TimeSpan.FromSeconds(time).ToString(@"m\:ss\.ff", inv); // "1:23.45"
        // [/snippet:Formats]
    }

    private static void Invariant()
    {
        // [snippet:Invariant]
        // At the very start of the program (Program.cs), before the game is created:
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        // [/snippet:Invariant]
    }
}

// [snippet:Centered]
public static class TextHelpers
{
// [/snippet:Centered]
    // [snippet:Shadow]
    /// <summary>A drop shadow: the same text, darker and offset, drawn first.</summary>
    public static void DrawShadowed(this SpriteBatch batch, SpriteFont font, string text,
        Vector2 position, Color color, Color shadow, int offset = 2)
    {
        batch.DrawString(font, text, position + new Vector2(offset, offset), shadow);
        batch.DrawString(font, text, position, color);
    }
    // [/snippet:Shadow]

    // [snippet:Centered]
    /// <summary>Draws text centred on a point, on whole pixels so it stays crisp.</summary>
    public static void DrawCentered(this SpriteBatch batch, SpriteFont font, string text,
        Vector2 center, Color color, float scale = 1f)
    {
        Vector2 size = font.MeasureString(text);
        Vector2 origin = new Vector2(MathF.Round(size.X / 2f), MathF.Round(size.Y / 2f));
        Vector2 position = new Vector2(MathF.Round(center.X), MathF.Round(center.Y));
        batch.DrawString(font, text, position, color, 0f, origin, scale,
            SpriteEffects.None, 0f);
    }
    // [/snippet:Centered]

    // [snippet:Sanitize]
    /// <summary>Replaces characters the font can't draw, such as tabs or emoji.</summary>
    public static string MakeDrawable(SpriteFont font, string text, char replacement = '?')
    {
        var result = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            if (c == '\n' || c == '\r' || font.Characters.Contains(c)) result.Append(c);
            else if (c == '\t') result.Append("    ");
            else result.Append(replacement);
        }
        return result.ToString();
    }
    // [/snippet:Sanitize]
// [snippet:Centered]
}
// [/snippet:Centered]
