using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.Screens;
using MonoGame.Extended.Screens.Transitions;

namespace Architecture;

// [snippet:Game1]
public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly ScreenManager _screens = new();

    public SpriteBatch SpriteBatch { get; private set; }

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        Components.Add(_screens);
    }

    protected override void Initialize()
    {
        base.Initialize();                         // LoadContent runs in here
        _screens.ShowScreen(new TitleScreen(this));
    }

    protected override void LoadContent()
    {
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        InputHelper.Setup(this);
    }

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);
        base.Update(gameTime);                     // updates the active screen
        InputHelper.UpdateCleanup();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        base.Draw(gameTime);                       // draws the screens
    }
}
// [/snippet:Game1]

// [snippet:TitleScreen]
public class TitleScreen : GameScreen
{
    private SpriteFont _font;

    public TitleScreen(Game1 game) : base(game) { }
    private new Game1 Game => (Game1)base.Game;    // our own class, for its SpriteBatch

    public override void LoadContent()
    {
        _font = Content.Load<SpriteFont>("Fonts/Title");
    }

    public override void Update(GameTime gameTime)
    {
        if (KeyboardCondition.Pressed(Keys.Enter))
            ScreenManager.SwitchTo(new PlayScreen(Game, level: 1));
        if (KeyboardCondition.Pressed(Keys.Escape))
            Game.Exit();
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.MidnightBlue);
        Game.SpriteBatch.Begin();
        Game.SpriteBatch.DrawString(_font, "PRESS ENTER", new Vector2(100, 100),
            Color.White);
        Game.SpriteBatch.End();
    }
}
// [/snippet:TitleScreen]

// [snippet:PlayScreen]
public class PlayScreen : GameScreen
{
    private readonly int _level;
    private Texture2D _hero;
    private Vector2 _position = new Vector2(100, 100);

    // The constructor takes what the screen needs to know.
    public PlayScreen(Game1 game, int level) : base(game)
    {
        _level = level;
        DrawWhenInactive = true;                  // stays visible behind the pause menu
    }

    private new Game1 Game => (Game1)base.Game;

    public override void LoadContent()
    {
        _hero = Content.Load<Texture2D>("Sprites/hero");
    }

    public override void Update(GameTime gameTime)
    {
        float direction = 0f;
        if (KeyboardCondition.Held(Keys.Left)) direction -= 1f;
        if (KeyboardCondition.Held(Keys.Right)) direction += 1f;
        _position.X += direction * 200f * gameTime.GetElapsedSeconds();

        if (KeyboardCondition.Pressed(Keys.Escape))
            ScreenManager.ShowScreen(new PauseScreen(Game));     // on top of this one
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        Game.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        Game.SpriteBatch.Draw(_hero, _position, null, Color.White, 0f, Vector2.Zero, 4f,
            SpriteEffects.None, 0f);
        Game.SpriteBatch.End();
    }
}
// [/snippet:PlayScreen]

// [snippet:PauseScreen]
public class PauseScreen : GameScreen
{
    private SpriteFont _font;

    public PauseScreen(Game1 game) : base(game) { }
    private new Game1 Game => (Game1)base.Game;

    public override void LoadContent()
    {
        _font = Content.Load<SpriteFont>("Fonts/Title");
    }

    public override void Update(GameTime gameTime)
    {
        if (KeyboardCondition.Pressed(Keys.Escape))
            ScreenManager.CloseScreen();                         // back to the game
        else if (KeyboardCondition.Pressed(Keys.Q))
            ScreenManager.SwitchTo(new TitleScreen(Game));       // quit to the title
    }

    public override void Draw(GameTime gameTime)
    {
        // No Clear here: the level is already drawn, and we only darken it.
        Game.SpriteBatch.Begin();
        Game.SpriteBatch.FillRectangle(GraphicsDevice.Viewport.Bounds.ToRectangleF(),
            Color.Black * 0.6f);
        Game.SpriteBatch.DrawString(_font, "PAUSED", new Vector2(100, 100),
            Color.White);
        Game.SpriteBatch.End();
    }
}
// [/snippet:PauseScreen]

// [snippet:SwitchTo]
public static class ScreenManagerExtensions
{
    /// <summary>Fades out, closes all screens, shows the next one, fades in.</summary>
    public static void SwitchTo(this ScreenManager screens, GameScreen next,
        float seconds = 0.5f)
    {
        var fade = new FadeTransition(next.GraphicsDevice, Color.Black, seconds);
        // StateChanged comes halfway, when everything is black.
        fade.StateChanged += (_, _) => screens.ClearScreens();
        screens.ShowScreen(next, fade);
    }
}
// [/snippet:SwitchTo]

// [snippet:LevelContent]
public class LevelScreen : GameScreen
{
    private readonly ContentManager _levelContent;
    private Texture2D _background;

    public LevelScreen(Game game) : base(game)
    {
        _levelContent = new ContentManager(Services, Content.RootDirectory);
    }

    public override void LoadContent()
    {
        _background = _levelContent.Load<Texture2D>("Levels/forest-background");
    }

    // Frees everything this screen loaded. The game's own Content isn't touched.
    public override void UnloadContent() => _levelContent.Unload();

    public override void Update(GameTime gameTime) { /* … */ }
    public override void Draw(GameTime gameTime) { /* … */ }
}
// [/snippet:LevelContent]
