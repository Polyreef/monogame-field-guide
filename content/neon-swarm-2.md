---
title: "Neon Swarm, part 2: the ship and the swarm"
nav: "Part 2: ship and swarm"
description: The second Neon Swarm chapter. Input as intentions rather than keys, a ship with smooth movement and frame-rate-independent firing, bullets in a reusable array, particle effects, four enemies built on one base class, waves of groups, a look-ahead camera with shake, and drawing hundreds of glowing sprites in about ten draw calls.
level: advanced
---

[Part 1](neon-swarm-1.html) built everything around the game: the toolkit, the look, the menus and the high scores. This part fills the arena. By the end, the ship flies and shoots, enemies arrive in waves and chase it, and the camera follows the action. Collisions come in [part 3](neon-swarm-3.html).

## What the player wants

The ship shouldn't care whether the player uses a keyboard, a mouse or a gamepad. It only needs to know what the player *wants*: a direction to move, a direction to aim, whether to fire. So that's what it gets:

```csharp file="projects/NeonSwarm/Source/World/Ship.cs" title="Source/World/Ship.cs" region="PlayerInput"
```

A `record struct` is a small value type that the compiler completes with a constructor, equality and a readable `ToString`. Being a struct, creating one every frame allocates nothing. The play scene fills it from the devices; the ship reads it. This split is the [Actions, not keys](input.html#actions-not-keys) idea from the Input chapter, and it pays off in part 3, where a test program flies the ship by producing its own `PlayerInput`.

## The ship

```csharp file="projects/NeonSwarm/Source/World/Ship.cs" title="Source/World/Ship.cs" region="Ship"
```

**Movement** uses the smoothing formula from [Following smoothly](animation.html#following-smoothly): each frame, the velocity moves part of the way towards the velocity the player asks for. With an acceleration of 14, that's 21% of the remaining difference per frame at 60 FPS, and 90% of full speed after about 0.16 seconds, at any frame rate. Releasing the stick glides the ship to a stop just as quickly. The result feels responsive without being twitchy.

**Firing** keeps the leftover time. The simple version, resetting the timer to 0.09 seconds after every shot, can only fire on a frame, so at 60 FPS it fires every sixth frame: every 0.1 seconds instead of 0.09, and a different rate at other frame rates. Adding the interval to the timer instead, which may be slightly negative, carries the remainder into the next shot, so the average is exactly 0.09 seconds everywhere. When the player stops firing, the timer stops at zero, so the next shot comes at once.

Each shot fires **two bullets**, six pixels either side of the nose, each turned by a random angle of up to 2°. The spread makes the stream look alive and catches enemies that are almost, but not quite, in line.

## Bullets

Up to 22 bullets a second are created, and each lives about a second. That's a lot of objects, but they're all the same size and short-lived: an ideal case for an array of structs.

```csharp file="projects/NeonSwarm/Source/World/Bullets.cs" title="Source/World/Bullets.cs" region="Bullets"
```

This is the same structure as the [particle emitter](particles.html#the-emitter): a fixed array, a count, and removal by moving the last bullet into the gap. Firing a new bullet overwrites a slot that's already there, so nothing is allocated, and the garbage collector never has to clean up after the bullets. It's an [object pool](performance.html#object-pools) in its simplest form.

The indexer returns `ref Bullet`: a reference to the struct inside the array, not a copy. Code that does `ref Bullets.Bullet bullet = ref _bullets[i]` and changes `bullet.Position` changes the bullet itself. Each bullet also remembers its `Previous` position, which part 3 uses to catch bullets that would otherwise fly through small enemies.

## Particle effects

The explosions, sparks and engine trail use the particle emitter from the [Particles](particles.html) chapter:

```csharp file="projects/NeonSwarm/Source/World/Effects.cs" title="Source/World/Effects.cs" region="Effects"
```

An emitter's colours apply to all its particles, so explosions get **one emitter per colour**, created the first time each colour explodes. In practice that's four: three enemy colours (shards share the splitter's green) and the ship's. The sparks use a different trick: their direction only matters at the moment they're created, so one emitter can send each burst a different way by changing `Settings.Direction` just before `Burst`.

Every setting has `Additive = true`. The explosions use the tiny `particle.png` with `AlignToVelocity`, which stretches each particle along its direction of travel: fast particles become streaks, and they shrink back to dots as drag slows them down.

## Enemies

Four kinds of enemy share most of their code: position, velocity, health, the arrival warning, bouncing off walls, flashing when hit, and drawing. That shared part is a base class, and each kind fills in only how it moves:

```csharp file="projects/NeonSwarm/Source/World/Enemies.cs" title="Source/World/Enemies.cs" region="Enemy"
```

`Update` runs the same steps for every enemy and calls the abstract `Steer` in the middle, where the kinds differ. This shape has a name, the *template method* pattern, and it's the [base class](architecture.html#a-base-class) approach from Architecture.

Some details:

- **The arrival warning.** For 0.9 seconds after it's created, an enemy only counts down: it doesn't move, can't hurt the ship and can't be shot. It's drawn shrinking from three times its size and blinking, so the player sees exactly where it will appear. Without it, enemies would appear on top of the ship and destroy it with no chance to react, which feels unfair even when it's rare.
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

`Update` reports a group through two `out` parameters instead of calling a method you pass in. That's deliberate. Passing a method of the play scene, as in `_waves.Update(dt, count, SpawnGroup)`, converts it into a delegate object, and for a method that uses `this`, C# creates a new delegate on every call. Measured: 64 bytes per call, 60 times a second, for nothing. Returning the result avoids the allocation, and it's simpler to read too.

## The play scene

The play scene runs the game. It's the longest file, so this part covers the movement and drawing, and part 3 adds collisions. Its fields:

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="Fields"
```

`_spawned` exists because a list can't be changed while a `foreach` loop is going through it: shards from a splitter destroyed in the middle of a loop wait in `_spawned` and join `_enemies` afterwards. `_nearby` is a list that every collision check reuses, so checks don't allocate.

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="LoadContent"
```

`Update` is a list of steps in a deliberate order:

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="Update"
```

Everything moves first; then the collisions in part 3 see where things ended up this frame; then dead enemies are removed and new ones arrive; the camera goes last, so it follows the ship's final position and never lags a frame behind.

After the ship is hit, the world runs at a third of its speed for a second while the explosion plays out ([slow motion](game-feel.html#hitstop-and-slow-motion)). The camera keeps real time, so the screen shake doesn't slow down with it.

### Reading the devices

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="ReadInput"
```

- **The right stick wins when it's pushed**, and firing while it's pushed is what twin-stick players expect. Using it hides the crosshair; moving or clicking the mouse brings it back. The game switches devices as soon as the player does, without a setting.
- **The mouse needs two conversions.** `Input.MousePosition` is in window pixels. The virtual screen's `WindowToGame` converts that to the 1280×720 picture, and the camera's `ScreenToWorld` converts that to the arena. Skip the first and aiming is wrong as soon as the window isn't exactly 1280×720; skip the second and it's wrong as soon as the camera moves.
- **The game pauses itself when the player switches to another window** (`Game.IsActive` is false), so the swarm can't destroy the ship while they read a message (see [Focus](input.html#focus)).
- **The method is `virtual`**, so a subclass can replace the devices entirely. Part 3 uses this for automated testing.

### The ship's update

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="UpdateShip"
```

While the ship is destroyed, a timer counts down to its respawn, as long as lives remain. The engine trail is an emitter that follows the ship: it's placed 12 pixels behind it and sends its particles backwards, but only while the ship moves faster than 60 pixels per second, so a ship standing still doesn't smoke.

### Spawning a group

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="SpawnGroup"
```

A group appears around a random point at least 380 pixels from the ship. Trying random points until one fits is a simple, common technique; the attempt limit makes sure it can't loop forever in a corner case, such as an arena too small for any point to qualify.

### The camera

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="Camera"
```

The camera follows a point 90 pixels ahead of the ship, in the aiming direction, so the player sees more of the space they're shooting into. `ClampTo` keeps the view inside the arena, enlarged by 80 pixels so the glowing border comes into view near the edges. The [screen shake](game-feel.html#screen-shake) is applied through the camera's `Offset` and `Rotation`, which the camera adds when it builds its matrix: the shake never changes `Position`, so it can't build up over time.

### Drawing

```csharp file="projects/NeonSwarm/Source/Scenes/PlayScene.cs" title="Source/Scenes/PlayScene.cs" region="Draw"
```

The world is drawn in two batches. The arena comes first, normally. Everything after it adds light, and addition gives the same result in any order, so the second batch uses `SpriteSortMode.Texture`. SpriteBatch then groups the sprites by texture instead of drawing them in the order they were submitted.

That matters because every enemy alternates between two textures, the glow and its shape, and every texture change ends a batch (see [Draw calls and batching](performance.html#draw-calls-and-batching)). In test runs before this change, the busiest frames had about 650 sprites and needed up to **141** draw calls. With the sorting, frames like them took **9 to 11**, and the picture doesn't change, because adding light doesn't depend on order. This only works because everything in that batch is additive: sprites that cover each other must be drawn in order, and sorting would mix them up.

The HUD is drawn last, on top, without the camera, and with point sampling, so the text is copied pixel for pixel from the font's texture and stays sharp. The score and multiplier strings were built when they changed, so drawing them allocates nothing.

## Try it

The update calls six methods that part 3 writes. To run the game now, add empty versions at the end of the `PlayScene` class:

```csharp
    // Temporary: part 3 replaces these.
    private void FillHash() { }
    private void SeparateEnemies() { }
    private void ShootEnemies() { }
    private void CheckShipHit() { }
    private void RemoveDeadEnemies() { }
    private void CheckGameOver(float dt) { }
```

The compiler warns about a few fields that aren't used yet, such as `_score` and `_kills`; part 3 uses them. Run the game and start playing: the ship flies, the guns fire, the trail streams behind the ship, the camera looks ahead, and the first wave's enemies appear with their warning and close in. Bullets pass straight through them, and nothing can hurt you yet. Because nothing ever dies, the first wave never ends.

In [part 3](neon-swarm-3.html), the bullets start to hit.
