using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace NeonSwarm;

// [snippet:Game]
/// <summary>
/// Creates the window and the shared services, then hands over to the scenes.
/// </summary>
public class NeonSwarmGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    public VirtualScreen Screen { get; private set; }
    public SceneManager Scenes { get; private set; }
    public Assets Assets { get; private set; }
    public SoundManager Sound { get; } = new();
    public HighScoreTable HighScores { get; private set; }

    public NeonSwarmGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = Tuning.ScreenWidth,
            PreferredBackBufferHeight = Tuning.ScreenHeight,
        };
        Content.RootDirectory = "Content";
        Window.Title = "Neon Swarm";
        Window.AllowUserResizing = true;
        IsMouseVisible = false;               // the game draws its own crosshair
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        Screen = new VirtualScreen(GraphicsDevice, Tuning.ScreenWidth,
            Tuning.ScreenHeight);
        Assets = new Assets(Content, GraphicsDevice);
        HighScores = HighScoreTable.Load();
        Sound.MusicVolume = 0.5f;

        Scenes = new SceneManager(this);
        Scenes.Change(FirstScene(), fadeSeconds: 0f);
    }

    protected override void Update(GameTime gameTime)
    {
        Input.Update();
        if (Input.WasPressed(Keys.F11)
            || (MenuInput.AltDown && Input.WasPressed(Keys.Enter)))
            ToggleFullscreen();
        if (Input.WasPressed(Keys.F12))
            TakeScreenshot();

        Sound.Update(gameTime);
        Scenes.Update(gameTime);
        SaveScreenshotWhenReady();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        DrawScreenshotIfRequested(gameTime);

        // Every scene draws at 1280 x 720; the virtual screen scales that to the
        // window, with bars if the shapes don't match.
        Screen.BeginDraw();
        Scenes.Draw(gameTime, _spriteBatch);
        Screen.EndDraw(_spriteBatch, SamplerState.LinearClamp);
        base.Draw(gameTime);
    }
    // [/snippet:Game]

    // [snippet:FirstScene]
    /// <summary>
    /// The title screen, or with --autoplay on the command line, the game playing
    /// itself: dotnet run --project Platforms/DesktopGL -- --autoplay
    /// </summary>
    private Scene FirstScene()
    {
        string[] arguments = Environment.GetCommandLineArgs();
        if (Array.IndexOf(arguments, "--autoplay") >= 0)
            return new AutoPilotScene(this);
        return new TitleScene(this);
    }
    // [/snippet:FirstScene]

    // [snippet:Fullscreen]
    private Point _windowedSize = new(Tuning.ScreenWidth, Tuning.ScreenHeight);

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
    }
    // [/snippet:Fullscreen]

    // ---------------------------------------------------------------------
    // Screenshots (F12), as in Brick Breaker
    // ---------------------------------------------------------------------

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
        _screenshot = new RenderTarget2D(GraphicsDevice, Tuning.ScreenWidth,
            Tuning.ScreenHeight);
        GraphicsDevice.SetRenderTarget(_screenshot);
        Scenes.Draw(gameTime, _spriteBatch);
        GraphicsDevice.SetRenderTarget(null);
        _screenshotDelay = 2;
    }

    private void SaveScreenshotWhenReady()
    {
        // Reading the texture a couple of frames after drawing it avoids getting
        // an empty image on some graphics backends.
        if (_screenshot == null || --_screenshotDelay > 0)
            return;
        try
        {
            using FileStream file = File.Create(_screenshotPath);
            _screenshot.SaveAsPng(file, Tuning.ScreenWidth, Tuning.ScreenHeight);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        _screenshot.Dispose();
        _screenshot = null;
        _screenshotPath = null;
    }
}
