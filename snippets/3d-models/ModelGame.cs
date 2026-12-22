using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Models3D;

public class ModelGame : Game
{
    private readonly GraphicsDeviceManager _graphics;

    public ModelGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:Load]
    private Model _windmill;
    private Matrix _view, _projection;

    protected override void LoadContent()
    {
        _windmill = Content.Load<Model>("Models/windmill");

        // Each part of the model comes with its own BasicEffect, already set
        // up with the colours and textures from the file. Add lighting once.
        foreach (var mesh in _windmill.Meshes)
            foreach (BasicEffect effect in mesh.Effects)
            {
                effect.EnableDefaultLighting();
                effect.PreferPerPixelLighting = true;
            }

        // A camera that never moves: it stands at (6, 4, 10) and looks at the windmill.
        _view = Matrix.CreateLookAt(new Vector3(6, 4, 10), new Vector3(0, 2.5f, 0),
            Vector3.Up);
        _projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver4,
            GraphicsDevice.Viewport.AspectRatio, 0.1f, 200f);
        // [/snippet:Load]
        LoadBones();
        // [snippet:Load]
    }
    // [/snippet:Load]

    private void DrawSimple()
    {
        // [snippet:DrawSimple]
        GraphicsDevice.DepthStencilState = DepthStencilState.Default;
        _windmill.Draw(Matrix.Identity, _view, _projection);
        // [/snippet:DrawSimple]
    }

    // [snippet:Bones]
    private ModelBone _blades;
    private Matrix _bladesAtRest;
    private Matrix[] _boneTransforms;

    private void LoadBones()
    {
        // Every named part of the file is a bone. Find the one that turns.
        _blades = _windmill.Bones["Blades"];
        _bladesAtRest = _blades.Transform;      // its position on the tower
        _boneTransforms = new Matrix[_windmill.Bones.Count];
    }

    protected override void Update(GameTime gameTime)
    {
        float seconds = (float)gameTime.TotalGameTime.TotalSeconds;
        // Spin around its own axis first, then put it back on the tower.
        _blades.Transform = Matrix.CreateRotationZ(seconds * 1.5f) * _bladesAtRest;
        base.Update(gameTime);
    }
    // [/snippet:Bones]

    // [snippet:DrawMeshes]
    private void DrawModel(Model model, Matrix world, Matrix view, Matrix projection)
    {
        // Combine every bone with its parents, so each part knows where it is
        // relative to the whole model.
        model.CopyAbsoluteBoneTransformsTo(_boneTransforms);

        foreach (var mesh in model.Meshes)
        {
            foreach (BasicEffect effect in mesh.Effects)
            {
                effect.World = _boneTransforms[mesh.ParentBone.Index] * world;
                effect.View = view;
                effect.Projection = projection;
            }
            mesh.Draw();
        }
    }
    // [/snippet:DrawMeshes]

    // [snippet:Culling]
    private void DrawVisible(Model model, Matrix world, Matrix view, Matrix projection)
    {
        // Everything the camera can see is inside this frustum: a pyramid
        // with its tip cut off.
        var frustum = new BoundingFrustum(view * projection);
        model.CopyAbsoluteBoneTransformsTo(_boneTransforms);

        foreach (var mesh in model.Meshes)
        {
            var meshWorld = _boneTransforms[mesh.ParentBone.Index] * world;
            // The sphere is stored relative to the mesh: move it into the world.
            var sphere = mesh.BoundingSphere.Transform(meshWorld);
            if (!frustum.Intersects(sphere))
                continue;                   // completely off screen: skip it

            foreach (BasicEffect effect in mesh.Effects)
            {
                effect.World = meshWorld;
                effect.View = view;
                effect.Projection = projection;
            }
            mesh.Draw();
        }
    }
    // [/snippet:Culling]

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        GraphicsDevice.DepthStencilState = DepthStencilState.Default;
        DrawModel(_windmill, Matrix.Identity, _view, _projection);
        DrawVisible(_windmill, Matrix.CreateTranslation(8, 0, 0), _view, _projection);
        base.Draw(gameTime);
    }
}
