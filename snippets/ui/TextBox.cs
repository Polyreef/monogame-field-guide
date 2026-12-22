using System;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace UI;

// [snippet:TextBox]
/// <summary>A one-line text field. Backspace deletes; Enter finishes.</summary>
public class TextBox : IDisposable
{
    public readonly StringBuilder Text = new();
    public Rectangle Bounds;
    public int MaxLength = 12;
    public bool Focused;
    public event Action<string> Submitted;

    private readonly GameWindow _window;
    private readonly SpriteFont _font;
    private float _caretTime;

    public TextBox(GameWindow window, SpriteFont font, Rectangle bounds)
    {
        _window = window;
        _font = font;
        Bounds = bounds;
        _window.TextInput += OnTextInput;
    }

    // Unsubscribe when the text box is thrown away. Otherwise the window keeps
    // it alive, and it goes on receiving keys.
    public void Dispose() => _window.TextInput -= OnTextInput;

    private void OnTextInput(object sender, TextInputEventArgs e)
    {
        if (!Focused)
            return;
        _caretTime = 0f;                         // keep the caret visible while typing
        if (e.Key == Keys.Back)
        {
            if (Text.Length > 0)
                Text.Length--;
        }
        else if (e.Key == Keys.Enter)
        {
            Submitted?.Invoke(Text.ToString());
        }
        else if (!char.IsControl(e.Character) && Text.Length < MaxLength
            && _font.Characters.Contains(e.Character))
        {
            Text.Append(e.Character);            // only characters the font has
        }
    }

    public void Update(float dt, Point mouse)
    {
        _caretTime += dt;
        if (Input.LeftClicked)
            Focused = Bounds.Contains(mouse);  // click inside: type; outside: stop
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D panel, Texture2D pixel)
    {
        Color background = Focused ? Color.White : new Color(200, 205, 225);
        NineSlice.Draw(spriteBatch, panel, Bounds, 3, background, scale: 2);
        int textTop = Bounds.Center.Y - _font.LineSpacing / 2;
        var position = new Vector2(Bounds.X + 10, textTop);
        spriteBatch.DrawString(_font, Text, position, Button.Ink);

        // The caret: a thin bar after the text, visible for half of every second.
        if (Focused && _caretTime % 1f < 0.5f)
        {
            int x = (int)(position.X + _font.MeasureString(Text).X) + 1;
            var caret = new Rectangle(x, (int)position.Y + 2, 2, _font.LineSpacing - 4);
            spriteBatch.Draw(pixel, caret, Button.Ink);
        }
    }
}
// [/snippet:TextBox]
