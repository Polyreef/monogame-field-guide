using System;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace Mobile;

public class Player
{
    public void Move(float direction) { }
    public void Jump() { }
    public void Fire() { }
}

public class MobileGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private SpriteFont _font;
    private readonly Player _player = new();
    private bool _paused;
    private GamePadState _previousPad;

    // [snippet:Orientation]
    public MobileGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        // Either way up, as long as the phone is held sideways.
        _graphics.SupportedOrientations =
            DisplayOrientation.LandscapeLeft | DisplayOrientation.LandscapeRight;
    }
    // [/snippet:Orientation]

    // [snippet:Lifecycle]
    protected override void Initialize()
    {
        // On a phone, the game can be stopped for good at any time after
        // the player switches away. Pause, and save while you still can.
        Deactivated += (sender, args) =>
        {
            _paused = true;
            SaveGame();
        };
        base.Initialize();
    }
    // [/snippet:Lifecycle]

    private void SaveGame() { }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _font = Content.Load<SpriteFont>("Fonts/Hud");
        // [snippet:Setup]
        _hasTouch = TouchPanel.GetCapabilities().IsConnected;
        _circle = VirtualStick.CreateCircle(GraphicsDevice);
        LayOutControls();
        Window.ClientSizeChanged += (sender, args) => LayOutControls();
        // [/snippet:Setup]
    }

    // [snippet:Layout]
    private VirtualStick _stick;
    private TouchButton _jump, _fire;
    private Texture2D _circle;
    private bool _hasTouch;                         // is there a touch screen?

    private void LayOutControls()
    {
        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        float unit = screen.Height / 10f;           // sizes follow the screen
        // The stick: anywhere in the lower part of the left half.
        var stickArea = new Rectangle(0, screen.Height / 3,
            screen.Width / 2, screen.Height * 2 / 3);
        var stickRest = new Vector2(unit * 2.2f, screen.Height - unit * 2.2f);
        _stick = new VirtualStick(stickArea, stickRest) { Radius = unit * 1.3f };
        // Two buttons on the right, where the right thumb rests.
        _jump = new TouchButton(new Vector2(screen.Width - unit * 1.8f,
            screen.Height - unit * 2.4f), unit * 0.95f, "A");
        _fire = new TouchButton(new Vector2(screen.Width - unit * 4.1f,
            screen.Height - unit * 1.5f), unit * 0.8f, "B");
    }
    // [/snippet:Layout]

    protected override void Update(GameTime gameTime)
    {
        // [snippet:BackButton]
        // On Android, the system's Back button or gesture arrives as the
        // gamepad's Back button. Read the gamepad once per frame.
        GamePadState pad = GamePad.GetState(PlayerIndex.One);
        bool back = pad.Buttons.Back == ButtonState.Pressed
            && _previousPad.Buttons.Back == ButtonState.Released;
        _previousPad = pad;

        if (back)
        {
            if (!_paused)
                _paused = true;         // Back during play pauses the game
            else if (!OperatingSystem.IsIOS())
                Exit();                 // and again on the pause screen leaves
        }
        // [/snippet:BackButton]

        CheckNameEntry();
        if (_paused)
        {
            base.Update(gameTime);
            return;
        }

        // [snippet:ControlsUpdate]
        TouchCollection touches = TouchPanel.GetState();
        _stick.Update(touches);
        _jump.Update(touches);
        _fire.Update(touches);

        _player.Move(_stick.Direction.X);
        if (_jump.WasPressed)
            _player.Jump();
        if (_fire.IsDown)
            _player.Fire();
        // [/snippet:ControlsUpdate]

        base.Update(gameTime);
    }

    // [snippet:NameEntry]
    private Task<string> _nameEntry;
    private string _playerName = "Player";

    private void AskForName()
    {
        if (_nameEntry == null)
            _nameEntry = KeyboardInput.Show("New high score!", "Your name:", _playerName);
    }

    // Called every frame in Update.
    private void CheckNameEntry()
    {
        if (_nameEntry == null || !_nameEntry.IsCompleted)
            return;
        // null means the player cancelled; a failed task means no keyboard.
        if (_nameEntry.IsCompletedSuccessfully
            && !string.IsNullOrWhiteSpace(_nameEntry.Result))
            _playerName = _nameEntry.Result.Trim();
        _nameEntry = null;
    }
    // [/snippet:NameEntry]

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        // ... draw the game ...
        // [snippet:ControlsDraw]
        // After the game, in window coordinates, so they keep their size.
        if (_hasTouch)
        {
            _spriteBatch.Begin();
            _stick.Draw(_spriteBatch, _circle);
            _jump.Draw(_spriteBatch, _circle, _font);
            _fire.Draw(_spriteBatch, _circle, _font);
            _spriteBatch.End();
        }
        // [/snippet:ControlsDraw]
        base.Draw(gameTime);
    }

    public void ShowNameEntry() => AskForName();
}
