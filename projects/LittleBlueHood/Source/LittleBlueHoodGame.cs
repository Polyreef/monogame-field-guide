using System;
using Apos.Input;
using Gum;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using MonoGame.Extended.Screens;

namespace LittleBlueHood;

// [snippet:Game]
/// <summary>
/// Creates the window and what the screens share, then shows the first screen.
/// </summary>
public class LittleBlueHoodGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly ScreenManager _screens = new();

    public SpriteBatch SpriteBatch { get; private set; }
    /// <summary>The level is drawn into this small picture, then scaled up.</summary>
    public VirtualScreen Screen { get; private set; }
    public Assets Assets { get; private set; }
    public SoundManager Sound { get; } = new() { MusicVolume = 0.6f };
    public Progress Progress { get; } = Progress.Load();

    public LittleBlueHoodGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = LevelView.Width * 4,
            PreferredBackBufferHeight = LevelView.Height * 4,
        };
        Content.RootDirectory = "Content";
        Window.Title = "Little Blue Hood";
        Window.AllowUserResizing = true;
        Components.Add(_screens);
    }

    protected override void LoadContent()
    {
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        Screen = new VirtualScreen(GraphicsDevice, LevelView.Width, LevelView.Height);
        Assets = new Assets(Content, GraphicsDevice);
        InputHelper.Setup(this);
        for (int i = 0; i < InputHelper.GamePadDeadZone.Length; i++)
            InputHelper.GamePadDeadZone[i] = GamePadDeadZone.Circular;
    }

    protected override void Initialize()
    {
        base.Initialize();                    // LoadContent runs in here
        Theme.SetUp(this);
        Sound.PlayMusic(Assets.Music);
        _screens.ShowScreen(FirstScreen());
    }

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);
        GumService.Default.Update(gameTime);  // the menus' buttons

        bool altEnter = KeyboardCondition.Held(Keys.LeftAlt)
            && KeyboardCondition.Pressed(Keys.Enter);
        if (altEnter || KeyboardCondition.Pressed(Keys.F11))
            ToggleFullscreen();
        if (KeyboardCondition.Pressed(Keys.M))
            MediaPlayer.IsMuted = !MediaPlayer.IsMuted;

        Sound.Update(gameTime);
        base.Update(gameTime);                // the active screen
        InputHelper.UpdateCleanup();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        base.Draw(gameTime);                  // all visible screens
    }
    // [/snippet:Game]

    // [snippet:FirstScreen]
    /// <summary>
    /// The title screen, or with a number on the command line, that level:
    /// dotnet run --project Platforms/DesktopGL -- --level 2
    /// </summary>
    private UiScreen FirstScreen()
    {
        string[] arguments = Environment.GetCommandLineArgs();
        int option = Array.IndexOf(arguments, "--level") + 1;
        if (option > 0 && option < arguments.Length
            && int.TryParse(arguments[option], out int level)
            && level >= 1 && level <= Assets.Levels.Length)
            return new PlayScreen(this, level - 1);
        return new TitleScreen(this);
    }
    // [/snippet:FirstScreen]

    // [snippet:HiddenFullscreen]
    private Point _windowedSize;

    /// <summary>Borderless fullscreen at the monitor's resolution, and back.</summary>
    private void ToggleFullscreen()
    {
        if (!_graphics.IsFullScreen)
        {
            _windowedSize = Window.ClientBounds.Size;
            DisplayMode display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            _graphics.PreferredBackBufferWidth = display.Width;
            _graphics.PreferredBackBufferHeight = display.Height;
            _graphics.HardwareModeSwitch = false;
            _graphics.IsFullScreen = true;
        }
        else
        {
            _graphics.PreferredBackBufferWidth = _windowedSize.X;
            _graphics.PreferredBackBufferHeight = _windowedSize.Y;
            _graphics.IsFullScreen = false;
        }
        _graphics.ApplyChanges();
    }
    // [/snippet:HiddenFullscreen]
// [snippet:Game]
}
// [/snippet:Game]
