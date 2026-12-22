using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace UI;

public class UiGame : Game
{
    private const int MaxLives = 3;

    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private VirtualScreen _screen;
    private Texture2D _panel, _pixel, _heart;
    private SpriteFont _font;
    private Menu _menu;
    private TextBox _name;
    private bool _playing;

    private int _lives = 2, _score, _shownScore = -1;
    private string _scoreText;
    private float _health = 0.6f, _healthTrail = 0.85f;

    public UiGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720,
        };
        Content.RootDirectory = "Content";
        Window.AllowUserResizing = true;
        IsMouseVisible = true;
    }

    // [snippet:BuildMenu]
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _panel = Content.Load<Texture2D>("Sprites/panel");
        _pixel = Content.Load<Texture2D>("Sprites/pixel");
        _heart = Content.Load<Texture2D>("Sprites/heart");
        _font = Content.Load<SpriteFont>("Fonts/Hud");
        _screen = new VirtualScreen(GraphicsDevice, 640, 360) { IntegerScaling = true };
        var screen = new Rectangle(0, 0, 640, 360);

        // Three buttons in a column, centred on the screen.
        _menu = new Menu();
        string[] labels = { "Play", "Options", "Quit" };
        var size = new Vector2(160, 32);
        for (int i = 0; i < labels.Length; i++)
        {
            Point position = Layout.Place(size, Anchor.Center, screen).ToPoint();
            position.Y += (i - 1) * 44;                 // -44, 0 and +44 from the centre
            _menu.Items.Add(new Button(labels[i], new Rectangle(position, size.ToPoint())));
        }
        _menu.Items[0].Clicked += () => _playing = true;
        _menu.Items[2].Clicked += Exit;
        _menu.Back += Exit;

        _name = new TextBox(Window, _font, new Rectangle(240, 60, 160, 32));
    }
    // [/snippet:BuildMenu]

    // [snippet:Update]
    protected override void Update(GameTime gameTime)
    {
        Input.Update();
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // The window is scaled; the UI isn't. Convert the mouse to UI coordinates.
        Point mouse = _screen.WindowToGame(Input.MousePosition).ToPoint();

        if (!_playing)
        {
            _name.Update(dt, mouse);
            // While the player types a name, the menu ignores the keyboard:
            // otherwise Enter would also click a button.
            if (!_name.Focused)
                _menu.Update(mouse);
        }
        else
        {
            // The lighter part of the health bar catches up with the real value.
            _healthTrail = Math.Max(_health, _healthTrail - 0.4f * dt);
        }
        base.Update(gameTime);
    }
    // [/snippet:Update]

    // [snippet:Hud]
    private void DrawHud(SpriteBatch spriteBatch)
    {
        var screen = new Rectangle(0, 0, _screen.Width, _screen.Height);

        // Lives: hearts in the top-left corner, lost ones darkened.
        for (int i = 0; i < MaxLives; i++)
        {
            Color tint = i < _lives ? Color.White : new Color(50, 55, 80);
            var heart = new Rectangle(8 + i * 18, 8, 14, 14);
            spriteBatch.Draw(_heart, heart, tint);
        }

        // Score: top-right, so its right edge stays put as the number grows.
        // The text is rebuilt only when the score changes.
        if (_score != _shownScore)
        {
            _shownScore = _score;
            _scoreText = $"Score {_score}";
        }
        Vector2 size = _font.MeasureString(_scoreText);
        Vector2 position = Layout.Place(size, Anchor.TopRight, screen, 8);
        spriteBatch.DrawString(_font, _scoreText, position, Color.White);

        // Health bar, bottom centre. The light part shows what was just lost.
        var barSize = new Vector2(200, 12);
        var bar = new Rectangle(Layout.Place(barSize, Anchor.Bottom, screen, 10).ToPoint(),
            barSize.ToPoint());
        spriteBatch.Draw(_pixel, bar, Button.Ink);
        spriteBatch.Draw(_pixel, Fill(bar, _healthTrail), new Color(255, 236, 190));
        spriteBatch.Draw(_pixel, Fill(bar, _health), new Color(255, 99, 71));
    }

    // The inside of a bar, filled to 'amount' (0 to 1).
    private static Rectangle Fill(Rectangle bar, float amount)
    {
        Rectangle inside = bar;
        inside.Inflate(-2, -2);
        inside.Width = (int)(inside.Width * MathHelper.Clamp(amount, 0f, 1f));
        return inside;
    }
    // [/snippet:Hud]

    protected override void Draw(GameTime gameTime)
    {
        _screen.BeginDraw();
        GraphicsDevice.Clear(new Color(40, 46, 80));
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        if (_playing)
        {
            DrawHud(_spriteBatch);
        }
        else
        {
            _name.Draw(_spriteBatch, _panel, _pixel);
            _menu.Draw(_spriteBatch, _panel, _font);
        }
        _spriteBatch.End();
        _screen.EndDraw(_spriteBatch, SamplerState.PointClamp);
        base.Draw(gameTime);
    }

    protected override void UnloadContent()
    {
        _name.Dispose();
        _screen.Dispose();
    }
}
