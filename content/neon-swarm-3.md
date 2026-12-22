---
title: "Neon Swarm, part 3: collisions, scoring and testing"
nav: "Part 3: collisions and testing"
description: The last Neon Swarm chapter. Collisions through a spatial hash, enemies that push each other apart, swept tests so fast bullets can't skip small enemies, scoring with a multiplier, losing lives with slow motion and a safe respawn, a mode in which the game plays itself for testing, measured performance, packaging, and ideas to take the game further.
level: advanced
---

At the end of [part 2](neon-swarm-2.html), the bullets flew straight through everything. This part makes them hit, and turns the moving pieces into a game: points, lives, a game over. Then it lets the game play itself, which is how its difficulty and performance were tested.

Start by deleting the six temporary methods at the end of `PlayScene`. The rest of this part writes the real ones.

## A grid for collisions

Every collision check in the game goes through the spatial hash from the [Collision](collision.html#many-objects-spatial-hashing) chapter:

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="Hash"
```

Every frame, the hash is emptied and each active enemy is inserted with the rectangle around its circle. The cells are 64 pixels, about twice an enemy's size, so each enemy touches between one and four cells. Enemies that are still arriving aren't inserted at all, which is all it takes to make them impossible to hit or be hit by.

`Bounds` rounds outwards: down for the corner, up for the size, plus a pixel. A rectangle one pixel too small could miss a cell that the circle touches, and with it a collision.

`SeparateEnemies` is the first user of the hash. Each enemy looks up its neighbours, and if two overlap, each moves half of the overlap away from the other. Without it, chasers that follow the same ship end up stacked on the same spot and look like one enemy. With it, they spread into a pack. With 70 enemies, comparing every pair would take 2,415 checks per frame; the hash only compares enemies in the same cells.

## Bullets that can't miss

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="Shoot"
```

At 1,150 pixels per second, a bullet moves 19 pixels per frame, and a shard's hitbox is only about 13 pixels across. Checking only where the bullet is each frame, a shard could sit between two of its positions and never be touched: [tunnelling](collision.html#tunnelling). So each bullet checks the whole line it travelled this frame, from `Previous` to `Position`. That's a **sweep**, the most precise of the fixes listed in the Collision chapter, and for a point against a circle it's only a few lines:

1. Project the circle's centre onto the line with a dot product. That gives how far along the line the closest point is, as a fraction: 0 at the start, 1 at the end.
2. Clamp the fraction between 0 and 1, so the closest point stays on the line segment.
3. Compare the squared distance from that point to the centre with the squared radius. Comparing squares gives the same answer without a square root.

The radius used is the enemy's plus the bullet's, which is the same as testing a circle the size of the bullet against the enemy.

On a hit, the enemy takes damage and a push in the bullet's direction, so hits visibly shove enemies back. If it survives, sparks fly back the way the bullet came and a hit sound plays, at most two at a time. Either way the bullet is removed, and `break` ends the search, because one bullet can only hit one enemy. The outer loop goes backwards, because removing a bullet moves the last one into its place.

## Destroying enemies and scoring

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="Destroy"
```

`Destroy` is where many small effects come together, which is typical of [game feel](game-feel.html#particles-sound-and-small-touches): particles, a flash, a sound panned towards the enemy's side of the screen, and a little screen shake. The shake grows with the square of the trauma, so one explosion's 0.12 hardly moves the screen, but a group destroyed at once adds up to a real shake.

Only enemies destroyed by the player score points and release shards. Enemies cleared away when the ship is hit explode too, but give nothing: a lost life shouldn't fill the arena with shards, or reward the player.

`AddScore` multiplies the points by the multiplier, raises the multiplier every 20 kills, and awards extra lives. The HUD strings are rebuilt here, the only place the score changes, so drawing the HUD allocates nothing.

`RemoveDeadEnemies` removes destroyed enemies in one call, then adds the shards waiting in `_spawned`. The lambda `enemy => enemy.IsDead` doesn't use any variable from around it, so the compiler creates it once and reuses it: no allocation per frame.

## Losing a life

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="ShipHit"
```

The ship checks the enemies in its cells with the circle test from the Collision chapter, comparing squared distances.

Losing a life is the biggest moment in the game, so it gets the biggest effects: 150 particles, heavy screen shake and a second of slow motion. Then the enemies within 350 pixels of the ship explode, the multiplier drops back to ×1, and soon after, the ship returns, blinking and invulnerable for 2.5 seconds. Clearing the area matters: respawning into the same swarm that just destroyed the ship would cost another life before the player could react, which feels unfair even when it's the player's fault.

After the last life, the game waits 2.5 seconds, so the explosion can play out, then fades the music and the screen and moves to the game-over scene.

The game is complete. Run it:

```bash
dotnet run --project Platforms/DesktopGL
dotnet run --project Platforms/DesktopVK     # the Vulkan version
```

## The game plays itself

Testing a game like this by hand is slow. Reaching wave 15 takes five minutes or more of good play, and the bugs that matter hide in situations that are hard to set up on purpose: a splitter destroyed right next to the ship, the last life lost while shards are flying, a thousand particles at once. So the game has a mode in which it plays itself.

`PlayScene` gives subclasses a little access:

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="Subclasses"
```

And a subclass replaces the player:

```csharp file="projects/NeonSwarm/Source/Scenes/AutoPilotScene.cs" title="Source/Scenes/AutoPilotScene.cs" region="AutoPilot"
```

The autopilot is deliberately an imperfect player. It makes a decision five times a second and keeps it in between, as if it had a reaction time; it misses its aim by up to 14 degrees; it only dodges enemies that come within 150 pixels. A perfect robot would test nothing about whether people can play the game. Everything else, from the collisions to the waves and the game over, is the real game, because the only thing replaced is `ReadInput`. Its scores don't enter the high score table, and since it doesn't read `Game.IsActive`, it keeps playing while its window is in the background.

`FirstScene`, the method from part 1, now chooses the autopilot when the game is started with `--autoplay`:

```csharp file="projects/NeonSwarm/Source/NeonSwarmGame.cs" title="Source/NeonSwarmGame.cs" region="FirstScene"
```

```bash
dotnet run --project Platforms/DesktopGL -- --autoplay
```

The `--` separates the options for `dotnet run` from the arguments passed to the game.

### What testing found

While this guide was written, a test program ran the game with robot players for well over an hour of game time: it muted the sound, ran four updates per frame to play four times faster than real time, and logged the wave, the number of enemies, bullets and particles, the time spent updating and drawing, and the memory allocated, every second of game time. It found real problems:

- **The game was too easy.** An early version gave an extra life every 75,000 points, with no limit. A test pilot survived for 20 minutes, reached wave 34 and had collected 50 lives. Now extra lives come every 100,000 points, up to five, and the waves are larger.
- **Over a hundred draw calls.** The logs showed up to 141 draw calls for about 650 sprites, which led to the texture sorting from part 2: 9 to 11 draw calls.
- **A hidden allocation.** The wave director first took the spawning method as a delegate, which allocates 64 bytes every frame. It now returns the group instead.

With the final values, the autopilot above lost its first life in waves 9 to 11 and its last in waves 15 to 21, after five and a half to nine and a half minutes, in three runs. People play differently from robots, better at some things and worse at others, so treat those numbers as a starting point, and tune `Tuning.cs` after watching real players.

### How fast is it?

The same logs measured the performance, on a laptop with an AMD Ryzen 7 8840HS processor and its integrated Radeon 780M graphics, in a Debug build:

| Measurement | Result |
|---|---|
| CPU time per update | 0.02 to 0.10 ms |
| CPU time per draw | 0.1 to 0.4 ms, with up to about 650 sprites |
| Draw calls per frame | 9 to 11 |
| Memory allocated per update | Usually 20 to 60 bytes on average: new enemies, sound instances and score strings |
| Memory allocated per draw | 0 bytes, after the first few seconds |

A frame at 60 FPS has 16.7 ms, and the game uses well under one of them. A few dozen bytes per frame is so little that the garbage collector rarely has any work to do. None of this needed clever optimisation; it comes from habits the [Performance](performance.html) chapter recommends: reused arrays instead of new objects, strings built only when they change, a spatial hash instead of checking every pair, and batches sorted to avoid texture switches.

## Shipping it

The packaging script from [Publishing](publishing.html#a-packaging-script) works with two changed settings:

```bash
GAME="Neon Swarm"              # the AssemblyName from Resources/Identity.props
PROJECT="Platforms/DesktopGL"
```

Before you publish anything, change the `ApplicationId` in `Resources/Identity.props` from `com.companyname.neonswarm` to an identifier of your own, and replace the default icons in `Resources/`. The [Publishing](publishing.html) chapter covers the rest: self-contained builds for each system, Mac app bundles, itch.io and Steam.

## Ideas to extend it

Some ideas, roughly from easiest to hardest:

1. **Rumble.** Shake the gamepad when the ship is hit, and briefly when a splitter breaks (see [Rumble](input.html#rumble)).
2. **An options screen.** Music and effects volume, screen shake strength and fullscreen, saved with the settings code from [Saving](saving.html#settings-and-key-bindings). `ScreenShake` already has a `Strength` for players who want less shaking.
3. **Power-ups.** Let destroyed enemies sometimes drop a pickup that the ship collects: a wider spread of bullets, faster firing or a shield, each for ten seconds.
4. **A new enemy.** A turret that keeps its distance and fires slow bullets at the ship. Enemy bullets need their own `Bullets` object and a check against the ship.
5. **Bloom.** Draw the world into a render target, blur its bright parts with a shader, and add them back on top for a real neon glow (see [Post-processing](shaders.html#post-processing)).
6. **A boss every five waves.** One big enemy with a health bar, several attack patterns, and a reward for beating it.
7. **Touch controls.** Two virtual sticks for Android and iOS, from [Mobile, consoles and the web](mobile-console-web.html#touch-controls).
8. **Two players.** A second ship for the second gamepad. `PlayerInput` and the ship already don't care where their input comes from.

## Where to go from here

You've built two complete games, and seen most of what MonoGame offers along the way. Some next steps:

- **Make something of your own.** A small, finished game teaches more than a large, unfinished one. Game jams, such as the many hosted on itch.io, are a good way to practise finishing.
- **Keep the reference close.** The [cheat sheet](cheat-sheet.html) has the common code in one page, and the [glossary](glossary.html) explains the terms.
- **Use the community's work.** [Libraries, tools and resources](ecosystem.html) lists what's available, from UI and physics libraries to editors and free assets.
- **Read other people's code.** The official [MonoGame samples](https://github.com/MonoGame/MonoGame.Samples) are complete games, and the MonoGame source code answers questions no documentation does.
