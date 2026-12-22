// A small input helper used by the input chapter and both game projects.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Architecture;

// [snippet:Input]
/// <summary>
/// Keeps this frame's and last frame's input, so you can ask "is it down?"
/// and also "was it pressed this frame?". Call Input.Update() once at the
/// start of your game's Update method.
/// </summary>
public static class Input
{
    private const int Players = 4;

    private static KeyboardState _keys, _previousKeys;
    private static MouseState _mouse, _previousMouse;
    private static readonly GamePadState[] _pads = new GamePadState[Players];
    private static readonly GamePadState[] _previousPads = new GamePadState[Players];

    public static void Update()
    {
        _previousKeys = _keys;
        _keys = Keyboard.GetState();

        _previousMouse = _mouse;
        _mouse = Mouse.GetState();

        for (int i = 0; i < Players; i++)
        {
            _previousPads[i] = _pads[i];
            _pads[i] = GamePad.GetState(i);
        }
    }

    // ---- Keyboard ----
    public static bool IsDown(Keys key) => _keys.IsKeyDown(key);
    public static bool WasPressed(Keys key) =>
        _keys.IsKeyDown(key) && _previousKeys.IsKeyUp(key);
    public static bool WasReleased(Keys key) =>
        _keys.IsKeyUp(key) && _previousKeys.IsKeyDown(key);

    // ---- Gamepads (player 0 to 3) ----
    public static GamePadState Pad(int player = 0) => _pads[player];
    public static bool IsDown(Buttons button, int player = 0) =>
        _pads[player].IsButtonDown(button);
    public static bool WasPressed(Buttons button, int player = 0) =>
        _pads[player].IsButtonDown(button) && _previousPads[player].IsButtonUp(button);
    public static bool WasReleased(Buttons button, int player = 0) =>
        _pads[player].IsButtonUp(button) && _previousPads[player].IsButtonDown(button);

    // ---- Mouse ----
    public static Point MousePosition => _mouse.Position;
    public static Point MouseDelta => _mouse.Position - _previousMouse.Position;
    public static bool LeftDown => _mouse.LeftButton == ButtonState.Pressed;
    public static bool LeftClicked =>
        LeftDown && _previousMouse.LeftButton == ButtonState.Released;
    public static bool RightDown => _mouse.RightButton == ButtonState.Pressed;
    public static bool RightClicked =>
        RightDown && _previousMouse.RightButton == ButtonState.Released;

    /// <summary>
    /// Scroll wheel movement this frame. Most mice report 120 per notch.
    /// </summary>
    public static int ScrollDelta =>
        _mouse.ScrollWheelValue - _previousMouse.ScrollWheelValue;

    // ---- Combined ----
    /// <summary>
    /// A movement direction from WASD, the arrow keys or the left stick of player 1.
    /// Length 0 to 1, with screen directions: +Y is down.
    /// </summary>
    public static Vector2 Movement()
    {
        Vector2 move = Vector2.Zero;
        if (IsDown(Keys.Left) || IsDown(Keys.A)) move.X -= 1f;
        if (IsDown(Keys.Right) || IsDown(Keys.D)) move.X += 1f;
        if (IsDown(Keys.Up) || IsDown(Keys.W)) move.Y -= 1f;
        if (IsDown(Keys.Down) || IsDown(Keys.S)) move.Y += 1f;
        if (move != Vector2.Zero)
            move.Normalize();                  // diagonals aren't faster

        Vector2 stick = Pad().ThumbSticks.Left;
        stick.Y = -stick.Y;                    // stick up is +Y; screen up is -Y
        return stick.LengthSquared() > move.LengthSquared() ? stick : move;
    }
}
// [/snippet:Input]
