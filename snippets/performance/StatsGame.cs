using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Performance;

public class StatsGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private SpriteFont _font;
    private KeyboardState _previousKeys;

    public StatsGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _font = Content.Load<SpriteFont>("Fonts/Hud");
    }

    // [snippet:Usage]
    private readonly FrameStats _stats = new();

    protected override void Update(GameTime gameTime)
    {
        _stats.BeginFrame();

        var keys = Keyboard.GetState();
        if (keys.IsKeyDown(Keys.F3) && _previousKeys.IsKeyUp(Keys.F3))
            _stats.Visible = !_stats.Visible;
        _previousKeys = keys;

        // ... the game's own update ...

        _stats.EndUpdate();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        // ... draw the game ...

        _stats.EndDraw(GraphicsDevice, gameTime);
        _stats.Draw(_spriteBatch, _font);       // last, on top of everything
        base.Draw(gameTime);
    }
    // [/snippet:Usage]
}
