// Easing, tweens and procedural animation for the animation chapter.
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Tweening;

namespace Animation;

// [snippet:Title]
/// <summary>The title of the game, which slides in and then fades out.</summary>
public class Title
{
    // Public, because the tweener looks them up by name.
    public Vector2 Position = new Vector2(400f, -100f);
    public float Opacity = 1f;
}
// [/snippet:Title]

public class TweenGame : Game
{
    private SpriteBatch _spriteBatch;
    private SpriteFont _font;

    // [snippet:TweenUse]
    private readonly Tweener _tweener = new();
    private readonly Title _title = new();

    protected override void Initialize()
    {
        base.Initialize();

        _tweener.TweenTo(_title, title => title.Position, new Vector2(400f, 120f),
                duration: 0.8f)
            .Easing(EasingFunctions.BackOut);

        _tweener.TweenTo(_title, title => title.Opacity, 0f, duration: 0.5f, delay: 2.5f)
            .OnEnd(_ => StartGame());
    }

    protected override void Update(GameTime gameTime)
    {
        _tweener.Update(gameTime.GetElapsedSeconds());    // moves every tween along
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin();
        _spriteBatch.DrawString(_font, "GET READY", _title.Position,
            Color.White * _title.Opacity);
        _spriteBatch.End();
    }
    // [/snippet:TweenUse]

    private void StartGame() { }

    public static void Lerps(Vector2 start, Vector2 end, float t)
    {
        // [snippet:Lerp]
        float x = MathHelper.Lerp(0f, 100f, 0.25f);                  // 25
        Vector2 p = Vector2.Lerp(start, end, t);                      // a point along the line
        Color c = Color.Lerp(Color.Red, Color.Yellow, t);             // a colour in between
        float angle = MathHelper.Lerp(0f, MathHelper.TwoPi, t);      // angles work too
        // [/snippet:Lerp]
    }

    // [snippet:Easing]
    public static float QuadraticOut(float t) => 1f - (1f - t) * (1f - t);

    public static float EasedX(float elapsed)
    {
        float t = MathHelper.Clamp(elapsed / 0.5f, 0f, 1f);     // half a second
        return MathHelper.Lerp(100f, 300f, QuadraticOut(t));    // from 100 to 300
    }
    // [/snippet:Easing]

    // [snippet:GentleBack]
    public static float GentleBackOut(float t) =>       // overshoots by 10%
        1f + 2.70158f * MathF.Pow(t - 1f, 3f) + 1.70158f * MathF.Pow(t - 1f, 2f);
    // [/snippet:GentleBack]

    // [snippet:Smooth]
    // Smoothly follow a moving target, the same speed at any frame rate.
    // "sharpness" is roughly how many times per second the gap closes by ~63%.
    public static Vector2 SmoothTowards(Vector2 current, Vector2 target,
        float sharpness, float dt)
    {
        float blend = 1f - MathF.Exp(-sharpness * dt);
        return Vector2.Lerp(current, target, blend);
    }
    // [/snippet:Smooth]

    public static void Naive(Vector2 position, Vector2 target)
    {
        // [snippet:NaiveLerp]
        position = Vector2.Lerp(position, target, 0.1f);   // frame-rate dependent!
        // [/snippet:NaiveLerp]
    }

    public static void Procedural(GameTime gameTime, Vector2 basePosition)
    {
        // [snippet:Procedural]
        float time = (float)gameTime.TotalGameTime.TotalSeconds;

        // Bob up and down by 4 pixels, once per second.
        Vector2 bob = basePosition + new Vector2(0f, MathF.Sin(time * MathHelper.TwoPi) * 4f);

        // Pulse between 90% and 110% size, twice per second.
        float pulse = 1f + 0.1f * MathF.Sin(time * MathHelper.TwoPi * 2f);

        // Wobble between -10 and +10 degrees.
        float wobble = MathHelper.ToRadians(10f) * MathF.Sin(time * 5f);
        // [/snippet:Procedural]
    }

    // [snippet:Squash]
    // Squash and stretch: keep the area roughly constant.
    // stretch > 1 makes it tall and thin (jumping), < 1 short and wide (landing).
    public static Vector2 SquashScale(float stretch) => new Vector2(1f / stretch, stretch);
    // [/snippet:Squash]
}
