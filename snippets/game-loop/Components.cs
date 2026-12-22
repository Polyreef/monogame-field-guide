// Game components and services, for the game loop chapter.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameLoop;

// [snippet:FrameCounter]
// Counts how many frames are drawn each second and shows the result in the title bar.
public class FrameCounter : DrawableGameComponent
{
    private int _framesThisSecond;
    private double _secondTimer;

    public int FramesPerSecond { get; private set; }

    public FrameCounter(Game game) : base(game)
    {
        DrawOrder = int.MaxValue;   // draw after every other component
    }

    public override void Update(GameTime gameTime)
    {
        _secondTimer += gameTime.ElapsedGameTime.TotalSeconds;
        if (_secondTimer >= 1.0)
        {
            FramesPerSecond = _framesThisSecond;
            _framesThisSecond = 0;
            _secondTimer -= 1.0;
            Game.Window.Title = $"FPS: {FramesPerSecond}";
        }
    }

    public override void Draw(GameTime gameTime)
    {
        _framesThisSecond++;
    }
}
// [/snippet:FrameCounter]

public class ComponentGame : Game
{
    private GraphicsDeviceManager _graphics;

    public ComponentGame()
    {
        _graphics = new GraphicsDeviceManager(this);
    }

    // [snippet:AddComponent]
    protected override void Initialize()
    {
        Components.Add(new FrameCounter(this));
        base.Initialize();   // also initializes every component added so far
    }
    // [/snippet:AddComponent]

    // [snippet:Services]
    protected override void LoadContent()
    {
        var spriteBatch = new SpriteBatch(GraphicsDevice);
        Services.AddService(spriteBatch);          // register it once...
    }

    // ...and fetch it anywhere that can reach the Game, such as a component:
    private void Elsewhere()
    {
        var spriteBatch = Services.GetService<SpriteBatch>();
    }
    // [/snippet:Services]
}

// [snippet:FixedStep]
// Your own fixed time step: physics runs at exactly 120 steps per second,
// whatever the frame rate. Use it with IsFixedTimeStep = false.
public class Simulation
{
    private const double Step = 1.0 / 120.0;
    private double _accumulator;

    public Vector2 Position, PreviousPosition, Velocity;

    public void Update(GameTime gameTime)
    {
        // Clamp to avoid a "spiral of death" after a long pause.
        _accumulator += Math.Min(gameTime.ElapsedGameTime.TotalSeconds, 0.25);

        while (_accumulator >= Step)
        {
            PreviousPosition = Position;
            StepPhysics((float)Step);
            _accumulator -= Step;
        }
    }

    // How far we are between the last two physics steps (0 to 1), for smooth drawing.
    public float Alpha => (float)(_accumulator / Step);

    public Vector2 DrawPosition => Vector2.Lerp(PreviousPosition, Position, Alpha);

    private void StepPhysics(float dt)
    {
        Velocity.Y += 900f * dt;     // gravity
        Position += Velocity * dt;
    }
}
// [/snippet:FixedStep]
