// Copied from the Game feel chapter of the MonoGame Field Guide.
using System;
using Microsoft.Xna.Framework;

namespace LittleBlueHood;

/// <summary>
/// Screen shake driven by "trauma". Add trauma when something hits hard; it
/// fades by itself. The shake grows with the square of the trauma, so small hits
/// barely move the screen and big ones really shake it.
/// </summary>
public class ScreenShake
{
    public float Trauma;                      // 0 to 1
    public float MaxOffset = 12f;             // units of the view, at full trauma
    public float MaxAngle = 0.04f;            // radians, at full trauma
    public float Recovery = 1.5f;             // trauma lost per second
    public float Frequency = 25f;             // how fast it wiggles
    public float Strength = 1f;               // a player option: 0 turns it off

    public Vector2 Offset { get; private set; }
    public float Angle { get; private set; }

    private float _time;

    public void Add(float amount) => Trauma = MathHelper.Clamp(Trauma + amount, 0f, 1f);

    public void Update(float dt)
    {
        _time += dt;
        Trauma = MathF.Max(0f, Trauma - Recovery * dt);
        float shake = Trauma * Trauma * Strength;
        float t = _time * Frequency;
        Offset = new Vector2(Noise(t, 1), Noise(t, 2)) * (MaxOffset * shake);
        Angle = Noise(t, 3) * MaxAngle * shake;
    }

    // A smooth random wiggle from -1 to 1: random values at whole numbers, blended
    // smoothly in between. Each seed gives a different wiggle.
    private static float Noise(float x, int seed)
    {
        int i = (int)MathF.Floor(x);
        float t = x - i;
        t = t * t * (3f - 2f * t);            // smoothstep: eases in and out
        return MathHelper.Lerp(Hash(i, seed), Hash(i + 1, seed), t);
    }

    // The same "random" number every time for the same inputs, from -1 to 1.
    private static float Hash(int i, int seed)
    {
        uint h = (uint)(i * 374761393 + seed * 668265263);
        h = (h ^ (h >> 13)) * 1274126177u;
        return (h & 0xFFFF) / 32767.5f - 1f;
    }
}
