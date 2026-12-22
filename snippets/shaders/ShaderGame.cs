using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Shaders;

public class ShaderGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _hero, _slime;
    private Effect _flash, _wave, _outline, _crt;
    private EffectParameter _flashAmount, _waveTime;
    private RenderTarget2D _gameImage;

    public ShaderGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:Load]
    private Effect _grayscale;
    private EffectParameter _grayAmount;

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");

        _grayscale = Content.Load<Effect>("Effects/Grayscale");
        _grayAmount = _grayscale.Parameters["Amount"];     // look it up once
        // [/snippet:Load]

        _slime = Content.Load<Texture2D>("Sprites/slime");
        _flash = Content.Load<Effect>("Effects/Flash");
        _flashAmount = _flash.Parameters["Amount"];

        // [snippet:SetUp]
        _wave = Content.Load<Effect>("Effects/Wave");
        _wave.Parameters["Amplitude"].SetValue(0.03f);
        _wave.Parameters["Frequency"].SetValue(20f);
        _waveTime = _wave.Parameters["Time"];

        _outline = Content.Load<Effect>("Effects/Outline");
        var texel = new Vector2(1f / _slime.Width, 1f / _slime.Height);
        _outline.Parameters["TexelSize"].SetValue(texel);
        _outline.Parameters["OutlineColor"].SetValue(Color.Yellow.ToVector4());
        // [/snippet:SetUp]

        _crt = Content.Load<Effect>("Effects/Crt");
        _gameImage = new RenderTarget2D(GraphicsDevice, 320, 180);
    }

    protected override void Draw(GameTime gameTime)
    {
        // [snippet:Draw]
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // Everything drawn in this batch goes through the grayscale shader.
        _grayAmount.SetValue(1f);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, effect: _grayscale);
        _spriteBatch.Draw(_hero, new Vector2(100, 100), Color.White);
        _spriteBatch.End();

        // A batch without an effect draws normally.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_hero, new Vector2(140, 100), Color.White);
        _spriteBatch.End();
        // [/snippet:Draw]

        // [snippet:Time]
        _waveTime.SetValue((float)gameTime.TotalGameTime.TotalSeconds);
        // [/snippet:Time]

        base.Draw(gameTime);
    }

    private void OneValuePerBatch(Vector2 left, Vector2 right)
    {
        // [snippet:OneValuePerBatch]
        // Wrong: sprites are drawn when End is called, all with the last value,
        // so both slimes come out white.
        _spriteBatch.Begin(effect: _flash);
        _flashAmount.SetValue(0f);
        _spriteBatch.Draw(_slime, left, Color.White);
        _flashAmount.SetValue(1f);
        _spriteBatch.Draw(_slime, right, Color.White);
        _spriteBatch.End();

        // Right: one batch for each value.
        _flashAmount.SetValue(0f);
        _spriteBatch.Begin(effect: _flash);
        _spriteBatch.Draw(_slime, left, Color.White);
        _spriteBatch.End();

        _flashAmount.SetValue(1f);
        _spriteBatch.Begin(effect: _flash);
        _spriteBatch.Draw(_slime, right, Color.White);
        _spriteBatch.End();
        // [/snippet:OneValuePerBatch]
    }

    private void DrawGame()
    {
    }

    private void PostProcess()
    {
        // [snippet:PostProcess]
        // 1. Draw the game into a 320 x 180 render target, as usual.
        GraphicsDevice.SetRenderTarget(_gameImage);
        DrawGame();
        GraphicsDevice.SetRenderTarget(null);

        // 2. Draw that image to the window through the CRT shader.
        _crt.Parameters["GameSize"].SetValue(new Vector2(320, 180));
        _crt.Parameters["Scanlines"].SetValue(0.8f);
        _crt.Parameters["Vignette"].SetValue(0.6f);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, effect: _crt);
        _spriteBatch.Draw(_gameImage, GraphicsDevice.Viewport.Bounds, Color.White);
        _spriteBatch.End();
        // [/snippet:PostProcess]
    }
}
