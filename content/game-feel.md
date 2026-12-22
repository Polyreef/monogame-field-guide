---
title: Game feel
nav: Game feel
description: Making a game feel good to play. Responsive controls with acceleration, coyote time, jump buffering and variable jump height, and feedback with screen shake, hitstop, hit flashes, squash and stretch, particles and sound. Also slow motion, and options that keep the effects comfortable for every player.
level: intermediate
---

Two games can have the same rules and the same levels, yet one feels sluggish and the other feels wonderful. The difference is **game feel**: how quickly and precisely the game responds to the player, and how strongly it reacts when something happens. Each technique in this chapter takes only a few lines of code, but together they transform a game.

Two talks show this better than any text. In [Juice it or Lose it](https://www.youtube.com/watch?v=Fy0aCDmgnxg) (2012), Martin Jonasson and Petri Purho add effect after effect to a plain block-breaking game until it's a joy to watch. In [The Art of Screenshake](https://www.youtube.com/watch?v=AJdEqssNZ-U), Jan Willem Nijman of Vlambeer does the same to a shooter. Both are worth watching before you start.

The chapter has two halves: **responsiveness**, making the controls do what the player meant, and **feedback**, making the game show and sound like something happened.

## Responsive controls

Players judge a game by its controls within seconds. For a platformer, these are the techniques that matter most:

- **Acceleration.** Reaching full speed instantly feels stiff; taking a second feels like steering a boat. A tenth of a second or so feels responsive yet physical.
- **Coyote time.** Named after the cartoon coyote who runs off a cliff and only falls when he notices. For a moment after running off a ledge, jumping still works. Players press jump at what *looks* like the edge, often a few frames too late, and without coyote time the game ignores them and they fall.
- **Jump buffering.** The same problem in the other direction: a jump pressed just *before* landing is remembered and performed on landing, instead of being ignored.
- **Variable jump height.** Holding the button jumps high; tapping it jumps low. Letting go early cuts the upward speed.
- **Falling faster than rising.** Real jumps are symmetrical, but symmetrical game jumps feel floaty. Stronger gravity on the way down makes jumps feel weighty and quick.

All of these live in one class, with every number in a settings object so you can tune them:

```csharp file="snippets/game-feel/Controller.cs" region="Settings" title="PlatformerController.cs"
```

```csharp file="snippets/game-feel/Controller.cs" region="Controller" title="PlatformerController.cs"
```

The controller only decides the velocity. Moving and colliding is still the job of `MoveAndCollide` from the [Collision](collision.html#movement-that-slides-along-walls) chapter, which also works out `OnGround`. Copy the velocity back afterwards, because hitting a wall or a floor changes it:

```csharp file="snippets/game-feel/FeelGame.cs" region="WithCollision"
```

### Testing the jump

I ran the controller in a simulation at 60 updates per second, with a floor, a ledge and the default settings:

| Test | Result |
|---|---|
| Jump, button held | Rises 58 pixels, lands after 0.63 s |
| Jump, button released after 3 frames | Rises 23 pixels, lands after 0.35 s |
| Held jump with `FallGravityMultiplier = 1` | Rises 58 pixels, lands after 0.70 s |
| Run off a ledge, press jump 50 or 83 ms later | Jumps. With `CoyoteTime = 0`, falls |
| Run off a ledge, press jump 133 ms later | Falls: too late even with coyote time |
| Press jump 50 or 83 ms before landing | Jumps on landing. With `JumpBuffer = 0`, nothing happens |
| Press jump 133 ms before landing | Nothing: too early even with buffering |
| Run from standing still | Full speed after 0.117 s; stops in 0.1 s when released |

<figure class="fig diagram">
<svg viewBox="0 0 640 270" role="img" aria-label="A chart of jump height over time. The held jump rises to 58 pixels and lands after 0.63 seconds. A tapped jump, released after three frames, rises to only 23 pixels and lands after 0.35 seconds. The same held jump with normal gravity when falling rises equally high but comes down more slowly, landing after 0.70 seconds.">
<path class="grid" d="M60 220.0 L600 220.0"/>
<text x="52" y="224.0" text-anchor="end" class="small muted">0</text>
<path class="grid" d="M60 156.7 L600 156.7"/>
<text x="52" y="160.7" text-anchor="end" class="small muted">20</text>
<path class="grid" d="M60 93.3 L600 93.3"/>
<text x="52" y="97.3" text-anchor="end" class="small muted">40</text>
<path class="grid" d="M60 30.0 L600 30.0"/>
<text x="52" y="34.0" text-anchor="end" class="small muted">60</text>
<text x="60.0" y="240" text-anchor="middle" class="small muted">0 s</text>
<text x="195.0" y="240" text-anchor="middle" class="small muted">0.2 s</text>
<text x="330.0" y="240" text-anchor="middle" class="small muted">0.4 s</text>
<text x="465.0" y="240" text-anchor="middle" class="small muted">0.6 s</text>
<text x="600.0" y="240" text-anchor="middle" class="small muted">0.8 s</text>
<text x="52" y="18" text-anchor="start" class="small muted">Height (pixels)</text>
<path class="line dash" d="M60.0 220.0 L71.3 203.4 L82.5 187.5 L93.8 172.5 L105.0 158.2 L116.2 144.8 L127.5 132.1 L138.8 120.2 L150.0 109.2 L161.2 98.9 L172.5 89.4 L183.7 80.7 L195.0 72.8 L206.3 65.6 L217.5 59.3 L228.8 53.8 L240.0 49.0 L251.2 45.0 L262.5 41.9 L273.8 39.5 L285.0 37.9 L296.2 37.1 L307.5 37.1 L318.7 37.9 L330.0 39.5 L341.3 41.9 L352.5 45.0 L363.8 49.0 L375.0 53.8 L386.2 59.3 L397.5 65.6 L408.8 72.8 L420.0 80.7 L431.2 89.4 L442.5 98.9 L453.7 109.2 L465.0 120.2 L476.3 132.1 L487.5 144.8 L498.8 158.2 L510.0 172.5 L521.2 187.5 L532.5 203.4 L543.8 220.0"/>
<path class="line hot" d="M60.0 220.0 L71.3 203.4 L82.5 187.5 L93.8 172.5 L105.0 158.2 L116.2 144.8 L127.5 132.1 L138.8 120.2 L150.0 109.2 L161.2 98.9 L172.5 89.4 L183.7 80.7 L195.0 72.8 L206.3 65.6 L217.5 59.3 L228.8 53.8 L240.0 49.0 L251.2 45.0 L262.5 41.9 L273.8 39.5 L285.0 37.9 L296.2 37.1 L307.5 37.1 L318.7 38.4 L330.0 40.9 L341.3 44.7 L352.5 49.8 L363.8 56.1 L375.0 63.7 L386.2 72.6 L397.5 82.7 L408.8 94.1 L420.0 106.8 L431.2 120.7 L442.5 135.9 L453.7 152.4 L465.0 170.1 L476.3 189.1 L487.5 209.4 L498.8 220.0"/>
<path class="line warm" d="M60.0 220.0 L71.3 203.4 L82.5 187.5 L93.8 172.5 L105.0 166.5 L116.2 161.3 L127.5 157.0 L138.8 153.3 L150.0 150.5 L161.2 148.5 L172.5 147.3 L183.7 146.8 L195.0 147.2 L206.3 148.8 L217.5 151.7 L228.8 155.9 L240.0 161.3 L251.2 168.0 L262.5 176.0 L273.8 185.2 L285.0 195.6 L296.2 207.4 L307.5 220.0"/>
<text x="282.8" y="24.0" class="small">Held: 58 px, lands at 0.63 s</text>
<text x="188.2" y="171.2" text-anchor="middle" class="small">Tapped: 23 px</text>
<text x="465.0" y="74.3" class="small">Normal fall gravity:</text>
<text x="465.0" y="91.3" class="small">lands at 0.70 s</text>
</svg>
<figcaption>Height over time for three jumps, from the simulation. The stronger fall gravity shortens the way down without changing the height.</figcaption>
</figure>

A tenth of a second of coyote time and buffering is common (*Celeste* uses [exactly that](projects-to-explore.html#one-file-from-celeste)), and it's enough to cover the misses in the test above. Tune the numbers while playing, not on paper: put the `MoveSettings` in a JSON file you can reload with a key (see [Saving and loading](saving.html)), or change them with [sliders](debugging.html#changing-values-while-the-game-runs) while the game runs.

## Screen shake

Shaking the camera when something big happens is the most famous feedback effect, and the easiest to overdo. A good way to control it is **trauma**: each impact adds some trauma, from 0 to 1, which fades on its own. The shake is based on the *square* of the trauma, so small hits barely move the screen while big ones really shake it, and overlapping hits build up naturally:

```csharp file="snippets/game-feel/Shake.cs" region="Shake" title="ScreenShake.cs"
```

The [Camera](camera.html#rotation-and-shake) chapter's `GetShakenViewMatrix` applies it. It moves and turns the picture without disturbing the camera's following and world bounds:

```csharp file="snippets/game-feel/FeelGame.cs" region="ApplyShake" title="Game1.cs"
```

In a test, a trauma of 0.3 moved the view by at most 0.6 units for 0.2 seconds, a gentle bump, while a full trauma of 1 moved it by up to 9.3 units and lasted two thirds of a second.

The shake uses smooth noise rather than a new random offset every frame. Random offsets look like jittery vibration, while noise looks like a rumble. Rotation adds a lot: a few hundredths of a radian is enough. Shake only the world camera, never the HUD, which must stay readable.

The idea of trauma-based shake was popularised by Squirrel Eiserloh's GDC 2016 talk [Math for Game Programmers: Juicing Your Cameras With Math](https://gdcvault.com/play/1023146/Math-for-Game-Programmers-Juicing), which covers camera smoothing in depth too.

## Hitstop and slow motion

**Hitstop** freezes the action for a few frames when a hit lands. It sounds strange, but it gives impacts weight: the brief pause makes the hit readable and makes it feel solid. Fighting games and action games use it constantly. Freezing only the game world needs one extra variable, and a **time scale** gives slow motion the same way:

```csharp file="snippets/game-feel/FeelGame.cs" region="TimeControl"
```

Only the world receives the scaled and frozen `dt`. The shake, the UI and the menus use the real time, so they keep moving during a freeze and run at full speed during slow motion. Keep hitstop short, around 0.03 to 0.1 seconds: longer freezes feel like stutters.

## Hit flashes

Flashing an enemy white for a moment when it's hit is a clear signal that the attack connected. Tinting can't do it, because tinting multiplies colours and can only darken a sprite, never make it whiter. Instead, make a white silhouette of the texture once, when the game loads:

```csharp file="snippets/game-feel/Effects.cs" region="Silhouette" title="Silhouette.cs"
```

```csharp file="snippets/game-feel/FeelGame.cs" region="LoadSilhouette"
```

Then draw it over the sprite, fading it out:

```csharp file="snippets/game-feel/FeelGame.cs" region="Flash"
```

`GetData` needs an uncompressed texture, which is what the content pipeline produces for sprites by default. The slime's picture is a sprite sheet, so its silhouette is one too, and both are drawn with the same source rectangle. A [shader](shaders.html) can also flash a sprite without an extra texture.

## Squash and stretch

Animators have used squash and stretch for nearly a century: a bouncing ball stretches as it falls and squashes when it hits the ground, which makes it look soft and alive. For a game character, stretching on a jump and squashing on landing takes a scale that springs back:

```csharp file="snippets/game-feel/Effects.cs" region="Squash"
```

```csharp file="snippets/game-feel/FeelGame.cs" region="Landing"
```

The controller's `Jumped` event calls `Squash.Jump`, and landing is detected by the body's `OnGround` changing from false to true. The origin is at the bottom centre of the sprite, so the feet stay planted while the body squashes.

<figure class="fig"><img src="img/game-feel-squash-flash.png" alt="Left: the hero drawn normally, stretched tall and thin for a jump, and squashed short and wide for a landing, all standing on the same ground line. Right: a purple slime drawn normally, completely white at the moment it's hit, and half white as the flash fades." width="1100" height="240" loading="lazy"><figcaption>Squash and stretch, and a hit flash, drawn with this chapter's <code>Squash</code> and <code>Silhouette</code> classes.</figcaption></figure>

:::details The rest of this example
Everything around the code above: a hero, a platform and a slime. Run with the arrow keys, jump with Space, and press H to hit the slime. `Player` comes from the [Collision](collision.html#movement-that-slides-along-walls) chapter, the camera from the [Camera](camera.html) chapter, and the pictures from the [starter asset pack](downloads/StarterAssets.zip).

```csharp file="snippets/game-feel/FeelGame.cs" region="Rest" usings="all"
```
:::

## Particles, sound and small touches

- **Particles** mark events: dust when landing or turning sharply, sparks on hits, a burst when something is destroyed. The [Particles](particles.html) chapter has an emitter and presets.
- **Sound** is half of the feedback. Every action needs a sound, and a small random [pitch variation](audio.html#pitch-variation) keeps repeated sounds from getting tiring.
- **Rumble** on gamepads, short and light, adds a physical sense of impact (see [Rumble](input.html#rumble)).
- **Anticipation**: a short wind-up before a big attack makes it readable.
- **Numbers that pop**: when the score increases, scale it up briefly and let it settle, with the [tweens](animation.html#tweening-from-a-to-b-over-time) from the Animation chapter.
- **A camera that looks ahead** in the direction of movement shows players what's coming (see [Following the player](camera.html#following-the-player)).

Effects should support the game, not bury it. Add them one at a time, play, and remove any you don't miss.

## Keep it comfortable

Strong effects can make a game uncomfortable or even unplayable for some people. Offer options:

- **Screen shake strength**, from off to full. The `Strength` field of `ScreenShake` is ready for a settings slider.
- **Reduced flashing.** Rapid flashing can trigger seizures in people with photosensitive epilepsy. The web accessibility guidelines use a limit of [three flashes per second](https://www.w3.org/WAI/WCAG21/Understanding/three-flashes-or-below-threshold.html), and large, bright, full-screen flashes are the most dangerous. Avoid them, or offer a setting that tones them down.
- **Rumble** on or off.
- **Assist options** such as a slower game speed: the time scale from this chapter makes that easy. Celeste, one of the games in MonoGame's showcase, is well known for its Assist Mode, which includes exactly that.

## Common mistakes

| Problem | Fix |
|---|---|
| Everything shakes all the time and nothing stands out | Scale the shake with the importance of the event, and let small events add little trauma. |
| The HUD shakes too | Apply the shake only to the camera used for the world. |
| The menus or sounds freeze during hitstop | Freeze only the world's `dt`; update the UI with the real time. |
| The jump can be used twice from one ledge | Reset the coyote timer when jumping, as the controller does. |
| Releasing jump early makes the character stop dead in the air | `JumpCut` is too small. Values between 0.3 and 0.6 feel natural. |
| A squashed sprite sinks into the floor or floats | Draw it with the origin at the feet. |
| Effects run at different speeds on different monitors | Use `dt` for timers and fading, and `MathF.Exp` for smoothing. |

## Exercises

1. Combine the controller with the [Tilemaps](tilemaps.html) chapter's level, and add landing dust with the particle emitter.
2. Try extreme settings: a `FallGravityMultiplier` of 1 and then 3, a `JumpCut` of 0.1 and then 1, no acceleration at all. Describe how each feels.
3. Add a "kick" to the shake: a push in one direction, such as recoil opposite to a shot, that springs back to zero.
4. Make the score "pop" when it increases: draw it at a scale of 1.3 that eases back to 1 over 0.2 seconds.
5. When the last enemy of a wave dies, slow the game to 30% for half a second, then ease back to full speed.
6. Add an options screen with a shake strength slider and a reduced-flashing toggle, using the [UI](ui.html) chapter's controls.
