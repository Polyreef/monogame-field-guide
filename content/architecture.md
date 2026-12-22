---
title: Structuring a game
nav: Architecture
description: How to organise a game as it grows beyond one class. Screens with fades and pause menus using MonoGame.Extended, content per level, entity lists that are safe to change, inheritance, components and ECS compared with real numbers, events, services and a folder layout that scales.
level: intermediate
---

Brick Breaker fits comfortably in one `Game` class with a few helpers. Most games don't. Once you have a title screen, an options menu, several levels, a pause menu and a dozen kinds of enemies, a single class becomes a wall of `if (state == ...)` checks that nobody wants to touch.

This chapter shows the structures most MonoGame games use, from simplest to most flexible. None of them is required: MonoGame is a framework, not an engine, so the structure is your choice. Pick the simplest one that keeps your code easy to change.

## Screens {#scenes}

A **screen** is one self-contained part of the game: the title screen, a level, the game over screen. Other frameworks call it a *scene* or a *state*. Each screen loads what it needs, updates and draws itself, and knows nothing about the others except how to ask for a change.

[MonoGame.Extended](https://www.monogameextended.net/), which you may already use for [cameras](camera.html) and [tilemaps](tilemaps.html), comes with a screen manager, so there's no need to write one. If it isn't in your project yet, [add it](first-project.html#adding-a-library). You write a class for every screen, based on its `GameScreen`:

```csharp file="snippets/architecture/Screens.cs" region="TitleScreen"
```

`GameScreen` gives you `Content`, `GraphicsDevice`, `Services` and `Game`. The line with `new` replaces that last one, so that `Game` is your own `Game1` class with everything you've put in it, like the `SpriteBatch`. The keyboard check comes from [Apos.Input](input.html).

## The screen manager {#a-scene-manager}

`ScreenManager` is a [game component](game-loop.html): add it to `Components`, and `base.Update` and `base.Draw` run your screens. The `Game` class becomes tiny:

```csharp file="snippets/architecture/Screens.cs" region="Game1"
```

> [!IMPORTANT]
> Show the first screen **after** `base.Initialize()`. If you show it earlier, for example in the constructor, its `LoadContent` runs twice.

The manager holds the open screens in a **stack**. Normally there's one. A pause menu goes *on top* of the level: only the top screen is active and gets updates, so the level freezes, but it can still be drawn underneath.

<figure class="fig diagram">
<svg viewBox="0 0 760 230" role="img" aria-label="A stack of screens. On the left, the stack holds only PlayScreen, which updates and draws. In the middle, PauseScreen has been shown on top: PlayScreen is frozen but still drawn, and PauseScreen updates and draws. On the right, SwitchTo has replaced the whole stack with TitleScreen.">
<text x="120" y="24" text-anchor="middle" class="small">Playing</text>
<rect class="box hot" x="40" y="150" width="160" height="44" rx="8"/><text x="120" y="177" text-anchor="middle" class="mono">PlayScreen</text>
<text x="380" y="24" text-anchor="middle" class="small">After ShowScreen(pause)</text>
<rect class="box hot" x="300" y="96" width="160" height="44" rx="8"/><text x="380" y="123" text-anchor="middle" class="mono">PauseScreen</text>
<rect class="box" x="300" y="150" width="160" height="44" rx="8"/><text x="380" y="177" text-anchor="middle" class="mono">PlayScreen</text>
<text x="472" y="123" class="small">updates, draws</text>
<text x="472" y="177" class="small">frozen, drawn</text>
<text x="660" y="24" text-anchor="middle" class="small">After SwitchTo(title)</text>
<rect class="box hot" x="580" y="150" width="160" height="44" rx="8"/><text x="660" y="177" text-anchor="middle" class="mono">TitleScreen</text>
<path class="line" d="M215 172 H285" marker-end="url(#ar-arr)"/>
<path class="line dash" d="M300 210 Q450 228 600 202" marker-end="url(#ar-arr)"/>
<defs><marker id="ar-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
</svg>
<figcaption>A pause menu is shown on top of the level. Going back to the title closes both.</figcaption>
</figure>

| Method | What it does |
|---|---|
| `ShowScreen(screen)` | Opens a screen on top of the others |
| `CloseScreen()` | Closes the top one, and the one below becomes active again |
| `ReplaceScreen(screen)` | Closes the top one and opens another in its place |
| `ClearScreens()` | Closes all of them |

The play screen shows both sides of this. Its constructor takes what the screen needs to know, such as the level number. `DrawWhenInactive` keeps the level visible while something is on top of it, and there's a matching `UpdateWhenInactive`, for an online game that can't stop for a menu.

```csharp file="snippets/architecture/Screens.cs" region="PlayScreen"
```

The pause screen doesn't clear the picture. It darkens what's already there and writes on top of it:

```csharp file="snippets/architecture/Screens.cs" region="PauseScreen"
```

Screens also have `OnActivated` and `OnDeactivated` methods that you can override. They're the right place to pause and resume the music when a menu opens over the level.

### Fading from one screen to another

The methods in the table take an optional **transition**: `ReplaceScreen(next, new FadeTransition(GraphicsDevice, Color.Black, 0.5f))` fades to black, swaps the screens while nothing is visible, and fades back in.

There's one catch. `ReplaceScreen` replaces only the *top* screen. Quitting to the title from the pause menu that way would close the menu, but leave the level open under the title screen, with everything it has loaded. This small extension method closes all of them, and it's the `SwitchTo` that the screens above use:

```csharp file="snippets/architecture/Screens.cs" region="SwitchTo"
```

Two things to know about switching:

- **With a transition, the old screen keeps running while it fades out.** With half a second at 60 updates per second, mine was updated 16 more times. If the player could still be hit during that time, set a field like `_leaving` when you ask for the switch, and skip the game logic while it's true. A second transition that's requested during the first is ignored.
- **Without a transition, the change is immediate**, even in the middle of your `Update`. After `CloseScreen()` or `ReplaceScreen(next)`, the current screen has already unloaded its content, so `return` right after the call.

### Content per level

`Content` in a screen is the **game's own** `ContentManager`, which all screens share. If two screens load the same font, they get the same object, and everything stays in memory until the game closes. That's fine for most games. Never call `Content.Unload()` from a screen, though: it frees the assets of all the others too.

If your levels have big backgrounds and music of their own, give each level its own `ContentManager`. Then its assets leave memory together with the screen:

```csharp file="snippets/architecture/Screens.cs" region="LevelContent"
```

Two managers don't share assets, so load what every level needs, like the player's sprites, through the game's `Content`.

## Game objects

Inside a screen, you need a way to represent the things in the world: the player, enemies, bullets, pickups. There are three common designs.

### A class per kind of thing

The simplest: a `Player` class, an `Enemy` class, a `List<Enemy>`, a `List<Bullet>`. Brick Breaker works this way, and so do many finished games. The code is explicit and easy to follow, and each list can be updated and drawn in exactly the order you want.

It gets repetitive once there are many kinds of objects, because every new kind needs its own list and its own loops.

### A base class

The next step is a shared base class, so one list can hold everything:

```csharp file="snippets/architecture/Entities.cs" region="Entity"
```

The `World` class owns the list. Its important job is making it **safe to add and remove entities at any time**, including from inside an entity's own `Update`:

```csharp file="snippets/architecture/Entities.cs" region="World"
```

Without this, a rocket that spawns coins as it explodes would add to the list that's being looped over, and .NET stops you with:

```text
InvalidOperationException: Collection was modified; enumeration operation may not execute.
```

Instead, new entities wait in `_toAdd` until the loop has finished, and removed ones are only marked, then swept out with `RemoveAll`. The examples below rely on that:

```csharp file="snippets/architecture/Entities.cs" region="EntityExamples"
```

The weakness of base classes shows up as the game grows. A `FlyingEnemy` and a `ShootingEnemy` are easy, but a flying, shooting enemy doesn't fit a single inheritance tree. Deep hierarchies (`Entity` → `Character` → `Enemy` → `FlyingEnemy` → `Bat`) become hard to change, because a fix in the middle affects everything below.

### Components

**Composition** solves that: instead of *being* a kind of thing, an object *has* parts. A game object is a position and a list of components, and each component adds one ability: a sprite, movement, health, a collider.

```csharp file="snippets/architecture/Components.cs" region="Components"
```

```csharp file="snippets/architecture/Components.cs" region="ComponentExamples"
```

A flying, shooting enemy is then just an object with a `Flying` and a `Shooter` component. This is how Unity and Godot work, so it may feel familiar.

### Entity component systems

An **entity component system** (ECS) takes composition further. Entities are just ID numbers, components are plain data without any behaviour, and all the logic lives in *systems*: functions that process every entity that has a given set of components, for example "move everything that has a `Position` and a `Velocity`".

You don't write one yourself, because good ones exist. [Arch](https://github.com/genaray/Arch) is the best-known one in the MonoGame community. It doesn't depend on MonoGame, so it works on every platform. Install it with `dotnet add package Arch`:

```csharp file="snippets/architecture/EcsExample.cs" region="Arch" title="Simulation.cs"
```

A new kind of thing is a new combination of components, and it needs no new class. A bullet that homes in on the player gets a `Homing` component, and one new system handles everything that has one, whether it's a bullet, a missile or a ghost.

Alternatives are [Friflo.Engine.ECS](https://github.com/friflo/Friflo.Engine.ECS), which has a similar design, and the ECS in [MonoGame.Extended](https://www.monogameextended.net/docs/features/entities/), whose systems are updated and drawn like game components, and whose components are ordinary classes.

People often choose an ECS for its speed, because it keeps the same kind of data together in memory. How much does that matter? I moved 100,000 objects that each have a position and a velocity:

| Design | One update |
|---|---|
| A list of objects with a virtual `Update` method | 0.16 ms |
| The same list, with the objects scattered in memory | 0.28 ms |
| MonoGame.Extended's ECS | 0.32 ms |
| Arch | 0.10 ms |

A whole frame lasts 16.7 ms, so all of them are fast enough for almost any 2D game. Choose an ECS because you like organising a game this way, not because you think you need the speed.

### Which one?

| Design | Good for | Watch out for |
|---|---|---|
| Class per kind | Small games, game jams, a handful of object types | Repetition as the number of types grows |
| Base class + `World` | Most small and medium games | Deep inheritance trees |
| Components | Many object types that mix and match abilities | Finding components costs a little; communication between components needs care |
| ECS | Thousands of similar objects, simulations | A different way of thinking; more upfront structure |

Mixing is normal: Neon Swarm, the capstone project, keeps its bullets as structs in one big array, because there are many of them, and uses plain classes for everything else.

## Communication

Objects need to tell each other things: the player died, a coin was collected, the score changed. Some options, from tightest to loosest coupling:

1. **Direct references.** The enemy holds a reference to the player and calls `player.TakeDamage(1)`. Simple, clear, and fine when one object genuinely needs another.
2. **Events.** The player raises an event and doesn't care who listens. The HUD, the sound system and the achievement tracker can all react without the player knowing they exist.
3. **Services.** Shared systems are registered once and looked up where they're needed.

C# events are built into the language:

```csharp file="snippets/architecture/Communication.cs" region="Events" title=""
```

> [!WARNING]
> An event keeps its subscribers alive. If a HUD subscribes to the player's events and is then thrown away without unsubscribing, the player keeps calling it. Unsubscribe with `-=` when a listener goes away, typically in the screen's `UnloadContent`.

MonoGame has a small service container built into `Game`. Register an object once, and anything with access to the `Game` can look it up by type:

```csharp file="snippets/architecture/Communication.cs" region="Services" title=""
```

And sometimes a **static class** is the right answer. The checks in [Apos.Input](input.html), like `KeyboardCondition.Pressed`, are static because there's exactly one keyboard and the whole game reads it. Keep statics for things that really are global and have no per-level state; otherwise they become hidden dependencies that are hard to reset when a new game starts.

## A folder layout

Organise source files by what they do. A medium-sized game might look like this:

```text
Source/
├── Game1.cs                 creates the window and the screen manager
├── Core/                    reusable code that knows nothing about this game
│   ├── JsonFile.cs
│   ├── ScreenShake.cs
│   └── SoundManager.cs
├── Screens/
│   ├── TitleScreen.cs
│   ├── PlayScreen.cs
│   └── PauseScreen.cs
├── World/                   the things in the game
│   ├── Player.cs
│   ├── Enemies/
│   └── Pickups/
├── UI/
└── Data/                    save files, settings, level loading
```

The libraries do the big jobs. The `Core` folder is for the small helpers you write yourself that don't depend on this particular game. Copy it into your next one, and after a few games you'll have your own toolkit.

## Data-driven design

Hard-coding every enemy's speed and health in C# means recompiling for every tweak. Moving those numbers into data files (JSON, or your own text format like Brick Breaker's level strings) lets you change the game without touching the code, and lets a designer who doesn't program make levels.

Start small: put tuning values in one `GameSettings` class with named fields, so they're at least in one place. Move them to a file when you find yourself tweaking them often. [Saving and loading](saving.html) covers reading JSON, [Tilemaps](tilemaps.html) loads levels made in an editor, and [Extending the content pipeline](content-extensions.html) shows how to turn your own file formats into content.

## Common mistakes

| Problem | Fix |
|---|---|
| `InvalidOperationException: Collection was modified` | Adding or removing items from a list while looping over it with `foreach`. Defer changes as `World` does, or loop backwards with `for` when removing. |
| A crash or strange behaviour right after changing screens | The code after `CloseScreen()` or `ReplaceScreen(next)` still ran, although the screen's content was gone. Return right after the call. |
| A screen loads everything twice | It was shown before `base.Initialize()`. Show it after. |
| The level disappears behind the pause menu | Set `DrawWhenInactive = true` on the level's screen, and don't call `Clear` in the menu's `Draw`. |
| Memory grows every time a level is replayed | The old level screen is still open under the new one (look at `ScreenManager.Screens`), or textures that you create in code are never disposed. |
| `ObjectDisposedException` for a texture or font after leaving a screen | A screen called `Content.Unload()`, which frees the assets of every screen. |
| A destroyed enemy still reacts to events | It never unsubscribed. Remove event handlers when objects go away. |
| Fixing one enemy type breaks another | A deep inheritance hierarchy. Prefer composition for abilities that mix. |
| Restarting the game keeps old state | Static fields that survive between games. Reset them explicitly, or move the state into a screen. |

## Exercises

1. Split Brick Breaker into a `TitleScreen`, a `PlayScreen` and a `GameOverScreen`, with a pause menu on top.
2. Add an `OptionsScreen`, shown on top of the title screen, that changes the music volume. Leave `DrawWhenInactive` off for the title, so it's hidden behind the options.
3. Give `SwitchTo` a colour parameter, and fade to white when the player wins. Then try the library's `ExpandTransition` instead of a fade.
4. Build a small shooter with the `World` class: the player's bullets are entities that remove themselves when they leave the screen. Show `World.Count` on screen to check that they really are removed.
5. Rewrite the rocket with components: a `Velocity`, a `Fuse` component that raises an event when it runs out, and a `SpriteRenderer`.
