using System;
using System.IO;
using Apos.Input;
using Gum;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Screens;
using MonoGame.Extended.ViewportAdapters;

namespace NeonSwarm;

// [snippet:Game]
/// <summary>
/// Creates the window and everything the screens share, then shows the first one.
/// </summary>
public class NeonSwarmGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly ScreenManager _screens = new();

    public SpriteBatch SpriteBatch { get; private set; }
    /// <summary>Fits the view of 1280 x 720 units into any window.</summary>
    public ViewportAdapter View { get; private set; }
    public Assets Assets { get; private set; }
    public SoundManager Sound { get; } = new();
    public Controls Controls { get; }
    public Settings Settings { get; } = Settings.Load();
    public HighScoreTable HighScores { get; } = HighScoreTable.Load();

    public NeonSwarmGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = Tuning.ViewWidth,
            PreferredBackBufferHeight = Tuning.ViewHeight,
        };
        Content.RootDirectory = "Content";
        Window.Title = "Neon Swarm";
        Window.AllowUserResizing = true;
        Components.Add(_screens);
        Controls = new Controls(Settings.KeyMap);
    }

    protected override void LoadContent()
    {
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        Assets = new Assets(Content);
        InputHelper.Setup(this);
        InputHelper.GamePadDeadZone[0] = GamePadDeadZone.Circular;
    }

    protected override void Initialize()
    {
        base.Initialize();                    // LoadContent runs in here
        View = new BoxingViewportAdapter(Window, GraphicsDevice, Tuning.ViewWidth,
            Tuning.ViewHeight);
        Theme.SetUp(this);
        ApplySettings();
        _screens.ShowScreen(FirstScreen());
    }

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);
        View.Reset();                         // the mouse's position depends on it
        GumService.Default.Update(gameTime);  // buttons and sliders

        bool altEnter = KeyboardCondition.Held(Keys.LeftAlt)
            && KeyboardCondition.Pressed(Keys.Enter);
        if (altEnter || KeyboardCondition.Pressed(Keys.F11))
        {
            ToggleFullscreen();
            Settings.Save();                  // the next start looks the same
        }
        if (KeyboardCondition.Pressed(Keys.F12))
            TakeScreenshot();
        SaveScreenshotWhenReady();

        Sound.Update(gameTime);
        base.Update(gameTime);                // the active screen
        InputHelper.UpdateCleanup();
    }

    protected override void Draw(GameTime gameTime)
    {
        DrawScreenshotIfRequested(gameTime);
        GraphicsDevice.Clear(Color.Black);
        base.Draw(gameTime);                  // all visible screens
    }
    // [/snippet:Game]

    // [snippet:FirstScreen]
    /// <summary>
    /// The title screen, or with --autoplay on the command line, the game playing
    /// itself: dotnet run --project Platforms/DesktopGL -- --autoplay
    /// </summary>
    private UiScreen FirstScreen()
    {
        string[] arguments = Environment.GetCommandLineArgs();
        if (Array.IndexOf(arguments, "--autoplay") >= 0)
            return new AutoPilotScreen(this);
        return new TitleScreen(this);
    }
    // [/snippet:FirstScreen]

    // [snippet:Settings]
    /// <summary>Puts the player's choices into effect.</summary>
    public void ApplySettings()
    {
        Sound.MusicVolume = Settings.MusicVolume;
        Sound.EffectsVolume = Settings.EffectsVolume;
        if (_graphics.IsFullScreen != Settings.Fullscreen)
            ToggleFullscreen();
    }

    private Point _windowedSize = new(Tuning.ViewWidth, Tuning.ViewHeight);

    /// <summary>Borderless fullscreen at the monitor's resolution, and back.</summary>
    public void ToggleFullscreen()
    {
        if (!_graphics.IsFullScreen)
        {
            _windowedSize = new Point(_graphics.PreferredBackBufferWidth,
                _graphics.PreferredBackBufferHeight);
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
        Settings.Fullscreen = _graphics.IsFullScreen;
    }
    // [/snippet:Settings]

    // ---------------------------------------------------------------------
    // Screenshots (F12), as in Brick Breaker
    // ---------------------------------------------------------------------

    // [snippet:HiddenScreenshots]
    private RenderTarget2D _screenshot;
    private string _screenshotPath;
    private int _screenshotDelay;

    /// <summary>Saves the next frame as a PNG; by default in Pictures.</summary>
    public void TakeScreenshot(string path = null)
    {
        string folder = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        if (string.IsNullOrEmpty(folder))
            folder = AppContext.BaseDirectory;
        _screenshotPath = path
            ?? Path.Combine(folder, $"NeonSwarm-{DateTime.Now:yyyyMMdd-HHmmss}.png");
    }

    private void DrawScreenshotIfRequested(GameTime gameTime)
    {
        if (_screenshotPath == null || _screenshot != null)
            return;
        // Draw this frame a second time, into a texture that can be saved.
        Point size = GraphicsDevice.PresentationParameters.Bounds.Size;
        _screenshot = new RenderTarget2D(GraphicsDevice, size.X, size.Y);
        GraphicsDevice.SetRenderTarget(_screenshot);
        GraphicsDevice.Clear(Color.Black);
        base.Draw(gameTime);
        GraphicsDevice.SetRenderTarget(null);
        _screenshotDelay = 4;
    }

    private void SaveScreenshotWhenReady()
    {
        // Reading the texture a few frames after drawing it avoids getting an empty
        // image on some graphics backends.
        if (_screenshot == null || --_screenshotDelay > 0)
            return;
        // The UI's blending leaves see-through pixels. A picture shouldn't have any.
        var pixels = new Color[_screenshot.Width * _screenshot.Height];
        _screenshot.GetData(pixels);
        for (int i = 0; i < pixels.Length; i++)
            pixels[i].A = 255;
        _screenshot.SetData(pixels);
        try
        {
            using FileStream file = File.Create(_screenshotPath);
            _screenshot.SaveAsPng(file, _screenshot.Width, _screenshot.Height);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        _screenshot.Dispose();
        _screenshot = null;
        _screenshotPath = null;
    }
    // [/snippet:HiddenScreenshots]
// [snippet:Game]
}
// [/snippet:Game]
