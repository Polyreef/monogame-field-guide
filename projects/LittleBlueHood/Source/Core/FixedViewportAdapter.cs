// Copied from the Render targets chapter of the MonoGame Field Guide.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.ViewportAdapters;

namespace LittleBlueHood;

/// <summary>
/// For a camera that draws into a render target: its view always has the same size,
/// and it doesn't scale, because that happens later.
/// </summary>
public class FixedViewportAdapter : ViewportAdapter
{
    public FixedViewportAdapter(GraphicsDevice device, int width, int height)
        : base(device)
    {
        VirtualWidth = width;
        VirtualHeight = height;
    }

    public override int VirtualWidth { get; }
    public override int VirtualHeight { get; }
    public override int ViewportWidth => VirtualWidth;
    public override int ViewportHeight => VirtualHeight;
    public override Matrix GetScaleMatrix() => Matrix.Identity;
}
