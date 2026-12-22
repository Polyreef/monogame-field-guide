// Code for the input chapter.
using System;
using System.Text;
using Apos.Input;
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

    // [snippet:Setup]
    protected override void Initialize()
    {
        InputHelper.Setup(this);
        // Ignore a stick that isn't quite centred. The library doesn't by default.
        for (int i = 0; i < InputHelper.GamePadDeadZone.Length; i++)
            InputHelper.GamePadDeadZone[i] = GamePadDeadZone.Circular;

        base.Initialize();
    }
    // [/snippet:Setup]

    // [snippet:UseInput]
    protected override void Update(GameTime gameTime)
    {
        InputHelper.UpdateSetup(gameTime);                // first, in every frame
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (KeyboardCondition.Held(Keys.Right))
            _position.X += Speed * dt;
        if (KeyboardCondition.Pressed(Keys.Space)
            || GamePadCondition.Pressed(GamePadButton.A, 0))
            Jump();
        if (MouseCondition.Pressed(MouseButton.LeftButton))
            Shoot();

        InputHelper.UpdateCleanup();                      // last
        base.Update(gameTime);
    }
    // [/snippet:UseInput]

    // [snippet:UseControls]
    private readonly Controls _controls = new(Controls.DefaultKeys());

    private void MovePlayer(float dt)
    {
        _position += _controls.Movement() * Speed * dt;

        if (_controls[GameAction.Jump].Pressed())
            Jump();
        if (_controls[GameAction.Jump].Released())
            EndJumpEarly();                  // let go early for a lower jump
    }
    // [/snippet:UseControls]

    // [snippet:RebindScreen]
    private GameAction? _rebinding;          // the action that's waiting for a key

    // Call this before the menu reads its input. Otherwise, the Enter that
    // chose "Change key" would become the new key straight away.
    private void UpdateRebinding()
    {
        if (_rebinding is not GameAction action)
            return;

        foreach (Keys key in InputHelper.NewKeyboard.GetPressedKeys())
        {
            if (!KeyboardCondition.Pressed(key))
                continue;                    // it was already down before
            if (key != Keys.Escape)          // Escape cancels
                _controls.Rebind(action, key);
            _rebinding = null;
            break;
        }
    }
    // [/snippet:RebindScreen]

    // [snippet:Repeat]
    // Menus: one step at once, then after 0.4 seconds, a step every 0.1 seconds.
    private readonly ICondition _nextEntry =
        new RepeatCondition(new KeyboardCondition(Keys.Down), 400, 100);

    // A long press: triggers when E has been down for 0.8 seconds.
    private readonly HoldCondition _openChest =
        new HoldCondition(new KeyboardCondition(Keys.E), 800);

    private void UpdateLongPresses()
    {
        if (_nextEntry.Pressed())
            _selected++;
        if (_openChest.Pressed())
            OpenChest();
        _ringFill = _openChest.Progress;     // 0 to 1, for a ring that fills up
    }
    // [/snippet:Repeat]
    private int _selected;
    private float _ringFill;

    // [snippet:Tracked]
    private readonly ICondition _closeMap =
        new Apos.Input.Track.KeyboardCondition(Keys.Escape);
    private readonly ICondition _pause =
        new Apos.Input.Track.KeyboardCondition(Keys.Escape);

    private void UpdateEscape()
    {
        if (_mapIsOpen && _closeMap.Pressed())
            _mapIsOpen = false;              // this uses up the key press
        if (_pause.Pressed())
            Pause();                         // so this doesn't see it
    }
    // [/snippet:Tracked]
    private bool _mapIsOpen;

    private void MouseBasics()
    {
        // [snippet:Mouse]
        Point position = InputHelper.NewMouse.Position;   // from the top-left corner
        bool clicked = MouseCondition.Pressed(MouseButton.LeftButton);
        bool dragging = MouseCondition.HeldOnly(MouseButton.LeftButton);
        Point moved = MouseCondition.PointerDelta;        // since the last frame
        float notches = MouseCondition.ScrollDelta / 120f;      // +1: away from you
        // [/snippet:Mouse]
    }

    private void HitTest()
    {
        // [snippet:HitTest]
        var chest = new Rectangle(300, 200, 64, 48);
        bool hovered = chest.Contains(InputHelper.NewMouse.Position);

        if (hovered && MouseCondition.Pressed(MouseButton.LeftButton))
            OpenChest();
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
        GamePadState pad = InputHelper.NewGamePad[0];          // the first gamepad
        if (pad.IsConnected)
        {
            Vector2 stick = pad.ThumbSticks.Left;              // -1 to 1; +Y is UP
            _velocity = new Vector2(stick.X, -stick.Y) * Speed;

            float throttle = pad.Triggers.Right;               // 0 to 1
        }
        // [/snippet:GamePad]
    }

    private void DeadZones()
    {
        // [snippet:DeadZone]
        // Both axes together: good for movement in every direction.
        InputHelper.GamePadDeadZone[0] = GamePadDeadZone.Circular;
        // Each axis on its own: straight lines are easier to hit.
        InputHelper.GamePadDeadZone[0] = GamePadDeadZone.IndependentAxes;
        // Raw values: apply your own dead zone.
        InputHelper.GamePadDeadZone[0] = GamePadDeadZone.None;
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
    private readonly ICondition _backspace =
        new RepeatCondition(new KeyboardCondition(Keys.Back), 400, 50);
    private const int MaxNameLength = 12;

    private void UpdatePlayerName()
    {
        foreach (TextInputEventArgs e in InputHelper.TextEvents)
        {
            if (!char.IsControl(e.Character) && _playerName.Length < MaxNameLength
                && _hud.Characters.Contains(e.Character))   // only what the font can draw
                _playerName.Append(e.Character);
        }

        if (_backspace.Pressed() && _playerName.Length > 0)
            _playerName.Length--;                           // delete the last character
        if (KeyboardCondition.Pressed(Keys.Enter))
            ConfirmName(_playerName.ToString());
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
    private void Shoot() { }
    private void OpenChest() { }
    private void Pause() { }
    private void StartDrag(int id, Vector2 p) { }
    private void Drag(int id, Vector2 p) { }
    private void EndDrag(int id) { }
    private void Fire(Vector2 p) { }
    private void Throw(Vector2 v) { }
    private void ConfirmName(string name) { }
}
