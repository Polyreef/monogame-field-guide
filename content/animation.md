---
title: Animation
nav: Animation
description: Bringing sprites to life. Frame animation from sprite sheets, animated sprites and tweens with MonoGame.Extended, loading Aseprite files with MonoGame.Aseprite, easing curves, animation events, and procedural effects like bobbing, wobbling and squash and stretch.
level: beginner
---

Games use three kinds of animation, usually together:

- **Frame animation** (flipbook): show a sequence of pictures, one after another. Characters running, coins spinning, explosions.
- **Tweening**: move a value smoothly from A to B over time, shaped by an **easing curve**. Menus sliding in, doors opening, numbers counting up.
- **Procedural animation**: compute motion from a formula every frame. Bobbing pickups, pulsing buttons, wobbling jelly.

This chapter covers all three. You'll first build a tiny frame animation by hand, to see how it works. After that, two libraries do the work, as in most MonoGame projects: [MonoGame.Extended](https://www.monogameextended.net/) for animated sprites and tweens, and [MonoGame.Aseprite](https://monogameaseprite.net/) for animations made in the Aseprite editor.

## Frame animation from a sprite sheet

A frame animation is a sprite sheet (see [Drawing sprites](drawing-sprites.html#sprite-sheets-and-source-rectangles)) plus a timer. The asset pack's `hero-run.png` holds four 16×16 frames side by side:

<figure class="fig"><img src="img/animation-run.png" alt="Four frames of the hero running, side by side, labelled frame 0 to frame 3, at 0.0, 0.1, 0.2 and 0.3 seconds." width="900" height="260" loading="lazy"><figcaption>A four-frame run cycle. At 10 frames per second, each frame is shown for 0.1 seconds.</figcaption></figure>

The simplest possible version shows a spinning coin. The pack's `coin.png` has six 8×8 frames; load it as `_coinSheet`, like any texture. Then you need three fields:

```csharp file="snippets/animation/CoinGame.cs" region="SimpleFields" title="Game1.cs"
```

Each update, add the elapsed time to a timer. Whenever it passes the frame duration, move to the next frame:

```csharp file="snippets/animation/CoinGame.cs" region="SimpleUpdate" title=""
```

And draw the current frame with a source rectangle:

```csharp file="snippets/animation/CoinGame.cs" region="SimpleDraw" title=""
```

### Why a timer, not a frame counter

It's tempting to write `_coinFrame++` every update, or "every 6 updates". Don't: the animation speed would then depend on the update rate. On a 144 Hz monitor with a variable time step it would play more than twice as fast as on a 60 Hz one. Counting **seconds** keeps the speed the same everywhere, which is the same rule you learned for movement in [The game loop](game-loop.html#delta-time-moving-at-the-same-speed-everywhere).

The `while` loop (instead of `if`) handles slow frames: if a hiccup makes one update take 0.25 seconds, the animation skips ahead by two frames instead of falling behind. Subtracting the frame time, instead of resetting the timer to zero, keeps the leftover fraction so the rhythm stays exact.

## Animated sprites with MonoGame.Extended {#a-reusable-animation-player}

One coin is easy. A hero with several animations, some looping and some not, needs more bookkeeping, and MonoGame.Extended already has it. [Add the library](first-project.html#adding-a-library) if you haven't yet:

```bash
dotnet add Platforms/DesktopGL package MonoGame.Extended --version {{lib:MonoGame.Extended}}
dotnet add Platforms/DesktopVK package MonoGame.Extended --version {{lib:MonoGame.Extended}}
```

It works with three objects. A `Texture2DAtlas` cuts a picture into numbered regions. A `SpriteSheet` gives names to sequences of regions. An `AnimatedSprite` plays one of them. The asset pack's `hero-sheet.png` has all of the hero's frames in one row: two for idle, four for running and one for jumping.

```csharp file="snippets/animation/Hero.cs" region="Sheet" title="Hero.cs"
```

Every frame has its own duration. Animators use that a lot: they hold the key poses longer, like the wind-up before an attack, and rush through the others. An animation loops only if you ask for it with `IsLooping(true)`. `IsPingPong(true)` plays it forwards and then backwards, and `IsReversed(true)` plays it backwards.

One `SpriteSheet` can serve many sprites. For a hundred coins, create the sheet once and a hundred `AnimatedSprite`s from it, each with its own position in the animation.

> [!NOTE]
> I ran this in a test: at 60 updates per second, the run animation showed each region for exactly 6 updates (`222222333333444444555555222222`), and a 0.35 s hiccup skipped straight to the fourth frame, as it should.

### Choosing the animation from the state

Let the game's state decide which animation plays: in the air means jumping, moving means running, otherwise idle. The same code flips the sprite to face the direction of movement:

```csharp file="snippets/animation/Hero.cs" region="HeroUpdate" title="Hero.cs"
```

In the game class, create a hero, then update and draw it. Here, the arrow keys make it run, and holding Space shows the jump:

```csharp file="snippets/animation/HeroGame.cs" region="HeroUse"
```

Real jumping and walking into walls come in the [Collision](collision.html#movement-that-slides-along-walls) and [Game feel](game-feel.html#responsive-controls) chapters.

The check in `Play` matters. `SetAnimation` always starts again from the first frame, even if that animation is already playing. When I called it on every update without the check, the hero stayed frozen on the first running frame.

The bottom-centre origin makes `Position` the point between the hero's feet. That point stays put when the sprite flips, so turning around doesn't make the hero jump sideways. With a top-left origin, flipping a sprite that isn't perfectly symmetrical visibly shifts it.

### Animation events

Sometimes gameplay must happen on a particular frame: a footstep sound when a foot touches the ground, damage on the frame where the sword connects. `SetAnimation` returns a controller, and its `OnAnimationEvent` tells you what's happening. This is a new body for `Play`. `Footstep` is a public field of the hero, a `SoundEffect` that the game loads for it:

```csharp file="snippets/animation/Hero.cs" region="Footsteps" title=""
```

The other triggers include `AnimationLoop`, when a looping animation starts over, and `AnimationCompleted`, when a one-shot animation has finished, which is the moment to go from "attacking" back to "idle". Every call to `SetAnimation` creates a new controller, so subscribe again each time.

### Frame timing tips

- **8 to 12 frames per second** is typical for pixel-art characters. Smooth hand-drawn animation might use 24.
- **Speed can follow movement.** Set `_sprite.Controller.Speed` from the character's speed, where 1 is normal, so a slow walk animates slowly and the feet don't slide.
- **To play a one-shot animation again**, call `SetAnimation` again. In version {{lib:MonoGame.Extended}}, the controller's own `Play` method doesn't restart an animation that has finished: in my test, it stayed paused.

## Animations from Aseprite

[Aseprite](https://www.aseprite.org/) is the pixel-art editor you'll hear about most. Inside it, you draw frames, set how long each one lasts, and group them into named **tags** such as "Idle" and "Run". Typing those numbers into your code again would be a waste of time, and you'd have to do it again after each change. [MonoGame.Aseprite](https://monogameaseprite.net/) reads the `.aseprite` file itself, with its layers, tags and durations.

It comes in two parts, one for the game and one for the content project:

```bash
dotnet add Platforms/DesktopGL package MonoGame.Aseprite --version {{lib:MonoGame.Aseprite}}
dotnet add Platforms/DesktopVK package MonoGame.Aseprite --version {{lib:MonoGame.Aseprite}}
dotnet add Content package MonoGame.Aseprite.Content.Pipeline --version {{lib:MonoGame.Aseprite.Content.Pipeline}}
```

Add the namespaces and a rule to `Content/Builder/Builder.cs` (the [content pipeline chapter](content-pipeline.html) explains these rules):

```csharp file="snippets/animation-builder/Builder.cs" region="Usings"
```

```csharp file="snippets/animation-builder/Builder.cs" region="Rule"
```

Then load the file and create a sprite for each tag. The asset pack has the hero as `Aseprite/hero.aseprite`:

```csharp file="snippets/animation/AsepriteHero.cs" region="Aseprite" title="AsepriteHero.cs"
```

From now on, a change in Aseprite is in the game after the next build, with no code to touch.

> [!WARNING]
> Asset names don't include the file's extension. If `hero.png` and `hero.aseprite` are in the same folder, both become the asset `hero`, and one silently replaces the other. Keep them in different folders, as the asset pack does.

Two small differences from MonoGame.Extended: a sprite doesn't start by itself, so call `Play`, and a slow update moves it by only one frame, however long it took. Both libraries have classes called `SpriteSheet` and `AnimatedSprite`. If you use both in one file, pick one with an alias: `using AnimatedSprite = MonoGame.Aseprite.AnimatedSprite;`.

## Tweening: from A to B over time

Frame animation swaps pictures. **Tweening** (from "in-betweening") changes a number smoothly: a position, a scale, an opacity, a rotation. The core is **linear interpolation**, or **lerp**:

```csharp file="snippets/animation/Tweens.cs" region="Lerp" title=""
```

`Lerp(a, b, t)` returns `a` when `t` is 0, `b` when `t` is 1, and the matching point in between. To animate over time, compute `t` as *elapsed time ÷ duration* and lerp from the start to the end value.

A straight lerp moves at constant speed and stops dead, which looks mechanical. Real objects speed up and slow down. An **easing function** reshapes `t` before you lerp: it takes progress from 0 to 1 and returns an eased progress, usually also from 0 to 1. Pick one and watch it:

<div data-demo="easing"></div>

By hand, that's just a formula and a lerp:

```csharp file="snippets/animation/Tweens.cs" region="Easing" title=""
```

The names describe where the motion is gentle. **In** starts slowly and speeds up (good for things leaving the screen). **Out** starts fast and slows into place (good for things arriving, and the most useful family overall). **InOut** is gentle at both ends. **Back** goes a little too far and returns, **Elastic** swings like a spring, and **Bounce** hops like a ball. The shapes were popularised by Robert Penner, and [easings.net](https://easings.net/) shows them all.

### Tweens with MonoGame.Extended {#a-small-tween-class}

Keeping track of timers for every moving thing gets old fast. A `Tweener` does it for you: tell it which property of which object to change, to what value and how fast, and it runs until it's done. The object needs public properties or fields:

```csharp file="snippets/animation/Tweens.cs" region="Title" title="Title.cs"
```

```csharp file="snippets/animation/Tweens.cs" region="TweenUse" title="Game1.cs"
```

This slides the title in from above, waits, fades it out, and then starts the game. (`_font` is a font [loaded in `LoadContent`](text.html#drawing-text), and `StartGame` is a method of yours.) A few more things a tweener can do:

- `RepeatForever()` and `AutoReverse()` together make a value go back and forth, for a pulsing "Press Start".
- `OnEnd` runs your code when a tween finishes, which can start the next one.
- Starting a tween on a property that already has one replaces it. The value continues from where it was, so a button that grows and shrinks as the mouse passes over it never jumps.
- `_tweener.CancelAll()` stops everything, for example when the player skips the intro.

Two things to know before you tween everything. Starting a tween isn't free: in my tests, each one took about 0.15 milliseconds and left 11 KB of garbage. That's nothing for a menu, but too much for hundreds of coins per second. And a tweener remembers every object that it has ever changed, so they all stay in memory. If your objects come and go, call `_tweener.Dispose()` when a level ends. It forgets them all, and you can go on using it.

> [!TIP]
> MonoGame.Extended's `BackOut` is wilder than the one in the demo above. In my test, it overshot by 38% of the distance instead of 10%. `Easing` accepts any function from `float` to `float`, so you can use your own when you want something calmer:
>
> ```csharp file="snippets/animation/Tweens.cs" region="GentleBack" title=""
> ```

## Following smoothly

A very common trick is to move something a fraction of the way towards a target every frame, for a camera following the player or a health bar catching up:

```csharp file="snippets/animation/Tweens.cs" region="NaiveLerp" title=""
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

Pass the result as the `scale` argument, with a bottom-centre origin so the feet stay on the ground. Tween `stretch` back to 1 over about 0.15 seconds with `EasingFunctions.QuadraticOut` for a satisfying landing. The [Game feel](game-feel.html) chapter uses this and more.

## Tools and libraries

- **[Aseprite](https://www.aseprite.org/)** is the usual choice for pixel art and animation. It's a paid program, and its source code is public.
- **[LibreSprite](https://libresprite.github.io/)** is a free fork of an older version of Aseprite. It saves `.aseprite` files too.
- **[TexturePacker](https://www.codeandweb.com/texturepacker)** packs many separate pictures into one atlas. MonoGame.Extended's pipeline package reads the JSON files it exports, as a `Texture2DAtlas`.
- **Skeletal animation** (bones and meshes instead of frames) is available through [Spine](https://esotericsoftware.com/), a commercial tool with a runtime for MonoGame.

## Common mistakes

| Problem | Fix |
|---|---|
| The animation is frozen on its first frame | `SetAnimation` is called on every update and restarts it each time. Call it only when the animation changes. Or `Update` isn't called at all. |
| `KeyNotFoundException` from `SetAnimation` | The name doesn't match the one in `DefineAnimation`. Capitals count: "run" isn't "Run". |
| An Aseprite animation doesn't move | Call `Play` once after creating the sprite. |
| `CreateSpriteSheet` is "ambiguous between the following methods" | It has two versions that both fit. Pass one of the options by name, as in `onlyVisibleLayers: true`. |
| `ArgumentNullException` with `(Parameter 'method')` from `TweenTo` | The tween's target can't be written to. Tween the whole `title.Position`, not `title.Position.X`, and give the property a public setter. |
| "is not a property or field of the target" from `TweenTo` | The field is private. Make it public, or put it in a small class like `Title`. |
| The animation plays faster on some computers | It counts frames instead of seconds. |

## Exercises

1. Animate the spinning coin from the asset pack at 10 frames per second, then make it twice as fast while a key is held.
2. Draw twenty coins in a row, each bobbing with a sine wave. Offset each coin's wave by its index so they form a travelling wave.
3. Make the hero run left and right with the arrow keys, using the idle, run and jump animations and flipping to face the direction of movement.
4. Slide a "GET READY" title in from above the screen when the game starts, then fade it out after two seconds.
5. Add squash and stretch to the hero: stretch to `(0.8, 1.25)` when jumping and squash to `(1.25, 0.8)` on landing, then tween the scale back to 1.
6. If you have Aseprite or LibreSprite, open `hero.aseprite`, add a "Wave" tag with two or three frames, and play it when a key is pressed.
