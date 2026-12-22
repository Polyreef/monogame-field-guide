// Code for the drawing sprites chapter.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DrawingSprites;

public class SpritesGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _coinSheet, _glow, _pixel;
    private float _angle;

    // [snippet:Fields]
    private Texture2D _hero;
    private Vector2 _heroPosition = new Vector2(100, 100);
    // [/snippet:Fields]

    public SpritesGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    // [snippet:Load]
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _hero = Content.Load<Texture2D>("Sprites/hero");
    }
    // [/snippet:Load]

    // [snippet:Draw]
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();
        _spriteBatch.Draw(_hero, _heroPosition, Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
    // [/snippet:Draw]

    private void Overloads()
    {
        // [snippet:Overloads]
        // 1. At a position, original size. Color.White means "no tint".
        _spriteBatch.Draw(_hero, new Vector2(100, 100), Color.White);

        // 2. Stretched to fill a rectangle (x, y, width, height).
        _spriteBatch.Draw(_hero, new Rectangle(200, 100, 64, 64), Color.White);

        // 3. Only part of the texture: the 8x8 square at (16, 0) of a sprite sheet.
        _spriteBatch.Draw(_coinSheet, new Vector2(300, 100), new Rectangle(16, 0, 8, 8),
            Color.White);
        // [/snippet:Overloads]
    }

    private void FullOverload()
    {
        // [snippet:Full]
        _spriteBatch.Draw(
            texture: _hero,
            position: new Vector2(400, 240),       // where the origin point lands on screen
            sourceRectangle: null,                 // null = the whole texture
            color: Color.White,                    // tint; White = unchanged
            rotation: MathHelper.ToRadians(30),    // radians, clockwise
            origin: new Vector2(8, 8),             // pivot point, in texture pixels
            scale: 4f,                             // or new Vector2(4, 2) for different x/y
            effects: SpriteEffects.FlipHorizontally,
            layerDepth: 0f);                       // 0 to 1, only used by some sort modes
        // [/snippet:Full]
    }

    private void Centered()
    {
        // [snippet:Centered]
        // Rotate around the middle of the sprite: origin = half its size.
        Vector2 origin = new Vector2(_hero.Width / 2f, _hero.Height / 2f);
        _spriteBatch.Draw(_hero, _heroPosition, null, Color.White, _angle, origin, 1f,
            SpriteEffects.None, 0f);
        // [/snippet:Centered]
    }

    private void PixelArt()
    {
        // [snippet:PixelArt]
        // Nearest-neighbour sampling keeps pixel art sharp when scaled.
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_hero, new Vector2(100, 100), null, Color.White, 0f, Vector2.Zero,
            6f, SpriteEffects.None, 0f);
        _spriteBatch.End();
        // [/snippet:PixelArt]
    }

    private void Tint(float health)
    {
        // [snippet:Tint]
        _spriteBatch.Draw(_hero, _heroPosition, Color.Tomato);               // reddish
        _spriteBatch.Draw(_hero, _heroPosition, Color.White * 0.5f);         // half transparent
        _spriteBatch.Draw(_hero, _heroPosition, Color.Tomato * 0.5f);        // both

        // Flash red when hurt: blend from white towards red as health drops.
        // health from 0 to 1
        Color tint = Color.Lerp(Color.Red, Color.White, health);
        _spriteBatch.Draw(_hero, _heroPosition, tint);
        // [/snippet:Tint]
    }

    // [snippet:AddBlend]
    // Additive blending for premultiplied textures: source + destination.
    private static readonly BlendState AdditivePremultiplied = new BlendState
    {
        ColorSourceBlend = Blend.One,
        AlphaSourceBlend = Blend.One,
        ColorDestinationBlend = Blend.One,
        AlphaDestinationBlend = Blend.One,
    };
    // [/snippet:AddBlend]

    private void Glow(Vector2 position)
    {
        // [snippet:Glow]
        _spriteBatch.Begin(blendState: AdditivePremultiplied);
        _spriteBatch.Draw(_glow, position, null, Color.Orange, 0f, new Vector2(32, 32), 2f,
            SpriteEffects.None, 0f);
        _spriteBatch.End();

        // The same effect without changing blend state: a tint with zero alpha
        // makes premultiplied alpha blending add the colour instead of covering.
        _spriteBatch.Begin();
        _spriteBatch.Draw(_glow, position, null, Color.Orange with { A = 0 }, 0f,
            new Vector2(32, 32), 2f, SpriteEffects.None, 0f);
        _spriteBatch.End();
        // [/snippet:Glow]
    }

    private void Sorting()
    {
        // [snippet:Sorting]
        // BackToFront: higher layerDepth is drawn first (further back).
        _spriteBatch.Begin(SpriteSortMode.BackToFront);
        // front
        _spriteBatch.Draw(_hero, new Vector2(110, 100), null, Color.White, 0f, Vector2.Zero,
            1f, SpriteEffects.None, 0.1f);
        // back
        _spriteBatch.Draw(_hero, new Vector2(100, 100), null, Color.Gray, 0f, Vector2.Zero,
            1f, SpriteEffects.None, 0.9f);
        _spriteBatch.End();
        // [/snippet:Sorting]
    }

    private void TopDownSort(Vector2 position, int screenHeight)
    {
        // [snippet:YSort]
        // Top-down games: things lower on screen are in front. Map y to a depth.
        float depth = 1f - MathHelper.Clamp(position.Y / screenHeight, 0f, 1f);
        _spriteBatch.Draw(_hero, position, null, Color.White, 0f, Vector2.Zero, 1f,
            SpriteEffects.None, depth);
        // [/snippet:YSort]
    }

    private void CreatePixel()
    {
        // [snippet:Pixel]
        // A 1x1 white texture: stretch it to draw rectangles, lines and bars.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        // [/snippet:Pixel]
    }
}

// [snippet:Shapes]
public static class SpriteBatchShapes
{
    public static void FillRectangle(this SpriteBatch batch, Texture2D pixel,
        Rectangle area, Color color)
    {
        batch.Draw(pixel, area, color);
    }

    public static void DrawRectangle(this SpriteBatch batch, Texture2D pixel,
        Rectangle area, Color color, int thickness = 1)
    {
        int right = area.Right - thickness, bottom = area.Bottom - thickness;
        batch.Draw(pixel, new Rectangle(area.X, area.Y, area.Width, thickness), color);
        batch.Draw(pixel, new Rectangle(area.X, bottom, area.Width, thickness), color);
        batch.Draw(pixel, new Rectangle(area.X, area.Y, thickness, area.Height), color);
        batch.Draw(pixel, new Rectangle(right, area.Y, thickness, area.Height), color);
    }

    public static void DrawLine(this SpriteBatch batch, Texture2D pixel,
        Vector2 from, Vector2 to, Color color, float thickness = 1f)
    {
        Vector2 delta = to - from;
        float angle = MathF.Atan2(delta.Y, delta.X);
        // Stretch the 1x1 pixel to the line's length and thickness, then rotate it.
        batch.Draw(pixel, from, null, color, angle, new Vector2(0f, 0.5f),
            new Vector2(delta.Length(), thickness), SpriteEffects.None, 0f);
    }
}
// [/snippet:Shapes]

// [snippet:SpriteClass]
public class Sprite
{
    public Texture2D Texture;
    public Rectangle? Source;                 // null = whole texture
    public Vector2 Position;
    public Vector2 Origin;
    public Vector2 Scale = Vector2.One;
    public float Rotation;
    public Color Color = Color.White;
    public SpriteEffects Effects;
    public float LayerDepth;

    public Sprite(Texture2D texture, Rectangle? source = null)
    {
        Texture = texture;
        Source = source;
        Rectangle frame = source ?? texture.Bounds;
        // centred by default
        Origin = new Vector2(frame.Width / 2f, frame.Height / 2f);
    }

    public void Draw(SpriteBatch batch)
    {
        batch.Draw(Texture, Position, Source, Color, Rotation, Origin, Scale,
            Effects, LayerDepth);
    }
}
// [/snippet:SpriteClass]
