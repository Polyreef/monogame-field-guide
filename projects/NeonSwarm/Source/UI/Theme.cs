using Gum;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using KernSmith.Gum;
using Microsoft.Xna.Framework;
using Button = Gum.Forms.Controls.Button;
using ButtonVisual = Gum.Forms.DefaultVisuals.V3.ButtonVisual;
using Styling = Gum.Forms.DefaultVisuals.V3.Styling;

namespace NeonSwarm;

// [snippet:Theme]
/// <summary>Sets up Gum, the UI library: its font, its keys and its colours.</summary>
public static class Theme
{
    public const int HeadingSize = 56, TextSize = 22, ScoreSize = 26;
    private const string Font = "Space Grotesk";

    public static void SetUp(Game game)
    {
        GumService gum = GumService.Default;
        gum.Initialize(game);
        // The UI is designed for a window that's 720 pixels high.
        gum.EnableZoomToWindow(
            defaultZoom: game.Window.ClientBounds.Height / (float)Tuning.ViewHeight);

        gum.UseKernSmith();
        KernSmithFontCreator.RegisterFont(Font, "Fonts/SpaceGrotesk-Medium.ttf");
        KernSmithFontCreator.RegisterFont(Font, "Fonts/SpaceGrotesk-Bold.ttf",
            style: "Bold");
        TextRuntime.UseFontOversampling = true;
        TextRuntime.UseAutomaticFontGrowth = true;

        gum.UseKeyboardDefaults();
        gum.UseGamepadDefaults();
        AddKeys(Gum.Forms.Input.Keys.Up, Gum.Forms.Input.Keys.Down);
        AddKeys(Gum.Forms.Input.Keys.W, Gum.Forms.Input.Keys.S);

        Styling style = Styling.ActiveStyle;
        style.Colors.Primary = new Color(30, 52, 118);
        style.Colors.InputBackground = new Color(22, 30, 66);
        style.Colors.Warning = Palette.Highlight;               // what has the focus
        style.Colors.TextPrimary = Palette.Text;
        style.Text.Normal.SetValue("Font", Font, "string");
        style.Text.Normal.SetValue("FontSize", TextSize, "int");

        // A font is made when a text first asks for it, and that takes longer than a
        // frame. So ask for the ones that the game needs now, before anything moves.
        GlowingText("", HeadingSize, Color.White);
        Text("", ScoreSize, Color.White);
    }

    private static void AddKeys(Gum.Forms.Input.Keys up, Gum.Forms.Input.Keys down)
    {
        FrameworkElement.UpKeyCombos.Add(
            new KeyCombo { PushedKey = up, IsTriggeredOnRepeat = true });
        FrameworkElement.DownKeyCombos.Add(
            new KeyCombo { PushedKey = down, IsTriggeredOnRepeat = true });
    }

    /// <summary>A button that's only an outline, like the enemies.</summary>
    public static Button Button(string text)
    {
        // Height is how much higher than its text the button is.
        var button = new Button { Text = text, Width = 280, Height = 14 };
        var visual = (ButtonVisual)button.Visual;
        visual.Background.ApplyState(Styling.ActiveStyle.NineSlice.Outlined);
        visual.BackgroundColor = Palette.Border;
        return button;
    }

    public static TextRuntime Text(string text, int size, Color color) => new()
    {
        Text = text, Font = Font, FontSize = size, Color = color,
    };

    /// <summary>
    /// Bold text with a glow. The glow is a shadow: it's as bright as the text,
    /// blurred, and straight behind it instead of below.
    /// </summary>
    public static TextRuntime GlowingText(string text, int size, Color color)
    {
        var glowing = new TextRuntime();
        // Gum makes a new font after every change to one of these properties. While
        // the layout is suspended, it waits and makes only the last one.
        glowing.SuspendLayout();
        glowing.Text = text;
        glowing.Color = color;
        glowing.Font = Font;
        glowing.FontSize = size;
        glowing.IsBold = true;
        glowing.HasDropshadow = true;
        glowing.DropshadowColor = color * 0.8f;
        glowing.DropshadowOffsetY = 0f;
        glowing.DropshadowBlur = size / 6;
        glowing.ResumeLayout();
        return glowing;
    }
}
// [/snippet:Theme]
