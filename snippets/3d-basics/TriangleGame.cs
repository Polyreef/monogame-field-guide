// [snippet:All]
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Basics3D;

public class TriangleGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private BasicEffect _effect;
    private VertexPositionColor[] _triangle;

    public TriangleGame()
    {
        _graphics = new GraphicsDeviceManager(this);
    }

    protected override void LoadContent()
    {
        // Three corners, each with a position in the world and a colour.
        _triangle = new[]
        {
            new VertexPositionColor(new Vector3(0, 1, 0), Color.Red),      // top
            new VertexPositionColor(new Vector3(1, -1, 0), Color.Lime),    // right
            new VertexPositionColor(new Vector3(-1, -1, 0), Color.Blue),   // left
        };

        // BasicEffect is MonoGame's built-in 3D shader.
        _effect = new BasicEffect(GraphicsDevice) { VertexColorEnabled = true };
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        float seconds = (float)gameTime.TotalGameTime.TotalSeconds;
        // World: where the triangle is. Here it spins around the vertical axis.
        _effect.World = Matrix.CreateRotationY(seconds);
        // View: where the camera is (5 units in front), and what it looks at.
        _effect.View = Matrix.CreateLookAt(
            new Vector3(0, 0, 5), Vector3.Zero, Vector3.Up);
        // Projection: how the camera sees: a 45 degree lens, drawing from 0.1 to 100.
        _effect.Projection = Matrix.CreatePerspectiveFieldOfView(
            MathHelper.PiOver4, GraphicsDevice.Viewport.AspectRatio, 0.1f, 100f);

        // Both sides of this triangle should be visible as it spins.
        GraphicsDevice.RasterizerState = RasterizerState.CullNone;
        foreach (var pass in _effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            GraphicsDevice.DrawUserPrimitives(
                PrimitiveType.TriangleList, _triangle, 0, 1);
        }

        base.Draw(gameTime);
    }
}
// [/snippet:All]
