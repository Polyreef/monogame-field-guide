using Gum;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using KernSmith.Gum;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Button = Gum.Forms.Controls.Button;
using ButtonVisual = Gum.Forms.DefaultVisuals.V3.ButtonVisual;
using Styling = Gum.Forms.DefaultVisuals.V3.Styling;
using TextureAddress = Gum.Managers.TextureAddress;

namespace LittleBlueHood;

// [snippet:Theme]
/// <summary>Sets up Gum, the UI library, and makes texts and buttons.</summary>
public static class Theme
{
    public static readonly Color Gold = new(255, 211, 77);
    public static readonly Color Ink = new(27, 31, 58);
    private const string Font = "Space Grotesk";
    private const int ViewHeight = 720;       // the UI is designed for this height
    private static Texture2D _panel;

    public static void SetUp(LittleBlueHoodGame game)
    {
        GumService gum = GumService.Default;
        gum.Initialize(game);
        gum.EnableZoomToWindow(
            defaultZoom: game.Window.ClientBounds.Height / (float)ViewHeight);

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

        _panel = game.Assets.Panel;
        Styling style = Styling.ActiveStyle;
        style.Colors.Primary = new Color(74, 120, 208);
        style.Colors.Warning = Gold;                            // what has the focus
        style.Text.Normal.SetValue("Font", Font, "string");
        style.Text.Normal.SetValue("FontSize", 22, "int");

        // Make the fonts of the later screens too. Each takes about 20 milliseconds:
        // here, nobody notices, but the game would stop for a moment.
        Text(" ", 28, Color.White);
        foreach (int size in new[] { 30, 56, 64 })
            Text(" ", size, Color.White, bold: true);
    }

    private static void AddKeys(Gum.Forms.Input.Keys up, Gum.Forms.Input.Keys down)
    {
        FrameworkElement.UpKeyCombos.Add(
            new KeyCombo { PushedKey = up, IsTriggeredOnRepeat = true });
        FrameworkElement.DownKeyCombos.Add(
            new KeyCombo { PushedKey = down, IsTriggeredOnRepeat = true });
    }

    /// <summary>A button with the pixel-art frame from panel.png.</summary>
    public static Button Button(string text)
    {
        var button = new Button { Text = text, Width = 380, Height = 18 };
        NineSliceRuntime frame = ((ButtonVisual)button.Visual).Background;
        frame.Texture = _panel;
        frame.TextureAddress = TextureAddress.EntireTexture;
        frame.CustomFrameTextureCoordinateWidth = 3;
        frame.BorderScale = 4;                // as big as the game's pixels
        return button;
    }

    /// <summary>Text that's readable on any background: it has a hard shadow.</summary>
    public static TextRuntime Text(string text, int size, Color color,
        bool bold = false)
    {
        var result = new TextRuntime();
        result.SuspendLayout();               // makes one font instead of several
        result.Text = text;
        result.Font = Font;
        result.FontSize = size;
        result.IsBold = bold;
        result.Color = color;
        result.HasDropshadow = true;
        result.DropshadowColor = Ink;
        result.DropshadowOffsetX = 0f;
        result.DropshadowOffsetY = size / 14f;
        result.DropshadowBlur = 0;
        result.ResumeLayout();
        return result;
    }
}
// [/snippet:Theme]
