using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Particles;
using MonoGame.Extended.Particles.Data;
using MonoGame.Extended.Particles.Modifiers;
using MonoGame.Extended.Particles.Modifiers.Interpolators;
using MonoGame.Extended.Particles.Profiles;

namespace LittleBlueHood;

// [snippet:Effects]
/// <summary>Small squares that fly out of things.</summary>
public class Effects : IDisposable
{
    private readonly ParticleEmitter _bits, _dust;
    private readonly ParticleEffect _effect = new("bits") { AutoTrigger = false };
    private readonly ParticleEffect _dustEffect = new("dust") { AutoTrigger = false };

    public Effects(Assets assets)
    {
        _bits = Emitter(assets.Pixel, lifeSpan: 0.6f, maxSize: 3f);
        _bits.Modifiers.Add(new LinearGravityModifier
            { Direction = Vector2.UnitY, Strength = 400f });
        _effect.Emitters.Add(_bits);

        _dust = Emitter(assets.Pixel, lifeSpan: 0.35f, maxSize: 2f);
        _dustEffect.Emitters.Add(_dust);
    }

    /// <summary>Bits that fly in all directions and fall.</summary>
    public void Burst(Vector2 position, Color color, int amount, float speed)
    {
        SetUp(_bits, color, amount, speed);
        _effect.Trigger(position);
    }

    /// <summary>A little cloud at the hero's feet.</summary>
    public void Dust(Vector2 position)
    {
        SetUp(_dust, new Color(236, 239, 248), 7, 30f);
        _dustEffect.Trigger(position - new Vector2(0f, 2f));
    }

    public void Update(GameTime gameTime)
    {
        _effect.Update(gameTime);
        _dustEffect.Update(gameTime);
    }

    public void Draw(SpriteBatch batch, Matrix view)
    {
        batch.GraphicsDevice.BlendState = BlendState.AlphaBlend;
        batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: view);
        batch.Draw(_dustEffect);
        batch.Draw(_effect);
        batch.End();
    }

    /// <summary>Frees the particles: the garbage collector doesn't see them.</summary>
    public void Dispose()
    {
        _effect.Dispose();
        _dustEffect.Dispose();
    }

    private static void SetUp(ParticleEmitter emitter, Color color, int amount,
        float speed)
    {
        HslColor hsl = HslColor.FromRgb(color);
        emitter.Parameters.Color =
            new ParticleColorParameter(new Vector3(hsl.H, hsl.S, hsl.L));
        emitter.Parameters.Quantity = new ParticleInt32Parameter(amount);
        emitter.Parameters.Speed = new ParticleFloatParameter(speed / 4f, speed);
    }

    private static ParticleEmitter Emitter(Texture2D pixel, float lifeSpan,
        float maxSize) => new(initialCapacity: 300)
    {
        TextureRegion = new Texture2DRegion(pixel),
        LifeSpan = lifeSpan,
        Profile = Profile.Point(),
        Parameters = new ParticleReleaseParameters
        {
            Scale = new ParticleVector2Parameter(Vector2.One, new Vector2(maxSize))
                { Uniform = true },
            Rotation = new ParticleFloatParameter(0f),
        },
        Modifiers =
        {
            new AgeModifier
            {
                Interpolators =
                {
                    new OpacityInterpolator { StartValue = 1f, EndValue = 0f },
                },
            },
        },
    };
}
// [/snippet:Effects]
