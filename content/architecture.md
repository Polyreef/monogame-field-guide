---
title: Structuring a game
nav: Architecture
description: How to organise a game as it grows beyond one class. Scenes and a scene manager with fades and overlays, per-scene content, entity lists that are safe to change, inheritance versus components versus ECS, events, services and a folder layout that scales.
level: intermediate
---

Brick Breaker fits comfortably in one `Game` class with a few helpers. Most games don't. Once you have a title screen, an options menu, several levels, a pause menu and a dozen kinds of enemies, a single class becomes a wall of `if (state == ...)` checks that nobody wants to touch.

This chapter shows the structures most MonoGame games use, from simplest to most flexible. None of them is required: MonoGame is a framework, not an engine, so the structure is your choice. Pick the simplest one that keeps your code easy to change.

## Scenes

A **scene** (other frameworks say *screen* or *state*) is one self-contained part of the game: the title screen, a level, the game over screen. Each scene loads its own content, updates and draws itself, and knows nothing about the others except how to ask for a change.

```csharp file="snippets/architecture/Scenes.cs" region="Scene"
```

Each scene gets its own `ContentManager`. A `ContentManager` remembers everything it loaded and frees it all in `Unload()`, so when the player leaves a level, its textures and sounds leave memory too. Assets that every scene uses (the UI font, the click sound) can stay in the game's main `Content`, which is never unloaded.

> [!NOTE]
> Two `ContentManager`s don't share assets. If both the main `Content` and a scene's `Content` load `Sprites/hero`, the texture is in memory twice. That's usually fine; just don't load large shared assets per scene.

## A scene manager

The scene manager holds the active scenes in a **stack**. Normally the stack holds one scene. A pause menu is **pushed** on top of the level: only the top scene updates, so the level freezes, but because the pause menu is an overlay, the level is still drawn underneath.

<figure class="fig diagram">
<svg viewBox="0 0 760 230" role="img" aria-label="A scene stack. On the left, the stack holds only PlayScene, which updates and draws. In the middle, PauseScene has been pushed on top: PlayScene is frozen but still drawn, and PauseScene updates and draws. On the right, Change has replaced the whole stack with TitleScene.">
<text x="120" y="24" text-anchor="middle" class="small">Playing</text>
<rect class="box hot" x="40" y="150" width="160" height="44" rx="8"/><text x="120" y="177" text-anchor="middle" class="mono">PlayScene</text>
<text x="380" y="24" text-anchor="middle" class="small">After Push(new PauseScene())</text>
<rect class="box hot" x="300" y="96" width="160" height="44" rx="8"/><text x="380" y="123" text-anchor="middle" class="mono">PauseScene</text>
<rect class="box" x="300" y="150" width="160" height="44" rx="8"/><text x="380" y="177" text-anchor="middle" class="mono">PlayScene</text>
<text x="472" y="123" class="small">updates, draws</text>
<text x="472" y="177" class="small">frozen, drawn</text>
<text x="660" y="24" text-anchor="middle" class="small">After Change(new TitleScene())</text>
<rect class="box hot" x="580" y="150" width="160" height="44" rx="8"/><text x="660" y="177" text-anchor="middle" class="mono">TitleScene</text>
<path class="line" d="M215 172 H285" marker-end="url(#ar-arr)"/>
<path class="line dash" d="M300 210 Q450 228 600 202" marker-end="url(#ar-arr)"/>
<defs><marker id="ar-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
</svg>
<figcaption>Push adds an overlay, Pop removes it, and Change replaces everything.</figcaption>
</figure>

```csharp file="snippets/architecture/Scenes.cs" region="SceneManager"
```

Three details make this manager robust:

- **Changes are deferred.** When a scene calls `Change`, `Push` or `Pop`, the manager only records the request and applies it at the start of the next update. Swapping scenes in the middle of a scene's own `Update` would unload its content while its code is still running.
- **Fades.** `Change` fades to black over a quarter of a second, swaps the scenes while the screen is black, then fades back in. Nothing updates during the fade-out, so the player can't act in a scene that's about to disappear.
- **Overlays.** Drawing starts at the highest scene that isn't an overlay, so a pause menu shows the level behind it, but a full-screen options menu pushed on top of the title screen hides it.

The `Game` class becomes tiny: it creates the manager and hands it the update and draw calls.

```csharp file="snippets/architecture/ExampleScenes.cs" region="Game1"
```

A scene that leads somewhere creates the next scene and passes it whatever it needs, such as the level number:

```csharp file="snippets/architecture/ExampleScenes.cs" region="TitleScene"
```

```csharp file="snippets/architecture/ExampleScenes.cs" region="PlayScene"
```

The pause scene is an overlay. It dims the game with a translucent rectangle and either pops itself or quits to the title:

```csharp file="snippets/architecture/ExampleScenes.cs" region="PauseScene"
```

I tested this manager with scenes that log their calls: after `Change` with a 0.25-second fade at 60 frames per second, the old scene stayed current for 15 frames, then unloaded, and the new one loaded. While the pause overlay was pushed, each frame drew the play scene and then the pause scene; after `Pop`, only the play scene.

> [!TIP]
> `Game` also has `Components`, a built-in list of `GameComponent`s that update and draw automatically (see [The game loop](game-loop.html)). It works for global services such as an input manager or an FPS counter, but scenes need control over order and lifetime, which is why most games use their own manager like this one.

## Game objects

Inside a scene, you need a way to represent the things in the world: the player, enemies, bullets, pickups. There are three common designs.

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

An **entity component system** (ECS) takes composition further, for performance. Entities are just ID numbers, components are plain data structs stored in tightly packed arrays, and all behaviour lives in *systems* that process every entity with a given set of components at once, for example "move everything that has a `Position` and a `Velocity`". Packed data makes loops over tens of thousands of entities very fast.

The price is a less direct style of programming. Use an ECS when you need very large numbers of objects, or when you like the style; don't start with one just because it's fashionable. Two actively developed C# ECS libraries that you can use with MonoGame are [Arch](https://www.nuget.org/packages/Arch) and [Friflo.Engine.ECS](https://www.nuget.org/packages/Friflo.Engine.ECS); neither depends on MonoGame, so they work on every platform.

### Which one?

| Design | Good for | Watch out for |
|---|---|---|
| Class per kind | Small games, game jams, a handful of object types | Repetition as the number of types grows |
| Base class + `World` | Most small and medium games | Deep inheritance trees |
| Components | Many object types that mix and match abilities | Finding components costs a little; communication between components needs care |
| ECS | Thousands of similar objects, simulations | A different way of thinking; more upfront structure |

Mixing is normal: Neon Swarm, the capstone project, uses separate classes and pooled arrays for its bullets and particles, because they exist in the thousands, and plain classes for everything else.

## Communication

Objects need to tell each other things: the player died, a coin was collected, the score changed. Some options, from tightest to loosest coupling:

1. **Direct references.** The enemy holds a reference to the player and calls `player.TakeDamage(1)`. Simple, clear, and fine when one object genuinely needs another.
2. **Events.** The player raises an event and doesn't care who listens. The HUD, the sound system and the achievement tracker can all react without the player knowing they exist.
3. **Services.** Shared systems are registered once and looked up where they're needed.

C# events are built into the language:

```csharp file="snippets/architecture/Communication.cs" region="Events"
```

> [!WARNING]
> An event keeps its subscribers alive. If a HUD subscribes to the player's events and is then thrown away without unsubscribing, the player keeps calling it. Unsubscribe with `-=` when a listener goes away, typically in the scene's `UnloadContent`.

MonoGame has a small service container built into `Game`. Register an object once, and anything with access to the `Game` can look it up by type:

```csharp file="snippets/architecture/Communication.cs" region="Services"
```

And sometimes a **static class** is the right answer. The `Input` helper from the [Input](input.html#a-reusable-input-helper) chapter is static because there's exactly one keyboard and the whole game reads it. Keep statics for things that really are global and have no per-level state; otherwise they become hidden dependencies that are hard to reset when a new game starts.

## A folder layout

Organise source files by what they do. A medium-sized game might look like this:

```text
Source/
├── Game1.cs                 creates the window and the scene manager
├── Core/                    reusable code that knows nothing about this game
│   ├── Input.cs
│   ├── Camera.cs
│   ├── SceneManager.cs
│   └── SpatialHash.cs
├── Scenes/
│   ├── TitleScene.cs
│   ├── PlayScene.cs
│   └── PauseScene.cs
├── World/                   the things in the game
│   ├── Player.cs
│   ├── Enemies/
│   └── Pickups/
├── UI/
└── Data/                    save files, settings, level loading
```

The `Core` folder is the beginning of your own toolkit. Code that doesn't depend on this particular game can be copied into the next one, and after a few games you'll have a personal engine built from pieces you understand completely.

## Data-driven design

Hard-coding every enemy's speed and health in C# means recompiling for every tweak. Moving those numbers into data files (JSON, or your own text format like Brick Breaker's level strings) lets you change the game without touching the code, and lets a designer who doesn't program make levels.

Start small: put tuning values in one `GameSettings` class with named fields, so they're at least in one place. Move them to a file when you find yourself tweaking them often. [Saving and loading](saving.html) covers reading JSON, [Tilemaps](tilemaps.html) loads levels made in an editor, and [Extending the content pipeline](content-extensions.html) shows how to turn your own file formats into content.

## Common mistakes

| Problem | Fix |
|---|---|
| `InvalidOperationException: Collection was modified` | Adding or removing items from a list while looping over it with `foreach`. Defer changes as `World` does, or loop backwards with `for` when removing. |
| A crash or strange behaviour right after changing scenes | The scene was swapped in the middle of its own update. Apply scene changes at a safe point, as the manager above does. |
| Memory grows every time a level is replayed | Content loaded through a `ContentManager` that's never unloaded, or textures created in code and never disposed. |
| A destroyed enemy still reacts to events | It never unsubscribed. Remove event handlers when objects go away. |
| Fixing one enemy type breaks another | A deep inheritance hierarchy. Prefer composition for abilities that mix. |
| Restarting the game keeps old state | Static fields that survive between games. Reset them explicitly, or move the state into a scene. |

## Exercises

1. Add the scene manager to Brick Breaker: split it into `TitleScene`, `PlayScene` and `GameOverScene`, with a pause overlay.
2. Add an `OptionsScene`, pushed from the title screen, that changes the music volume. Make it a non-overlay scene so the title screen is hidden behind it.
3. Make a fade to white instead of black for one particular transition, by giving `Change` a colour parameter.
4. Build a small shooter with the `World` class: the player's bullets are entities that remove themselves when they leave the screen. Show `World.Count` on screen to check that they really are removed.
5. Rewrite the rocket with components: a `Velocity`, a `Fuse` component that raises an event when it runs out, and a `SpriteRenderer`.
