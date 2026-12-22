// Uses the hero of the animation chapter in a game.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Animation;

public class HeroGame : Game
{
    private SpriteBatch _spriteBatch;

    public HeroGame()
    {
        _ = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:HeroUse]
    private Hero _hero;

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = new Hero(Content.Load<Texture2D>("Sprites/hero-sheet"))
        {
            Position = new Vector2(400f, 300f),
        };
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState keys = Keyboard.GetState();
        float move = 0f;
        if (keys.IsKeyDown(Keys.Left)) move -= 1f;
        if (keys.IsKeyDown(Keys.Right)) move += 1f;

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _hero.Velocity = new Vector2(move * 250f, 0f);
        _hero.Position += _hero.Velocity * dt;
        _hero.OnGround = keys.IsKeyUp(Keys.Space);     // only to see the jump frame
        _hero.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _hero.Draw(_spriteBatch);
        _spriteBatch.End();
        base.Draw(gameTime);
    }
    // [/snippet:HeroUse]
}
