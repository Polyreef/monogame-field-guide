using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ParticleExamples;

public class ParticleGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private ParticleEmitter _fire, _explosions;
    private MouseState _previousMouse;

    public ParticleGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    // [snippet:Usage]
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        Texture2D glow = Content.Load<Texture2D>("Neon/glow");     // a soft white circle

        // A torch that burns all the time...
        _fire = new ParticleEmitter(glow, Effects.Fire) { Position = new Vector2(200,
            300) };
        _fire.Emitting = true;

        // ...and one emitter reused for every explosion.
        _explosions = new ParticleEmitter(glow, Effects.Explosion, capacity: 2000);
    }

    protected override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        MouseState mouse = Mouse.GetState();
        bool clicked = mouse.LeftButton == ButtonState.Pressed
            && _previousMouse.LeftButton == ButtonState.Released;
        if (clicked)
        {
            _explosions.Position = mouse.Position.ToVector2();
            _explosions.Burst(60);
        }
        _previousMouse = mouse;

        _fire.Update(dt);
        _explosions.Update(dt);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(15, 18, 32));
        // Additive particles set their alpha to zero, so one AlphaBlend batch
        // can draw glowing and ordinary particles together.
        _spriteBatch.Begin(blendState: BlendState.AlphaBlend);
        _fire.Draw(_spriteBatch);
        _explosions.Draw(_spriteBatch);
        _spriteBatch.End();
        base.Draw(gameTime);
    }
    // [/snippet:Usage]
}
