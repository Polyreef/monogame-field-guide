// The Shaders chapter: parameter tests and the effect gallery (Vulkan).
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Screens;

public partial class Game1
{
    private Color ReadPixel(RenderTarget2D rt, int x, int y)
    {
        var data = new Color[rt.Width * rt.Height];
        rt.GetData(data);
        return data[y * rt.Width + x];
    }

    private void ShaderTests()
    {
        var test = Content.Load<Effect>("Effects/TestParams");
        Console.WriteLine($"unused parameter: Parameters[\"Unused\"] is {(test.Parameters["Unused"] == null ? "null" : "present")}; Amount present: {test.Parameters["Amount"] != null}, its value before setting: {test.Parameters["Amount"]?.GetValueSingle()}");
        Console.WriteLine("parameters in Grayscale: " + string.Join(", ", Array.ConvertAll(System.Linq.Enumerable.ToArray(Content.Load<Effect>("Effects/Grayscale").Parameters), p => $"{p.Name} ({p.ParameterClass} {p.ParameterType})")));

        var red = new Texture2D(GraphicsDevice, 1, 1); red.SetData(new[] { new Color(255, 0, 0) });
        Console.WriteLine($"case: Parameters[\"amount\"] is {(test.Parameters["amount"] == null ? "null" : "present")}");
        {
            var moved = new RenderTarget2D(GraphicsDevice, 8, 4);
            GraphicsDevice.SetRenderTarget(moved);
            GraphicsDevice.Clear(Color.Black);
            var g = Content.Load<Effect>("Effects/Grayscale"); g.Parameters["Amount"].SetValue(0f);
            _sb.Begin(effect: g, transformMatrix: Matrix.CreateTranslation(4, 0, 0));
            _sb.Draw(red, new Rectangle(0, 0, 4, 4), Color.White);   // drawn at x 0..3, moved to 4..7
            _sb.End();
            GraphicsDevice.SetRenderTarget(null);
            _later.Add(() => Console.WriteLine($"transform with effect: pixel 1 = {ReadPixel(moved, 1, 1)}, pixel 6 = {ReadPixel(moved, 6, 1)}"));
        }
        var rt = new RenderTarget2D(GraphicsDevice, 8, 4);
        GraphicsDevice.SetRenderTarget(rt);
        GraphicsDevice.Clear(Color.Black);
        _sb.Begin(effect: test);                  // Amount never set from C#
        _sb.Draw(red, new Rectangle(0, 0, 8, 4), Color.White);
        _sb.End();
        GraphicsDevice.SetRenderTarget(null);
        _later.Add(() => Console.WriteLine($"initializer 'float Amount = 1.0' with no SetValue: red pixel drawn as {ReadPixel(rt, 1, 1)} (grey would mean the initializer was used)"));

        var flash = Content.Load<Effect>("Effects/Flash");
        var amount = flash.Parameters["Amount"];
        foreach (var mode in new[] { SpriteSortMode.Deferred, SpriteSortMode.Immediate })
        {
            var target = new RenderTarget2D(GraphicsDevice, 8, 4);
            GraphicsDevice.SetRenderTarget(target);
            GraphicsDevice.Clear(Color.Black);
            _sb.Begin(mode, effect: flash);
            amount.SetValue(0f);
            _sb.Draw(red, new Rectangle(0, 0, 4, 4), Color.White);
            amount.SetValue(1f);
            _sb.Draw(red, new Rectangle(4, 0, 4, 4), Color.White);
            _sb.End();
            GraphicsDevice.SetRenderTarget(null);
            _later.Add(() => Console.WriteLine($"{mode}: SetValue(0), Draw left, SetValue(1), Draw right -> left {ReadPixel(target, 1, 1)}, right {ReadPixel(target, 6, 1)}"));
        }
        GraphicsDevice.SetRenderTarget(_rt);
    }

    private void ShaderGallery()
    {
        ShaderTests();
        GraphicsDevice.Clear(new Color(92, 116, 178));
        const float S = 6f;
        var frame = new Rectangle(0, 0, 16, 12);
        string[] names = { "Original", "Grayscale", "Flash", "Dissolve", "Wave", "Outline" };
        var gray = Content.Load<Effect>("Effects/Grayscale"); gray.Parameters["Amount"].SetValue(1f);
        var flash = Content.Load<Effect>("Effects/Flash"); flash.Parameters["Amount"].SetValue(0.8f);
        var dissolve = Content.Load<Effect>("Effects/Dissolve");
        dissolve.Parameters["Amount"].SetValue(0.4f);
        dissolve.Parameters["TextureSize"].SetValue(new Vector2(_slime.Width, _slime.Height));
        dissolve.Parameters["EdgeColor"].SetValue(new Color(255, 170, 60).ToVector4());
        var wave = Content.Load<Effect>("Effects/Wave");
        wave.Parameters["Time"].SetValue(0.6f); wave.Parameters["Amplitude"].SetValue(0.03f); wave.Parameters["Frequency"].SetValue(20f);
        var outline = Content.Load<Effect>("Effects/Outline");
        outline.Parameters["TexelSize"].SetValue(new Vector2(1f / _slime.Width, 1f / _slime.Height));
        outline.Parameters["OutlineColor"].SetValue(Color.Yellow.ToVector4());
        Effect[] effects = { null, gray, flash, dissolve, wave, outline };
        void SizeFor(Texture2D t)
        {
            dissolve.Parameters["TextureSize"].SetValue(new Vector2(t.Width, t.Height));
            outline.Parameters["TexelSize"].SetValue(new Vector2(1f / t.Width, 1f / t.Height));
        }
        for (int i = 0; i < effects.Length; i++)
        {
            var at = new Vector2(30 + i * 180, 40);
            SizeFor(_slime);
            _sb.Begin(samplerState: SamplerState.PointClamp, effect: effects[i]);
            _sb.Draw(_slime, at, frame, Color.White, 0f, Vector2.Zero, S, SpriteEffects.None, 0f);
            _sb.End();
            SizeFor(_hero);
            _sb.Begin(samplerState: SamplerState.PointClamp, effect: effects[i]);
            _sb.Draw(_hero, at + new Vector2(0, 75), null, Color.White, 0f, Vector2.Zero, S, SpriteEffects.None, 0f);
            _sb.End();
            _sb.Begin();
            Label(names[i], new Vector2(at.X + 48, 222), Color.White, center: true);
            _sb.End();
        }
    }

    private void ShaderCrt()
    {
        var game = new RenderTarget2D(GraphicsDevice, 320, 180);
        GraphicsDevice.SetRenderTarget(game);
        DrawLevel(_sb);
        GraphicsDevice.SetRenderTarget(_rt);
        GraphicsDevice.Clear(Paper);
        var crt = Content.Load<Effect>("Effects/Crt");
        crt.Parameters["GameSize"].SetValue(new Vector2(320, 180));
        crt.Parameters["Scanlines"].SetValue(0.8f);
        crt.Parameters["Vignette"].SetValue(0.6f);
        _sb.Begin(samplerState: SamplerState.PointClamp);
        _sb.Draw(game, new Rectangle(10, 10, 640, 360), Color.White);
        _sb.End();
        _sb.Begin(samplerState: SamplerState.PointClamp, effect: crt);
        _sb.Draw(game, new Rectangle(660, 10, 640, 360), Color.White);
        _sb.End();
    }
}
