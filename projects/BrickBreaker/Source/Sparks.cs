using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Particles;
using MonoGame.Extended.Particles.Data;
using MonoGame.Extended.Particles.Modifiers;
using MonoGame.Extended.Particles.Modifiers.Interpolators;
using MonoGame.Extended.Particles.Profiles;

namespace BrickBreaker;

// [snippet:Sparks]
/// <summary>The sparks that fly out of a broken brick, fall and fade.</summary>
public class Sparks
{
    private readonly ParticleEffect _effect;
    private readonly ParticleEmitter _emitter;

    public Sparks(Texture2D pixel)
    {
        _emitter = new ParticleEmitter(initialCapacity: 600)
        {
            TextureRegion = new Texture2DRegion(pixel),
            LifeSpan = 0.7f,                       // seconds
            Profile = Profile.Point(),             // from one point, in all directions
            Parameters = new ParticleReleaseParameters
            {
                Quantity = new ParticleInt32Parameter(16),
                Speed = new ParticleFloatParameter(60f, 300f),
                Scale = new ParticleVector2Parameter(new Vector2(3f), new Vector2(9f))
                    { Uniform = true },            // squares, 3 to 9 pixels big
                Rotation = new ParticleFloatParameter(0f),     // upright, not random
            },
            Modifiers =
            {
                new LinearGravityModifier
                    { Direction = Vector2.UnitY, Strength = 900f },
                new AgeModifier
                {
                    Interpolators =
                    {
                        new OpacityInterpolator { StartValue = 1f, EndValue = 0f },
                    },
                },
            },
        };
        _effect = new ParticleEffect("sparks")
        {
            AutoTrigger = false,                   // only when a brick breaks
            Emitters = { _emitter },
        };
    }

    public void Burst(Vector2 position, Color color)
    {
        // The colour is only read when particles are created, so every burst can have
        // its own. The library wants it as hue, saturation and lightness.
        HslColor hsl = HslColor.FromRgb(color);
        _emitter.Parameters.Color =
            new ParticleColorParameter(new Vector3(hsl.H, hsl.S, hsl.L));
        _effect.Trigger(position);
    }

    public void Update(GameTime gameTime) => _effect.Update(gameTime);

    public void Draw(SpriteBatch batch) => batch.Draw(_effect);
}
// [/snippet:Sparks]
