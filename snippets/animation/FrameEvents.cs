// Two short examples from the animation chapter, compiled inside a game class.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Animation;

public class FrameEventExamples : Game
{
    private readonly AnimationPlayer _hero = new AnimationPlayer();
    private SpriteAnimation _run;
    private SoundEffect _footstep;

    protected override void LoadContent()
    {
        // [snippet:Footsteps]
        _hero.FrameChanged += frame =>
        {
            if (_hero.Current == _run && (frame == 0 || frame == 2))
                _footstep.Play(0.3f, 0f, 0f);    // see the Audio chapter
        };
        // [/snippet:Footsteps]
    }

    protected override void Update(GameTime gameTime)
    {
        Vector2 position = Vector2.Zero, target = new Vector2(100f, 50f);
        // [snippet:NaiveLerp]
        position = Vector2.Lerp(position, target, 0.1f);   // frame-rate dependent!
        // [/snippet:NaiveLerp]
        base.Update(gameTime);
    }
}
