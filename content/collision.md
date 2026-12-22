---
title: Collision detection
nav: Collision
description: Detecting and resolving collisions in 2D games made with MonoGame. Rectangles and hitboxes, circles, rotated boxes and rays from MonoGame.Extended, pushing objects apart, platformer movement that slides along walls, fast bullets, collision layers, and finding the pairs that touch among thousands of objects.
level: beginner
---

Collision handling has two halves:

1. **Detection**: are these two things touching?
2. **Response**: what happens now? Collect the coin, damage the player, or stop the player walking through the wall.

MonoGame itself can test rectangles, and nothing more. For the other shapes, this chapter uses [MonoGame.Extended](https://www.monogameextended.net/), which also works out how to push overlapping things apart, and finds the pairs that touch among thousands of objects. The response is up to you, because it decides how your game feels.

If you want things to topple, roll and bounce realistically, use a [physics engine](physics.html) instead. Most 2D games don't need one.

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

Draw hitboxes while you develop, behind a debug key. You'll catch many bugs just by looking at them. MonoGame.Extended has the method for it: `_spriteBatch.DrawRectangle(player.Hitbox.ToRectangleF(), Color.Red)`.

### Rectangles with float coordinates

`Rectangle` only holds whole numbers. That's fine for hitboxes, but not for positions: something that moves half a pixel per frame would never get anywhere. MonoGame.Extended's `RectangleF` is the same thing with `float`s, and its shapes in the next section use `float`s too.

## Circles and other shapes {#circles}

Add the package `MonoGame.Extended` ([how to add a library](first-project.html#adding-a-library)) and `using MonoGame.Extended;`. It has these shapes:

| Shape | Good for |
|---|---|
| `BoundingBox2D` | Characters, walls, tiles, coins |
| `BoundingCircle2D` | Balls, bullets, explosions, and things that turn, because a circle looks the same at every angle |
| `OrientedBoundingBox2D` | Rotated boxes: ships and cars |
| `BoundingCapsule2D` | Long, thin things: swords, laser beams |
| `BoundingPolygon2D` | Other shapes without dents: ramps, asteroids |
| `LineSegment2D`, `Ray2D` | Lines of sight, very fast bullets |

You create them from your object's position whenever you need them, and every shape can be tested against every other one:

```csharp file="snippets/collision/Collision.cs" region="Kinds" title=""
```

They're structs, so creating them in every frame costs next to nothing.

The tests underneath are simple geometry. Two circles touch when the distance between their centres isn't larger than their radii added together. For a circle and a box, you look for the point of the box that's closest to the circle's centre, and check whether it's inside the circle.

> [!NOTE]
> These shapes also "intersect" when they only touch at an edge. MonoGame's `Rectangle` says no in that case.

## Pushing objects apart

Detection tells you that two things overlap. For solid objects, you then need to **separate** them. The classic answer is the **minimum translation vector**: the shortest move that ends the overlap. `TryGetCollision` works it out:

```csharp file="snippets/collision/Collision.cs" region="PushOut" title=""
```

In my test, a 10×10 box overlapping another by 5 pixels horizontally got the vector (-5, 0), and one overlapping by 2 pixels from above got (0, -2). `hit.Normal` is the direction of the push, which you need for bouncing: `Vector2.Reflect(velocity, hit.Normal)`.

> [!WARNING]
> In version {{lib:MonoGame.Extended}}, `TryGetCollision` doesn't support every pair of shapes. A capsule only gives a result with a circle, and a polygon gives none with a circle. If you wrap them in a `CollisionShape2D`, as [below](#many-objects-spatial-hashing), you get no error: the answer is simply always `false`. `Intersects` works for all pairs.

Pushing out after the fact is fine for characters that bump into each other. For a player moving through a level, it has a flaw. At corners, the shortest way out can be **sideways** when the player is actually landing, so they get caught on the edges of floor tiles. The next technique avoids that.

## Movement that slides along walls

No library decides this for you, because it's the heart of how your game feels. The standard approach for platformers and top-down games is to move **one axis at a time**: move horizontally and fix any overlap horizontally, then move vertically and fix any overlap vertically. Because each axis is resolved on its own, you always know which way to push, and the player slides smoothly along walls and floors. This `Player` class does it in `MoveAndCollide`, with the `Hitbox` from above. Several later chapters use the class too:

```csharp file="snippets/collision/Collision.cs" region="Player" title="Player.cs"
```

In a test, a player with gravity and a constant rightward speed fell onto a floor and slid into a wall: after two seconds, its hitbox rested exactly on the floor (`Bottom` = 100, the floor's top) and against the wall (`Right` = 200, the wall's left side), with `OnGround` true.

`OnGround` decides whether the player may jump, so it has to be reliable. That's why it's worked out from a one-pixel strip under the hitbox, not from the landing itself. My first version set it only when the player landed, and a test showed the problem: standing still, the player rests a fraction of a pixel above the floor, gravity needs a few frames to push it back in, and `OnGround` flickered between true and false, so jumps randomly failed. With the strip, it read true on every one of the next twelve frames.

> [!TIP]
> For the same reason, the player's `Position.Y` creeps up and down by a fraction of a pixel while standing. Draw the sprite at whole pixels, the same way the hitbox is computed: `new Vector2((int)Position.X, (int)Position.Y)`. Otherwise pixel art can bob by one pixel.

With a [tilemap](tilemaps.html), the list of solids comes from the tiles around the player rather than from every tile in the level.

## Tunnelling

Collision checks only look at where things **are** each frame, not where they passed through. A bullet moving 3,000 pixels per second travels 50 pixels per frame at 60 FPS, so it can be on one side of a 4-pixel wall in one frame and on the other side in the next, without ever overlapping it. This is called **tunnelling**.

Simple fixes are to limit speeds, so that nothing moves further than its own size in one frame, or to make the walls thicker. The exact way is to test the bullet's whole path. In one frame, that's a line:

```csharp file="snippets/collision/Collision.cs" region="Sweep" title=""
```

`enter` tells you how far along the line the wall begins, from 0 to 1, so the bullet stops exactly at the wall's surface. In my test, a bullet at 3,000 pixels per second stopped at x = 100, the left side of a wall only 4 pixels thick.

For a big, fast ball, use a `BoundingCapsule2D` from the old position to the new one, with the ball's radius. That's the exact shape of its path.

## Many objects: the collision world {#many-objects-spatial-hashing}

Testing every object against every other object is simple, and it's what you should do first. But the number of pairs grows with the **square** of the object count: 100 objects make 4,950 pairs, and 2,000 make almost 2 million.

A **spatial hash** helps. It divides the world into a grid of cells and remembers which objects are in which cells. Then you only need to test objects that share a cell. MonoGame.Extended's `CollisionWorld2D` does this for you:

```csharp file="snippets/collision/World.cs" region="Usings" title="Swarm.cs"
```

Everything you put into the world implements `ICollisionActor`, which needs an `Id` and a `Shape`:

```csharp file="snippets/collision/World.cs" region="Enemy" title="Enemy.cs"
```

The bullets in this example don't need that, because they're only used to ask questions:

```csharp file="snippets/collision/World.cs" region="Bullet"
```

One class looks after all of them:

```csharp file="snippets/collision/World.cs" region="World" title="Swarm.cs"
```

In every frame, move everything first. Then call `RebuildDynamicLayers`, because the world doesn't notice by itself that something has moved, and ask your questions:

```csharp file="snippets/collision/World.cs" region="Collide" title=""
```

- **`QueryCandidates`** gives you everything whose bounding box touches the area you ask about. That's quick but rough, so test the exact shapes afterwards. The bullets don't have to be in the world for this.
- **`QueryCollisionPairs`** finds all pairs that touch, once each, and includes the vectors that push them apart.
- **`QueryCollisions`** finds everything that touches *one* actor in the world, also with the push-out vector.

Here is what it saves, measured with 2,000 boxes of 16×16 pixels in an area of 4,000 × 3,000:

| | Time per frame | Garbage per frame |
|---|---|---|
| Testing every pair | 8.7 ms | None |
| `CollisionWorld2D` with a `SpatialHash` | 0.7 ms | 0.8 MB |

The world creates new lists and sets for its answers, so it's faster but not free. A more typical shooter, with 300 enemies and 300 bullets and the code above, took 0.3 ms and created 155 KB. For a few dozen objects, plain loops are just as good. If the [garbage collector](performance.html) becomes a problem in a game with thousands of objects, keep your own grid with lists that you reuse.

## Collision layers

Not everything should collide with everything. Player bullets shouldn't hit the player, and coins shouldn't block enemies. In the collision world, each kind of object gets its own **layer**, and you decide which layers can meet:

```csharp file="snippets/collision/World.cs" region="Layers" title=""
```

A layer collides with itself unless you say otherwise. Two different layers ignore each other until you call `EnableCollisionBetweenLayers`. After that, you ask for one layer at a time:

```csharp file="snippets/collision/World.cs" region="Query" title=""
```

## Pixel-perfect collision

Occasionally, rectangles and circles aren't accurate enough: an irregular asteroid, or a game where precise collision is the whole point. You can then test the actual pixels where two sprites' rectangles overlap. This method goes into a static class, such as `PixelPerfect`:

```csharp file="snippets/collision/Collision.cs" region="PixelPerfect"
```

It only works for sprites that aren't rotated or scaled, and it's slow compared to shape tests. Test the rectangles first, and only check pixels when they overlap. In most games, a well-chosen hitbox or a couple of circles plays better anyway.

## Physics engines

Handle collisions as in this chapter for platformers, shooters, puzzle games and most other genres. You control exactly how it feels, and it's easy to debug. A physics engine is the right choice when you need **real physics**: stacking and toppling, ropes and chains, ragdolls, vehicles with suspension, or many rotating shapes that bounce off each other. The [Physics](physics.html) chapter shows how to use one.

## Common mistakes

| Symptom | Cause |
|---|---|
| Collisions are detected a frame late, or objects visibly overlap before reacting | Testing before moving. Move first, then test and resolve, in the same update. |
| The collision world finds nothing, or finds things where they used to be | `RebuildDynamicLayers` wasn't called after moving, or the two layers aren't enabled for each other. |
| `Collection was modified` | An actor was removed from the world inside a loop over its pairs. Remove it afterwards. |
| The player sticks to walls or jitters at corners | Resolving both axes at once. Move and resolve X and Y separately. |
| The player falls through the floor at low frame rates | Tunnelling: with a large `dt`, the player moves further than the floor is thick. Limit the fall speed. |
| Bullets hit their own shooter | They're in the same layer, or the bullet starts inside the shooter. |
| Things hit when they visibly didn't touch | Hitboxes are the full sprite size, including transparent space. |
| The game slows down with many objects | Every pair is tested. Use a collision world. |

## Exercises

1. Make a coin disappear when the player's hitbox touches it, and count collected coins.
2. Draw the player's hitbox while F1 is held.
3. Build a small room out of rectangles and move the player with `MoveAndCollide`. Add gravity, and jumping that's only allowed when `OnGround` is true.
4. Make 50 balls bounce around the screen and off each other, with `BoundingCircle2D` and `TryGetCollision`. When two collide, push them apart and swap their velocities, which looks convincing for balls of the same weight.
5. Give a guard a line of sight: they see the player when no wall crosses the `LineSegment2D` between them.
6. Spawn 2,000 moving boxes. Measure the time for testing every pair and for a `CollisionWorld2D` with `System.Diagnostics.Stopwatch`, and try different cell sizes.
