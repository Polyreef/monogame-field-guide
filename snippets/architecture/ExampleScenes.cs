using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Architecture;

// [snippet:Game1]
public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private SceneManager _scenes;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _scenes = new SceneManager(this);
        _scenes.Change(new TitleScene(), fadeSeconds: 0f);
    }

    protected override void Update(GameTime gameTime)
    {
        Input.Update();
        _scenes.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _scenes.Draw(gameTime, _spriteBatch);
        base.Draw(gameTime);
    }
}
// [/snippet:Game1]

// [snippet:TitleScene]
public class TitleScene : Scene
{
    private SpriteFont _font;

    public override void LoadContent()
    {
        _font = Content.Load<SpriteFont>("Fonts/Title");
    }

    public override void Update(GameTime gameTime)
    {
        if (Input.WasPressed(Keys.Enter))
            Scenes.Change(new PlayScene(level: 1));
        if (Input.WasPressed(Keys.Escape))
            Game.Exit();
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        GraphicsDevice.Clear(Color.MidnightBlue);
        spriteBatch.Begin();
        spriteBatch.DrawString(_font, "PRESS ENTER", new Vector2(100, 100),
            Color.White);
        spriteBatch.End();
    }
}
// [/snippet:TitleScene]

// [snippet:PlayScene]
public class PlayScene : Scene
{
    private readonly int _level;
    private Texture2D _hero;
    private Vector2 _position = new Vector2(100, 100);

    public PlayScene(int level) => _level = level;     // pass in what the scene needs

    public override void LoadContent()
    {
        _hero = Content.Load<Texture2D>("Sprites/hero");
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _position += Input.Movement() * 200f * dt;

        if (Input.WasPressed(Keys.Escape))
            Scenes.Push(new PauseScene());              // the game stays underneath
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        spriteBatch.Draw(_hero, _position, null, Color.White, 0f, Vector2.Zero, 4f,
            SpriteEffects.None, 0f);
        spriteBatch.End();
    }
}
// [/snippet:PlayScene]

// [snippet:PauseScene]
public class PauseScene : Scene
{
    private SpriteFont _font;
    private Texture2D _pixel;

    public override bool IsOverlay => true;             // draw the game behind us

    public override void LoadContent()
    {
        _font = Content.Load<SpriteFont>("Fonts/Title");
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    public override void Update(GameTime gameTime)
    {
        if (Input.WasPressed(Keys.Escape))
            Scenes.Pop();                               // back to the game
        if (Input.WasPressed(Keys.Q))
            Scenes.Change(new TitleScene());            // quit to the title
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        spriteBatch.Begin();
        spriteBatch.Draw(_pixel, GraphicsDevice.Viewport.Bounds, Color.Black * 0.6f);
        spriteBatch.DrawString(_font, "PAUSED", new Vector2(100, 100), Color.White);
        spriteBatch.End();
    }

    public override void UnloadContent()
    {
        _pixel.Dispose();       // created in code, so not owned by the ContentManager
        base.UnloadContent();
    }
}
// [/snippet:PauseScene]
