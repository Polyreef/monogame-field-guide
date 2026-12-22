using System;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Button = Gum.Forms.Controls.Button;

namespace LittleBlueHood;

// [snippet:MenuScreen]
/// <summary>What the menus have in common: a heading over a column of buttons.</summary>
public abstract class MenuScreen : UiScreen
{
    private readonly TextRuntime _heading;
    private readonly StackPanel _column = new() { Spacing = 12 };

    protected MenuScreen(LittleBlueHoodGame game, string heading, int size) : base(game)
        => _heading = Theme.Text(heading, size, Color.White, bold: true);

    protected new LittleBlueHoodGame Game => (LittleBlueHoodGame)base.Game;

    public override void LoadContent()
    {
        base.LoadContent();
        Ui.AddChild(_heading);
        _heading.Anchor(Anchor.Top);
        _heading.Y = 70f;
        Ui.AddChild(_column);
        _column.Anchor(Anchor.Top);
        _column.Y = 220f;
    }

    public override void OnActivated()
    {
        base.OnActivated();
        Game.IsMouseVisible = true;
    }

    public override void Update(GameTime gameTime)
    {
        if (Controls.Back.Pressed())
            GoBack();
    }

    /// <summary>What Escape and the B button do.</summary>
    protected abstract void GoBack();

    protected void Add(GraphicalUiElement element)
    {
        _column.AddChild(element);
        element.Anchor(Anchor.CenterHorizontally);
    }

    protected Button AddButton(string text, Action onClick)
    {
        Button button = Theme.Button(text);
        button.Click += (_, _) =>
        {
            Game.Sound.Play(Game.Assets.Click);
            onClick();
        };
        Add(button.Visual);
        return button;
    }

    /// <summary>Darkens the game behind the menu.</summary>
    protected void AddShade()
    {
        var shade = new RectangleRuntime
            { IsFilled = true, FillColor = Theme.Ink * 0.7f, StrokeWidth = 0 };
        Ui.AddChild(shade);
        shade.Dock(Dock.Fill);
    }
}
// [/snippet:MenuScreen]
