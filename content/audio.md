---
title: Audio
nav: Audio
description: Sound effects and music. SoundEffect and SoundEffectInstance, MediaPlayer and Song, pitch variation, looping sounds, volume settings that feel right, positional sound, voice limits, file formats and generating sounds in code.
level: beginner
---

MonoGame has two audio systems, and you'll use both:

| | Sound effects | Music |
|---|---|---|
| Class | `SoundEffect` (and `SoundEffectInstance`) | `Song`, played by `MediaPlayer` |
| Namespace | `Microsoft.Xna.Framework.Audio` | `Microsoft.Xna.Framework.Media` |
| Loaded | Entirely into memory | Streamed from disk while playing |
| Plays | Many at once, instantly | One song at a time |
| Use for | Jumps, hits, clicks, explosions, short loops | Background music, long ambient tracks |

## Getting sounds into the game

Sounds go through the content pipeline like everything else (see [The content pipeline](content-pipeline.html)). WAV files become sound effects, and OGG or MP3 files become songs, with the importers chosen by extension.

> [!IMPORTANT]
> Export music as **44.1 kHz stereo**. While testing for this guide, building a 22,050 Hz mono OGG as a song failed at every quality setting (`libvorbis encoder setup failed`), while the same music at 44.1 kHz stereo built fine. Sound effects in WAV format can use any common rate.

> [!WARNING]
> Save **sound effects in stereo** too. MonoGame 3.8.6 has a bug on its newer platforms, DesktopVK and WindowsDX12: they play mono sounds with the right channel upside down. I recorded a mono tone on DesktopVK, and the two sides came out as exact opposites. On a single speaker, they cancel each other out, and there's silence. Stereo files were right on DesktopGL and DesktopVK, even panned to one side. The bug [is fixed](https://github.com/MonoGame/MonoGame/pull/9645) in the previews of 3.8.7.
>
> Many tools save mono files. [FFmpeg](https://ffmpeg.org/) turns them into stereo without changing how loud they are:
>
> ```bash
> ffmpeg -i jump-mono.wav -af "pan=stereo|c0=c0|c1=c0" jump.wav
> ```

The guide's asset pack contains 13 generated sound effects (`jump`, `coin`, `bounce`, `paddle`, `brick`, `hit`, `lose`, `win`, `shoot`, `explosion`, `powerup`, `click`, `select`) and a short music loop, `theme.ogg`. For more, [freesound.org](https://freesound.org/) has thousands of sounds (check each licence), and tools like [jsfxr](https://sfxr.me/) generate retro sound effects in your browser.

Load them in `LoadContent`:

```csharp file="snippets/audio/AudioGame.cs" region="Fields"
```

```csharp file="snippets/audio/AudioGame.cs" region="Load"
```

## Playing sound effects

```csharp file="snippets/audio/AudioGame.cs" region="Play"
```

`Play` starts the sound and forgets about it: you can't stop it or change it afterwards. Any number of sounds can play at once (up to a limit, see [below](#voice-limits)), including several copies of the same one. The arguments must stay in range: a volume of 1.5 or a pan of -2 throws `ArgumentOutOfRangeException`.

### Pitch variation

Hearing the exact same sample over and over, like footsteps or coin pickups, quickly becomes grating, a problem known as "machine-gun" sound. A tiny random pitch change each time fixes most of it:

```csharp file="snippets/audio/AudioGame.cs" region="Variation"
```

Even better, record or generate two to four versions of frequent sounds and pick one at random.

## Controlling a sound: SoundEffectInstance

When you need to stop, pause, loop or change a sound **while it plays**, create a `SoundEffectInstance`:

```csharp file="snippets/audio/AudioGame.cs" region="InstanceFields"
```

```csharp file="snippets/audio/AudioGame.cs" region="Instance"
```

An instance has `Volume`, `Pitch` and `Pan` properties you can change at any time, `Play`, `Pause`, `Resume` and `Stop` methods, and a `State` (`Playing`, `Paused` or `Stopped`). An instance plays one copy at a time: calling `Play` while it's playing does nothing. Typical uses are engines, ambient loops (rain, wind), charging sounds, and anything that must stop when something happens. Dispose instances you no longer need.

## Music

`MediaPlayer` plays one `Song` at a time, streaming it from disk so even long tracks use little memory:

```csharp file="snippets/audio/AudioGame.cs" region="Music"
```

```csharp file="snippets/audio/AudioGame.cs" region="MusicInfo"
```

`MediaPlayer` is static: there's one for the whole game. Starting a new song stops the current one immediately, so there's no crossfading between songs. If you need that, or several music layers that fade in and out with the action, play the music as looping `SoundEffectInstance`s instead. Each one is held in memory, which is fine for loops a minute or two long. Uncompressed 44.1 kHz stereo audio takes about 10 MB per minute.

> [!NOTE]
> A built song is **two files**: a tiny `.xnb` and the audio itself (for example `theme.xnb` and `theme.ogg` on DesktopGL). Both must ship with the game; the build puts them side by side automatically.

## Volume settings

Players expect separate **music** and **sound effects** volume sliders. MonoGame has a volume for each system:

```csharp file="snippets/audio/AudioGame.cs" region="Master"
```

Ears perceive loudness roughly logarithmically, so a slider that sets the volume directly feels uneven: most of the change happens near the bottom, and the top half seems to do little. Squaring the setting (`volume = setting * setting`) is a simple, popular fix, and the sound manager below uses it.

## A sound manager

Putting the techniques together in one class keeps sound code out of your game logic. It applies the player's volume settings, varies the pitch, limits how many copies of the same sound overlap, and handles music, including fading out:

```csharp file="snippets/audio/AudioGame.cs" region="Manager" title="SoundManager.cs"
```

The overlap limit matters more than it seems. When ten coins are collected in the same frame, ten identical sounds stacked on top of each other are just one sound, ten times as loud, and possibly distorted. Testing the manager: ten `Play` calls in one frame played 4 copies, and once the 349 ms coin sound had finished, it could play again.

## Positional sound

In a 2D game, quiet distant sounds and left-right panning give a strong sense of space for very little work:

```csharp file="snippets/audio/AudioGame.cs" region="PositionalUse"
```

`SoundManager.Positional` (in the class above) fades the sound out with distance and pans it towards the side it comes from. MonoGame also has 3D audio with `AudioListener`, `AudioEmitter` and `SoundEffectInstance.Apply3D`, which positions a sound relative to a listener in 3D space. It's mostly useful in 3D games, and it has traps of its own in 3.8.6, which I found by recording what comes out:

- On DesktopGL, `Apply3D` only works on **mono** sounds, and only when you call it **after** `Play`. Called before, or with a stereo sound, it does nothing.
- On DesktopVK, left and right are swapped, and this isn't fixed in the first preview of 3.8.7.

For a 2D game, volume and pan are simpler, and they work everywhere.

## Voice limits

Every playing sound uses a **voice**, and there's a fixed number of them. Tested on DesktopGL and DesktopVK with MonoGame 3.8.6.1:

- 256 sounds can play at the same time.
- When they're all in use, `SoundEffect.Play()` returns **false** and plays nothing.
- `SoundEffectInstance.Play()` throws **`InstancePlayLimitException`** instead.
- With music and a looping instance also playing, even `SoundEffect.Play()` threw `InstancePlayLimitException` in one test, because the music used voices of its own.

No real game should get near 256 sounds, but a bug can: playing a sound every frame for every enemy in range reaches the limit in seconds. Limiting overlaps as the sound manager does prevents it, and its `try`/`catch` keeps a burst of sounds from crashing the game.

## Formats and quality

| Source file | Built as | Notes |
|---|---|---|
| `.wav` | `SoundEffect` | Use 16-bit PCM WAV, in stereo. Any common sample rate. |
| `.ogg` | `Song` | Ogg Vorbis. 44.1 kHz stereo is the safe choice. |
| `.mp3` | `Song` | |
| `.wma` | `Song` | Windows Media Audio. |

The processors have a `Quality` setting (`Best`, `Medium` or `Low`) that trades size for quality. Measured with the 0.7-second explosion sound and the 15-second music loop:

| Quality | `explosion` sound effect | `theme` song |
|---|---|---|
| Best (default) | 61,841 bytes (uncompressed) | 212,737 bytes |
| Medium | 12,393 bytes | 208,430 bytes |
| Low | 8,297 bytes | 131,690 bytes |

All three versions loaded and played. Set it with a processor parameter in your Content Builder rules:

```csharp file="snippets/audio-builder/Builder.cs" region="QualityRule" title=""
```

`SoundEffect.FromFile` and `SoundEffect.FromStream` load WAV files at runtime without the pipeline (useful for mods and user content), and `Song.FromUri` does the same for songs.

## Sounds made in code

`SoundEffect` has a constructor that takes raw sample data, so you can generate sounds while the game runs. This makes a beep that fades out:

```csharp file="snippets/audio/AudioGame.cs" region="Synth"
```

Change the formula and you have a tiny synthesiser: a square wave (`wave >= 0 ? 1 : -1`) sounds retro, random values make noise for explosions, and sliding the frequency down makes a classic "pew". The guide's asset pack was made exactly this way. For sound that must be produced continuously, such as an emulator or a music tracker, `DynamicSoundEffectInstance` lets you submit buffers while it plays.

## Beyond MonoGame's audio

For music-heavy games, adaptive soundtracks, or audio designers who work in dedicated tools, professional audio middleware can replace MonoGame's audio. **[FMOD](https://www.fmod.com/)** ships C# bindings and is the usual choice with MonoGame. It's free for small indie projects under its current licence; check the terms for yours. For filters or streaming without a big tool, there's [MonoSound](ecosystem.html#sound-stories-and-multiplayer).

## Common mistakes

| Symptom | Cause |
|---|---|
| A sound plays many times, or loudly | Played every frame while a condition is true, instead of once when it becomes true. |
| `ArgumentOutOfRangeException` from `Play` | Volume outside 0 to 1, or pan outside -1 to 1. Clamp computed values. |
| A looping sound keeps playing after the level ends | Looping instances need `Stop()`. Keep a reference to them. |
| Music restarts every frame | `MediaPlayer.Play` called every frame. Check whether the song is already playing (as `PlayMusic` does). |
| The released game has no music | The song's `.ogg` (or other audio file) wasn't shipped next to its `.xnb`. |
| A sound effect is silent on a single speaker, on DesktopVK or WindowsDX12 | It's a mono file. Save it in stereo (see [Getting sounds into the game](#getting-sounds-into-the-game)). |
| Building music fails with `libvorbis encoder setup failed` | Re-export the music as 44.1 kHz stereo. |

## Exercises

1. Play the `jump` sound when Space is pressed, with a random pitch variation of ±0.1.
2. Start the theme music when the game starts, pause it with P, and fade it out over two seconds with F.
3. Make a ship that moves with the arrow keys and plays a looping engine sound whose pitch rises with speed.
4. Make a sound pan from left to right as a sprite crosses the screen, using `SoundManager.Positional`.
5. Use `Synth.CreateBeep` to make a "pew" sound whose frequency falls from 1200 Hz to 300 Hz. (Hint: compute the frequency from `i / samples` inside the loop, and accumulate a phase instead of using `time * frequency`.)
