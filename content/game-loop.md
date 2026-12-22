---
title: The game loop
nav: The game loop
description: How MonoGame calls Initialize, LoadContent, Update and Draw; fixed and variable time steps; delta time; what happens when the game can't keep up; timers, pausing, components and services.
level: beginner
---

Every game is a loop: read input, update the world a tiny amount, draw it, repeat. MonoGame runs that loop for you and calls your `Update` and `Draw` methods from it. Understanding exactly *when* and *how often* they're called is the difference between a game that feels solid everywhere and one that runs too fast on one computer and stutters on another.

## The lifecycle

<figure class="fig diagram">
<svg viewBox="-14 0 844 340" role="img" aria-label="The MonoGame lifecycle. The constructor runs, then Initialize, then LoadContent. Then Update and Draw alternate in a loop, about sixty times a second, until Exit is called. After that, UnloadContent runs.">
<defs><marker id="gl-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<rect class="box" x="10" y="118" width="140" height="46" rx="8"/><text x="80" y="146" text-anchor="middle" class="mono">Game1()</text>
<rect class="box" x="185" y="118" width="140" height="46" rx="8"/><text x="255" y="146" text-anchor="middle" class="mono">Initialize()</text>
<rect class="box" x="360" y="118" width="140" height="46" rx="8"/><text x="430" y="146" text-anchor="middle" class="mono">LoadContent()</text>
<path class="line" d="M150 141 H182" marker-end="url(#gl-arr)"/>
<path class="line" d="M325 141 H357" marker-end="url(#gl-arr)"/>
<path class="line" d="M500 141 H530 V63 H557" marker-end="url(#gl-arr)"/>
<rect class="box hot" x="560" y="40" width="140" height="46" rx="8"/><text x="630" y="68" text-anchor="middle" class="mono">Update()</text>
<rect class="box hot" x="560" y="196" width="140" height="46" rx="8"/><text x="630" y="224" text-anchor="middle" class="mono">Draw()</text>
<path class="line hot" d="M680 86 V193" marker-end="url(#gl-arr)"/>
<path class="line hot" d="M580 196 V89" marker-end="url(#gl-arr)"/>
<text x="630" y="138" text-anchor="middle" class="small muted">repeats</text>
<text x="630" y="155" text-anchor="middle" class="small muted">until Exit()</text>
<text x="712" y="60" class="small muted">game logic</text>
<text x="712" y="78" class="small muted">≈ 60 per sec</text>
<text x="712" y="216" class="small muted">rendering</text>
<text x="712" y="234" class="small muted">once per frame</text>
<path class="line dash" d="M630 242 V300 H533" marker-end="url(#gl-arr)"/>
<rect class="box" x="360" y="277" width="170" height="46" rx="8"/><text x="445" y="305" text-anchor="middle" class="mono">UnloadContent()</text>
<text x="642" y="292" class="small muted">after Exit()</text>
<text x="80" y="190" text-anchor="middle" class="small muted">create the</text>
<text x="80" y="206" text-anchor="middle" class="small muted">GraphicsDeviceManager</text>
<text x="255" y="190" text-anchor="middle" class="small muted">non-graphics setup</text>
<text x="430" y="190" text-anchor="middle" class="small muted">load assets</text>
</svg>
<figcaption>MonoGame calls each method for you. Only Update and Draw repeat.</figcaption>
</figure>

| Method | When it runs | What to put there |
|---|---|---|
| Constructor | Once, when `Program.cs` calls `new Game1()` | Create the `GraphicsDeviceManager`; set window size, timing options and the content folder. The graphics device doesn't exist yet. |
| `Initialize()` | Once, after the graphics device is created | Setup that doesn't need assets: create objects, set initial state, add components. `base.Initialize()` calls `LoadContent()`. |
| `LoadContent()` | Once, from `base.Initialize()` | Create the `SpriteBatch` and load textures, fonts and sounds. |
| `Update(GameTime)` | Repeatedly; 60 times a second by default | Everything that changes the game: input, movement, collisions, AI, timers. |
| `Draw(GameTime)` | Repeatedly; normally once after each `Update` | Draw the current state. Don't change game state here. |
| `UnloadContent()` | Once, when the game shuts down | Dispose resources you created yourself. |

The very first `Update` call is special: MonoGame makes it before the loop starts, with an elapsed time of **zero**. Code that divides by the elapsed time must handle that.

## Why separate Update and Draw?

`Update` decides *what is true* about the world; `Draw` *shows* it. Keeping them apart pays off immediately:

- MonoGame can skip `Draw` calls when the computer is too slow, while the game logic keeps running at full speed (see [below](#when-the-game-cant-keep-up)).
- You can pause the game by skipping `Update` while still drawing a pause menu.
- Bugs are easier to find: a drawing bug can't corrupt your game state if `Draw` never changes it.

## Delta time: moving at the same speed everywhere

Here's the first real interactive program in this guide: a square you move with the arrow keys. In `Game1.cs`, add these fields to the ones that are there, and replace the template's `LoadContent`, `Update` and `Draw`:

```csharp file="snippets/game-loop/LoopGame.cs" region="Fields"
```

```csharp file="snippets/game-loop/LoopGame.cs" region="Load"
```

```csharp file="snippets/game-loop/LoopGame.cs" region="Update"
```

```csharp file="snippets/game-loop/LoopGame.cs" region="Draw"
```

The important line is `_position += direction * Speed * dt;`. `dt` (short for **delta time**) is the time since the previous update, in seconds. Because the speed is stored in *pixels per second* and multiplied by the time that actually passed, the square covers 300 pixels every second whether `Update` runs 30, 60 or 144 times a second.

Without `dt` you'd write `_position.X += 5;`, meaning 5 pixels *per frame*. That's 300 pixels a second at 60 updates a second but 720 at 144, so the game would literally run faster on faster machines. Plenty of old games did exactly that.

> [!TIP]
> Store speeds in units per second and multiply by `dt` everywhere: movement, rotation, timers, animation, fading. It also makes your numbers easy to reason about: "the enemy moves 120 pixels per second" means something; "2 pixels per frame" depends on the machine.

`GameTime` has two useful properties:

- `ElapsedGameTime`: time since the last `Update`. Use it for movement and timers.
- `TotalGameTime`: time since the game started. Use it for effects driven by a clock, such as bobbing with `MathF.Sin((float)gameTime.TotalGameTime.TotalSeconds * 3f)`.

Both are `TimeSpan` values, and `TotalSeconds` is a `double`, hence the `(float)` cast.

## The fixed time step (the default)

By default MonoGame uses a **fixed time step**:

```csharp file="snippets/game-loop/LoopGame.cs" region="TimingSettings"
```

With these settings MonoGame calls `Update` exactly 60 times per second of real time, and `ElapsedGameTime` is always exactly 1/60 of a second (16.67 ms). If a frame finishes early, MonoGame waits. Measured on a test machine over three seconds, every single update after the first received exactly 16.67 ms.

A fixed step makes games **predictable**: physics behaves identically on every computer, a jump always reaches the same height, and replays and networked games can stay in sync. That's why it's the default and why this guide keeps it on.

One consequence: with a fixed step of 1/60 s, MonoGame never draws more than 60 frames per second, even on a 144 Hz monitor, because it only draws after an update. If you want to use a faster display, either raise the rate (`TargetElapsedTime = TimeSpan.FromSeconds(1.0 / 144.0)`, which also runs your logic 144 times a second) or use a variable time step with your own fixed-step physics, shown [later on this page](#your-own-fixed-step).

## When the game can't keep up

What if one frame takes longer than 16.67 ms, say because `Draw` is slow? MonoGame keeps game time in step with real time by calling `Update` several times in a row **without** calling `Draw` in between, and it sets `gameTime.IsRunningSlowly` to `true` while that's happening. Gameplay keeps its correct speed; only the smoothness of the picture suffers.

In a test where `Draw` was made to take 40 ms, the game still ran 169 updates in three seconds (on schedule) but only 69 draws, and `IsRunningSlowly` was true for almost all of them.

```csharp file="snippets/game-loop/LoopGame.cs" region="Slow"
```

There's a limit: MonoGame won't catch up on more than `MaxElapsedTime` (half a second by default) in one go, so a long hitch, such as dragging the window or hitting a breakpoint, doesn't make the game fast-forward afterwards. If you deliberately block for a while, for example loading a level synchronously, tell MonoGame to forget the gap:

```csharp file="snippets/game-loop/LoopGame.cs" region="Reset"
```

## The variable time step

Set `IsFixedTimeStep` to `false` and MonoGame calls `Update` and `Draw` once each per frame, as often as it can:

```csharp file="snippets/game-loop/LoopGame.cs" region="Variable"
```

`ElapsedGameTime` then varies from frame to frame. With vsync on, the frame rate matches the monitor's refresh rate. With vsync **off** as well (`_graphics.SynchronizeWithVerticalRetrace = false`) the loop runs flat out: the simple test game ran at about 9,600 frames per second, keeping a CPU core and the GPU busy for no visible benefit. Turn vsync off only for benchmarking, or offer it as a player option.

| | Fixed (default) | Variable |
|---|---|---|
| `Update` rate | Exactly `TargetElapsedTime` | Once per drawn frame |
| `ElapsedGameTime` | Always the same | Varies every frame |
| Physics | Identical on every machine | Results can differ slightly with frame rate |
| High-refresh monitors | Capped at the update rate | Uses every refresh |
| Slow machines | Skips draws to keep logic on time | Everything slows into bigger steps |

**Recommendation:** keep the fixed time step unless you have a specific reason to change it. Most 2D games are perfect at 60 updates a second.

## Your own fixed step

The best of both worlds, a fixed step for physics and smooth drawing at any refresh rate, takes a few lines. Run MonoGame in variable mode, accumulate the elapsed time and advance the simulation in fixed steps, then draw positions **interpolated** between the last two steps:

```csharp file="snippets/game-loop/Components.cs" region="FixedStep" title="Simulation.cs"
```

This is the technique described in Glenn Fiedler's well-known article [Fix Your Timestep!](https://gafferongames.com/post/fix_your_timestep/). You don't need it for any project in this guide, but it's the standard answer when someone asks how to support 144 Hz monitors and keep deterministic physics.

## Timers and cooldowns

Most game rules involving time are a float that counts down by `dt`:

```csharp file="snippets/game-loop/LoopGame.cs" region="CooldownFields"
```

```csharp file="snippets/game-loop/LoopGame.cs" region="Cooldown"
```

The same pattern handles invincibility after being hit, respawn delays, enemy spawn waves and "press any key" prompts that appear after two seconds.

## Focus, pausing and exiting

`Update` and `Draw` keep running when the window loses focus. MonoGame only sleeps a little between frames (`InactiveSleepTime`, 20 ms by default) to save power. Most games should pause:

```csharp file="snippets/game-loop/LoopGame.cs" region="Pause"
```

`Game` also raises events at these moments, which you can subscribe to anywhere you have the game object:

```csharp file="snippets/game-loop/LoopGame.cs" region="Events"
```

Call `Exit()` to quit. MonoGame finishes the current frame, raises `Exiting`, and then the shutdown methods run:

```csharp file="snippets/game-loop/LoopGame.cs" region="Exiting"
```

Content loaded with `Content.Load` is disposed automatically when the `ContentManager` is. Things you create with `new` that hold graphics resources (a `Texture2D` built in code, a `RenderTarget2D`, a `SpriteBatch`) should be disposed by you.

## Game components and services

MonoGame has a small built-in way to plug self-contained pieces into the loop. A **`GameComponent`** has its own `Update`; a **`DrawableGameComponent`** also has `Draw`. Add them to `Components` and the game calls them for you, in `UpdateOrder` and `DrawOrder`, from inside `base.Update` and `base.Draw`.

```csharp file="snippets/game-loop/Components.cs" region="FrameCounter" title="FrameCounter.cs"
```

```csharp file="snippets/game-loop/Components.cs" region="AddComponent"
```

**Services** are a simple registry for shared objects, keyed by type. They let components find things like the shared `SpriteBatch` without global variables:

```csharp file="snippets/game-loop/Components.cs" region="Services"
```

Components are handy for cross-cutting tools such as frame counters, debug overlays, input managers and audio managers. For game objects such as players and enemies, most developers prefer their own lists and classes; the [architecture chapter](architecture.html) compares the options.

## Common mistakes

| Mistake | Symptom | Fix |
|---|---|---|
| Forgetting `base.Update(gameTime)` or `base.Draw(gameTime)` | Components stop updating or drawing | Keep the `base` calls at the end of both methods. |
| Moving by a fixed amount per frame | The game runs at different speeds on different machines or monitors | Multiply speeds by `dt`. |
| Storing positions in `int` | Slow objects never move: 60 px/s × 0.0167 s = 1.0 px, but 50 px/s gives 0.83 px, which truncates to 0 every frame | Store positions as `float` or `Vector2`; round only when drawing, if at all. |
| Loading content in `Update` or `Draw` | Stutters, rising memory use | Load once in `LoadContent`. |
| Changing game state in `Draw` | Bugs that appear only when the game runs slowly, because `Draw` gets skipped | Change state only in `Update`. |
| Using `TotalGameTime` while paused | Clock-driven effects jump forward when unpausing | Keep your own clock that only advances while unpaused. |

## Exercises

1. Run the moving-square example and change `Speed`. Then set `TargetElapsedTime` to 1/30 of a second: does the square move at the same speed? Does it look as smooth?
2. Add a `FrameCounter` to your game and watch the frame rate. Then set `IsFixedTimeStep = false` and turn vsync off; what does the counter show now?
3. Make the square wrap around: when it leaves the right edge, it reappears on the left. Use `GraphicsDevice.Viewport.Width`.
4. Add a dash: pressing <kbd>Shift</kbd> triples the speed for 0.2 seconds, followed by a one-second cooldown before you can dash again.
5. Pause the game when the window loses focus and show the word "Paused" in the window title until the player presses <kbd>P</kbd>.
