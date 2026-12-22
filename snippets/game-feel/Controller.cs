using System;
using Microsoft.Xna.Framework;

namespace GameFeel;

// [snippet:Settings]
/// <summary>The numbers that decide how running and jumping feel.</summary>
public class MoveSettings
{
    // Running, in pixels per second (and per second per second). In the air,
    // only AirControl (60%) of the acceleration and deceleration is available.
    public float RunSpeed = 140f;
    public float Acceleration = 1200f;
    public float Deceleration = 1600f;
    public float AirControl = 0.6f;

    // Jumping. Releasing the button early multiplies the upward speed by JumpCut;
    // falling uses stronger gravity than rising.
    public float JumpSpeed = 330f;
    public float Gravity = 900f;
    public float FallGravityMultiplier = 1.6f;
    public float JumpCut = 0.45f;
    public float MaxFallSpeed = 420f;

    // Forgiveness, in seconds: jumping still works this long after leaving a
    // ledge (coyote time), and a press is remembered this long before landing.
    public float CoyoteTime = 0.1f;
    public float JumpBuffer = 0.1f;
}
// [/snippet:Settings]

// [snippet:Controller]
/// <summary>
/// Turns input into velocity for a platformer character. Move it with
/// MoveAndCollide from the Collision chapter, which also sets OnGround.
/// </summary>
public class PlatformerController
{
    public MoveSettings Settings = new();
    public Vector2 Velocity;
    public bool OnGround;
    public event Action Jumped;

    private float _coyoteTimer;               // counts down after leaving the ground
    private float _bufferTimer;               // counts down after jump is pressed
    private bool _rising;                     // going up in a jump, button still held

    /// <param name="move">-1 for left, 1 for right, or a stick value between.</param>
    public void Update(float dt, float move, bool jumpPressed, bool jumpHeld)
    {
        MoveSettings s = Settings;

        // Running: speed up and slow down over a short time instead of instantly.
        float rate = move != 0f ? s.Acceleration : s.Deceleration;
        if (!OnGround)
            rate *= s.AirControl;
        Velocity.X = MoveTowards(Velocity.X, move * s.RunSpeed, rate * dt);

        // Coyote time: having been on the ground a moment ago is good enough.
        _coyoteTimer = OnGround ? s.CoyoteTime : _coyoteTimer - dt;
        // Jump buffering: a press a moment before landing still counts.
        _bufferTimer = jumpPressed ? s.JumpBuffer : _bufferTimer - dt;

        if (_bufferTimer > 0f && _coyoteTimer > 0f)
        {
            Velocity.Y = -s.JumpSpeed;
            _bufferTimer = 0f;
            _coyoteTimer = 0f;                // one jump per take-off
            _rising = true;
            Jumped?.Invoke();
        }

        // Variable jump height: letting go early cuts the jump short.
        if (_rising && !jumpHeld && Velocity.Y < 0f)
        {
            Velocity.Y *= s.JumpCut;
            _rising = false;
        }
        if (Velocity.Y >= 0f)
            _rising = false;

        // Gravity, stronger when falling: quick, weighty jumps instead of floaty ones.
        float gravity = s.Gravity;
        if (Velocity.Y > 0f)
            gravity *= s.FallGravityMultiplier;
        Velocity.Y = MathF.Min(Velocity.Y + gravity * dt, s.MaxFallSpeed);
    }

    private static float MoveTowards(float value, float target, float maxStep) =>
        value < target ? MathF.Min(value + maxStep, target)
                       : MathF.Max(value - maxStep, target);
}
// [/snippet:Controller]
