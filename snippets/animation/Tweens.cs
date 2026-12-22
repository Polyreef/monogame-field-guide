// Easing functions, tweens and procedural animation for the animation chapter.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Animation;

// [snippet:Easing]
/// <summary>Easing functions: map progress t (0 to 1) to an eased value (0 to 1).</summary>
public static class Easing
{
    public static float Linear(float t) => t;
    public static float QuadIn(float t) => t * t;
    public static float QuadOut(float t) => 1f - (1f - t) * (1f - t);
    public static float QuadInOut(float t) =>
        t < 0.5f ? 2f * t * t : 1f - MathF.Pow(-2f * t + 2f, 2f) / 2f;
    public static float CubicOut(float t) => 1f - MathF.Pow(1f - t, 3f);
    public static float SineInOut(float t) => -(MathF.Cos(MathF.PI * t) - 1f) / 2f;

    public static float BackOut(float t)   // overshoots, then settles
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * MathF.Pow(t - 1f, 3f) + c1 * MathF.Pow(t - 1f, 2f);
    }

    public static float ElasticOut(float t)
    {
        if (t <= 0f) return 0f;
        if (t >= 1f) return 1f;
        float decay = MathF.Pow(2f, -10f * t);
        return decay * MathF.Sin((t * 10f - 0.75f) * (2f * MathF.PI / 3f)) + 1f;
    }

    public static float BounceOut(float t)
    {
        const float n1 = 7.5625f, d1 = 2.75f;
        if (t < 1f / d1) return n1 * t * t;
        if (t < 2f / d1) return n1 * (t -= 1.5f / d1) * t + 0.75f;
        if (t < 2.5f / d1) return n1 * (t -= 2.25f / d1) * t + 0.9375f;
        return n1 * (t -= 2.625f / d1) * t + 0.984375f;
    }
}
// [/snippet:Easing]

// [snippet:Tween]
/// <summary>Animates one float from a start value to an end value over time.</summary>
public class Tween
{
    private readonly float _from, _to, _duration;
    private readonly Func<float, float> _ease;
    private float _elapsed;

    public float Value { get; private set; }
    public bool IsDone => _elapsed >= _duration;

    public Tween(float from, float to, float duration, Func<float, float> ease = null)
    {
        _from = from;
        _to = to;
        _duration = duration;
        _ease = ease ?? Easing.Linear;
        Value = from;
    }

    public void Update(float dt)
    {
        _elapsed = MathF.Min(_elapsed + dt, _duration);
        float t = _duration > 0f ? _elapsed / _duration : 1f;
        Value = MathHelper.Lerp(_from, _to, _ease(t));
    }
}
// [/snippet:Tween]

public class TweenExamples
{
    // [snippet:TweenUse]
    private Tween _titleSlide = new Tween(-200f, 120f, 0.8f, Easing.BackOut);
    private Tween _fadeOut;

    public void StartFade() => _fadeOut = new Tween(1f, 0f, 0.5f, Easing.QuadIn);

    public void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _titleSlide.Update(dt);
        _fadeOut?.Update(dt);
        // Draw the title at y = _titleSlide.Value, tinted Color.White * (_fadeOut?.Value ?? 1f)
    }
    // [/snippet:TweenUse]

    public static void Lerps(Vector2 start, Vector2 end, float t)
    {
        // [snippet:Lerp]
        float x = MathHelper.Lerp(0f, 100f, 0.25f);                  // 25
        Vector2 p = Vector2.Lerp(start, end, t);                      // a point along the line
        Color c = Color.Lerp(Color.Red, Color.Yellow, t);             // a colour in between
        float angle = MathHelper.Lerp(0f, MathHelper.TwoPi, t);      // angles work too
        // [/snippet:Lerp]
    }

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
