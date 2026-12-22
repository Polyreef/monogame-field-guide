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
    private int _score = 1250;

    // [snippet:Fields]
    private SpriteFont _hud, _title;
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
        _spriteBatch.DrawString(_hud, text, new Vector2(screenWidth - 20 - width, 20), Color.White);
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

    // [snippet:TypeFields]
    private string _dialog = "";
    private float _typeTime;
    private const float CharactersPerSecond = 40f;

    public void ShowDialog(string text, float width)
    {
        // wrap first, so words never jump lines
        _dialog = TextHelpers.Wrap(_hud, text, width);
        _typeTime = 0f;
    }
    // [/snippet:TypeFields]

    private void Typewriter(GameTime gameTime, Vector2 position)
    {
        // [snippet:Typewriter]
        // In Update:
        _typeTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

        // In Draw:
        int shown = Math.Min(_dialog.Length, (int)(_typeTime * CharactersPerSecond));
        _spriteBatch.DrawString(_hud, _dialog.Substring(0, shown), position, Color.White);
        // [/snippet:Typewriter]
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
        string e = TimeSpan.FromSeconds(time).ToString(@"m\:ss\.ff", inv);   // "1:23.45"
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

public static class TextHelpers
{
    // [snippet:Centered]
    /// <summary>Draws text centred on a point, snapped to whole pixels so it stays crisp.</summary>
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

    // [snippet:Effects]
    /// <summary>A drop shadow: the same text, darker and offset, drawn first.</summary>
    public static void DrawShadowed(this SpriteBatch batch, SpriteFont font, string text,
        Vector2 position, Color color, Color shadow, int offset = 2)
    {
        batch.DrawString(font, text, position + new Vector2(offset, offset), shadow);
        batch.DrawString(font, text, position, color);
    }

    /// <summary>An outline: the text drawn 8 times around the position, then once on top.</summary>
    public static void DrawOutlined(this SpriteBatch batch, SpriteFont font, string text,
        Vector2 position, Color color, Color outline, int thickness = 2)
    {
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                if (x != 0 || y != 0)
                    batch.DrawString(font, text, position + new Vector2(x, y) * thickness,
                        outline);
        batch.DrawString(font, text, position, color);
    }
    // [/snippet:Effects]

    // [snippet:Wrap]
    /// <summary>Inserts line breaks so no line is wider than maxWidth pixels.</summary>
    public static string Wrap(SpriteFont font, string text, float maxWidth)
    {
        var result = new StringBuilder();
        float spaceWidth = font.MeasureString(" ").X;
        string[] paragraphs = text.Split('\n');

        for (int p = 0; p < paragraphs.Length; p++)
        {
            float lineWidth = 0f;
            foreach (string word in paragraphs[p].Split(' '))
            {
                float wordWidth = font.MeasureString(word).X;
                if (lineWidth > 0f && lineWidth + spaceWidth + wordWidth > maxWidth)
                {
                    result.Append('\n');                 // no room: start a new line
                    lineWidth = 0f;
                }
                else if (lineWidth > 0f)
                {
                    result.Append(' ');
                    lineWidth += spaceWidth;
                }
                result.Append(word);
                lineWidth += wordWidth;
            }
            if (p < paragraphs.Length - 1)
                result.Append('\n');                     // keep the original line breaks
        }
        return result.ToString();
    }
    // [/snippet:Wrap]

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
}
