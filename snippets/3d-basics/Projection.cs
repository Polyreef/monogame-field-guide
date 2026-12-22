// Two short examples from the 3D basics chapter, compiled inside a game class.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Basics3D;

public class ProjectionExamples : Game
{
    public ProjectionExamples() => new GraphicsDeviceManager(this);

    protected override void LoadContent()
    {
        // [snippet:Projection]
        Matrix.CreatePerspectiveFieldOfView(
            MathHelper.PiOver4,                    // field of view: 45 degrees, top to bottom
            GraphicsDevice.Viewport.AspectRatio,   // width / height, so nothing is stretched
            0.1f,                                  // near plane: closer than this is not drawn
            200f);                                 // far plane: further than this is not drawn
        // [/snippet:Projection]

        // [snippet:DepthTarget]
        var target = new RenderTarget2D(GraphicsDevice, 1280, 720, false,
            SurfaceFormat.Color, DepthFormat.Depth24);
        // [/snippet:DepthTarget]
    }
}
