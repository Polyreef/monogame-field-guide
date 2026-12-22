// Copied from the UI chapter of the MonoGame Field Guide.
using Gum;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;

namespace LittleBlueHood;

/// <summary>A screen with its own UI, which comes and goes with it.</summary>
public abstract class UiScreen : GameScreen
{
    private object _focused;

    protected UiScreen(Game game) : base(game) { }

    protected Panel Ui { get; } = new();

    public override void LoadContent()
    {
        Ui.AddToRoot();
        Ui.Dock(Dock.Fill);
    }

    public override void UnloadContent() => Ui.RemoveFromRoot();

    public override void OnActivated()
    {
        Ui.IsVisible = true;
        Ui.Visual.IsInputBlocked = false;
        if (_focused is FrameworkElement control)
            control.IsFocused = true;               // continue where the player was
    }

    // Another screen is on top now, so these controls mustn't react any more.
    public override void OnDeactivated()
    {
        _focused = InteractiveGue.CurrentInputReceiver;
        Ui.IsVisible = DrawWhenInactive;
        Ui.Visual.IsInputBlocked = true;
    }

    // The top screen draws the UI of all of them. Call this last in your Draw.
    public override void Draw(GameTime gameTime)
    {
        if (!IsActive)
            return;
        // The UI needs the whole window, but a camera may have set a smaller viewport.
        GraphicsDevice.Viewport =
            new Viewport(GraphicsDevice.PresentationParameters.Bounds);
        GumService.Default.Draw();
    }
}
