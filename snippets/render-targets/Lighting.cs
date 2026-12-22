using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RenderTargets;

// [snippet:Lighting]
public struct Light
{
    public Vector2 Position;
    public float Radius;
    public Color Color;
}

/// <summary>Darkens the scene everywhere except where lights shine.</summary>
public class LightMap : IDisposable
{
    // Adds colours together: overlapping lights get brighter.
    private static readonly BlendState AddLight = new BlendState
    {
        ColorSourceBlend = Blend.One, ColorDestinationBlend = Blend.One,
        AlphaSourceBlend = Blend.One, AlphaDestinationBlend = Blend.One,
    };

    // Multiplies what's on screen by the light map: white keeps, black darkens.
    private static readonly BlendState Multiply = new BlendState
    {
        ColorSourceBlend = Blend.DestinationColor, ColorDestinationBlend = Blend.Zero,
        AlphaSourceBlend = Blend.DestinationAlpha, AlphaDestinationBlend = Blend.Zero,
    };

    private readonly RenderTarget2D _target;
    private readonly Texture2D _glow;          // a soft white circle
    public Color Ambient = new Color(40, 44, 80);   // the light where no lamp shines
    public readonly List<Light> Lights = new();

    public LightMap(GraphicsDevice device, int width, int height, Texture2D glow)
    {
        _target = new RenderTarget2D(device, width, height);
        _glow = glow;
    }

    /// <summary>
    /// Step 1: draw the lights. Call before drawing anything else this frame.
    /// </summary>
    public void Render(GraphicsDevice device, SpriteBatch spriteBatch, Matrix camera)
    {
        device.SetRenderTarget(_target);
        device.Clear(Ambient);
        spriteBatch.Begin(blendState: AddLight, transformMatrix: camera);
        var origin = new Vector2(_glow.Width / 2f, _glow.Height / 2f);
        foreach (Light light in Lights)
        {
            float scale = light.Radius * 2f / _glow.Width;
            spriteBatch.Draw(_glow, light.Position, null, light.Color, 0f, origin,
                scale, SpriteEffects.None, 0f);
        }
        spriteBatch.End();
        device.SetRenderTarget(null);
    }

    /// <summary>
    /// Step 3: after drawing the scene, darken it with the light map.
    /// </summary>
    public void Apply(SpriteBatch spriteBatch, Rectangle destination)
    {
        spriteBatch.Begin(blendState: Multiply);
        spriteBatch.Draw(_target, destination, Color.White);
        spriteBatch.End();
    }

    public void Dispose() => _target.Dispose();
}
// [/snippet:Lighting]

public class LightingUsage
{
    private GraphicsDevice GraphicsDevice;
    private SpriteBatch _spriteBatch;
    private LightMap _lights;
    private Vector2 _player;
    private Matrix _camera = Matrix.Identity;

    private void DrawWorld() { }

    // [snippet:LightingDraw]
    private void Draw()
    {
        // 1. Lights first: switching render targets later would clear the window.
        _lights.Lights.Clear();
        _lights.Lights.Add(new Light { Position = _player, Radius = 90,
            Color = Color.Orange });
        _lights.Render(GraphicsDevice, _spriteBatch, _camera);

        // 2. The world, fully lit, straight into the window.
        GraphicsDevice.Clear(Color.Black);
        DrawWorld();

        // 3. Multiply by the light map.
        _lights.Apply(_spriteBatch, GraphicsDevice.Viewport.Bounds);
    }
    // [/snippet:LightingDraw]
}
