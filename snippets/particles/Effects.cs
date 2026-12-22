// [snippet:Usings]
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Particles;
using MonoGame.Extended.Particles.Data;
using MonoGame.Extended.Particles.Modifiers;
using MonoGame.Extended.Particles.Modifiers.Interpolators;
using MonoGame.Extended.Particles.Profiles;
// [/snippet:Usings]

// [snippet:Fire]
public static class Effects
{
    public static ParticleEffect Fire(Texture2DRegion glow) => new("fire")
    {
        AutoTriggerFrequency = 1f / 30f,           // thirty times a second...
        Emitters =
        {
            new ParticleEmitter(initialCapacity: 200)
            {
                TextureRegion = glow,
                LifeSpan = 0.8f,                   // seconds
                Profile = Profile.Line(Vector2.UnitX, 26f, LineRadiation.Directional,
                    direction: -Vector2.UnitY),
                Parameters = new ParticleReleaseParameters
                {
                    Quantity = new ParticleInt32Parameter(4),    // ...four particles
                    Speed = new ParticleFloatParameter(20f, 120f),
                },
                Modifiers =
                {
                    new LinearGravityModifier
                        { Direction = -Vector2.UnitY, Strength = 60f },
                    new AgeModifier
                    {
                        Interpolators =
                        {
                            new ColorInterpolator
                            {
                                StartValue = HslColor.FromRgb(new Color(230, 120, 40)),
                                EndValue = HslColor.FromRgb(new Color(150, 20, 10)),
                            },
                            new ScaleInterpolator
                            {
                                StartValue = new Vector2(0.7f),
                                EndValue = new Vector2(0.15f),
                            },
                            new OpacityInterpolator
                                { StartValue = 0.6f, EndValue = 0f },
                        },
                    },
                },
            },
        },
    };
    // [/snippet:Fire]

    // [snippet:Presets]
    public static ParticleEffect Smoke(Texture2DRegion glow) => new("smoke")
    {
        AutoTriggerFrequency = 1f / 30f,
        Emitters =
        {
            Emitter(glow, Profile.Spray(-Vector2.UnitY, MathHelper.ToRadians(30f)),
                quantity: 1, lifeSpan: 2.5f, speedMin: 30f, speedMax: 60f,
                scaleStart: 0.5f, scaleEnd: 1.6f, opacity: 0.35f,
                new Color(150, 150, 160), new Color(90, 90, 100), drag: 0.3f),
        },
    };

    public static ParticleEffect Explosion(Texture2DRegion glow) => new("explosion")
    {
        AutoTrigger = false,                       // only when Trigger is called
        Emitters =
        {
            // A fireball of big, slow particles...
            Emitter(glow, Profile.Circle(10f, CircleRadiation.Out),
                quantity: 40, lifeSpan: 0.5f, speedMin: 20f, speedMax: 220f,
                scaleStart: 1.2f, scaleEnd: 0.3f, opacity: 0.8f,
                new Color(235, 130, 45), new Color(170, 25, 10), drag: 3f),
            // ...and small, fast ones that fly out of it.
            Emitter(glow, Profile.Point(),
                quantity: 40, lifeSpan: 0.8f, speedMin: 120f, speedMax: 480f,
                scaleStart: 0.35f, scaleEnd: 0f, opacity: 1f,
                new Color(255, 220, 140), new Color(255, 90, 20), drag: 3f),
        },
    };

    public static ParticleEffect Sparks(Texture2DRegion glow) => new("sparks")
    {
        AutoTrigger = false,
        Emitters =
        {
            Emitter(glow, Profile.Spray(-Vector2.UnitY, MathHelper.ToRadians(120f)),
                quantity: 40, lifeSpan: 0.7f, speedMin: 120f, speedMax: 400f,
                scaleStart: 0.35f, scaleEnd: 0.1f, opacity: 1f,
                new Color(255, 230, 140), new Color(255, 120, 40), gravity: 700f),
        },
    };

    // The parts that all of these effects set.
    private static ParticleEmitter Emitter(Texture2DRegion texture, Profile profile,
        int quantity, float lifeSpan, float speedMin, float speedMax, float scaleStart,
        float scaleEnd, float opacity, Color colorStart, Color colorEnd, float drag = 0f,
        float gravity = 0f) => new(initialCapacity: 1000)
    {
        TextureRegion = texture,
        LifeSpan = lifeSpan,
        Profile = profile,
        Parameters = new ParticleReleaseParameters
        {
            Quantity = new ParticleInt32Parameter(quantity),
            Speed = new ParticleFloatParameter(speedMin, speedMax),
        },
        Modifiers =
        {
            new DragModifier { DragCoefficient = drag, Density = 1f },
            new LinearGravityModifier { Direction = Vector2.UnitY, Strength = gravity },
            new AgeModifier
            {
                Interpolators =
                {
                    new ColorInterpolator
                    {
                        StartValue = HslColor.FromRgb(colorStart),
                        EndValue = HslColor.FromRgb(colorEnd),
                    },
                    new ScaleInterpolator
                    {
                        StartValue = new Vector2(scaleStart),
                        EndValue = new Vector2(scaleEnd),
                    },
                    new OpacityInterpolator { StartValue = opacity, EndValue = 0f },
                },
            },
        },
    };
    // [/snippet:Presets]
// [snippet:Fire]
}
// [/snippet:Fire]
