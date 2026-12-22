---
title: "Neon Swarm, part 2: the ship and the swarm"
nav: "Part 2: ship and swarm"
description: The second Neon Swarm chapter. Input as intentions rather than keys, a ship with smooth movement and frame-rate-independent firing, bullets in a reusable array, particle effects that change colour and direction, points that float up, four enemies built on one base class, waves of groups, a look-ahead camera with shake, a HUD, and drawing a thousand glowing sprites in about 20 draw calls.
level: advanced
---

[Part 1](neon-swarm-1.html) built everything around the game: the libraries, the look, the menus and the high scores. This part fills the arena. By the end, the ship flies and shoots, enemies arrive in waves and chase it, and the camera follows the action. Collisions come in [part 3](neon-swarm-3.html).

## What the player wants

The ship shouldn't care whether the player uses a keyboard, a mouse or a gamepad. It only needs to know what the player *wants*: a direction to move, a direction to aim, whether to fire. So that's what it gets:

```csharp file="projects/NeonSwarm/Source/World/Ship.cs" title="Source/World/Ship.cs" region="PlayerInput"
```

A `record struct` is a small value type that the compiler completes with a constructor, equality and a readable `ToString`. Because it's a struct, creating one every frame allocates nothing. The play screen fills it from the devices; the ship reads it. This split takes the [Actions, not keys](input.html#actions-not-keys) idea from the Input chapter one step further, and it pays off in part 3, where a test program flies the ship by producing its own `PlayerInput`.

## The ship

```csharp file="projects/NeonSwarm/Source/World/Ship.cs" title="Source/World/Ship.cs" region="Ship"
```

**Movement** uses the smoothing formula from [Following smoothly](animation.html#following-smoothly): each frame, the velocity moves part of the way towards the velocity the player asks for. With an acceleration of 14, that's 21% of the remaining difference per frame at 60 FPS, and 90% of full speed after about 0.16 seconds, at any frame rate. Releasing the stick glides the ship to a stop just as quickly. The result feels responsive without being twitchy.

**Firing** keeps the leftover time. The simple version, resetting the timer to 0.09 seconds after every shot, can only fire on a frame, so at 60 FPS it fires every sixth frame: every 0.1 seconds instead of 0.09, and a different rate at other frame rates. Adding the interval to the timer instead, which may be slightly negative, carries the remainder into the next shot, so the average is exactly 0.09 seconds everywhere. When the player stops firing, the timer stops at zero, so the next shot comes at once.

Each shot fires **two bullets**, six units either side of the nose, each turned by a random angle of up to 2°. The spread makes the stream look alive and catches enemies that are almost, but not quite, in line.

## Bullets

Up to 22 bullets a second are created, and each lives about a second. That's a lot of objects, but they're all the same size and short-lived: an ideal case for an array of structs.

```csharp file="projects/NeonSwarm/Source/World/Bullets.cs" title="Source/World/Bullets.cs" region="Bullets"
```

A fixed array, a count, and removal by moving the last bullet into the gap: firing a new bullet overwrites a slot that's already there, so nothing is allocated, and the garbage collector never has to clean up after the bullets. It's an [object pool](performance.html#object-pools) in its simplest form.

The indexer returns `ref Bullet`: a reference to the struct inside the array, not a copy. Code that does `ref Bullets.Bullet bullet = ref _bullets[i]` and changes `bullet.Position` changes the bullet itself. Each bullet also remembers its `Previous` position, which part 3 uses to catch bullets that would otherwise fly through small enemies.

## Particle effects

The explosions, sparks and engine trail use MonoGame.Extended's particles, as in the [Particles](particles.html) chapter:

```csharp file="projects/NeonSwarm/Source/World/Effects.cs" title="Source/World/Effects.cs" region="Effects"
```

There are only three effects, although there are four colours of explosions in several sizes, and sparks that fly in every direction. An emitter reads its `Parameters` and its `Profile` only at the moment when it creates particles. So one effect can serve them all: change the colour, the number of particles or the direction just before `Trigger`, and particles that are already flying stay as they are.

- **`AutoTrigger = false`** makes the effects wait for `Trigger`. Without it, they'd also make particles by themselves, over and over.
- **An explosion has two emitters**: streaks that fly apart, and one big, bright glow that's gone after 0.18 seconds.
- **The trail** gets a line instead of a point. The library spreads the dots along it, so the trail has no gaps when the ship is fast.
- **`BackToFront`** isn't about how it looks here. With the default order, the library allocates memory in every frame as soon as there are more than 1,024 particles in one emitter (see [Performance](particles.html#performance)).

The library has ready-made modifiers for drag, colour, size and opacity, but none that turns particles into streaks. You can write your own:

```csharp file="projects/NeonSwarm/Source/World/Effects.cs" title="Source/World/Effects.cs" region="Streak"
```

A modifier is handed the living particles, about 60 times a second, and may change anything about them. This one turns each particle into the direction it flies, and stretches it along that direction. Fast particles become long streaks, and shrink back to dots as the drag slows them down. The library keeps its particles in unmanaged memory, outside the reach of the garbage collector, and hands them out as pointers. That's what the word `unsafe` and the `AllowUnsafeBlocks` line from part 1 are for. It sounds worse than it is: this code only reads and writes the fields of the particle that it was given.

### Points that float up

Every destroyed enemy shows how many points it was worth, and a high multiplier makes the number bigger:

```csharp file="projects/NeonSwarm/Source/World/ScorePopups.cs" title="Source/World/ScorePopups.cs" region="ScorePopups"
```

This is a second kind of short-lived object, but a `List` is good enough for it: there are never more than a few, and each is a struct with a text that has to be created anyway. The position isn't changed at all while the text floats up. `Draw` works it out from the popup's age, with the [easing](animation.html#tweening-from-a-to-b-over-time) formula "fast at first, then slower".

`WarmUp` avoids a small stutter. FontStashSharp makes the picture of a letter when it's first drawn, in each size. That saves memory, but it took 20 milliseconds when the first enemy exploded: more than a frame, in the middle of the action. So the play screen draws all ten digits and the plus sign once in every size, with a transparent colour, while it's still loading.

## Enemies

Four kinds of enemy share most of their code: position, velocity, health, the arrival warning, bouncing off walls, flashing when hit, and drawing. That shared part is a base class, and each kind fills in only how it moves:

```csharp file="projects/NeonSwarm/Source/World/Enemies.cs" title="Source/World/Enemies.cs" region="Enemy"
```

`Update` runs the same steps for every enemy and calls the abstract `Steer` in the middle, where the kinds differ. This shape has a name, the *template method* pattern, and it's the [base class](architecture.html#a-base-class) approach from Architecture.

Some details:

- **The arrival warning.** For 0.9 seconds after it's created, an enemy only counts down: it doesn't move, can't hurt the ship and can't be shot. It's drawn shrinking from three times its size and blinking, so the player sees exactly where it will appear. Without it, enemies would appear on top of the ship and destroy it with no chance to react, which feels unfair even when it's rare.
- **`ICollisionActor`** has two members, `Id` and `Shape`, and it's all that MonoGame.Extended's collision world wants to know. Part 3 uses it.
- **A forgiving hitbox.** `Radius` is 42% of the sprite's width, a bit smaller than the shape. Near misses that look like misses should count as misses (see [Hitboxes](collision.html#hitboxes)).
- **Bouncing.** An enemy that crosses an edge is moved back inside, and its velocity is set to point away from that wall. Setting the direction, rather than reversing it, matters when the enemy is already heading back inside, for example after a bullet pushed it over the edge: reversing would turn it around, into the wall.
- **`Create`** turns an `EnemyKind` into the right class with a `switch` expression, so the wave code only deals with kinds.

The wanderer drifts and swings:

```csharp file="projects/NeonSwarm/Source/World/Enemies.cs" title="Source/World/Enemies.cs" region="Wanderer"
```

Its heading is read back from its velocity every frame, then turned a little. That's why bouncing works without any extra code: the base class reverses the velocity, and the wanderer simply carries on in the new direction.

The chaser steers towards the ship:

```csharp file="projects/NeonSwarm/Source/World/Enemies.cs" title="Source/World/Enemies.cs" region="Chaser"
```

It doesn't point straight at the ship; its velocity turns gradually towards it, with the same smoothing formula the ship uses. A chaser that's already moving takes time to change direction, so it overshoots when the player dodges. Chasers also start at half the ship's speed. Both choices make them threatening in groups but beatable one at a time, which is what makes them fun to play against.

The splitter weaves towards the ship, and leaves three shards when it's destroyed:

```csharp file="projects/NeonSwarm/Source/World/Enemies.cs" title="Source/World/Enemies.cs" region="Splitter"
```

The weave adds a sideways vector, at right angles to the direction of the ship, that swings back and forth with a sine wave. In `OnDestroyed`, the three shards fly out 120° apart and then curve back towards the ship. Shards have no warning: they're already there. Destroying a splitter at close range is a risk the player learns to avoid.

## Waves

The wave director decides what arrives and when:

```csharp file="projects/NeonSwarm/Source/World/Waves.cs" title="Source/World/Waves.cs" region="Waves"
```

A wave is a recipe that grows with the wave number: wave 1 is nine wanderers; wave 2 adds three chasers; wave 3 adds two splitters; wave 10 has 36 wanderers, 27 chasers and 9 splitters. The recipe is split into groups of a few enemies, the groups are shuffled so the kinds arrive mixed, and a group arrives roughly every two seconds, a little faster each wave. The next wave starts when the last enemy is gone, after a banner announcing it. Enemies also get 5% faster each wave, up to 60% faster.

`Update` reports a group through two `out` parameters instead of calling a method you pass in. That's deliberate. Passing a method of the play screen, as in `_waves.Update(dt, count, SpawnGroup)`, converts it into a delegate object, and for a method that uses `this`, C# creates a new delegate on every call. Measured: 64 bytes per call, 60 times a second, for nothing. Returning the result avoids the allocation, and it's simpler to read too.

## The play screen {#the-play-scene}

The play screen runs the game. It's the longest file, so this part covers the movement and drawing, and part 3 adds collisions. Delete the placeholder from part 1, and start with the fields:

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="Fields"
```

`_spawned` exists because a list can't be changed while a `foreach` loop is going through it: shards from a splitter that's destroyed in the middle of a loop wait in `_spawned` and join `_enemies` afterwards.

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="Setup"
```

- **`DrawWhenInactive`** keeps the arena visible behind the pause menu.
- **`_world`** is the library's [collision world](collision.html#many-objects-spatial-hashing), with one layer for the enemies. Its cells are 64 units wide, about twice an enemy's size.
- **The camera's bounds** are the arena plus 80 units on each side, so the glowing border comes into view near the edges, and hardly more.
- **`OnActivated`** runs when the screen opens, and again whenever the pause menu closes. The player may have been in the options in the meantime, so this is the place to read the strength of the screen shake.
- **`UnloadContent`** runs when the screen closes for good. Particles live outside the garbage collector's reach, so the screen frees them itself.

`Update` is a list of steps in a deliberate order:

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="Update"
```

Everything moves first; then the collisions in part 3 see where things ended up this frame; then dead enemies are removed and new ones arrive; the camera goes last, so it follows the ship's final position and never lags a frame behind. The effects are updated after everything that can start one.

After the ship is hit, the world runs at a third of its speed for a second while the explosion plays out ([slow motion](game-feel.html#hitstop-and-slow-motion)). The camera keeps real time, so the screen shake doesn't slow down with it.

### Reading the devices

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="ReadInput"
```

- **The right stick wins when it's pushed**, and firing while it's pushed is what twin-stick players expect. Using it hides the crosshair; moving or clicking the mouse brings it back. The game switches devices as soon as the player does, without a setting.
- **The mouse needs a conversion.** Its position is in pixels of the window, and the ship's is in units of the arena. The camera's [`ScreenToWorld`](camera.html#the-mouse-in-the-world) takes care of everything in between: where the camera is, how much the view is scaled, and the bars at the sides.
- **The game pauses itself when the player switches to another window** (`Game.IsActive` is false), so the swarm can't destroy the ship while they read a message (see [Focus](input.html#focus)).
- **The method is `virtual`**, so a subclass can replace the devices entirely. Part 3 uses this for automated testing.

### The ship's update

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="UpdateShip"
```

While the ship is destroyed, a timer counts down to its respawn, as long as lives remain. The engine is a bit behind the ship's position, opposite to its velocity, and the trail covers the way that the engine has moved in this frame. It only appears above 60 units per second, so a ship that stands still doesn't smoke.

### The enemies' update

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="UpdateEnemies"
```

An enemy joins the collision world when its warning ends, and that's all it takes to make it impossible to hit, or be hit by, before. The world doesn't notice when its actors move, so `RebuildDynamicLayers` tells it to look again.

### Spawning a group

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="SpawnGroup"
```

A group appears around a random point at least 380 units from the ship. Trying random points until one fits is a simple, common technique; the attempt limit makes sure it can't loop forever in a corner case, such as an arena too small for any point to qualify.

### The camera

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="Camera"
```

The camera follows a point 90 units ahead of the ship, in the aiming direction, so the player sees more of the space they're shooting into. `Follow` is the method from the [Camera](camera.html#following-the-player) chapter. The [screen shake](game-feel.html#screen-shake) doesn't touch the camera: it's only added to the matrix when the picture is drawn. That way it can't build up over time or push the camera out of the arena.

### Drawing

```csharp file="projects/NeonSwarm/Source/Screens/PlayScreen.cs" title="Source/Screens/PlayScreen.cs" region="Draw"
```

The arena comes first, normally. Everything after it adds light, and addition gives the same result in any order, so the batch with the ship, the bullets and the enemies uses `SpriteSortMode.Texture`. SpriteBatch then groups the sprites by texture instead of drawing them in the order they were submitted.

That matters because every enemy alternates between two textures, the glow and its shape, and every texture change ends a batch (see [Draw calls and batching](performance.html#draw-calls-and-batching)). In the busiest moments of my tests, with about a thousand sprites in the whole picture, the game needed up to **145** draw calls without the sorting, and at most **23** with it. The picture is the same. This only works because everything in that batch is additive: sprites that cover each other must be drawn in order, and sorting would mix them up.

The particles have a batch of their own, inside `Effects.Draw`, and the points a third one, because they should cover what's behind them to stay readable. The crosshair is drawn with the camera's normal matrix. If it shook with the arena, it would no longer be where the mouse is, and that's where the ship shoots.

### The HUD {#the-hud}

The score, the multiplier, the wave and the lives are UI, so they're Gum controls in the screen's `Ui` panel:

```csharp file="projects/NeonSwarm/Source/UI/Hud.cs" title="Source/UI/Hud.cs" region="Hud"
```

The anchors keep everything in its corner, whatever the window's shape. The HUD belongs to the window, not to the view: in a very wide one, the score moves out onto the black bar and leaves the arena free.

`Update` is called in every frame, but it only touches what has changed. The first version set everything every time, and although all the values were the same, that created 1,400 bytes of garbage per frame. Now it's about 100, mostly for the new score texts.

## Try it

The update calls five methods that part 3 writes. To run the game now, add empty versions at the end of the `PlayScreen` class:

```csharp file="snippets/neon-swarm-2-checkpoint/Stubs.cs" region="Stubs" title="Source/Screens/PlayScreen.cs"
```

The compiler warns about a few fields that aren't used yet, such as `_kills` and `_nextExtraLife`; part 3 uses them. Run the game and start playing: the ship flies, the guns fire, the trail streams behind the ship, the camera looks ahead, and the first wave's enemies appear with their warning and close in. Bullets pass straight through them, and nothing can hurt you yet. Because nothing ever dies, the first wave never ends.

In [part 3](neon-swarm-3.html), the bullets start to hit.
