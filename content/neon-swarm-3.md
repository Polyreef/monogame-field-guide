---
title: "Neon Swarm, part 3: collisions, scoring and testing"
nav: "Part 3: collisions and testing"
description: The last Neon Swarm chapter. Collisions through MonoGame.Extended's collision world, enemies that push each other apart, swept tests so fast bullets can't skip small enemies, scoring with a multiplier, losing lives with slow motion and a safe respawn, a mode in which the game plays itself for testing, measured performance, packaging, and ideas to take the game further.
level: advanced
---

At the end of [part 2](neon-swarm-2.html), the bullets flew straight through everything. This part makes them hit, and turns the moving pieces into a game: points, lives, a game over. Then it lets the game play itself, which is how its difficulty and performance were tested.

Start by deleting the five temporary methods at the end of `PlayScreen`. The rest of this part writes the real ones.

## A world for collisions {#a-grid-for-collisions}

Every enemy that has arrived is in the [collision world](collision.html#many-objects-spatial-hashing) already: `UpdateEnemies` puts it there and tells the world that everything has moved. From then on, the world answers questions. The simplest one is which enemies overlap each other:

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="Separate"
```

Each pair comes with the shortest push that would separate the two, and each enemy takes half of it. Without this method, chasers that follow the same ship end up stacked on the same spot and look like one enemy. With it, they spread into a pack.

With 60 enemies, comparing every pair would take 1,770 checks per frame. The world divides the arena into cells, and only compares enemies that share one.

`Update` calls this method after the bullets and the ship have had their turn. The enemies have moved a little by the end of it, but the world still has their old places. That's fine, because the next frame starts with everything moving, and with another `RebuildDynamicLayers`.

## Bullets that can't miss

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="Shoot"
```

At 1,150 units per second, a bullet moves 19 units per frame, and a shard's hitbox is only about 13 units across. If you only checked where the bullet is each frame, a shard could sit between two of its positions and never be touched: [tunnelling](collision.html#tunnelling). So each bullet checks everything it swept over in this frame, from `Previous` to `Position`. A circle that moves in a straight line covers the shape of a **capsule**: a rectangle with a half circle at each end. MonoGame.Extended has that shape, and it can test it against the enemies' circles.

`FindHit` does this in two steps. `QueryCandidates` returns the enemies whose surrounding boxes touch the box around the capsule. That's quick, but not exact. `Intersects` then tests the real shapes. The bullets themselves never enter the world: they only ask about a place.

On a hit, the enemy takes damage and a push in the bullet's direction, so hits visibly shove enemies back. If it survives, sparks fly back the way the bullet came and a hit sound plays, at most two at a time. Either way, the bullet is removed. The loop goes backwards, because removing a bullet moves the last one into its place.

An enemy that has just been destroyed is still in the world until the end of the frame. The pattern `actor is Enemy { IsDead: false } enemy` skips it, so a second bullet can fly on and hit the enemy behind it.

## Destroying enemies and scoring

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="Destroy"
```

`Destroy` is where many small effects come together, which is typical of [game feel](game-feel.html#particles-sound-and-small-touches): particles, a flash, a sound panned towards the enemy's side of the screen, and a little screen shake. The shake grows with the square of the trauma, so one explosion's 0.12 hardly moves the screen, but a group destroyed at once adds up to a real shake.

Only enemies destroyed by the player score points and release shards. Enemies cleared away when the ship is hit explode too, but give nothing: a lost life shouldn't fill the arena with shards, or reward the player.

`AddScore` multiplies the points by the multiplier, raises the multiplier every 20 kills, and awards extra lives.

`RemoveDeadEnemies` takes destroyed enemies out of the list and out of the world, and then adds the shards that waited in `_spawned` to both. It runs after all the loops over enemies are finished, because the world doesn't allow changes while you go through its pairs: that throws an `InvalidOperationException`, just like changing a list inside a `foreach`.

## Losing a life

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="ShipHit"
```

The ship asks the same question as the bullets, with a circle instead of a capsule.

Losing a life is the biggest moment in the game, so it gets the biggest effects: 150 particles, heavy screen shake and a second of slow motion. Then the enemies within 350 units of the ship explode, the multiplier drops back to ×1, and soon after, the ship returns, blinking and invulnerable for 2.5 seconds. Clearing the area matters: respawning into the same swarm that just destroyed the ship would cost another life before the player could react, which feels unfair even when it's the player's fault.

After the last life, the game waits 2.5 seconds, so the explosion can play out, then fades the music and the screen and moves to the game-over screen. The play screen keeps running while it fades out, so `_isOver` makes sure that this happens only once.

The game is complete. Run it:

```bash
dotnet run --project Platforms/DesktopGL
dotnet run --project Platforms/DesktopVK     # the Vulkan version
```

## The game plays itself

Testing a game like this by hand is slow. Reaching wave 15 takes five minutes or more of good play, and the bugs that matter hide in situations that are hard to set up on purpose: a splitter destroyed right next to the ship, the last life lost while shards are flying, a thousand particles at once. So the game has a mode in which it plays itself.

`PlayScreen` gives subclasses a little access:

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="Subclasses"
```

And a subclass replaces the player:

```csharp file="projects/NeonSwarm/Source/Screens/AutoPilotScreen.cs" title="Source/Screens/AutoPilotScreen.cs" region="AutoPilot"
```

The autopilot is deliberately an imperfect player. It makes a decision five times a second and keeps it in between, as if it had a reaction time; it misses its aim by up to 14 degrees; it only dodges enemies that come within 150 units. A perfect robot would test nothing about whether people can play the game. Everything else, from the collisions to the waves and the game over, is the real game, because the only thing replaced is `ReadInput`. Its scores don't enter the high score table, and since it doesn't read `Game.IsActive`, it keeps playing while its window is in the background.

`FirstScreen`, the method from part 1, now chooses the autopilot when the game is started with `--autoplay`:

```csharp file="projects/NeonSwarm/Source/NeonSwarmGame.cs" title="Source/NeonSwarmGame.cs" region="FirstScreen"
```

```bash
dotnet run --project Platforms/DesktopGL -- --autoplay
```

The `--` separates the options for `dotnet run` from the arguments passed to the game.

### What testing found

While this guide was written, a test program ran the game with robot players for hours of game time. It muted the sound, turned off vsync and ran four updates per frame, so that a whole game took about five seconds instead of six minutes. It logged the wave, the number of enemies, bullets and particles, the memory allocated, and the time that every single update and draw took. It found real problems:

- **The game was too easy.** An early version gave an extra life every 75,000 points, with no limit. A test pilot survived for 20 minutes, reached wave 34 and had collected 50 lives. Now extra lives come every 100,000 points, up to five, and the waves are larger.
- **Too many draw calls.** The logs showed up to 145 of them, which led to the texture sorting from part 2. Now it's 23 at most.
- **Hidden garbage.** The wave director first took the spawning method as a delegate, which allocates 64 bytes every frame. It now returns the group instead. The HUD set all its values in every frame, and created 1,400 bytes.
- **Single slow frames.** The average time per frame looked perfect, but one frame took 130 milliseconds, exactly when the game was over, and another took 20 at the first kill. Both times, letters were being made in the middle of the game. Now that happens while it loads: see `SetUp` in part 1 and `WarmUp` in part 2.

The last one is typical, and it's why it pays to log the **worst** frame and not just the average. Nobody sees an average. Everybody sees a game that stands still for an eighth of a second.

With the final values, the autopilot above played 33 games. It lost its last life in waves 11 to 19, after four to nine minutes. People play differently from robots, better at some things and worse at others, so treat those numbers as a starting point, and tune `Tuning.cs` after watching real players.

### How fast is it?

The same logs measured the performance, on a laptop with an AMD Ryzen 7 8840HS processor and its integrated Radeon 780M graphics, in a Debug build:

| Measurement | Result |
|---|---|
| CPU time per update | Typically 0.05 ms, and under 0.5 ms in 99 of 100 updates |
| CPU time per draw | Typically 0.15 ms, and under 1 ms in 99 of 100 frames |
| In the busiest frames | Up to 1,200 sprites, 60 enemies and 1,000 particles, in 23 draw calls |
| Memory allocated per update | 7 to 8 KB, almost all of it by the collision world |
| Memory allocated per draw | About 600 bytes |
| Garbage collections | One about every 15 seconds, of about 1 ms each |

A frame at 60 FPS has 16.7 ms, and the game uses well under one of them. Most of that comes from habits the [Performance](performance.html) chapter recommends: a reused array for the bullets, texts that only change when their value does, and batches sorted to avoid texture switches.

The memory is the price of a ready-made collision world, which creates new lists for its answers. Is that too much? The table says no: a millisecond every 15 seconds can't be seen. If your swarm has thousands of enemies, measure again. A grid of your own that reuses its lists would create no garbage at all, but it's also more code to write and to test.

## Shipping it

The packaging script from [Publishing](publishing.html#a-packaging-script) works with two changed settings:

```bash
GAME="Neon Swarm"              # the AssemblyName from Resources/Identity.props
PROJECT="Platforms/DesktopGL"
```

Before you publish anything, change the `ApplicationId` in `Resources/Identity.props` from `com.companyname.neonswarm` to an identifier of your own, and replace the default icons in `Resources/`. The game contains the work of other people now, so ship the licences of its libraries too. All of them are generous: MIT for MonoGame.Extended, Apos.Input and Gum, zlib for FontStashSharp. They only ask that their text stays with the code.

The [Publishing](publishing.html) chapter covers the rest: self-contained builds for each system, Mac app bundles, itch.io and Steam.

## Ideas to extend it

Some ideas, roughly from easiest to hardest:

1. **Rumble.** Shake the gamepad when the ship is hit, and briefly when a splitter breaks (see [Rumble](input.html#rumble)).
2. **Keys to choose.** Add a screen where players can change the keys. `Controls.Rebind` does the work, and the settings already save the result (see [Rebinding](input.html#rebinding)).
3. **Power-ups.** Let destroyed enemies sometimes drop a pickup that the ship collects: a wider spread of bullets, faster firing or a shield, each for ten seconds.
4. **A new enemy.** A turret that keeps its distance and fires slow bullets at the ship. Enemy bullets need their own `Bullets` object and a check against the ship.
5. **Bloom.** Draw the world into a render target, blur its bright parts with a shader, and add them back on top for a real neon glow (see [Post-processing](shaders.html#post-processing)).
6. **A boss every five waves.** One big enemy with a health bar, several attack patterns, and a reward for beating it.
7. **Touch controls.** Two virtual sticks for Android and iOS, from [Mobile, consoles and the web](mobile-console-web.html#touch-controls).
8. **Two players.** A second ship for the second gamepad. `PlayerInput` and the ship already don't care where their input comes from.

## Where to go from here

You've built complete games now, and seen most of what MonoGame offers along the way. Some next steps:

- **Make something of your own.** A small, finished game teaches more than a large, unfinished one. Game jams, such as the many hosted on itch.io, are a good way to practise finishing.
- **Keep the reference close.** The [cheat sheet](cheat-sheet.html) has the common code in one page, and the [glossary](glossary.html) explains the terms.
- **Use the community's work.** [Libraries, tools and resources](ecosystem.html) lists what's available, from the libraries in this game to editors and free assets.
- **Read other people's code.** [Games and projects to explore](projects-to-explore.html) has commercial and open-source games, official samples, and games you can write mods for. MonoGame's own [NeonShooter](https://github.com/MonoGame/MonoGame.Samples/tree/HEAD/NeonShooter) sample is a relative of this one, with a grid that bends around the action.
