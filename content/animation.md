---
title: Animation
nav: Animation
description: Frame-by-frame sprite animation that runs at the same speed at any frame rate, an animation player with states and events, tweening with easing curves, smooth following, and procedural motion.
level: beginner
---

Games use three kinds of animation, usually together:

- **Frame animation** (flipbook): show a sequence of pictures, one after another. Characters running, coins spinning, explosions.
- **Tweening**: move a value smoothly from A to B over time, shaped by an **easing curve**. Menus sliding in, doors opening, numbers counting up.
- **Procedural animation**: compute motion from a formula every frame. Bobbing pickups, pulsing buttons, wobbling jelly.

This chapter builds all three. Everything here works in plain MonoGame; no library is needed.

## Frame animation from a sprite sheet

A frame animation is a sprite sheet (see [Drawing sprites](drawing-sprites.html#sprite-sheets-and-source-rectangles)) plus a timer. The asset pack's `hero-run.png` holds four 16×16 frames side by side:

<figure class="fig"><img src="img/animation-run.png" alt="Four frames of the hero running, side by side, labelled frame 0 to frame 3, at 0.0, 0.1, 0.2 and 0.3 seconds." width="900" height="260" loading="lazy"><figcaption>A four-frame run cycle. At 10 frames per second, each frame is shown for 0.1 seconds.</figcaption></figure>

The simplest possible version, for the spinning coin (six 8×8 frames), needs three fields:

```csharp file="snippets/animation/Animation.cs" region="SimpleFields"
```

Each update, add the elapsed time to a timer. Whenever it passes the frame duration, move to the next frame:

```csharp file="snippets/animation/Animation.cs" region="SimpleUpdate"
```

And draw the current frame with a source rectangle:

```csharp file="snippets/animation/Animation.cs" region="SimpleDraw"
```

### Why a timer, not a frame counter

It's tempting to write `_coinFrame++` every update, or "every 6 updates". Don't: the animation speed would then depend on the update rate. On a 144 Hz monitor with a variable time step it would play more than twice as fast as on a 60 Hz one. Counting **seconds** keeps the speed the same everywhere, which is the same rule you learned for movement in [The game loop](game-loop.html#delta-time-moving-at-the-same-speed-everywhere).

The `while` loop (instead of `if`) handles slow frames: if a hiccup makes one update take 0.25 seconds, the animation skips ahead by two frames instead of falling behind. Subtracting the frame time, instead of resetting the timer to zero, keeps the leftover fraction so the rhythm stays exact.

## A reusable animation player

Once you have more than one animation, wrap the idea in two small classes. `SpriteAnimation` holds the data that never changes: the texture, the frame rectangles and the timing. `AnimationPlayer` holds the playback state: which animation is playing and how far along it is.

```csharp file="snippets/animation/Animation.cs" region="Animation" title="SpriteAnimation.cs"
```

```csharp file="snippets/animation/Animation.cs" region="Player" title="AnimationPlayer.cs"
```

A few details worth noticing:

- The player keeps one running time and **computes** the frame from it (`time / frameDuration`), so it never drifts.
- Looping animations wrap the time with `%`. One-shot animations (`loop: false`) stop on the last frame, and `IsFinished` tells you when they're done, which is handy for attacks and death animations.
- `Play` ignores a request for the animation that's already playing. That lets you call `Play` **every frame** with whatever animation fits the current state, without restarting it each time. Pass `restart: true` to force it back to frame 0.
- Many `AnimationPlayer`s can share one `SpriteAnimation`. A hundred coins can all use the same data, each with its own player.

> [!NOTE]
> These classes were run in a test: at 60 updates per second, a 4-frame animation at 0.1 s per frame shows each frame for exactly 6 updates (`000000111111222222333333000000...`), and a 0.35 s hiccup jumps straight to frame 3.

### Choosing the animation from the state

Let the game's state decide which animation plays: in the air means jumping, moving means running, otherwise idle. The same code flips the sprite to face the direction of movement:

```csharp file="snippets/animation/Animation.cs" region="HeroFields"
```

```csharp file="snippets/animation/Animation.cs" region="HeroLoad"
```

```csharp file="snippets/animation/Animation.cs" region="HeroUpdate"
```

The bottom-centre origin `(8, 16)` makes `_heroPosition` the point between the hero's feet. That point stays put when the sprite flips, so turning around doesn't make the hero jump sideways. With a top-left origin, flipping a sprite that isn't perfectly symmetrical visibly shifts it.

### Animation events

Sometimes gameplay must happen on a particular frame: a footstep sound when a foot touches the ground, damage on the frame where the sword connects. The player's `FrameChanged` event makes that easy:

```csharp
_hero.FrameChanged += frame =>
{
    if (_hero.Current == _run && (frame == 0 || frame == 2))
        _footstep.Play(0.3f, 0f, 0f);    // see the Audio chapter
};
```

### Frame timing tips

- **Not every frame needs the same duration.** Animators often hold key poses longer (an attack's wind-up) and rush through others. To support it, replace `FrameDuration` with an array of durations.
- **Speed can follow movement.** Scale the time you pass to the player by the character's speed, so a slow walk animates slowly and feet don't slide.
- **8 to 12 frames per second** is typical for pixel-art characters. Smooth hand-drawn animation might use 24.

## Tweening: from A to B over time

Frame animation swaps pictures. **Tweening** (from "in-betweening") changes a number smoothly: a position, a scale, an alpha, a rotation. The core is **linear interpolation**, or **lerp**:

```csharp file="snippets/animation/Tweens.cs" region="Lerp"
```

`Lerp(a, b, t)` returns `a` when `t` is 0, `b` when `t` is 1, and the matching point in between. To animate over time, compute `t` as *elapsed time ÷ duration* and lerp from the start to the end value.

A straight lerp moves at constant speed and stops dead, which looks mechanical. Real objects speed up and slow down. An **easing function** reshapes `t` before you lerp: it takes progress from 0 to 1 and returns an eased progress, usually also from 0 to 1. Pick one and watch it:

<div data-demo="easing"></div>

Here are the classic easing functions in C#, following the standard formulas popularised by Robert Penner and documented at [easings.net](https://easings.net/):

```csharp file="snippets/animation/Tweens.cs" region="Easing" title="Easing.cs"
```

The names describe where the motion is gentle. **In** starts slowly and speeds up (good for things leaving the screen). **Out** starts fast and slows into place (good for things arriving, and the most useful family overall). **InOut** is gentle at both ends. `BackOut` overshoots the target by about 10% before settling, and `ElasticOut` overshoots by about 37%, which gives energy to UI elements popping in.

### A small Tween class

Wrapping the idea in a class gives you fire-and-forget animations:

```csharp file="snippets/animation/Tweens.cs" region="Tween" title="Tween.cs"
```

```csharp file="snippets/animation/Tweens.cs" region="TweenUse"
```

For a bigger game you might add tweens for `Vector2` and `Color`, delays, sequences and callbacks when a tween finishes. Libraries such as MonoGame.Extended ship a full tweening system, but the class above covers a surprising amount of game polish.

## Following smoothly

A very common trick is to move something a fraction of the way towards a target every frame, for a camera following the player or a health bar catching up:

```csharp
position = Vector2.Lerp(position, target, 0.1f);   // frame-rate dependent!
```

It looks great, but it closes 10% of the gap **per update**, so it moves faster at higher frame rates. Measured in a test, after one second, chasing a target 100 pixels away:

| Updates per second | `Lerp(…, 0.1f)` each update | `SmoothTowards(…, sharpness: 5)` |
|---|---|---|
| 30 | 95.76 | 99.33 |
| 60 | 99.82 | 99.33 |
| 144 | 100.00 | 99.33 |

With the default fixed time step of 60 updates per second this doesn't matter much. If you use a variable time step, use an exponential version that takes the elapsed time into account:

```csharp file="snippets/animation/Tweens.cs" region="Smooth"
```

## Procedural animation

Plenty of motion needs no data at all, just a formula of time. Sine waves give smooth, endless back-and-forth movement:

```csharp file="snippets/animation/Tweens.cs" region="Procedural"
```

`MathF.Sin` swings between -1 and 1. Multiply the time inside it to change the **speed** (`time * TwoPi` completes one cycle per second), and multiply the result to change the **size** of the movement. Add a different offset per object, such as its x position, so a row of coins doesn't bob in perfect unison.

**Squash and stretch** is the oldest trick in animation, and it works wonders on simple sprites. Stretch a character tall and thin while it jumps, and squash it short and wide for a moment when it lands. Keep the area roughly the same so it reads as squishy rather than resized:

```csharp file="snippets/animation/Tweens.cs" region="Squash"
```

Pass the result as the `scale` argument, with a bottom-centre origin so the feet stay on the ground. Tween `stretch` back to 1 over about 0.15 seconds with `QuadOut` for a satisfying landing. The [Game feel](game-feel.html) chapter uses this and more.

## Tools and libraries

- **[Aseprite](https://www.aseprite.org/)** is the most popular pixel-art and animation editor. It exports sprite sheets plus a JSON file describing frames, durations and tags, and **[MonoGame.Aseprite](https://github.com/AristurtleDev/monogame-aseprite)** can load `.aseprite` files directly, animations and all.
- **[LibreSprite](https://libresprite.github.io/)** is a free fork of an older version of Aseprite.
- **Skeletal animation** (bones and meshes instead of frames) is available through the Spine runtime for MonoGame, a commercial tool, or by writing your own.

## Exercises

1. Animate the spinning coin from the asset pack at 10 frames per second, then make it twice as fast while a key is held.
2. Draw twenty coins in a row, each bobbing with a sine wave. Offset each coin's wave by its index so they form a travelling wave.
3. Make the hero run left and right with the arrow keys, using the idle, run and jump animations and flipping to face the direction of movement.
4. Slide a "GET READY" title in from above the screen with `BackOut` when the game starts, then fade it out after two seconds.
5. Add squash and stretch to the hero: stretch to `(0.8, 1.25)` when jumping and squash to `(1.25, 0.8)` on landing, tweening back to 1.
