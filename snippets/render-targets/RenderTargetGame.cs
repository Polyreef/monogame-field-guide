using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace RenderTargets;

public class BasicsGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    public BasicsGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:Create]
    private Texture2D _hero;
    private RenderTarget2D _canvas;

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");

        // A 320x180 texture that we can draw into.
        _canvas = new RenderTarget2D(GraphicsDevice, 320, 180);
    }
    // [/snippet:Create]

    // [snippet:Draw]
    protected override void Draw(GameTime gameTime)
    {
        // 1. Draw into the render target instead of the window.
        GraphicsDevice.SetRenderTarget(_canvas);
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_hero, new Vector2(152, 82), Color.White);
        _spriteBatch.End();

        // 2. Switch back to the window, and draw the render target like any texture.
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_canvas, new Rectangle(0, 0, 960, 540), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
    // [/snippet:Draw]

    // [snippet:Preserve]
    private RenderTarget2D CreateCanvasThatKeepsItsContents()
    {
        // The default, DiscardContents, starts the target over whenever it's
        // set again. PreserveContents keeps the drawing between frames.
        return new RenderTarget2D(GraphicsDevice, 320, 180, false, SurfaceFormat.Color,
            DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
    }
    // [/snippet:Preserve]

    // [snippet:Depth]
    private RenderTarget2D CreateTargetFor3D(int width, int height)
    {
        // Render targets have no depth buffer unless you ask for one.
        return new RenderTarget2D(GraphicsDevice, width, height, false, SurfaceFormat.Color,
            DepthFormat.Depth24);
    }
    // [/snippet:Depth]

    // [snippet:Save]
    private void SaveAsPicture(RenderTarget2D target, string path)
    {
        using FileStream file = File.Create(path);
        target.SaveAsPng(file, target.Width, target.Height);
    }
    // [/snippet:Save]
}

// [snippet:VirtualGame]
public class PixelGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private VirtualScreen _screen;
    private Texture2D _hero;
    private Vector2 _cursor;

    public PixelGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720,
        };
        Content.RootDirectory = "Content";
        Window.AllowUserResizing = true;            // the game must cope with any size
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");
        _screen = new VirtualScreen(GraphicsDevice, 320, 180) { IntegerScaling = true };
    }

    protected override void Update(GameTime gameTime)
    {
        // The mouse is in window pixels; the game thinks in 320x180.
        _cursor = _screen.WindowToGame(Mouse.GetState().Position);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.BeginDraw();
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        // Everything here uses game coordinates: (0, 0) to (320, 180).
        _spriteBatch.Draw(_hero, new Vector2(MathF.Floor(_cursor.X) - 8,
            MathF.Floor(_cursor.Y) - 8),
            Color.White);
        _spriteBatch.End();
        _screen.EndDraw(_spriteBatch, SamplerState.PointClamp);

        base.Draw(gameTime);
    }
}
// [/snippet:VirtualGame]
