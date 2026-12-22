// Code for the physics chapter: throw balls at a pile of crates.
using System.Collections.Generic;
using Apos.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;
// [snippet:DebugUsing]
using nkast.Aether.Physics2D.Diagnostics;
// [/snippet:DebugUsing]
// [snippet:Usings]
using nkast.Aether.Physics2D.Dynamics;
using nkast.Aether.Physics2D.Dynamics.Contacts;
using nkast.Aether.Physics2D.Dynamics.Joints;
// [/snippet:Usings]
// [snippet:ExplosionUsing]
using nkast.Aether.Physics2D.Common.PhysicsLogic;
// [/snippet:ExplosionUsing]

namespace Physics;

public class PhysicsGame : Game
{
    // [snippet:Rest]
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private ViewportAdapter _viewport;
    private OrthographicCamera _camera;
    private Texture2D _tiles, _ball;

    public PhysicsGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 960;
        _graphics.PreferredBackBufferHeight = 540;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }
    // [/snippet:Rest]

    // [snippet:World]
    private const float PixelsPerMeter = 16f;     // one tile is one meter

    // Gravity in meters per second squared. +Y is down, as on the screen.
    private readonly World _world = new World(new Vector2(0f, 10f));
    private readonly List<Body> _crates = new();
    private readonly List<Body> _balls = new();

    private void CreateLevel()
    {
        // The ground: a line from (0, 15) to (30, 15). It never moves.
        _world.CreateEdge(new Vector2(0f, 15f), new Vector2(30f, 15f));

        for (int row = 0; row < 6; row++)
        {
            for (int column = 0; column < 3; column++)
                AddCrate(new Vector2(20f + column * 1.05f, 14.5f - row));
        }
    }

    private void AddCrate(Vector2 center)
    {
        // 1 x 1 meters, and 1 kilogram per square meter.
        Body crate = _world.CreateRectangle(1f, 1f, 1f, center, 0f, BodyType.Dynamic);
        crate.FixtureList[0].Friction = 0.5f;     // 0 is slippery, 1 is rough
        crate.FixtureList[0].Restitution = 0.1f;  // bounciness: 0 not at all, 1 fully
        _crates.Add(crate);
        BreakOnImpact(crate);
    }
    // [/snippet:World]

    // [snippet:Rest]
    protected override void Initialize()
    {
        base.Initialize();
        InputHelper.Setup(this);
        _viewport = new BoxingViewportAdapter(Window, GraphicsDevice, 480, 270);
        _camera = new OrthographicCamera(_viewport);
        CreateLevel();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _tiles = Content.Load<Texture2D>("Sprites/tiles");
        _ball = Content.Load<Texture2D>("Sprites/ball");
        LoadDebugView();
    }
    // [/snippet:Rest]

    // [snippet:Step]
    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);
        _viewport.Reset();
        Vector2 mouse = _camera.ScreenToWorld(InputHelper.NewMouse.Position.ToVector2())
            / PixelsPerMeter;                     // the mouse, in meters

        if (MouseCondition.Pressed(MouseButton.RightButton))
            Throw(new Vector2(2f, 13f), mouse);
        DragWithMouse(mouse);

        _world.Step(gameTime.GetElapsedSeconds());
        RemoveBrokenCrates();

        InputHelper.UpdateCleanup();
        base.Update(gameTime);
    }
    // [/snippet:Step]

    // [snippet:Throw]
    private void Throw(Vector2 from, Vector2 target)
    {
        // A small, heavy ball: 20 kilograms per square meter.
        Body ball = _world.CreateCircle(0.25f, 20f, from, BodyType.Dynamic);
        ball.FixtureList[0].Restitution = 0.3f;
        ball.IsBullet = true;                     // it's fast: check its whole path

        // An impulse changes the speed at once. This one makes it 18 m/s.
        Vector2 direction = Vector2.Normalize(target - from);
        ball.ApplyLinearImpulse(direction * 18f * ball.Mass);
        _balls.Add(ball);
    }
    // [/snippet:Throw]

    // [snippet:Draw]
    private void DrawBody(Body body, Texture2D texture, Rectangle source)
    {
        // A body's position is its centre, so the origin is the centre of the picture.
        _spriteBatch.Draw(texture, body.Position * PixelsPerMeter, source, Color.White,
            body.Rotation, source.Size.ToVector2() / 2f, 1f, SpriteEffects.None, 0f);
    }

    protected override void Draw(GameTime gameTime)
    {
        _viewport.Reset();
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp,
            transformMatrix: _camera.GetViewMatrix());
        foreach (Body crate in _crates)
            DrawBody(crate, _tiles, new Rectangle(48, 0, 16, 16));
        foreach (Body ball in _balls)
            DrawBody(ball, _ball, _ball.Bounds);
        _spriteBatch.End();

        DrawDebugView();
        base.Draw(gameTime);
    }
    // [/snippet:Draw]

    // [snippet:Impact]
    private readonly List<Body> _broken = new();

    private void BreakOnImpact(Body crate)
    {
        crate.FixtureList[0].AfterCollision += (sender, other, contact, impulse) =>
        {
            // How hard the two bodies pushed each other apart in this step.
            if (impulse.points[0].normalImpulse > 12f && !_broken.Contains(crate))
                _broken.Add(crate);
        };
    }

    private void RemoveBrokenCrates()
    {
        foreach (Body crate in _broken)
        {
            _crates.Remove(crate);
            _world.Remove(crate);
        }
        _broken.Clear();
    }
    // [/snippet:Impact]

    // [snippet:Sensor]
    private readonly List<Body> _coins = new();
    private readonly List<Body> _collected = new();

    private void AddCoin(Vector2 position)
    {
        Body coin = _world.CreateCircle(0.25f, 1f, position);     // static: it stays there
        coin.FixtureList[0].IsSensor = true;
        coin.OnCollision += (sender, other, contact) =>
        {
            _collected.Add(coin);                 // remove it after Step
            return true;
        };
        _coins.Add(coin);
    }
    // [/snippet:Sensor]

    private void Categories(Body ball, Body smoke)
    {
        // [snippet:Categories]
        ball.FixtureList[0].CollisionCategories = Category.Cat2;    // balls
        smoke.FixtureList[0].CollisionCategories = Category.Cat3;   // debris
        // Debris hits the ground (Cat1, the default), but no balls and no other debris.
        smoke.FixtureList[0].CollidesWith = Category.Cat1;
        // [/snippet:Categories]
    }

    // [snippet:Bridge]
    private readonly List<Body> _planks = new();

    private void AddBridge(Vector2 left, int length)
    {
        Body previous = _world.CreateBody(left);                    // a fixed post
        for (int i = 0; i < length; i++)
        {
            Vector2 center = left + new Vector2(i + 0.5f, 0f);
            Body plank = _world.CreateRectangle(1f, 0.25f, 2f, center, 0f,
                BodyType.Dynamic);
            _planks.Add(plank);
            Hinge(previous, plank, left + new Vector2(i, 0f));
            previous = plank;
        }
        Vector2 right = left + new Vector2(length, 0f);
        Hinge(previous, _world.CreateBody(right), right);           // the other post
    }

    private void Hinge(Body a, Body b, Vector2 position) =>
        JointFactory.CreateRevoluteJoint(_world, a, b, position, position,
            useWorldCoordinates: true);
    // [/snippet:Bridge]

    // [snippet:Drag]
    private FixedMouseJoint _grab;

    private void DragWithMouse(Vector2 mouse)
    {
        if (MouseCondition.Pressed(MouseButton.LeftButton))
        {
            Body body = _world.TestPoint(mouse)?.Body;          // what's under the mouse?
            if (body != null && body.BodyType == BodyType.Dynamic)
            {
                _grab = JointFactory.CreateFixedMouseJoint(_world, body, mouse);
                _grab.MaxForce = 500f * body.Mass;
            }
        }
        else if (_grab != null && MouseCondition.Held(MouseButton.LeftButton))
        {
            _grab.BodyA.Awake = true;
            _grab.WorldAnchorB = mouse;                             // pull it here
        }
        else if (_grab != null)
        {
            if (_grab.BodyA.World != null)                          // it may be gone by now
                _world.Remove(_grab);
            _grab = null;
        }
    }
    // [/snippet:Drag]

    // [snippet:RayCast]
    /// <summary>True if nothing solid is between the two points.</summary>
    private bool CanSee(Vector2 from, Vector2 to)
    {
        bool blocked = false;
        _world.RayCast((fixture, point, normal, fraction) =>
        {
            if (fixture.IsSensor)
                return -1f;                       // ignore it and go on
            blocked = true;
            return 0f;                            // stop looking
        }, from, to);
        return !blocked;
    }
    // [/snippet:RayCast]

    private void Explode(Vector2 position)
    {
        // [snippet:Explosion]
        // Pushes everything within 4 meters away, strongest in the middle.
        new SimpleExplosion(_world).Activate(position, radius: 4f, force: 15f);
        // [/snippet:Explosion]
    }

    // [snippet:Player]
    private Body _hero;

    private void CreateHero(Vector2 position)
    {
        _hero = _world.CreateCapsule(1.4f, 0.35f, 1f, position, 0f, BodyType.Dynamic);
        _hero.FixedRotation = true;               // stay upright
        _hero.SleepingAllowed = false;
        foreach (Fixture fixture in _hero.FixtureList)
            fixture.Friction = 0f;                // don't stick to walls
    }

    private void MoveHero(float direction, bool jump)
    {
        // Set the sideways speed yourself, and leave falling to the engine.
        Vector2 velocity = _hero.LinearVelocity;
        velocity.X = direction * 6f;
        if (jump && IsOnGround(_hero))
            velocity.Y = -8f;
        _hero.LinearVelocity = velocity;
    }

    private static bool IsOnGround(Body body)
    {
        for (ContactEdge edge = body.ContactList; edge != null; edge = edge.Next)
        {
            if (!edge.Contact.IsTouching)
                continue;
            edge.Contact.GetWorldManifold(out Vector2 normal, out _);
            // The normal points from body A to body B. We want it to point at us.
            if (edge.Contact.FixtureA.Body == body)
                normal = -normal;
            if (normal.Y < -0.7f)
                return true;                      // something holds us from below
        }
        return false;
    }
    // [/snippet:Player]

    // [snippet:DebugView]
    private DebugView _debugView;

    private void LoadDebugView()
    {
        _debugView = new DebugView(_world);
        _debugView.LoadContent(GraphicsDevice, Content);
        _debugView.AppendFlags(DebugViewFlags.Shape | DebugViewFlags.Joint);
    }

    private void DrawDebugView()
    {
        if (!KeyboardCondition.Held(Keys.F1))
            return;
        // The same view as the camera's, but in meters.
        Matrix view = Matrix.CreateScale(PixelsPerMeter) * _camera.GetViewMatrix();
        Matrix projection = Matrix.CreateOrthographicOffCenter(0f,
            GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height, 0f, 0f, 1f);
        _debugView.RenderDebugData(projection, view);
    }
    // [/snippet:DebugView]

    // [snippet:Tiles]
    /// <summary>
    /// Makes solid ground from a grid of tiles, with one box for each row of
    /// neighbouring tiles instead of one for each tile.
    /// </summary>
    private void AddSolidTiles(bool[,] solid)
    {
        int width = solid.GetLength(0), height = solid.GetLength(1);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (!solid[x, y])
                    continue;
                int start = x;
                while (x < width && solid[x, y])
                    x++;
                float length = x - start;
                _world.CreateRectangle(length, 1f, 1f,
                    new Vector2(start + length / 2f, y + 0.5f));
            }
        }
    }
    // [/snippet:Tiles]
}
