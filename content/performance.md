---
title: Performance
nav: Performance
description: Making a MonoGame game run smoothly. The frame budget, measuring before changing anything, a frame statistics overlay, draw calls and batching with measured numbers, garbage and how much it really costs, object pools, CPU-bound versus GPU-bound, and the build settings that matter.
level: advanced
---

A game runs smoothly when every frame is finished in time. At 60 frames per second, that's 16.7 milliseconds for everything: input, game logic, drawing, and MonoGame handing the picture to the screen. Most 2D games use a small part of that budget. When one doesn't, the cause is almost always one of a few things, and this chapter shows how to find which with measurements rather than guesses.

| Refresh rate | Time per frame |
|---|---|
| 30 Hz | 33.3 ms |
| 60 Hz | 16.7 ms |
| 120 Hz | 8.3 ms |
| 144 Hz | 6.9 ms |

The numbers in this chapter were measured with MonoGame 3.8.6 on a machine with an AMD Radeon 780M integrated GPU, on Linux. Your numbers will differ; the differences between the cases are what matter.

## Measure first

Guessing where time goes is usually wrong, and code made "faster" without measuring is often just harder to read. Three rules:

1. **Measure a Release build.** `dotnet run -c Release`. Debug builds turn off many compiler optimizations; CPU-heavy code can be several times slower in them.
2. **Turn off the frame limit while measuring.** With vertical sync and the fixed time step on, the game waits for the screen, and a frame that takes 2 ms looks the same as one that takes 15. Set `_graphics.SynchronizeWithVerticalRetrace = false` and `IsFixedTimeStep = false` for the test, then put them back. The [game loop](game-loop.html#the-fixed-time-step-the-default) chapter explains both.
3. **Measure one change at a time**, and keep the numbers from before.

### A statistics overlay

This class measures every frame and shows the results in a corner, refreshed once per second:

```csharp file="snippets/performance/FrameStats.cs" region="FrameStats" title="FrameStats.cs"
```

Your game class tells it when each part of a frame begins and ends:

```csharp file="snippets/performance/StatsGame.cs" region="Usage"
```

`_font` is any [SpriteFont](text.html). The key is read with [Apos.Input](input.html#a-reusable-input-helper), which needs `InputHelper.Setup(this);` in `LoadContent`. If the frame rate is all you want to know, MonoGame.Extended has a small `FramesPerSecondCounter`.

- **update** and **draw** are the CPU time spent in your `Update` and `Draw`. They don't include waiting for the graphics card or the screen. A game that's too slow runs [several updates per drawn frame](game-loop.html#when-the-game-cant-keep-up), and **update** is their sum.
- **worst frame** catches stutters that an average hides.
- **draw calls**, **sprites**, **textures** and **render targets** come from `GraphicsDevice.Metrics`, which counts what happened since the last frame was shown: here, the game's drawing without the overlay. **textures** counts texture changes.
- **garbage** is how many bytes the game thread allocated per frame. **collections** are how many times the garbage collector has run, for each of its three generations, since the game started.

Drawing 10,000 small sprites in a Release build, the overlay showed:

```text
3053 fps
update 0.00 ms, draw 0.26 ms
worst frame 3.24 ms
draw calls 2, sprites 10000
textures 1, render targets 0
garbage 1 bytes per frame
collections 1 / 1 / 1
```

The single byte per frame was my test program printing these numbers to the console once a second: the overlay itself, including `DrawString` with a `StringBuilder`, allocated nothing.

### Profilers

The overlay tells you *whether* there's a problem. A profiler tells you *where*: it samples the program many times a second and shows which methods the time went to.

- **Visual Studio** (Windows): Debug, Performance Profiler, with CPU Usage and .NET Object Allocation Tracking.
- **JetBrains Rider** and **dotTrace**, on Windows, macOS and Linux.
- **dotnet-counters** (`dotnet tool install -g dotnet-counters`, then `dotnet-counters monitor -n YourGame`) shows live allocation rates and garbage collections from a terminal, on any system. **dotnet-trace** records a trace for a profiler to open.
- **[BenchmarkDotNet](https://benchmarkdotnet.org/)** compares two ways of writing the same method. It's a library that runs each version thousands of times, and prints a table with their times and their garbage.
- For the graphics card's side, a frame debugger such as **RenderDoc** shows every draw call; see [Debugging](debugging.html).

## Draw calls and batching

A **draw call** is one request from the CPU to the graphics card to draw something. Each one costs CPU time for setting it up, so drawing many things in few calls is the most important rule of 2D performance. `SpriteBatch` does this for you, with one condition: it can only put sprites with the **same texture** in one call.

I drew 10,000 sprites in one `Begin`/`End`, in three ways:

| Case | Draw calls | CPU time, OpenGL | CPU time, Vulkan |
|---|---|---|---|
| All with the same texture | 2 | 0.31 ms | 0.19 ms |
| Alternating between two textures | 10,000 | 6.47 ms | 3.40 ms |
| Alternating, with `SpriteSortMode.Texture` | 3 | 0.75 ms | 0.65 ms |
| Alternating, with `SpriteSortMode.Immediate` | 10,000 | 6.21 ms | 3.29 ms |

The same sprites cost 20 to 30 times more when every one switches texture. The two calls in the first row are because SpriteBatch puts at most 5,461 sprites in one call, so 10,000 sprites need two.

To keep the number of texture switches low:

- **Put sprites that are drawn together on one texture**, a [sprite sheet or atlas](drawing-sprites.html#sprite-sheets-and-source-rectangles). This is the most effective change: a whole level's tiles, characters and effects can share one texture. A `SpriteFont` is a texture too, so text between sprites breaks a batch.
- **Draw in texture order** where the order doesn't matter for overlapping: all tiles, then all enemies, then all bullets. `SpriteSortMode.Texture` sorts for you, at the cost of the [draw order](drawing-sprites.html#draw-order) you chose, and of the sorting itself.
- **Use few `Begin`/`End` pairs.** Every `End` sends what has been collected, and every `Begin` with different settings or a different effect starts a new batch.
- **Switch render targets as little as possible.** Each switch is expensive on some graphics cards, especially on phones.

Note that the Vulkan backend did the same work in about half the CPU time of OpenGL in this test. If your game is limited by draw calls, it's worth trying [both back ends](first-project.html#choose-your-platforms).

## Garbage

C# frees memory automatically: when objects are no longer used, the **garbage collector** finds and removes them. While it works, it can pause the game. Allocating less means collecting less often. I measured how much some common pieces of code allocate each time they run:

| Code | Bytes allocated |
|---|---|
| `$"Score: {score}"` | 48 |
| `"Score: " + score` | 80 |
| Appending to a reused `StringBuilder` | 0 |
| `foreach` over a `List<T>` | 0 |
| `foreach` over the same list as an `IEnumerable<T>` | 40 |
| A lambda that uses a local variable | 88 |
| `list.Where(...).ToList()` | 328 |
| Putting an `int` in an `object` (boxing) | 24 |
| `Keyboard.GetState()`, `Mouse.GetState()`, `GamePad.GetState()` | 0 |

You can measure any piece of code the same way:

```csharp file="snippets/performance/Garbage.cs" region="Measure"
```

### How much does it matter?

Less than its reputation suggests, but not nothing. I added code that allocates on purpose, a label string for each of 1,000 enemies and a LINQ query, every frame, to the 10,000-sprite test:

| Version | Garbage per frame | Collections per second | Worst frame |
|---|---|---|---|
| Without the extra code | 1 byte | none | 3.24 ms |
| With it | 44,089 bytes | about 14, at 2,700 fps | 3.36 ms |

Collections of the youngest generation are quick on a desktop, and the worst frame barely changed. At 60 frames per second, the same code would allocate 2.6 MB per second and cause a collection every few seconds. It matters more on phones and consoles, in games that keep a lot of data in memory, where the slower collections of older generations take longer, and when the allocations are larger. So keep the code that runs every frame free of needless allocations, without contorting the rest of the game.

### Avoiding allocations in code that runs every frame

The two most common sources are building text and using LINQ:

```csharp file="snippets/performance/Garbage.cs" region="Before"
```

```csharp file="snippets/performance/Garbage.cs" region="After"
```

Other habits that help:

- Create lists, arrays and `StringBuilder`s once, as fields, and `Clear()` them instead of making new ones.
- Use `foreach` on `List<T>` and arrays directly. Through an interface such as `IEnumerable<T>`, it allocates.
- Avoid lambdas that capture local variables in code that runs every frame.
- Use `struct`s for small, short-lived values, as MonoGame does for `Vector2`, `Rectangle` and `Color`.
- Load content in `LoadContent` or between levels, never in the middle of play.

### Object pools

Games constantly create and destroy short-lived objects: bullets, particles, floating damage numbers. A **pool** keeps finished objects and hands them out again. MonoGame.Extended has one, called `Pool<T>`, in the namespace `MonoGame.Extended.Collections`:

```csharp file="snippets/performance/Pool.cs" region="PoolUsage" title="Shooter.cs"
```

In my test, firing two bullets in every frame allocated 2 KB in 6,000 frames, which is next to nothing. There's no magic in it: a pool is a list of the objects that nobody is using.

> [!WARNING]
> Give every object back exactly once. When I freed the same bullet twice, the pool also handed it out twice. In a game, two bullets would then be one and the same object, and move together.

Removing from the middle of a list shifts every later element along, so the update copies the last bullet into the gap instead. The order of the list changes, which doesn't matter for bullets. For many small, simple things, an array of structs with a count of how many are in use avoids even the pool. [Neon Swarm](neon-swarm-2.html) keeps its bullets that way.

## Doing less work

Most real performance problems are about doing too much, not about doing it slowly:

- **Collisions:** testing every object against every other grows with the square of the count. In the [Collision](collision.html#many-objects-spatial-hashing) chapter's test, 2,000 objects took 8.7 ms by brute force and 0.7 ms with a collision world.
- **Drawing what can't be seen:** draw only the visible part of a tilemap, as in [Tilemaps](tilemaps.html#drawing-only-the-visible-tiles), and skip objects outside the camera's view.
- **Updating what doesn't need it:** enemies far away can think less often, for example every fourth frame.
- **Searching repeatedly:** keep references to things you use often, such as the player, an effect's parameters or a loaded texture, instead of looking them up every frame.

## Is it the CPU or the graphics card?

The overlay's update and draw times measure the CPU. If the frame rate is low while those times are small, the graphics card is the bottleneck, or vertical sync is still on. A quick test: make the window or the render target much smaller. If the game gets faster, it's limited by **pixels**: how many it draws, and how much work each one takes.

Pixel costs add up through:

- **Overdraw:** every layer of transparent sprites drawn over the same spot is paid for again. Large particles and full-screen effects stacked on each other are the usual cause.
- **Render targets and post-processing:** every full-screen pass draws every pixel once more. At 4K, that's over 8 million pixels per pass.
- **Expensive shaders:** a pixel shader runs for every pixel it covers, so a costly one on a full-screen quad costs the most.

Pixel-art games can draw the whole game into a small [render target](render-targets.html#resolution-independence) and scale it up once, which is very cheap.

## Build settings

The MonoGame project templates set two options in the platform project:

- `<TieredCompilation>false</TieredCompilation>`: by default, .NET first compiles methods quickly and without optimizations, and recompiles the busy ones later. Turning that off compiles every method fully optimized the first time, so the game doesn't start out slower and speed up during play.
- `<PublishReadyToRun>false</PublishReadyToRun>`: ReadyToRun precompiles code to start faster, but that code is less optimized.

The [Publishing](publishing.html) chapter uses the same settings for release builds.

## Common mistakes

| Symptom | Likely cause | What to do |
|---|---|---|
| Slow with many sprites | Texture switches: thousands of draw calls | Check `DrawCount`; use an atlas, or sort by texture. |
| Regular small stutters | Garbage collections | Check the overlay's garbage line; remove allocations from per-frame code. |
| One big stutter when something first appears | Content loaded, or code compiled, the first time it's used | Load content up front. |
| Slow at high resolution only | Too many pixels, or overdraw | Fewer and smaller transparent layers; a smaller render target. |
| Slower the longer the game runs | Something keeps growing: a list that's never cleared, objects never removed | Watch counts over time; check what you add to every frame. |
| Fast on your PC, slow on others | Your PC is faster, or theirs uses the other GPU | Test on low-end hardware early; measure, then fix the biggest cost. |
| Numbers look wrong while measuring | Debug build, or vertical sync still on | Measure a Release build with the frame limit off. |

## Exercises

1. Add `FrameStats` to one of your games, with F3 to show it. Note the numbers, then turn vertical sync off and compare.
2. Draw 10,000 sprites alternating between two textures, and watch the draw calls. Then put both images in one texture and draw them with source rectangles. What changes?
3. Measure the bytes allocated by your game's `Update` with the `Measure` code. Find the largest source and remove it.
4. Convert the bullets of a shooter to use `Pool<Bullet>`. Check with the overlay that firing continuously allocates nothing.
5. Add 2,000 moving objects that collide with each other, and compare brute-force testing with the [collision world](collision.html#many-objects-spatial-hashing) in the overlay.
6. Make a "worst case" scene for your game: all enemies, all effects, the biggest level. Find the slowest part with a profiler.
