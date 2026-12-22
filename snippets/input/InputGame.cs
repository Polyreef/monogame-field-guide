// Code for the input chapter.
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace InputChapter;

public class InputGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteFont _hud;
    private Texture2D _cursorTexture;
    private MouseCursor _customCursor;
    private Vector2 _position, _velocity;
    private const float Speed = 200f;

    // [snippet:PreviousFields]
    private KeyboardState _previousKeyboard;
    private MouseState _previousMouse;
    // [/snippet:PreviousFields]

    public InputGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    private void Polling(float dt)
    {
        // [snippet:Poll]
        KeyboardState keyboard = Keyboard.GetState();

        if (keyboard.IsKeyDown(Keys.Left))
            _position.X -= Speed * dt;
        if (keyboard.IsKeyDown(Keys.Right))
            _position.X += Speed * dt;

        if (keyboard.IsKeyDown(Keys.Escape))
            Exit();
        // [/snippet:Poll]
    }

    private void Edges()
    {
        // [snippet:Edges]
        KeyboardState keyboard = Keyboard.GetState();

        // Down now, but not last frame: pressed this frame.
        if (keyboard.IsKeyDown(Keys.Space) && _previousKeyboard.IsKeyUp(Keys.Space))
            Jump();

        // Up now, but down last frame: released this frame.
        if (keyboard.IsKeyUp(Keys.Space) && _previousKeyboard.IsKeyDown(Keys.Space))
            EndJumpEarly();

        _previousKeyboard = keyboard;   // remember for next frame
        // [/snippet:Edges]
    }

    // [snippet:UseInput]
    protected override void Update(GameTime gameTime)
    {
        Input.Update();                                   // first thing, every frame
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        _position += Input.Movement() * Speed * dt;

        if (Input.WasPressed(Keys.Space) || Input.WasPressed(Buttons.A))
            Jump();
        if (Input.WasPressed(Keys.Escape) || Input.WasPressed(Buttons.Back))
            Exit();

        base.Update(gameTime);
    }
    // [/snippet:UseInput]

    private void MouseBasics()
    {
        // [snippet:Mouse]
        MouseState mouse = Mouse.GetState();

        Point position = mouse.Position;    // in window pixels, from the top-left corner
        bool held = mouse.LeftButton == ButtonState.Pressed;
        bool clicked = held && _previousMouse.LeftButton == ButtonState.Released;
        // +120 per notch away from you
        int scroll = mouse.ScrollWheelValue - _previousMouse.ScrollWheelValue;

        _previousMouse = mouse;
        // [/snippet:Mouse]
    }

    private void HitTest()
    {
        // [snippet:HitTest]
        Rectangle playButton = new Rectangle(300, 200, 200, 60);
        bool hovered = playButton.Contains(Input.MousePosition);

        if (hovered && Input.LeftClicked)
            StartGame();
        // [/snippet:HitTest]
    }

    private void Cursors()
    {
        // [snippet:Cursor]
        IsMouseVisible = true;                    // the cursor is hidden by default
        // Arrow, Hand, IBeam, Crosshair, Wait, No, Size...
        Mouse.SetCursor(MouseCursor.Hand);

        // Your own cursor from a texture. Create it once (in LoadContent) and reuse it.
        // (1, 1) is the hotspot: the pixel that does the clicking.
        _customCursor = MouseCursor.FromTexture2D(_cursorTexture, 1, 1);
        Mouse.SetCursor(_customCursor);
        // [/snippet:Cursor]
    }

    private void MouseLook(float dt)
    {
        // [snippet:MouseLook]
        // Mouse look: measure how far the mouse moved from the centre, then put it back.
        Point center = new Point(GraphicsDevice.Viewport.Width / 2,
            GraphicsDevice.Viewport.Height / 2);
        if (IsActive)
        {
            Point delta = Mouse.GetState().Position - center;
            _yaw -= delta.X * MouseSensitivity;
            _pitch -= delta.Y * MouseSensitivity;
            Mouse.SetPosition(center.X, center.Y);
        }
        // [/snippet:MouseLook]
    }
    private float _yaw, _pitch;
    private const float MouseSensitivity = 0.003f;

    private void GamePadBasics(float dt)
    {
        // [snippet:GamePad]
        GamePadState pad = GamePad.GetState(PlayerIndex.One);
        if (pad.IsConnected)
        {
            Vector2 stick = pad.ThumbSticks.Left;              // -1 to 1 on each axis; +Y is UP
            _velocity = new Vector2(stick.X, -stick.Y) * Speed;

            if (pad.IsButtonDown(Buttons.A))                   // the bottom face button
                Jump();

            float throttle = pad.Triggers.Right;               // 0 to 1, analog
            bool left = pad.DPad.Left == ButtonState.Pressed;
        }
        // [/snippet:GamePad]
    }

    private void DeadZones()
    {
        // [snippet:DeadZone]
        // Default: Circular, good for movement.
        GamePadState normal = GamePad.GetState(PlayerIndex.One);
        // Each axis on its own: straight up, down, left and right are easier to hit,
        // which suits menus.
        GamePadState menus = GamePad.GetState(PlayerIndex.One,
            GamePadDeadZone.IndependentAxes);
        // Raw values: apply your own dead zone.
        GamePadState raw = GamePad.GetState(PlayerIndex.One, GamePadDeadZone.None);
        // [/snippet:DeadZone]
    }

    // [snippet:Rumble]
    private float _rumbleTime;

    public void Rumble(float strength, float seconds)
    {
        // left (low) and right (high) motors, 0 to 1
        GamePad.SetVibration(PlayerIndex.One, strength, strength);
        _rumbleTime = seconds;
    }

    private void UpdateRumble(float dt)
    {
        if (_rumbleTime > 0f)
        {
            _rumbleTime -= dt;
            if (_rumbleTime <= 0f)
                // vibration doesn't stop by itself
                GamePad.SetVibration(PlayerIndex.One, 0f, 0f);
        }
    }
    // [/snippet:Rumble]

    private void TouchBasics()
    {
        // [snippet:Touch]
        TouchCollection touches = TouchPanel.GetState();
        foreach (TouchLocation touch in touches)
        {
            switch (touch.State)
            {
                case TouchLocationState.Pressed:      // a finger just touched down
                    StartDrag(touch.Id, touch.Position);
                    break;
                case TouchLocationState.Moved:        // still down (may or may not have moved)
                    Drag(touch.Id, touch.Position);
                    break;
                case TouchLocationState.Released:     // lifted
                    EndDrag(touch.Id);
                    break;
            }
        }
        // [/snippet:Touch]
    }

    private void Gestures()
    {
        // [snippet:Gestures]
        // Once, for example in Initialize:
        TouchPanel.EnabledGestures = GestureType.Tap | GestureType.Flick | GestureType.Pinch;

        // Every Update:
        while (TouchPanel.IsGestureAvailable)
        {
            GestureSample gesture = TouchPanel.ReadGesture();
            switch (gesture.GestureType)
            {
                case GestureType.Tap:
                    Fire(gesture.Position);
                    break;
                case GestureType.Flick:
                    Throw(gesture.Delta);             // velocity, in pixels per second
                    break;
                case GestureType.Pinch:               // two fingers: Position and Position2
                    float distance = Vector2.Distance(gesture.Position, gesture.Position2);
                    break;
            }
        }
        // [/snippet:Gestures]
    }

    private void MouseAsTouch()
    {
        // [snippet:MouseTouch]
        // Test touch code on a desktop: the left mouse button acts as one finger.
        TouchPanel.EnableMouseTouchPoint = true;
        TouchPanel.EnableMouseGestures = true;
        // [/snippet:MouseTouch]
    }

    // [snippet:TextInput]
    private readonly StringBuilder _playerName = new StringBuilder();
    private const int MaxNameLength = 12;

    protected override void Initialize()
    {
        Window.TextInput += OnTextInput;
        base.Initialize();
    }

    private void OnTextInput(object sender, TextInputEventArgs e)
    {
        if (e.Key == Keys.Back)
        {
            if (_playerName.Length > 0)
                _playerName.Length--;                 // delete the last character
        }
        else if (e.Key == Keys.Enter)
        {
            ConfirmName(_playerName.ToString());
        }
        else if (!char.IsControl(e.Character)
                 && _playerName.Length < MaxNameLength
                 && _hud.Characters.Contains(e.Character))   // only what the font can draw
        {
            _playerName.Append(e.Character);
        }
    }
    // [/snippet:TextInput]

    private void FileDrop()
    {
        // [snippet:FileDrop]
        Window.FileDrop += (sender, e) =>
        {
            foreach (string path in e.Files)
                Console.WriteLine($"Dropped: {path}");   // e.g. load a level or an image
        };
        // [/snippet:FileDrop]
    }

    private void Jump() { }
    private void EndJumpEarly() { }
    private void StartGame() { }
    private void StartDrag(int id, Vector2 p) { }
    private void Drag(int id, Vector2 p) { }
    private void EndDrag(int id) { }
    private void Fire(Vector2 p) { }
    private void Throw(Vector2 v) { }
    private void ConfirmName(string name) { }
}

// [snippet:Actions]
public enum GameAction { Left, Right, Up, Down, Jump, Pause }

/// <summary>
/// Maps game actions to any number of keys and buttons. Players can rebind them.
/// </summary>
public class InputMap
{
    private readonly Dictionary<GameAction, List<Keys>> _keys = new();
    private readonly Dictionary<GameAction, List<Buttons>> _buttons = new();

    public InputMap Bind(GameAction action, params Keys[] keys)
    {
        if (!_keys.TryGetValue(action, out var list))
            _keys[action] = list = new List<Keys>();
        list.AddRange(keys);
        return this;
    }

    public InputMap Bind(GameAction action, params Buttons[] buttons)
    {
        if (!_buttons.TryGetValue(action, out var list))
            _buttons[action] = list = new List<Buttons>();
        list.AddRange(buttons);
        return this;
    }

    public void Clear(GameAction action)
    {
        _keys.Remove(action);
        _buttons.Remove(action);
    }

    public bool IsDown(GameAction action)
    {
        if (_keys.TryGetValue(action, out var keys))
            foreach (Keys key in keys)
                if (Input.IsDown(key)) return true;
        if (_buttons.TryGetValue(action, out var buttons))
            foreach (Buttons button in buttons)
                if (Input.IsDown(button)) return true;
        return false;
    }

    public bool WasPressed(GameAction action)
    {
        if (_keys.TryGetValue(action, out var keys))
            foreach (Keys key in keys)
                if (Input.WasPressed(key)) return true;
        if (_buttons.TryGetValue(action, out var buttons))
            foreach (Buttons button in buttons)
                if (Input.WasPressed(button)) return true;
        return false;
    }

    public static InputMap CreateDefault() => new InputMap()
        .Bind(GameAction.Left, Keys.Left, Keys.A)
        .Bind(GameAction.Left, Buttons.DPadLeft, Buttons.LeftThumbstickLeft)
        .Bind(GameAction.Right, Keys.Right, Keys.D)
        .Bind(GameAction.Right, Buttons.DPadRight, Buttons.LeftThumbstickRight)
        .Bind(GameAction.Up, Keys.Up, Keys.W)
        .Bind(GameAction.Up, Buttons.DPadUp, Buttons.LeftThumbstickUp)
        .Bind(GameAction.Down, Keys.Down, Keys.S)
        .Bind(GameAction.Down, Buttons.DPadDown, Buttons.LeftThumbstickDown)
        .Bind(GameAction.Jump, Keys.Space, Keys.Z)
        .Bind(GameAction.Jump, Buttons.A)
        .Bind(GameAction.Pause, Keys.Escape, Keys.P)
        .Bind(GameAction.Pause, Buttons.Start);
}
// [/snippet:Actions]

public class ActionUse
{
    private readonly InputMap _input = InputMap.CreateDefault();
    private Vector2 _velocity;

    public void Update()
    {
        // [snippet:ActionUse]
        if (_input.WasPressed(GameAction.Jump))
            _velocity.Y = -400f;
        if (_input.IsDown(GameAction.Left))
            _velocity.X = -150f;
        // [/snippet:ActionUse]
    }

    public void Rebind()
    {
        // [snippet:Rebind]
        // "Press a key for Jump": wait for any key, then bind it.
        Keys[] pressed = Keyboard.GetState().GetPressedKeys();
        if (pressed.Length > 0)
        {
            _input.Clear(GameAction.Jump);
            _input.Bind(GameAction.Jump, pressed[0]);
            _input.Bind(GameAction.Jump, Buttons.A);
        }
        // [/snippet:Rebind]
    }
}
