using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Basics3D;

// [snippet:Crate]
public class Crate
{
    public Vector3 Position;    // the middle of its bottom face, on the ground
    public float Turn;          // rotation around the vertical axis, in radians
    public float Size = 1f;

    // Scale first, then rotate, then move: the order matters.
    public Matrix World =>
        Matrix.CreateScale(Size)
        * Matrix.CreateRotationY(Turn)
        * Matrix.CreateTranslation(Position + new Vector3(0, Size / 2, 0));
}
// [/snippet:Crate]

public class Basics3DGame : Game
{
    private readonly GraphicsDeviceManager _graphics;

    public Basics3DGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    // [snippet:Load]
    private SpriteBatch _spriteBatch;
    private SpriteFont _font;
    private BasicEffect _effect;
    private Texture2D _crateTexture, _groundTexture;
    private VertexPositionNormalTexture[] _ground;
    private VertexBuffer _cubeVertices;
    private IndexBuffer _cubeIndices;
    private readonly List<Crate> _crates = new();

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _font = Content.Load<SpriteFont>("Fonts/Hud");
        _crateTexture = Content.Load<Texture2D>("Textures/crate");

        // A 2 x 2 checkerboard, repeated across the ground.
        _groundTexture = new Texture2D(GraphicsDevice, 2, 2);
        var light = new Color(120, 170, 90);
        var dark = new Color(100, 150, 75);
        _groundTexture.SetData(new[] { light, dark, dark, light });
        _ground = Shapes.Ground(40);

        // Copy the cube to the graphics card once, instead of every frame.
        var (vertices, indices) = Shapes.Cube();
        _cubeVertices = new VertexBuffer(GraphicsDevice,
            typeof(VertexPositionNormalTexture), vertices.Length, BufferUsage.WriteOnly);
        _cubeVertices.SetData(vertices);
        _cubeIndices = new IndexBuffer(GraphicsDevice,
            IndexElementSize.SixteenBits, indices.Length, BufferUsage.WriteOnly);
        _cubeIndices.SetData(indices);

        _effect = new BasicEffect(GraphicsDevice) { TextureEnabled = true };
        SetUpLighting();

        _crates.Add(new Crate { Position = new Vector3(0, 0, 0) });
        _crates.Add(new Crate { Position = new Vector3(1.1f, 0, 0.2f), Turn = 0.3f });
        _crates.Add(new Crate { Position = new Vector3(0.5f, 1, 0.1f), Turn = -0.2f });
        _crates.Add(new Crate { Position = new Vector3(-3, 0, 2),
            Size = 1.6f, Turn = 0.8f });
    }
    // [/snippet:Load]

    // [snippet:Lighting]
    private static readonly Color Sky = new(150, 190, 230);

    private void SetUpLighting()
    {
        _effect.LightingEnabled = true;
        // Light that reaches everything equally, so shadowed sides aren't black.
        _effect.AmbientLightColor = new Vector3(0.45f, 0.45f, 0.5f);
        // The sun: a directional light. Direction is the way the light travels:
        // here down, to the left and away from the default camera.
        _effect.DirectionalLight0.Enabled = true;
        _effect.DirectionalLight0.Direction =
            Vector3.Normalize(new Vector3(-0.5f, -1f, -0.3f));
        _effect.DirectionalLight0.DiffuseColor = new Vector3(0.65f, 0.6f, 0.5f);
        _effect.DirectionalLight0.SpecularColor = Vector3.Zero;   // no shiny highlights
        _effect.PreferPerPixelLighting = true;

        // Fog: things fade into the sky colour between 20 and 45 units away.
        _effect.FogEnabled = true;
        _effect.FogColor = Sky.ToVector3();
        _effect.FogStart = 20f;
        _effect.FogEnd = 45f;
    }
    // [/snippet:Lighting]

    // [snippet:CameraUpdate]
    private readonly OrbitCamera _camera = new();
    private MouseState _previousMouse;

    protected override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        MouseState mouse = Mouse.GetState();
        _camera.Update(dt, Keyboard.GetState(), mouse, _previousMouse);
        // [/snippet:CameraUpdate]
        // [snippet:Hover]
        _hovered = CrateUnder(mouse.Position);
        // [/snippet:Hover]
        // [snippet:CameraUpdate]
        _previousMouse = mouse;
        base.Update(gameTime);
    }
    // [/snippet:CameraUpdate]

    // [snippet:Picking]
    private Crate _hovered;                   // the crate under the mouse, or null

    // The cube's own corners, before its World matrix moves it.
    private static readonly BoundingBox UnitCube =
        new(new Vector3(-0.5f), new Vector3(0.5f));

    private Crate CrateUnder(Point mouse)
    {
        var ray = Picking.ScreenRay(mouse, GraphicsDevice.Viewport,
            _camera.View, _camera.GetProjection(GraphicsDevice.Viewport));
        Crate nearest = null;
        float nearestDistance = float.MaxValue;
        foreach (var crate in _crates)
        {
            // Move the ray into the crate's own space, where the crate is the
            // unit cube, so turned and scaled crates are tested exactly.
            var toCrate = Matrix.Invert(crate.World);
            var local = new Ray(Vector3.Transform(ray.Position, toCrate),
                Vector3.TransformNormal(ray.Direction, toCrate));
            // Not normalizing local.Direction keeps the distance in world units.
            float? distance = local.Intersects(UnitCube);
            if (distance < nearestDistance)
            {
                nearestDistance = distance.Value;
                nearest = crate;
            }
        }
        return nearest;
    }
    // [/snippet:Picking]

    // [snippet:Draw]
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Sky);

        // SpriteBatch changes these, so set what 3D needs at the start of every frame.
        GraphicsDevice.DepthStencilState = DepthStencilState.Default;
        GraphicsDevice.BlendState = BlendState.Opaque;
        GraphicsDevice.RasterizerState = RasterizerState.CullCounterClockwise;
        GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;

        _effect.View = _camera.View;
        _effect.Projection = _camera.GetProjection(GraphicsDevice.Viewport);

        // The ground: a few vertices, so sending them every frame is fine.
        _effect.World = Matrix.Identity;
        _effect.Texture = _groundTexture;
        _effect.EmissiveColor = Vector3.Zero;
        _effect.CurrentTechnique.Passes[0].Apply();
        GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleList, _ground, 0, 2);

        // The crates: the same cube, already on the graphics card, drawn
        // once per crate with a different World matrix.
        GraphicsDevice.SetVertexBuffer(_cubeVertices);
        GraphicsDevice.Indices = _cubeIndices;
        _effect.Texture = _crateTexture;
        foreach (var crate in _crates)
        {
            _effect.World = crate.World;
            // [/snippet:Draw]
            // [snippet:Glow]
            _effect.EmissiveColor =
                crate == _hovered ? new Vector3(0.25f, 0.2f, 0f) : Vector3.Zero;
            // [/snippet:Glow]
            // [snippet:Draw]
            _effect.CurrentTechnique.Passes[0].Apply();
            GraphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, 0, 12);
        }

        // 2D on top: SpriteBatch works as usual after 3D.
        _spriteBatch.Begin();
        _spriteBatch.DrawString(_font, "Right-drag to turn, wheel to zoom",
            new Vector2(10, 10), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
    // [/snippet:Draw]
}
