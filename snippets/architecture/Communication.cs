using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Architecture.Communication;

// [snippet:Events]
public class Player
{
    private int _health = 5;

    // Anyone interested can subscribe; the player doesn't know who's listening.
    public event Action<int> HealthChanged;
    public event Action Died;

    public void TakeDamage(int amount)
    {
        _health = Math.Max(0, _health - amount);
        HealthChanged?.Invoke(_health);
        if (_health == 0)
            Died?.Invoke();
    }
}

public class Hud
{
    private int _shownHealth;
    private readonly Player _player;

    public Hud(Player player)
    {
        _player = player;
        _player.HealthChanged += OnHealthChanged;
    }

    private void OnHealthChanged(int health) => _shownHealth = health;

    // Unsubscribe when the HUD goes away, or the player keeps it alive
    // (and keeps calling it).
    public void Dispose() => _player.HealthChanged -= OnHealthChanged;
}
// [/snippet:Events]

// [snippet:Services]
public class SoundService
{
    private readonly Dictionary<string, SoundEffect> _sounds = new();
    public float Volume = 1f;

    public void Register(string name, SoundEffect sound) => _sounds[name] = sound;
    public void Play(string name) => _sounds[name].Play(Volume, 0f, 0f);
}

public class GameWithServices : Game
{
    protected override void LoadContent()
    {
        var sounds = new SoundService();
        sounds.Register("coin", Content.Load<SoundEffect>("Sounds/coin"));

        // Register it once...
        Services.AddService(sounds);
    }
}

public class Pickup
{
    private readonly SoundService _sounds;

    // ...and look it up wherever it's needed.
    public Pickup(Game game) => _sounds = game.Services.GetService<SoundService>();

    public void Collect() => _sounds.Play("coin");
}
// [/snippet:Services]
