// Code for the audio chapter.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace AudioChapter;

public class AudioGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private Vector2 _shipPosition;

    // [snippet:Fields]
    private SoundEffect _jumpSound, _coinSound, _explosionSound;
    private Song _theme;
    // [/snippet:Fields]

    public AudioGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void LoadContent()
    {
        // [snippet:Load]
        _jumpSound = Content.Load<SoundEffect>("Sounds/jump");
        _coinSound = Content.Load<SoundEffect>("Sounds/coin");
        _explosionSound = Content.Load<SoundEffect>("Sounds/explosion");
        _theme = Content.Load<Song>("Music/theme");
        // [/snippet:Load]
    }

    private void PlayBasics()
    {
        // [snippet:Play]
        _coinSound.Play();                        // fire and forget

        _jumpSound.Play(
            volume: 0.6f,                         // 0 to 1
            pitch: 0.2f,                          // -1 (an octave down) to 1 (an octave up)
            pan: -0.5f);                          // -1 (left) to 1 (right)
        // [/snippet:Play]
    }

    private void Variation()
    {
        // [snippet:Variation]
        // A slightly different pitch every time stops repeated sounds from grating.
        float pitch = Random.Shared.NextSingle() * 0.2f - 0.1f;    // -0.1 to 0.1
        _coinSound.Play(1f, pitch, 0f);
        // [/snippet:Variation]
    }

    // [snippet:InstanceFields]
    private SoundEffectInstance _engine;
    // [/snippet:InstanceFields]

    private void Instances(float speed, float maxSpeed)
    {
        // [snippet:Instance]
        // Once, after loading:
        _engine = _explosionSound.CreateInstance();
        _engine.IsLooped = true;
        _engine.Volume = 0.4f;
        _engine.Play();

        // Every frame: the faster the ship, the higher the engine note.
        _engine.Pitch = MathHelper.Lerp(-0.5f, 0.5f, speed / maxSpeed);

        // Pausing the game:
        _engine.Pause();     // and later _engine.Resume();

        // Done with it:
        _engine.Stop();
        _engine.Dispose();
        // [/snippet:Instance]
    }

    private void Music()
    {
        // [snippet:Music]
        MediaPlayer.IsRepeating = true;          // loop the song
        MediaPlayer.Volume = 0.5f;               // 0 to 1, separate from sound effects
        MediaPlayer.Play(_theme);

        // Later:
        MediaPlayer.Pause();                     // MediaPlayer.Resume() continues
        MediaPlayer.Stop();
        // [/snippet:Music]
    }

    private void MusicInfo()
    {
        // [snippet:MusicInfo]
        bool playing = MediaPlayer.State == MediaState.Playing;
        TimeSpan where = MediaPlayer.PlayPosition;   // how far into the song
        TimeSpan length = _theme.Duration;
        // [/snippet:MusicInfo]
    }

    private void PositionalPlay()
    {
        // [snippet:PositionalUse]
        // A ship explodes. The listener is in the middle of a 1280 x 720 screen.
        var (volume, pan) = SoundManager.Positional(_shipPosition,
            listener: new Vector2(640, 360), hearingRange: 800f);
        if (volume > 0f)
            _explosionSound.Play(volume, 0f, pan);
        // [/snippet:PositionalUse]
    }

    private void Master()
    {
        // [snippet:Master]
        SoundEffect.MasterVolume = 0.8f;    // scales every sound effect (not music)
        MediaPlayer.Volume = 0.5f;          // music only
        MediaPlayer.IsMuted = true;         // mute music without losing the volume setting
        // [/snippet:Master]
    }
}

// [snippet:Manager]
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
// [/snippet:Manager]

public static class Synth
{
    // [snippet:Synth]
    /// <summary>Creates a sound effect in code: a sine wave that fades out.</summary>
    public static SoundEffect CreateBeep(float frequency, float seconds,
        int sampleRate = 44100)
    {
        int samples = (int)(sampleRate * seconds);
        // 16-bit stereo: 2 bytes for the left speaker, then 2 for the right one
        var data = new byte[samples * 4];
        for (int i = 0; i < samples; i++)
        {
            float time = i / (float)sampleRate;
            float fade = 1f - i / (float)samples;               // simple linear fade-out
            float wave = MathF.Sin(MathHelper.TwoPi * frequency * time);
            short value = (short)(wave * fade * 0.5f * short.MaxValue);
            data[i * 4] = data[i * 4 + 2] = (byte)value;        // little-endian
            data[i * 4 + 1] = data[i * 4 + 3] = (byte)(value >> 8);
        }
        return new SoundEffect(data, sampleRate, AudioChannels.Stereo);
    }
    // [/snippet:Synth]
}
