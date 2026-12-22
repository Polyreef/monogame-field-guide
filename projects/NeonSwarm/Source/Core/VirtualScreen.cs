// Copied from the Render targets chapter of the MonoGame Field Guide.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

/// <summary>
/// Draws the game at a fixed resolution, then scales it to fill the window,
/// keeping its shape and adding bars at the sides or top if needed.
/// </summary>
public class VirtualScreen : IDisposable
{
    private readonly GraphicsDevice _device;
    private readonly RenderTarget2D _target;

    public int Width { get; }
    public int Height { get; }

    /// <summary>
    /// Only scale by whole numbers (2x, 3x...): perfectly even pixel art.
    /// </summary>
    public bool IntegerScaling { get; set; }

    /// <summary>The colour of the bars around the game.</summary>
    public Color BarColor { get; set; } = Color.Black;

    /// <summary>Where the game appears in the window, in window pixels.</summary>
    public Rectangle Destination { get; private set; }

    public VirtualScreen(GraphicsDevice device, int width, int height)
    {
        _device = device;
        Width = width;
        Height = height;
        _target = new RenderTarget2D(device, width, height);
        UpdateDestination();
    }

    /// <summary>
    /// Call before drawing the game. Everything after this goes into the target.
    /// </summary>
    public void BeginDraw()
    {
        _device.SetRenderTarget(_target);
    }

    /// <summary>
    /// Call after drawing the game: scales the result into the window.
    /// </summary>
    public void EndDraw(SpriteBatch spriteBatch, SamplerState sampler)
    {
        _device.SetRenderTarget(null);
        UpdateDestination();
        _device.Clear(BarColor);
        spriteBatch.Begin(samplerState: sampler);
        spriteBatch.Draw(_target, Destination, Color.White);
        spriteBatch.End();
    }

    /// <summary>
    /// Converts a window position, such as the mouse, to game coordinates.
    /// </summary>
    public Vector2 WindowToGame(Point window)
    {
        return new Vector2(
            (window.X - Destination.X) * (float)Width / Destination.Width,
            (window.Y - Destination.Y) * (float)Height / Destination.Height);
    }

    private void UpdateDestination()
    {
        // The back buffer follows the window's size, also when the player resizes it.
        int windowWidth = _device.PresentationParameters.BackBufferWidth;
        int windowHeight = _device.PresentationParameters.BackBufferHeight;

        float scale = Math.Min(windowWidth / (float)Width,
            windowHeight / (float)Height);
        if (IntegerScaling)
            scale = Math.Max(1f, MathF.Floor(scale));

        int width = (int)(Width * scale);
        int height = (int)(Height * scale);
        Destination = new Rectangle((windowWidth - width) / 2,
            (windowHeight - height) / 2,
            width, height);
    }

    public void Dispose() => _target.Dispose();
}
