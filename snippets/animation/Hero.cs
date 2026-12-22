// [snippet:Sheet]
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Animations;
using MonoGame.Extended.Graphics;

public class Hero
{
    private readonly AnimatedSprite _sprite;

    public Vector2 Position, Velocity;        // Position is the middle of the feet
    public bool OnGround = true;

    public Hero(Texture2D texture)
    {
        // Cut the picture into 16×16 regions, numbered from the top left.
        Texture2DAtlas atlas = Texture2DAtlas.Create("hero", texture, 16, 16);
        var sheet = new SpriteSheet("hero", atlas);

        // Then name the animations, and say which regions they show and for how long.
        sheet.DefineAnimation("idle", animation => animation.IsLooping(true)
            .AddFrame(0, TimeSpan.FromSeconds(0.5))
            .AddFrame(1, TimeSpan.FromSeconds(0.5)));
        sheet.DefineAnimation("run", animation => animation.IsLooping(true)
            .AddFrame(2, TimeSpan.FromSeconds(0.1))
            .AddFrame(3, TimeSpan.FromSeconds(0.1))
            .AddFrame(4, TimeSpan.FromSeconds(0.1))
            .AddFrame(5, TimeSpan.FromSeconds(0.1)));
        sheet.DefineAnimation("jump", animation => animation
            .AddFrame(6, TimeSpan.FromSeconds(0.1)));

        _sprite = new AnimatedSprite(sheet, "idle")
        {
            OriginNormalized = new Vector2(0.5f, 1f),     // bottom centre: the feet
        };
    }
    // [/snippet:Sheet]

    public AnimatedSprite Sprite => _sprite;
    public SoundEffect Footstep;

    // [snippet:HeroUpdate]
    public void Update(GameTime gameTime)
    {
        // Pick the animation from what the hero is doing...
        if (!OnGround) Play("jump");
        else if (MathF.Abs(Velocity.X) > 1f) Play("run");
        else Play("idle");

        // ...face the direction of movement...
        if (Velocity.X < -1f) _sprite.Effect = SpriteEffects.FlipHorizontally;
        else if (Velocity.X > 1f) _sprite.Effect = SpriteEffects.None;

        // ...and advance the current animation.
        _sprite.Update(gameTime);
    }

    private void Play(string animation)
    {
        if (_sprite.CurrentAnimation != animation)     // SetAnimation always restarts
            _sprite.SetAnimation(animation);
    }

    public void Draw(SpriteBatch spriteBatch) =>
        spriteBatch.Draw(_sprite, Position, rotation: 0f, scale: new Vector2(4f));
    // [/snippet:HeroUpdate]

    public void PlayWithFootsteps(string animation)
    {
        // [snippet:Footsteps]
        if (_sprite.CurrentAnimation == animation) return;
        IAnimationController controller = _sprite.SetAnimation(animation);
        if (animation == "run")
        {
            controller.OnAnimationEvent += (running, trigger) =>
            {
                // Regions 2 and 4 of the sheet show a foot touching the ground.
                if (trigger == AnimationEventTrigger.FrameBegin
                    && running.CurrentFrame is 2 or 4)
                    Footstep.Play(0.3f, 0f, 0f);     // see the Audio chapter
            };
        }
        // [/snippet:Footsteps]
    }
// [snippet:Sheet]
}
// [/snippet:Sheet]
