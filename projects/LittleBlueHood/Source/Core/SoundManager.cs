// Copied from the Audio chapter of the MonoGame Field Guide.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace LittleBlueHood;

/// <summary>
/// Plays sound effects with volume settings, pitch variation and a limit on how
/// many copies of the same sound can overlap. Also handles music.
/// </summary>
public class SoundManager
{
    private readonly Dictionary<SoundEffect, List<SoundEffectInstance>> _playing =
        new();
    private float _musicVolume = 1f;
    private float _fadeSpeed;                 // volume per second, while fading out

    /// <summary>Player settings, 0 to 1.</summary>
    public float EffectsVolume { get; set; } = 1f;
    public float MusicVolume
    {
        get => _musicVolume;
        set
        {
            _musicVolume = MathHelper.Clamp(value, 0f, 1f);
            MediaPlayer.Volume = Perceived(_musicVolume);
        }
    }

    /// <summary>Plays a sound. Returns false if it was skipped.</summary>
    public bool Play(SoundEffect sound, float volume = 1f, float pitchVariation = 0.05f,
        float pan = 0f, int maxOverlapping = 4)
    {
        if (!_playing.TryGetValue(sound, out var instances))
            _playing[sound] = instances = new List<SoundEffectInstance>();

        // Forget copies that have finished.
        for (int i = instances.Count - 1; i >= 0; i--)
        {
            if (instances[i].State == SoundState.Stopped)
            {
                instances[i].Dispose();
                instances.RemoveAt(i);
            }
        }
        // Ten coins in one frame sound like one loud coin anyway.
        if (instances.Count >= maxOverlapping)
            return false;

        float pitch = (Random.Shared.NextSingle() * 2f - 1f) * pitchVariation;
        SoundEffectInstance instance = sound.CreateInstance();
        instance.Volume = MathHelper.Clamp(Perceived(EffectsVolume) * volume, 0f, 1f);
        instance.Pitch = MathHelper.Clamp(pitch, -1f, 1f);
        instance.Pan = MathHelper.Clamp(pan, -1f, 1f);
        try
        {
            instance.Play();
        }
        catch (InstancePlayLimitException)
        {
            instance.Dispose();               // every voice is busy: skip this sound
            return false;
        }
        instances.Add(instance);
        return true;
    }

    /// <summary>Starts a song, unless it's already the one playing.</summary>
    public void PlayMusic(Song song, bool loop = true)
    {
        _fadeSpeed = 0f;
        MediaPlayer.Volume = Perceived(_musicVolume);
        if (MediaPlayer.Queue.ActiveSong == song
            && MediaPlayer.State == MediaState.Playing)
            return;
        MediaPlayer.IsRepeating = loop;
        MediaPlayer.Play(song);
    }

    public void FadeOutMusic(float seconds)
    {
        if (seconds <= 0f || MediaPlayer.Volume <= 0f)
            MediaPlayer.Stop();
        else
            _fadeSpeed = MediaPlayer.Volume / seconds;
    }

    /// <summary>Call every frame.</summary>
    public void Update(GameTime gameTime)
    {
        if (_fadeSpeed <= 0f)
            return;
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        MediaPlayer.Volume = MathF.Max(0f, MediaPlayer.Volume - _fadeSpeed * dt);
        if (MediaPlayer.Volume <= 0f)
        {
            MediaPlayer.Stop();
            _fadeSpeed = 0f;
        }
    }

    /// <summary>
    /// Volume sliders feel more even when squared: ears hear loudness
    /// logarithmically, so a linear slider does most of its work near the bottom.
    /// </summary>
    public static float Perceived(float setting) => setting * setting;

    /// <summary>Volume and pan for a sound somewhere in the world.</summary>
    public static (float volume, float pan) Positional(Vector2 source,
        Vector2 listener, float hearingRange)
    {
        Vector2 offset = source - listener;
        float volume = 1f - MathHelper.Clamp(offset.Length() / hearingRange, 0f, 1f);
        float pan = MathHelper.Clamp(offset.X / hearingRange, -1f, 1f);
        return (volume, pan);
    }
}
