using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using LittleBlueHood;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace LevelCheck;

/// <summary>Everything that decides what can happen to the hero next.</summary>
internal struct Situation
{
    public Vector2 Position, Velocity;
    public float Coyote, Buffer;                  // the controller's timers
    public bool Rising, OnGround, JumpHeld;
    public sbyte Platform;                        // the one the hero stands on, or -1
    public uint Squashed;                         // slimes that are gone, one bit each
    public ulong Coins;                           // taken on the way here
    public int Frame;                             // decides where everything else is
    public int Parent;                            // the situation before this one...
    public byte Move;                             // ...and what the player did in it
}

internal enum Ending : byte { None, Door, Death }

internal struct Outcome
{
    public Situation Situation;
    public Ending Ending;
    public ulong Coins;                           // taken in this step
}

/// <summary>Where the platforms and slimes are in every frame. The hero doesn't matter
/// for that, as long as nobody squashes a slime.</summary>
internal class Timeline
{
    /// <summary>The same step as in the game: 166,667 ticks of 100 nanoseconds.</summary>
    public static readonly float Dt = (float)TimeSpan.FromSeconds(1 / 60.0).TotalSeconds;

    private readonly (float Time, RectangleF Bounds)[][] _platforms;
    private readonly (Vector2 Position, Vector2 Velocity, float Speed)[][] _slimes;
    private readonly RectangleF[] _reach;         // from where a platform matters
    private readonly int[] _period;               // frames until it's back

    public Timeline(Level level, int frames)
    {
        Start = new Situation { Position = level.Hero.Body.Position, Platform = -1 };
        _platforms = new (float, RectangleF)[frames][];
        _slimes = new (Vector2, Vector2, float)[frames][];
        for (int frame = 0; frame < frames; frame++)
        {
            _platforms[frame] = level.Platforms
                .Select(p => (Private.Time(p), p.Bounds)).ToArray();
            _slimes[frame] = level.Slimes
                .Select(s => (s.Body.Position, s.Body.Velocity, Private.Speed(s))).ToArray();
            foreach (Platform platform in level.Platforms)
                platform.Update(Dt);
            foreach (Slime slime in level.Slimes)
                slime.Update(level, Dt);
        }

        _reach = new RectangleF[level.Platforms.Count];
        _period = new int[level.Platforms.Count];
        for (int i = 0; i < _reach.Length; i++)
        {
            RectangleF start = _platforms[0][i].Bounds;
            var all = _platforms.Select(frame => frame[i].Bounds).ToArray();
            float left = all.Min(b => b.Left), top = all.Min(b => b.Top);
            _reach[i] = new RectangleF(left - 72f, top - 72f,
                all.Max(b => b.Right) - left + 144f, all.Max(b => b.Bottom) - top + 200f);
            _period[i] = Math.Max(1, 2 * Array.FindIndex(all, b => Vector2.Distance(
                b.Position, start.Position) >= all.Max(o => Vector2.Distance(
                o.Position, start.Position))));
        }
    }

    public Situation Start { get; }

    /// <summary>Which part of its way each platform near this place is on.</summary>
    public long PhaseNear(Vector2 position, int frame)
    {
        long phase = 0;
        for (int i = 0; i < _reach.Length; i++)
            if (_reach[i].Contains(position))
                phase = phase * 64 + 1 + frame % _period[i] / 15;
        return phase;
    }

    /// <summary>Puts everything except the hero where it is in a frame.</summary>
    public void Restore(Level level, IReadOnlyList<Slime> slimes, int frame, uint squashed)
    {
        for (int i = 0; i < level.Platforms.Count; i++)
        {
            Private.Time(level.Platforms[i]) = _platforms[frame][i].Time;
            Private.Bounds(level.Platforms[i]) = _platforms[frame][i].Bounds;
        }
        level.Slimes.Clear();
        for (int i = 0; i < slimes.Count; i++)
        {
            if ((squashed >> i & 1) != 0)
                continue;
            (slimes[i].Body.Position, slimes[i].Body.Velocity, Private.Speed(slimes[i])) =
                _slimes[frame][i];
            Private.IsSquashed(slimes[i]) = false;
            level.Slimes.Add(slimes[i]);
        }
    }
}

/// <summary>Plays a few frames from any situation, with the game's own Level class.</summary>
internal class Player
{
    /// <summary>The player changes their mind this often. 15 times a second is plenty.</summary>
    public const int Frames = 4;

    private readonly Level _level;
    private readonly Timeline _timeline;
    private readonly Slime[] _slimes;
    private readonly Vector2[] _coins;
    private ulong _taken;
    private uint _squashed;
    private Ending _ending;

    public Player(Level level, Timeline timeline)
    {
        _level = level;
        _timeline = timeline;
        _slimes = level.Slimes.ToArray();
        _coins = level.Coins.ToArray();
        level.CoinTaken += coin => _taken |= 1ul << Array.IndexOf(_coins, coin);
        level.HeroDied += _ => _ending = Ending.Death;
        level.Finished += () => _ending = Ending.Door;
    }

    public int TimesInsideWalls { get; private set; }

    /// <param name="move">0 to 2 for left, stay and right; 3 more with the jump button.
    /// </param>
    public Outcome Play(Situation from, int index, byte move)
    {
        Restore(from);
        _taken = 0;
        _squashed = from.Squashed;
        _ending = Ending.None;
        bool jump = move >= 3;
        int frame = from.Frame;
        for (int i = 0; i < Frames && _ending == Ending.None; i++, frame++)
        {
            _level.Update(Timeline.Dt,
                new HeroInput(move % 3 - 1, jump && !from.JumpHeld && i == 0, jump));
            RectangleF inside = _level.Hero.Body.Bounds;
            inside.Inflate(-0.01f, -0.01f);
            if (_ending != Ending.Death
                && _level.Tiles.Find(TileKind.Solid, inside) != null)
                TimesInsideWalls++;
        }
        for (int i = 0; i < _slimes.Length; i++)
            if (_slimes[i].IsSquashed)
                _squashed |= 1u << i;
        return new Outcome { Situation = Save(from, index, move, frame, jump),
            Ending = _ending, Coins = _taken };
    }

    private void Restore(in Situation s)
    {
        Hero hero = _level.Hero;
        hero.Respawn(s.Position);
        hero.Body.Velocity = s.Velocity;
        Private.OnGround(hero.Body) = s.OnGround;
        Private.Carrier(hero.Body) = s.Platform < 0 ? null : _level.Platforms[s.Platform];
        PlatformerController controller = Private.Controller(hero);
        Private.Coyote(controller) = s.Coyote;
        Private.Buffer(controller) = s.Buffer;
        Private.Rising(controller) = s.Rising;
        _level.Coins.Clear();
        _level.Coins.AddRange(_coins);
        _timeline.Restore(_level, _slimes, s.Frame, s.Squashed);
    }

    private Situation Save(in Situation from, int index, byte move, int frame, bool jump)
    {
        Body body = _level.Hero.Body;
        PlatformerController controller = Private.Controller(_level.Hero);
        return new Situation
        {
            Position = body.Position, Velocity = body.Velocity, OnGround = body.OnGround,
            Platform = (sbyte)_level.Platforms.IndexOf(Private.Carrier(body)),
            Coyote = MathF.Max(0f, Private.Coyote(controller)),
            Buffer = MathF.Max(0f, Private.Buffer(controller)),
            Rising = Private.Rising(controller), JumpHeld = jump,
            Squashed = _squashed, Coins = from.Coins | _taken,
            Frame = frame, Parent = index, Move = move,
        };
    }
}

/// <summary>
/// Ways into the private fields of the game's classes. The search has to put the hero back
/// into a situation, and nothing else should be able to do that.
/// </summary>
internal static class Private
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_controller")]
    public static extern ref PlatformerController Controller(Hero hero);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_coyoteTimer")]
    public static extern ref float Coyote(PlatformerController controller);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_bufferTimer")]
    public static extern ref float Buffer(PlatformerController controller);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_rising")]
    public static extern ref bool Rising(PlatformerController controller);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_carrier")]
    public static extern ref Platform Carrier(Body body);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<OnGround>k__BackingField")]
    public static extern ref bool OnGround(Body body);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_time")]
    public static extern ref float Time(Platform platform);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Bounds>k__BackingField")]
    public static extern ref RectangleF Bounds(Platform platform);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_speed")]
    public static extern ref float Speed(Slime slime);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<IsSquashed>k__BackingField")]
    public static extern ref bool IsSquashed(Slime slime);
}
