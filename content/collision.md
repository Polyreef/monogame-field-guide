---
title: Collision detection
nav: Collision
description: Detecting and resolving collisions in 2D. Rectangles, circles and hitboxes, pushing objects apart, platformer movement that slides along walls, tunnelling, collision layers, spatial hashing for many objects, pixel-perfect tests and when to use a physics engine.
level: beginner
---

Collision handling has two halves:

1. **Detection**: are these two things touching?
2. **Response**: what happens now? Collect the coin, damage the player, or stop the player walking through the wall.

MonoGame doesn't include a physics engine, so you write both halves yourself. That sounds daunting, but most 2D games need only rectangles and circles, and the code fits on a page. This chapter covers all of it, and points to physics libraries for when you need real physics.

## Rectangles

The most common collision shape is an **axis-aligned bounding box** (AABB): a rectangle that isn't rotated. MonoGame's `Rectangle` has the tests built in:

```csharp file="snippets/collision/Collision.cs" region="Rectangles"
```

Two rectangles overlap when they overlap on **both** axes: A's left edge is left of B's right edge, A's right edge is right of B's left edge, and the same vertically. Rectangles that only share an edge don't count: `(0, 0, 10, 10)` and `(10, 0, 10, 10)` don't intersect.

Drag the blue box over the wall. Tick "push out" to resolve the overlap the way the [next section](#pushing-objects-apart) does:

<div data-demo="aabb"></div>

### Hitboxes

A sprite's texture usually has transparent space around the character, so testing the whole image feels unfair: the player gets hit by things that visibly missed. Give each object a **hitbox**, a rectangle usually a bit smaller than its art:

```csharp file="snippets/collision/Collision.cs" region="Hitbox"
```

Draw hitboxes while developing (with the `DrawRectangle` helper from [Drawing sprites](drawing-sprites.html#rectangles-lines-and-bars)), behind a debug key. You'll catch many bugs just by looking at them.

### Rectangles with float coordinates

`Rectangle` uses integers. That's fine for hitboxes built from rounded positions, but for precise physics with slow movement you may want float bounds. A tiny struct does it:

```csharp file="snippets/collision/Collision.cs" region="Box" title="Box.cs"
```

## Circles

Circles are even simpler: two circles touch when the distance between their centres is less than the sum of their radii. Compare squared values to skip the square root:

```csharp file="snippets/collision/Collision.cs" region="Circles"
```

Circles suit round things (balls, bullets, asteroids) and anything that rotates, because a circle looks the same at every angle. A rotating ship with a rectangular hitbox would need a rotated rectangle, which is much more complicated.

A circle and a rectangle touch if the point of the rectangle **closest** to the circle's centre is inside the circle. Clamping the centre to the rectangle finds that point:

```csharp file="snippets/collision/Collision.cs" region="CircleRect"
```

## Pushing objects apart

Detection tells you two things overlap; for solid objects you then need to **separate** them. The classic answer is the **minimum translation vector**: push the object out along the axis where the overlap is smallest, because that's the shortest way out:

```csharp file="snippets/collision/Collision.cs" region="PushOut"
```

Tested: a 10×10 box overlapping another by 5 pixels horizontally gets pushed `(-5, 0)`; one overlapping by 2 pixels from above gets pushed `(0, -2)`.

Pushing out after the fact works for things like characters bumping into each other. For a player moving through a level it has a flaw: at corners, the shortest way out can be **sideways** when the player is actually landing, catching them on the edges of floor tiles. The next technique avoids that.

## Movement that slides along walls

The standard approach for platformers and top-down games is to move **one axis at a time**: move horizontally and fix any overlap horizontally, then move vertically and fix any overlap vertically. Because each axis is resolved on its own, you always know which way to push, and the player slides smoothly along walls and floors:

```csharp file="snippets/collision/Collision.cs" region="MoveAndCollide" title="Player.cs"
```

In a test, a player with gravity and a constant rightward speed fell onto a floor and slid into a wall: after two seconds, its hitbox rested exactly on the floor (`Bottom` = 100, the floor's top) and against the wall (`Right` = 200, the wall's left side), with `OnGround` true.

`OnGround` decides whether the player may jump, so it has to be reliable. That's why it's worked out from a one-pixel strip under the hitbox, not from the landing itself. My first version set it only when the player landed, and a test showed the problem: standing still, the player rests a fraction of a pixel above the floor, gravity needs a few frames to push it back in, and `OnGround` flickered between true and false, so jumps randomly failed. With the strip, it read true on every one of the next twelve frames.

> [!TIP]
> For the same reason, the player's `Position.Y` creeps up and down by a fraction of a pixel while standing. Draw the sprite at whole pixels, the same way the hitbox is computed: `new Vector2((int)Position.X, (int)Position.Y)`. Otherwise pixel art can bob by one pixel.

With a [tilemap](tilemaps.html), the list of solids comes from the tiles around the player rather than from every tile in the level.

## Tunnelling

Collision checks only look at where things **are** each frame, not where they passed through. A bullet moving 3,000 pixels per second travels 50 pixels per frame at 60 FPS, so it can be on one side of a 4-pixel wall in one frame and on the other side in the next, without ever overlapping it. This is called **tunnelling**.

Fixes, from simplest to most precise:

- **Limit speeds** so nothing moves further than its own size in one frame.
- **Make walls thicker** than the fastest object's movement per frame.
- **Move in smaller steps** and check each one:

```csharp file="snippets/collision/Collision.cs" region="Substeps"
```

- **Sweep** the shape along its path ("swept AABB" or a raycast) to find the exact moment of impact. It's more math, but exact, and it's what physics engines do.

## Collision layers

Not everything should collide with everything. Player bullets shouldn't hit the player, pickups shouldn't block enemies. **Layers** describe what each object is and what it reacts to, using a `[Flags]` enum so one value can hold several layers:

```csharp file="snippets/collision/Collision.cs" region="Layers"
```

The `&` (bitwise AND) checks whether the two sets share a layer. One integer comparison is cheap enough to run before every collision test.

## Many objects: spatial hashing

Testing every object against every other object is simple, and it's what you should do first. But the number of pairs grows with the **square** of the object count: 100 objects make 4,950 pairs, and 2,000 make almost 2 million.

A **spatial hash** divides the world into a grid of cells and remembers which objects touch which cells. Objects only need testing against objects in the same cells:

```csharp file="snippets/collision/Collision.cs" region="SpatialHash" title="SpatialHash.cs"
```

Each frame: `Clear()`, `Insert` every object with its bounds, then for each object `Query` its bounds and test only the results. Choose a cell size around the size of your typical object, or twice that.

Measured on the test machine with 2,000 small boxes spread over a 4,000 × 3,000 area: testing every pair took **1,999,000** tests and 10.7 ms per frame, which is most of a 60 FPS frame budget. The spatial hash found the same 179 overlaps with **1,461** tests in about 1.1 ms, including rebuilding the grid. With a few hundred objects, brute force is still well under a millisecond, so don't optimize until you need to. The [Neon Swarm](neon-swarm-1.html) capstone uses this class for its hundreds of enemies and bullets.

## Pixel-perfect collision

Occasionally, rectangles and circles aren't accurate enough: an irregular asteroid, or a game where precise collision is the whole point. You can then test the actual pixels where two sprites' rectangles overlap:

```csharp file="snippets/collision/Collision.cs" region="PixelPerfect"
```

It only works for sprites that aren't rotated or scaled, and it's slow compared to shape tests. Test the rectangles first, and only check pixels when they overlap. In most games, a well-chosen hitbox or a couple of circles plays better anyway.

## Physics engines

Write your own collision for platformers, shooters, puzzle games and most other genres: you control exactly how it feels, and it's easy to debug. Reach for a physics engine when you need **real physics**: stacking and toppling, ropes and chains, ragdolls, vehicles with suspension, realistic bouncing of many rotating shapes.

- **[Aether.Physics2D](https://github.com/nkast/Aether.Physics2D)** is a C# physics engine based on Box2D, with a MonoGame-specific package, `Aether.Physics2D.MG` (version 2.2.0 at the time of writing).
- **Box2D 3** has several .NET bindings on NuGet, such as Box2D.NET, if you want the original engine.

Physics engines work in **meters**, not pixels: a typical scale is 1 meter = 64 or 100 pixels. Objects measured in pixels would be hundreds of "meters" across and fall in slow motion.

## Common mistakes

| Symptom | Cause |
|---|---|
| Collisions are detected a frame late, or objects visibly overlap before reacting | Testing before moving. Move first, then test and resolve, in the same update. |
| The player sticks to walls or jitters at corners | Resolving both axes at once. Move and resolve X and Y separately. |
| The player falls through the floor at low frame rates | Tunnelling: with a large `dt`, the player moves further than the floor is thick. Limit fall speed or use substeps. |
| Bullets hit their own shooter | Missing collision layers, or a hitbox that starts inside the shooter. |
| Things hit when they visibly didn't touch | Hitboxes are the full sprite size, including transparent space. |
| The game slows down with many objects | Every pair is tested. Use a spatial hash. |
| Collisions behave differently at the edges of the screen or world | Objects outside the area used for the spatial hash or tile lookup. Check bounds before indexing. |

## Exercises

1. Make a coin disappear when the player's hitbox touches it, and count collected coins.
2. Draw the player's hitbox when F1 is held, using `DrawRectangle`.
3. Build a small room out of rectangles and move the player with `MoveAndCollide`. Add gravity and jumping (allowed only when `OnGround`).
4. Make 50 balls bounce around the screen and off each other with `CirclesOverlap`. When two collide, swap their velocities (a simple but convincing response for equal masses).
5. Spawn 2,000 moving boxes and measure the time spent on collisions with brute force and with `SpatialHash` (use `System.Diagnostics.Stopwatch`).
