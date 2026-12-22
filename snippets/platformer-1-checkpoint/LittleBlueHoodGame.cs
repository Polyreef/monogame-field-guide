using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Screens;

namespace LittleBlueHood;

// [snippet:Game]
public class LittleBlueHoodGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly ScreenManager _screens = new();

    public SpriteBatch SpriteBatch { get; private set; }
    /// <summary>The level is drawn into this small picture, then scaled up.</summary>
    public VirtualScreen Screen { get; private set; }
    public Assets Assets { get; private set; }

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
        _screens.ShowScreen(new PlayScreen(this, 0));
    }

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);
        base.Update(gameTime);                // the active screen
        InputHelper.UpdateCleanup();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        base.Draw(gameTime);                  // all visible screens
    }
}
// [/snippet:Game]
