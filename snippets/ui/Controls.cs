using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace UI;

// [snippet:Button]
/// <summary>A clickable button with a label, drawn as a nine-slice panel.</summary>
public class Button
{
    public static readonly Color Ink = new Color(27, 31, 58);

    public Rectangle Bounds;
    public string Text;
    public bool Focused;               // chosen with the keyboard or a gamepad
    public bool Hovered { get; private set; }
    public event Action Clicked;

    private bool _pressed;             // the mouse button went down on this button

    public Button(string text, Rectangle bounds)
    {
        Text = text;
        Bounds = bounds;
    }

    /// <summary>Call every frame with the mouse position in UI coordinates.</summary>
    public void Update(Point mouse)
    {
        Hovered = Bounds.Contains(mouse);
        if (Hovered && Input.LeftClicked)
            _pressed = true;
        if (_pressed && !Input.LeftDown)
        {
            // Released: a click only if the mouse is still over the button, so the
            // player can change their mind by moving away before letting go.
            _pressed = false;
            if (Hovered)
                Click();
        }
    }

    public void Click() => Clicked?.Invoke();

    public void Draw(SpriteBatch spriteBatch, Texture2D panel, SpriteFont font)
    {
        bool down = _pressed && Hovered;
        Color color = down ? new Color(170, 180, 215)
            : Focused || Hovered ? new Color(255, 214, 110)
            : Color.White;
        Rectangle box = Bounds;
        if (down)
            box.Offset(0, 2);                          // looks pushed in
        NineSlice.Draw(spriteBatch, panel, box, 3, color, scale: 2);

        Vector2 size = font.MeasureString(Text);
        Vector2 position = box.Center.ToVector2() - size / 2f;
        position = new Vector2(MathF.Round(position.X), MathF.Round(position.Y));
        spriteBatch.DrawString(font, Text, position, Ink);
    }
}
// [/snippet:Button]

// [snippet:Menu]
/// <summary>
/// A list of buttons for the mouse, the keyboard and gamepads. One button always
/// has the focus, and Enter, Space or the gamepad's A button clicks it.
/// </summary>
public class Menu
{
    public readonly List<Button> Items = new();
    public event Action Back;                      // Escape or the gamepad's B button

    private int _focus;

    public void Update(Point mouse)
    {
        if (Items.Count == 0)
            return;

        if (Input.WasPressed(Keys.Up) || Input.WasPressed(Buttons.DPadUp)
            || Input.WasPressed(Buttons.LeftThumbstickUp))
            MoveFocus(-1);
        if (Input.WasPressed(Keys.Down) || Input.WasPressed(Buttons.DPadDown)
            || Input.WasPressed(Buttons.LeftThumbstickDown))
            MoveFocus(+1);

        for (int i = 0; i < Items.Count; i++)
        {
            Items[i].Update(mouse);
            // The mouse takes the focus only when it moves, so a mouse resting
            // over a button doesn't fight with the arrow keys.
            if (Items[i].Hovered && Input.MouseDelta != Point.Zero)
                _focus = i;
        }
        for (int i = 0; i < Items.Count; i++)
            Items[i].Focused = i == _focus;

        if (Input.WasPressed(Keys.Enter) || Input.WasPressed(Keys.Space)
            || Input.WasPressed(Buttons.A))
            Items[_focus].Click();
        if (Input.WasPressed(Keys.Escape) || Input.WasPressed(Buttons.B))
            Back?.Invoke();
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D panel, SpriteFont font)
    {
        foreach (Button item in Items)
            item.Draw(spriteBatch, panel, font);
    }

    // Wraps around: up from the first item goes to the last.
    private void MoveFocus(int step) =>
        _focus = (_focus + step + Items.Count) % Items.Count;
}
// [/snippet:Menu]
