using System;
using System.Collections.Generic;

namespace NeonSwarm;

// [snippet:Waves]
/// <summary>
/// Decides what arrives, and when. Each wave is a list of groups that arrive one
/// after another; the next wave starts once every enemy is gone.
/// </summary>
public class Waves
{
    private readonly List<(EnemyKind Kind, int Count)> _groups = new();
    private float _timer;                     // until the next group or wave

    public int Number { get; private set; }

    /// <summary>Seconds left to show the "Wave 3" banner.</summary>
    public float Banner { get; private set; }

    /// <summary>Enemies get 5% faster each wave, up to 60% faster.</summary>
    public float SpeedScale => MathF.Min(1f + 0.05f * (Number - 1), 1.6f);

    /// <summary>
    /// Call every frame. Returns true when a group should arrive now, with its
    /// kind and size.
    /// </summary>
    public bool Update(float dt, int enemiesLeft, out EnemyKind kind, out int count)
    {
        Banner = MathF.Max(0f, Banner - dt);
        _timer -= dt;
        (kind, count) = (EnemyKind.Wanderer, 0);
        if (_timer > 0f)
            return false;

        if (_groups.Count > 0)
        {
            (kind, count) = _groups[0];
            _groups.RemoveAt(0);
            // Groups arrive closer together in later waves.
            _timer = MathF.Max(0.6f, 2f - 0.12f * Number);
            return true;
        }
        if (enemiesLeft == 0)
            StartWave(Number + 1);
        return false;
    }

    private void StartWave(int number)
    {
        Number = number;
        Banner = 2f;
        _timer = 1.2f;                        // show the banner before anything arrives

        // The recipe: more each wave. Chasers join in wave 2, splitters in wave 3.
        int wanderers = 6 + 3 * number;
        int chasers = number >= 2 ? 3 * (number - 1) : 0;
        int splitters = number >= 3 ? number - 1 : 0;

        _groups.Clear();
        AddGroups(EnemyKind.Wanderer, wanderers, perGroup: 6);
        AddGroups(EnemyKind.Chaser, chasers, perGroup: 4);
        AddGroups(EnemyKind.Splitter, splitters, perGroup: 2);

        // Shuffle (Fisher-Yates), so the kinds arrive mixed.
        for (int i = _groups.Count - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            (_groups[i], _groups[j]) = (_groups[j], _groups[i]);
        }
    }

    private void AddGroups(EnemyKind kind, int total, int perGroup)
    {
        for (int left = total; left > 0; left -= perGroup)
            _groups.Add((kind, Math.Min(perGroup, left)));
    }
}
// [/snippet:Waves]
