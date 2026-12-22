using Apos.Input;
using GameFeel;
using InputChapter;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Xunit;

namespace Tests;

// [snippet:JumpTests]
public class JumpTests
{
    private readonly PlatformerController _player = new();

    // Plays some frames, as a game with 60 updates per second would.
    private void Play(int frames, bool onGround, bool jump = false)
    {
        for (int i = 0; i < frames; i++)
        {
            _player.OnGround = onGround;
            _player.Update(1f / 60f, 0f, jump, jump);
        }
    }

    [Theory]
    [InlineData(3, true)]                    // 3 frames after the ledge: still jumps
    [InlineData(8, false)]                   // 8 frames after: too late
    public void JumpAfterALedge(int framesLate, bool jumps)
    {
        Play(10, onGround: true);            // standing on the ground...
        Play(framesLate, onGround: false);   // ...and walking off a ledge
        Play(1, onGround: false, jump: true);

        Assert.Equal(jumps, _player.Velocity.Y < 0f);
    }
}
// [/snippet:JumpTests]

// [snippet:InputTests]
public class InputTests
{
    [Fact]
    public void SpaceMeansJump()
    {
        var devices = new SimulatedInput();
        InputHelper.Setup(devices);          // instead of InputHelper.Setup(this)
        var controls = new Controls(Controls.DefaultKeys());

        devices.Keyboard = new KeyboardState(Keys.Space);
        InputHelper.UpdateSetup(new GameTime());

        Assert.True(controls[GameAction.Jump].Pressed());
    }
}
// [/snippet:InputTests]
