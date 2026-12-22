using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Particles;
using MonoGame.Extended.Particles.Primitives;

namespace ParticleExamples;

public class ParticleGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private Vector2 _rocketPosition, _previousRocketPosition;
    private ParticleEffect _trail;

    public ParticleGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    // [snippet:Usage]
    private SpriteBatch _spriteBatch;
    private ParticleEffect _fire, _smoke, _explosions;

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        InputHelper.Setup(this);

        var glow = new Texture2DRegion(Content.Load<Texture2D>("Neon/glow"));
        _fire = Effects.Fire(glow);                // burns all the time
        _fire.Position = new Vector2(200f, 300f);
        _smoke = Effects.Smoke(glow);
        _smoke.Position = new Vector2(200f, 260f);
        _explosions = Effects.Explosion(glow);     // one effect for every explosion
    }

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);

        // Trigger before Update, so that new particles get their first colour and size.
        if (MouseCondition.Pressed(MouseButton.LeftButton))
            _explosions.Trigger(InputHelper.NewMouse.Position.ToVector2());

        _fire.Update(gameTime);
        _smoke.Update(gameTime);
        _explosions.Update(gameTime);

        InputHelper.UpdateCleanup();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(15, 18, 32));
        DrawEffects(BlendState.AlphaBlend, _smoke);              // covers what's behind it
        DrawEffects(BlendState.Additive, _fire, _explosions);    // glows
        base.Draw(gameTime);
    }

    private void DrawEffects(BlendState blendState, params ParticleEffect[] effects)
    {
        // The library looks here to decide how to fade particles.
        GraphicsDevice.BlendState = blendState;
        _spriteBatch.Begin(blendState: blendState);
        foreach (ParticleEffect effect in effects)
            _spriteBatch.Draw(effect);
        _spriteBatch.End();
    }
    // [/snippet:Usage]

    private void Trail()
    {
        // [snippet:Trail]
        // Spread the new particles along the path since the last frame.
        _trail.Trigger(new LineSegment(_previousRocketPosition, _rocketPosition), 0f);
        _previousRocketPosition = _rocketPosition;
        // [/snippet:Trail]
    }

    private void Ember()
    {
        // [snippet:Ember]
        _fire = Content.Load<ParticleEffect>("Particles/fire");
        // [/snippet:Ember]
    }
}
