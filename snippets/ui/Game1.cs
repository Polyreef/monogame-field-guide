using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
// [snippet:Usings]
using Gum;
using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Button = Gum.Forms.Controls.Button;
// [/snippet:Usings]
// [snippet:FontUsing]
using KernSmith.Gum;
// [/snippet:FontUsing]
// [snippet:StyleUsing]
using Styling = Gum.Forms.DefaultVisuals.V3.Styling;
// [/snippet:StyleUsing]
using ButtonVisual = Gum.Forms.DefaultVisuals.V3.ButtonVisual;
using TextureAddress = Gum.Managers.TextureAddress;

namespace UI;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private StackPanel _menu;
    private Texture2D _panel;

    // [snippet:Constructor]
    // A short name for Gum's one service object.
    private static GumService GumUI => GumService.Default;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720,
        };
        Content.RootDirectory = "Content";
        Window.AllowUserResizing = true;
        IsMouseVisible = true;
    }
    // [/snippet:Constructor]

    protected override void Initialize()
    {
        base.Initialize();
        // [snippet:Setup]
        GumUI.Initialize(this);
        GumUI.EnableZoomToWindow();          // the UI grows and shrinks with the window
        // [/snippet:Setup]
        SetUpFont();
        SetUpInput();
        SetUpStyle();
        ShowTitle();
    }

    protected override void LoadContent()
    {
        _panel = Content.Load<Texture2D>("Sprites/panel");
    }

    private static void SetUpFont()
    {
        // [snippet:Font]
        GumUI.UseKernSmith();
        KernSmithFontCreator.RegisterFont("Space Grotesk",
            "Fonts/SpaceGrotesk-Medium.ttf");
        KernSmithFontCreator.RegisterFont("Space Grotesk",
            "Fonts/SpaceGrotesk-Bold.ttf", style: "Bold");
        TextRuntime.UseFontOversampling = true;     // sharp at any window size
        TextRuntime.UseAutomaticFontGrowth = true;  // adds missing characters
        // [/snippet:Font]
    }

    private static void SetUpInput()
    {
        // [snippet:Focus]
        GumUI.UseKeyboardDefaults();                // Tab, Enter and Space
        GumUI.UseGamepadDefaults();                 // D-pad, left stick and A

        // The arrow keys aren't included, so add up and down.
        FrameworkElement.UpKeyCombos.Add(new KeyCombo
            { PushedKey = Gum.Forms.Input.Keys.Up, IsTriggeredOnRepeat = true });
        FrameworkElement.DownKeyCombos.Add(new KeyCombo
            { PushedKey = Gum.Forms.Input.Keys.Down, IsTriggeredOnRepeat = true });
        // [/snippet:Focus]
    }

    private static void SetUpStyle()
    {
        // [snippet:Style]
        Styling style = Styling.ActiveStyle;
        style.Colors.Primary = new Color(70, 90, 170);          // buttons
        style.Colors.InputBackground = new Color(30, 36, 70);   // text boxes, sliders
        style.Colors.Warning = new Color(255, 210, 90);         // the focus
        style.Text.Normal.SetValue("Font", "Space Grotesk", "string");
        style.Text.Normal.SetValue("FontSize", 24, "int");
        // [/snippet:Style]
    }

    // [snippet:Title]
    private void ShowTitle()
    {
        OpenMenu();
        Button play = AddButton("Play", StartGame);
        AddButton("Options", ShowOptions);
        AddButton("Quit", Exit);
        play.IsFocused = true;               // where the keyboard and gamepad start
    }

    private void OpenMenu()
    {
        _menu?.RemoveFromRoot();             // close the one that's open
        _menu = new StackPanel { Spacing = 10 };
        _menu.AddToRoot();
        _menu.Anchor(Anchor.Center);
    }

    private Button AddButton(string text, Action onClick)
    {
        var button = new Button { Text = text, Width = 280, Height = 14 };
        button.Click += (_, _) => onClick();
        _menu.AddChild(button);
        return button;
    }
    // [/snippet:Title]

    private void UsePanelTexture(Button button)
    {
        // [snippet:ButtonTexture]
        NineSliceRuntime background = ((ButtonVisual)button.Visual).Background;
        background.Texture = _panel;
        background.TextureAddress = TextureAddress.EntireTexture;
        background.CustomFrameTextureCoordinateWidth = 3;
        background.BorderScale = 4;
        // [/snippet:ButtonTexture]
    }

    // [snippet:Options]
    private void ShowOptions()
    {
        OpenMenu();
        _menu.AddChild(new Label { Text = "Music volume" });
        var volume = new Slider
        {
            Width = 280, Minimum = 0, Maximum = 1, SmallChange = 0.1,
            Value = MediaPlayer.Volume,
        };
        volume.ValueChanged += (_, _) => MediaPlayer.Volume = (float)volume.Value;
        _menu.AddChild(volume);

        var fullScreen = new CheckBox
        {
            Text = "Full screen", Width = 280, IsChecked = _graphics.IsFullScreen,
        };
        fullScreen.Click += (_, _) => _graphics.ToggleFullScreen();
        _menu.AddChild(fullScreen);

        AddButton("Back", ShowTitle);
        volume.IsFocused = true;
    }
    // [/snippet:Options]

    // [snippet:TextBox]
    private string _playerName = "";

    private void AddNameBox()
    {
        var name = new TextBox
        {
            Width = 280, Height = 40, Placeholder = "Your name", MaxLength = 12,
            Text = _playerName,
        };
        name.TextChanged += (_, _) => _playerName = name.Text;
        _menu.AddChild(name);
    }
    // [/snippet:TextBox]

    // [snippet:Dialog]
    private void AskToQuit()
    {
        var dialog = new Panel();
        dialog.Anchor(Anchor.Center);
        dialog.WidthUnits = dialog.HeightUnits = DimensionUnitType.Absolute;
        dialog.Width = 420;
        dialog.Height = 180;
        GumUI.ModalRoot.AddChild(dialog);    // on top, and everything else is blocked

        // [snippet:NineSlice]
        var background = new NineSliceRuntime
        {
            Texture = _panel,                        // the 16 × 16 picture
            CustomFrameTextureCoordinateWidth = 3,   // its border is 3 pixels wide
            BorderScale = 4,                         // drawn four times as big
            Color = new Color(60, 74, 140),          // tints the light grey picture
        };
        dialog.AddChild(background);
        background.Dock(Dock.Fill);                  // as big as the dialog
        // [/snippet:NineSlice]

        var question = new Label { Text = "Quit to the title?" };
        dialog.AddChild(question);
        question.Anchor(Anchor.Top);
        question.Y = 30;

        AddAnswer("Yes", Anchor.BottomLeft, 20).Click += (_, _) => ShowTitle();
        AddAnswer("No", Anchor.BottomRight, -20).IsFocused = true;

        Button AddAnswer(string text, Anchor corner, float x)
        {
            var button = new Button { Text = text, Width = 180, Height = 14 };
            dialog.AddChild(button);
            button.Anchor(corner);
            button.X = x;                    // away from the edge
            button.Y = -20;
            button.Click += (_, _) => GumUI.ModalRoot.RemoveChild(dialog);
            return button;
        }
    }
    // [/snippet:Dialog]

    // [snippet:HudUse]
    private Hud _hud;

    private void StartGame()
    {
        _menu.RemoveFromRoot();                     // close the title menu
        _menu = null;
        _hud = new Hud(Content.Load<Texture2D>("Sprites/heart"));
    }
    // [/snippet:HudUse]

    private static bool IsMouseOverControl()
    {
        // [snippet:MouseOver]
        // A HUD's panel covers the whole screen, so panels don't count.
        bool overControl = GumUI.Cursor.FrameworkElementOver is not (null or Panel);
        // [/snippet:MouseOver]
        return overControl;
    }

    // [snippet:Loop]
    protected override void Update(GameTime gameTime)
    {
        GumUI.Update(gameTime);
        // …your game…
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(40, 46, 80));
        // …your game…
        GumUI.Draw();                        // last, so the UI is on top
        base.Draw(gameTime);
    }
    // [/snippet:Loop]
}
