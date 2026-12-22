using Gum;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using Button = Gum.Forms.Controls.Button;

namespace UI;

// [snippet:UiScreen]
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
// [/snippet:UiScreen]

// [snippet:PauseScreen]
public class PauseScreen : UiScreen
{
    public PauseScreen(Game game) : base(game) { }

    public override void LoadContent()
    {
        base.LoadContent();

        // Darkens the game and the HUD.
        var shade = new RectangleRuntime
            { IsFilled = true, FillColor = Color.Black * 0.6f, StrokeWidth = 0 };
        Ui.AddChild(shade);
        shade.Dock(Dock.Fill);

        var menu = new StackPanel { Spacing = 10 };
        Ui.AddChild(menu);
        menu.Anchor(Anchor.Center);
        menu.AddChild(new Label { Text = "Paused" });

        var resume = new Button { Text = "Resume", Width = 280, Height = 14 };
        resume.Click += (_, _) => ScreenManager.CloseScreen();
        menu.AddChild(resume);
        resume.IsFocused = true;
    }

    public override void Update(GameTime gameTime) { }
}
// [/snippet:PauseScreen]
