// Code for the window and graphics chapter.
using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace WindowAndGraphics;

public class WindowGame : Game
{
    private readonly GraphicsDeviceManager _graphics;

    // [snippet:Constructor]
    public WindowGame()
    {
        _graphics = new GraphicsDeviceManager(this);

        // Settings made here are applied when the window is first created.
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.IsFullScreen = false;
        _graphics.SynchronizeWithVerticalRetrace = true;   // vsync (the default)

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "My Game";
    }
    // [/snippet:Constructor]

    // [snippet:SetResolution]
    // Changing the resolution after startup: set the preferences, then apply them.
    public void SetResolution(int width, int height)
    {
        _graphics.PreferredBackBufferWidth = width;
        _graphics.PreferredBackBufferHeight = height;
        _graphics.ApplyChanges();
    }
    // [/snippet:SetResolution]

    // [snippet:Fullscreen]
    private Point _windowedSize = new Point(1280, 720);

    public void ToggleFullscreen()
    {
        if (!_graphics.IsFullScreen)
        {
            // Remember the windowed size, then fill the monitor at its own resolution.
            _windowedSize = new Point(_graphics.PreferredBackBufferWidth,
                _graphics.PreferredBackBufferHeight);
            DisplayMode display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            _graphics.PreferredBackBufferWidth = display.Width;
            _graphics.PreferredBackBufferHeight = display.Height;
            _graphics.HardwareModeSwitch = false;  // borderless fullscreen: fast Alt+Tab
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

    // [snippet:AltEnter]
    private KeyboardState _keyboard, _previousKeyboard;

    protected override void Update(GameTime gameTime)
    {
        _previousKeyboard = _keyboard;
        _keyboard = Keyboard.GetState();

        bool alt = _keyboard.IsKeyDown(Keys.LeftAlt)
            || _keyboard.IsKeyDown(Keys.RightAlt);
        if ((alt && Pressed(Keys.Enter)) || Pressed(Keys.F11))
            ToggleFullscreen();

        base.Update(gameTime);
    }

    // True only in the frame in which the key went down.
    private bool Pressed(Keys key) =>
        _keyboard.IsKeyDown(key) && _previousKeyboard.IsKeyUp(key);
    // [/snippet:AltEnter]

    // [snippet:Resizable]
    private bool _isResizing;

    protected override void Initialize()
    {
        Window.AllowUserResizing = true;
        Window.ClientSizeChanged += OnClientSizeChanged;
        base.Initialize();
    }

    private void OnClientSizeChanged(object sender, EventArgs e)
    {
        Rectangle bounds = Window.ClientBounds;
        if (_isResizing || bounds.Width <= 0 || bounds.Height <= 0)
            return;   // ignore our own changes, and minimised windows

        if (bounds.Width != _graphics.PreferredBackBufferWidth ||
            bounds.Height != _graphics.PreferredBackBufferHeight)
        {
            // Keep the back buffer (and our stored preferences) in step with the window.
            _isResizing = true;
            _graphics.PreferredBackBufferWidth = bounds.Width;
            _graphics.PreferredBackBufferHeight = bounds.Height;
            _graphics.ApplyChanges();
            _isResizing = false;
        }
    }
    // [/snippet:Resizable]

    private void ListModes()
    {
        // [snippet:DisplayModes]
        GraphicsAdapter adapter = GraphicsAdapter.DefaultAdapter;
        DisplayMode current = adapter.CurrentDisplayMode;
        Console.WriteLine($"Desktop: {current.Width}x{current.Height}");

        // Every resolution the monitor supports, largest first, without duplicates.
        var sizes = adapter.SupportedDisplayModes
            .Select(m => new Point(m.Width, m.Height))
            .Distinct()
            .OrderByDescending(p => p.X * p.Y);
        foreach (Point size in sizes)
            Console.WriteLine($"{size.X}x{size.Y}");
        // [/snippet:DisplayModes]
    }

    private void WindowOptions()
    {
        // [snippet:WindowOptions]
        Window.Title = "Neon Swarm: wave 3";        // change the title at any time
        Window.IsBorderless = true;                  // hide the title bar and border
        Window.Position = new Point(100, 100);       // move the window (desktop only)
        Window.AllowAltF4 = false;                   // let the game handle Alt+F4 itself
        IsMouseVisible = false;                      // hide the OS cursor over the window
        // [/snippet:WindowOptions]
    }

    // [snippet:Draw]
    protected override void Draw(GameTime gameTime)
    {
        // Size of the area you're drawing to right now.
        Viewport viewport = GraphicsDevice.Viewport;
        int width = viewport.Width, height = viewport.Height;

        GraphicsDevice.Clear(new Color(24, 26, 46));   // red, green, blue from 0 to 255
        base.Draw(gameTime);
    }
    // [/snippet:Draw]

    private void Colors()
    {
        // [snippet:Colors]
        Color a = Color.Tomato;                      // one of 140+ named colours
        Color b = new Color(255, 99, 71);            // bytes: 0 to 255
        Color c = new Color(1f, 0.39f, 0.28f);       // floats: 0 to 1
        Color d = new Color(255, 99, 71, 128);       // with alpha (opacity)
        Color halfVisible = Color.White * 0.5f;      // multiply to fade: see the note below
        Color mixed = Color.Lerp(Color.Red, Color.Blue, 0.25f);  // a quarter of the way to blue
        Color fromHue = Color.FromHSV(200f, 0.6f, 1f);           // hue 0-360, others 0-1
        // [/snippet:Colors]
    }
}
