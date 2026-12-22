using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LittleBlueHood;
using Microsoft.Xna.Framework;

namespace LevelCheck;

/// <summary>
/// Tries everything that the hero can do, a few frames at a time, and remembers every
/// situation it has seen. That's a breadth-first search: first everything that can happen
/// in 4 frames, then in 8, and so on, so the first way to a place is also the fastest.
///
/// Every way that it finds was really played, by the game's own rules. But it doesn't see
/// every trick: it doesn't know that waiting for a slime to come by can be a good idea.
/// </summary>
internal class Explorer
{
    private const int LongestTime = 60 * 100;     // frames
    private const int Moves = 6;                  // left, stay or right, with jump or without
    private const int MostSituations = 8_000_000;

    private readonly Func<Level> _create;
    private readonly float _cell;
    private readonly Timeline _timeline;
    private readonly Level _level;                // only to look things up
    private readonly Player[] _players;
    private readonly List<Situation> _seen = new();
    private readonly List<(int From, int To)> _ways = new();
    private readonly HashSet<int> _happyEnds = new(), _deadlyEnds = new();
    private ulong _coins;                         // found so far, one bit each

    /// <param name="cell">Places closer than this many pixels count as the same.</param>
    public Explorer(Func<Level> create, float cell)
    {
        _create = create;
        _cell = cell;
        _level = create();
        _timeline = new Timeline(create(), LongestTime * 3);
        _players = Enumerable.Range(0, Math.Max(1, Environment.ProcessorCount / 2))
            .Select(_ => new Player(create(), _timeline)).ToArray();
    }

    public int Count => _seen.Count;
    public int Deaths { get; private set; }
    public int TimesInsideWalls => _players.Sum(player => player.TimesInsideWalls);

    /// <summary>The frame in which the hero can be at the door, or -1.</summary>
    public int FirstExit { get; private set; } = -1;

    /// <summary>Whether it stopped before it had seen everything.</summary>
    public bool GaveUp { get; private set; }

    /// <summary>Goes on until there's nothing new.</summary>
    public void Explore() => Search(_timeline.Start, LongestTime, false, (outcome, from) =>
    {
        _coins |= outcome.Coins;
        if (outcome.Ending == Ending.Door)
        {
            _happyEnds.Add(from);
            if (FirstExit < 0)
                FirstExit = outcome.Situation.Frame;
        }
        else if (outcome.Ending == Ending.Death)
        {
            _deadlyEnds.Add(from);
            Deaths++;
        }
        return false;
    });

    public IEnumerable<Vector2> UnreachedCoins() =>
        _level.Coins.Where((_, i) => (_coins >> i & 1) == 0);

    /// <summary>
    /// Places where the hero can stand, but not get to the door, and not even die to start
    /// again at the last checkpoint.
    /// </summary>
    public List<string> DeadEnds()
    {
        // Walk all ways backwards, from the ends.
        var before = _ways.ToLookup(way => way.To, way => way.From);
        var fine = new HashSet<int>(_happyEnds.Concat(_deadlyEnds));
        var queue = new Queue<int>(fine);
        while (queue.Count > 0)
            foreach (int from in before[queue.Dequeue()])
                if (fine.Add(from))
                    queue.Enqueue(from);

        // The last ten seconds don't count: the search ended there, not the ways.
        int end = _seen[^1].Frame - 600;
        return Enumerable.Range(0, _seen.Count)
            .Where(i => !fine.Contains(i) && _seen[i].OnGround && _seen[i].Frame < end)
            .Select(i => Tile(_seen[i].Position - new Vector2(0f, 1f)))
            .Distinct().ToList();
    }

    /// <summary>A place as Tiled shows it: columns and rows start at 0.</summary>
    public static string Tile(Vector2 position) =>
        $"column {(int)(position.X / 16f)}, row {(int)(position.Y / 16f)}";

    /// <summary>
    /// Always goes to the nearest coin that's left, and to the door at the end. Returns one
    /// move for each frame, or null if there's no way.
    /// </summary>
    public byte[] CollectEverything()
    {
        ulong left = (1ul << _level.Coins.Count) - 1;
        Situation at = _timeline.Start;
        var moves = new List<byte>();
        while (true)
        {
            // A coin only counts once the hero stands somewhere after taking it. Otherwise,
            // the nearest coin would often be the one above the spikes.
            Situation? next = null;
            Search(at, at.Frame + 60 * 30, true, (outcome, _) =>
            {
                bool found = left == 0
                    ? outcome.Ending == Ending.Door
                    : outcome.Ending == Ending.None && outcome.Situation.OnGround
                        && (outcome.Situation.Coins & left) != 0;
                if (found)
                    next = outcome.Situation;
                return found;
            });
            if (next == null)
                return null;

            moves.AddRange(MovesTo(next.Value));
            if (left == 0)
                return moves.ToArray();
            at = next.Value;
            left &= ~at.Coins;
            at.Coins = 0;
        }
    }

    // Calls look for everything that can happen, until it returns true.
    private void Search(Situation start, int lastFrame, bool coinsMatter,
        Func<Outcome, int, bool> look)
    {
        _seen.Clear();
        _ways.Clear();
        start.Parent = -1;
        _seen.Add(start);
        var known = new Dictionary<(long, long), int> { [KeyOf(start, coinsMatter)] = 0 };
        var front = new List<int> { 0 };

        while (front.Count > 0 && _seen[front[0]].Frame + Player.Frames < lastFrame)
        {
            if (_seen.Count > MostSituations)
            {
                GaveUp = true;
                return;
            }

            // Each player tries all the moves for its share of the situations.
            var outcomes = new Outcome[front.Count * Moves];
            Parallel.For(0, _players.Length, p =>
            {
                for (int i = p; i < front.Count; i += _players.Length)
                    for (byte move = 0; move < Moves; move++)
                        outcomes[i * Moves + move] =
                            _players[p].Play(_seen[front[i]], front[i], move);
            });

            var next = new List<int>();
            for (int i = 0; i < outcomes.Length; i++)
            {
                int from = front[i / Moves];
                if (look(outcomes[i], from))
                    return;
                if (outcomes[i].Ending != Ending.None)
                    continue;
                var key = KeyOf(outcomes[i].Situation, coinsMatter);
                if (!known.TryGetValue(key, out int to))
                {
                    to = known[key] = _seen.Count;
                    _seen.Add(outcomes[i].Situation);
                    next.Add(to);
                }
                _ways.Add((from, to));
            }
            front = next;
        }
    }

    // Two situations with the same key are so similar that only the first is followed.
    // Where a platform is only matters to a hero who's near it.
    private (long, long) KeyOf(in Situation s, bool coinsMatter)
    {
        long place = (long)(s.Position.X / _cell) * 1_000_003
            + (long)((s.Position.Y + 400f) / _cell) * 4001
            + (long)((s.Velocity.X + 200f) / 50f) * 41 + (long)((s.Velocity.Y + 400f) / 70f);
        long rest = _timeline.PhaseNear(s.Position, s.Frame) * 32
            + (s.OnGround ? 1 : 0) + (s.JumpHeld ? 2 : 0) + (s.Rising ? 4 : 0)
            + (s.Coyote > 0f ? 8 : 0) + (coinsMatter && s.Coins != 0 ? 16 : 0);
        return (place, rest);
    }

    private IEnumerable<byte> MovesTo(Situation situation)
    {
        var steps = new List<byte>();
        for (; situation.Parent >= 0; situation = _seen[situation.Parent])
            steps.InsertRange(0, Enumerable.Repeat(situation.Move,
                situation.Frame - _seen[situation.Parent].Frame));
        return steps;
    }
}
