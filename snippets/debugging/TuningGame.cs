using Apos.Input;
using GameFeel;
// [snippet:TuningUsings]
using ImGuiNET;
using ImGuiNET.SampleProgram.XNA;          // the two files you copied
// [/snippet:TuningUsings]
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Debugging;

public class TuningGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly Vector2 _start = new(100, 200);
    private Vector2 _player = new(100, 200);
    public int Shots;

    public TuningGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    // [snippet:TuningSetup]
    private readonly MoveSettings _move = new();       // from the Game feel chapter
    private ImGuiRenderer _imgui;
    private bool _showTuning, _slowMotion;

    protected override void Initialize()
    {
        base.Initialize();
        InputHelper.Setup(this);
        _imgui = new ImGuiRenderer(this);
        _imgui.RebuildFontAtlas();                     // prepares its built-in font
    }
    // [/snippet:TuningSetup]

    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);
        // [snippet:TuningKey]
        if (KeyboardCondition.Pressed(Keys.F5))
            _showTuning = !_showTuning;
        // [/snippet:TuningKey]

        // [snippet:TuningMouse]
        // True while the mouse is over a panel, or drags one of its sliders.
        bool mouseIsBusy = ImGui.GetIO().WantCaptureMouse;
        if (MouseCondition.Pressed(MouseButton.LeftButton) && !mouseIsBusy)
            Shoot();
        // [/snippet:TuningMouse]
        base.Update(gameTime);
        InputHelper.UpdateCleanup();
    }

    private void Shoot() => Shots++;

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        // ... draw the game ...
        DrawTuning(gameTime);
        base.Draw(gameTime);
    }

    // [snippet:TuningPanel]
    /// <summary>Call this in every frame, at the end of Draw.</summary>
    private void DrawTuning(GameTime gameTime)
    {
        _imgui.BeforeLayout(gameTime);
        if (_showTuning)
        {
            // The ref adds a close button.
            ImGui.Begin("Tuning", ref _showTuning, ImGuiWindowFlags.AlwaysAutoResize);
            ImGui.SliderFloat("Run speed", ref _move.RunSpeed, 40f, 400f);
            ImGui.SliderFloat("Jump speed", ref _move.JumpSpeed, 100f, 600f);
            ImGui.SliderFloat("Coyote time", ref _move.CoyoteTime, 0f, 0.3f);
            ImGui.Checkbox("Slow motion", ref _slowMotion);
            if (ImGui.Button("Back to the start"))
                _player = _start;
            ImGui.End();
        }
        _imgui.AfterLayout();
    }
    // [/snippet:TuningPanel]
}
