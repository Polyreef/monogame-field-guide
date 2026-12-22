using System;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using Button = Gum.Forms.Controls.Button;

namespace NeonSwarm;

// [snippet:MenuScreen]
/// <summary>What the menus have in common: a glowing heading over a column.</summary>
public abstract class MenuScreen : UiScreen
{
    private readonly TextRuntime _heading;

    protected MenuScreen(NeonSwarmGame game, TextRuntime heading) : base(game) =>
        _heading = heading;

    protected new NeonSwarmGame Game => (NeonSwarmGame)base.Game;

    /// <summary>The controls, one below the other.</summary>
    protected StackPanel Column { get; } = new() { Spacing = 10 };

    /// <summary>Seconds since the screen appeared.</summary>
    protected float Time { get; private set; }

    public override void LoadContent()
    {
        base.LoadContent();
        Ui.AddChild(_heading);
        _heading.Anchor(Anchor.Top);
        _heading.Y = 130f;
        Ui.AddChild(Column);
        Column.Anchor(Anchor.Top);
        Column.Y = 300f;
    }

    public override void OnActivated()
    {
        base.OnActivated();
        Game.IsMouseVisible = true;
    }

    // The background may stay visible under the next screen, but not the controls.
    public override void OnDeactivated()
    {
        base.OnDeactivated();
        Ui.IsVisible = false;
    }

    public override void Update(GameTime gameTime)
    {
        Time += gameTime.GetElapsedSeconds();
        if (Game.Controls[GameAction.Back].Pressed())
            GoBack();
    }

    /// <summary>What Escape and the B button do.</summary>
    protected abstract void GoBack();

    /// <summary>Adds something to the column, centred.</summary>
    protected void Add(GraphicalUiElement element)
    {
        Column.AddChild(element);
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

    /// <summary>Darkens the screens below this one.</summary>
    protected void AddShade()
    {
        var shade = new RectangleRuntime
            { IsFilled = true, FillColor = Color.Black * 0.6f, StrokeWidth = 0 };
        Ui.AddChild(shade);
        shade.Dock(Dock.Fill);
    }
}
// [/snippet:MenuScreen]
