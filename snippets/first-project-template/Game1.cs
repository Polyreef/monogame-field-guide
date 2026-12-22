using Microsoft.Xna.Framework;           // core types: Game, Vector2, Color, Rectangle...
using Microsoft.Xna.Framework.Graphics;  // drawing: SpriteBatch, Texture2D...
using Microsoft.Xna.Framework.Input;     // Keyboard, Mouse, GamePad...

namespace HelloMonoGame;

public class Game1 : Microsoft.Xna.Framework.Game   // your game inherits from Game
{
    private GraphicsDeviceManager _graphics;  // creates and configures the graphics device
    private SpriteBatch _spriteBatch;         // draws 2D images and text

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";    // where built assets are loaded from
        IsMouseVisible = true;                // show the OS mouse cursor over the window
    }

    protected override void Initialize()
    {
        // Runs once, after the graphics device exists but before LoadContent.
        base.Initialize();                     // this call triggers LoadContent
    }

    protected override void LoadContent()
    {
        // Runs once: load textures, sounds and fonts here.
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        // Runs every frame (60 times a second by default): game logic goes here.
#if !__IOS__
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();                            // quit on Esc or the gamepad's Back button
#endif
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // Runs every frame after Update: drawing goes here.
        GraphicsDevice.Clear(Color.CornflowerBlue);
        base.Draw(gameTime);
    }
}
