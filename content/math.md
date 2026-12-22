---
title: Game math
nav: Math
description: The math every 2D game uses, explained for programmers: vectors, distances and directions, angles and rotation in screen coordinates, velocity and acceleration, the dot product, reflection, randomness, interpolation, matrices and the pitfalls of floats and integers.
level: beginner
---

You don't need much math to make games, but you need a few tools all the time, and they need to be second nature. This chapter covers them with MonoGame's types: `Vector2`, `MathHelper`, `Matrix` and C#'s `Random`. If school math is a distant memory, don't worry: everything is explained from the ground up, with code.

## Vectors

A `Vector2` is a pair of numbers, `X` and `Y`. Games use it for two different things:

- A **position**: a point on the screen or in the world, like `(100, 200)`.
- A **displacement**: an arrow with a direction and a length, like a velocity of `(150, -50)` pixels per second, meaning "150 right and 50 up, every second".

The arithmetic is the same for both:

```csharp file="snippets/math/MathExamples.cs" region="Vectors"
```

<figure class="fig diagram">
<svg viewBox="0 0 760 300" role="img" aria-label="Two points on a grid: a player at (2, 5) and a target at (8, 2), in screen coordinates where y grows downwards. An arrow from the player to the target is labelled target minus player, equal to (6, minus 3). Its length, the distance, is about 6.7.">
<defs><marker id="mt-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<g class="grid">
<path d="M60 20 V280 M100 20 V280 M140 20 V280 M180 20 V280 M220 20 V280 M260 20 V280 M300 20 V280 M340 20 V280 M380 20 V280 M420 20 V280"/>
<path d="M20 40 H460 M20 80 H460 M20 120 H460 M20 160 H460 M20 200 H460 M20 240 H460"/>
</g>
<path class="line" d="M20 40 H470" marker-end="url(#mt-arr)"/><text x="480" y="45" class="mono small">+X</text>
<path class="line" d="M20 40 V285" marker-end="url(#mt-arr)"/><text x="28" y="298" class="mono small">+Y</text>
<path class="line hot" d="M100 240 L337 121" marker-end="url(#mt-arr)" style="stroke-width:3"/>
<circle cx="100" cy="240" r="8" class="fill-cf"/>
<circle cx="340" cy="120" r="8" class="fill-tomato"/>
<text x="84" y="268" class="mono small">player (2, 5)</text>
<text x="300" y="104" class="mono small">target (8, 2)</text>
<text x="500" y="150" class="mono">target - player</text>
<text x="500" y="176" class="mono">= (6, -3)</text>
<text x="500" y="214" class="small muted">its Length() is the distance:</text>
<text x="500" y="236" class="small muted">√(6² + 3²) ≈ 6.7</text>
</svg>
<figcaption>Subtracting two positions gives the arrow from one to the other. Negative Y means "up" on screen.</figcaption>
</figure>

The single most useful fact in this chapter: **`target - position` is the arrow pointing from `position` to `target`**. Its length is the distance between them, and its direction is the way to go.

## Direction and distance

A **unit vector** has length 1. It's a pure direction, which you can multiply by any speed. Turning a vector into a unit vector is called **normalizing**:

```csharp file="snippets/math/MathExamples.cs" region="Direction"
```

> [!WARNING]
> Normalizing a zero vector gives `(NaN, NaN)`, "not a number", tested in MonoGame 3.8.6.1. NaN spreads through every calculation it touches: a sprite whose position becomes NaN simply vanishes, with no error. It happens whenever an object reaches exactly the point it's heading for. Always check for zero first, as `DirectionTo` does.

Moving towards a target at a constant speed, without overshooting it, is a function you'll write in almost every game:

```csharp file="snippets/math/MathExamples.cs" region="MoveTowards"
```

```csharp file="snippets/math/MathExamples.cs" region="Chase"
```

When you only need to **compare** distances ("is the enemy within 200 pixels?"), compare squared distances. It gives the same answer and skips a square root, which adds up when you check hundreds of objects:

```csharp file="snippets/math/MathExamples.cs" region="Squared"
```

## Angles in screen coordinates

MonoGame measures angles in **radians**: a full turn is 2π (about 6.283) radians, so 180° is π and 90° is π/2. `MathHelper.Pi`, `TwoPi`, `PiOver2` and `PiOver4` save typing, and `MathHelper.ToRadians` and `ToDegrees` convert.

Because screen Y points **down**, angles turn the opposite way from school diagrams: angle 0 points right, and **positive angles turn clockwise** on screen.

<figure class="fig diagram">
<svg viewBox="0 0 640 330" role="img" aria-label="A circle with axes. Angle 0 points right, plus Pi over 2 points down, Pi points left, and minus Pi over 2 points up. A curved arrow shows that positive angles turn clockwise on screen. MathF.Atan2 of y and x gives an angle between minus Pi and Pi.">
<defs><marker id="mt-arr2" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<circle cx="200" cy="165" r="110" class="line" fill="none"/>
<path class="line" d="M60 165 H345" marker-end="url(#mt-arr2)"/>
<path class="line" d="M200 35 V300" marker-end="url(#mt-arr2)"/>
<text x="352" y="170" class="mono small">+X</text><text x="208" y="318" class="mono small">+Y</text>
<circle cx="310" cy="165" r="6" class="fill-cf"/><text x="318" y="150" class="mono small">0</text>
<circle cx="200" cy="275" r="6" class="fill-cf"/><text x="214" y="297" class="mono small">π/2 (90°)</text>
<circle cx="90" cy="165" r="6" class="fill-cf"/><text x="82" y="152" text-anchor="end" class="mono small">π (180°)</text>
<circle cx="200" cy="55" r="6" class="fill-cf"/><text x="214" y="50" class="mono small">-π/2 (-90°)</text>
<path class="line hot" d="M262 95 A 95 95 0 0 1 270 230" fill="none" marker-end="url(#mt-arr2)" style="stroke-width:3"/>
<text x="298" y="254" class="small">positive = clockwise</text>
<text x="400" y="100" class="mono">Atan2(y, x)</text>
<text x="400" y="124" class="small muted">vector to angle,</text>
<text x="400" y="144" class="small muted">from -π to π</text>
<text x="400" y="196" class="mono">(Cos(a), Sin(a))</text>
<text x="400" y="220" class="small muted">angle to unit vector</text>
</svg>
<figcaption>Angles on screen. The same convention is used by SpriteBatch's rotation parameter.</figcaption>
</figure>

Converting between angles and vectors takes two functions:

```csharp file="snippets/math/MathExamples.cs" region="Angles"
```

`MathF.Atan2(y, x)` (note: **y first**) returns the angle of a vector, from -π to π. Use it to point a sprite at something. Draw your sprite artwork **facing right**, so that rotation 0 means "facing angle 0":

```csharp file="snippets/math/MathExamples.cs" region="Facing"
```

### Turning gradually

Snapping straight to a new angle looks robotic. To turn at a limited speed, take the difference between the angles, **wrapped** into -π to π so you always turn the short way round. Without wrapping, an object facing slightly below "left" (angle 3.0) that wants to face slightly above it (angle -3.0) would turn almost all the way round instead of 0.28 radians:

```csharp file="snippets/math/MathExamples.cs" region="Turn"
```

Combined with moving forward along the current angle, that's a homing missile:

```csharp file="snippets/math/MathExamples.cs" region="Steering"
```

### Rotating vectors

`Vector2.Rotate` turns a vector by an angle, and `RotateAround` turns a point around another point. Use them for things like a gun barrel's tip or the corners of a rotated box:

```csharp file="snippets/math/MathExamples.cs" region="Rotate"
```

## The dot product

`Vector2.Dot(a, b)` multiplies two vectors into a single number. For two **unit** vectors, the result is the cosine of the angle between them, which answers "how much do these point the same way?" without computing any angles:

```csharp file="snippets/math/MathExamples.cs" region="Dot"
```

Typical uses: guards that only see what's in front of them, checking whether the player is approaching or moving away, and the strength of lighting on a surface.

## Reflection: bouncing

To bounce off a surface, reflect the velocity around the surface's **normal**, the unit vector pointing straight out of it. Walls facing right have the normal `(1, 0)`, a floor `(0, -1)`, and so on:

```csharp file="snippets/math/MathExamples.cs" region="Reflect"
```

For walls aligned with the screen axes, reflecting is just flipping the sign of one component: `Velocity.X = -Velocity.X` for a side wall. [Brick Breaker](project-brick-breaker.html#step-4-the-ball) uses `Reflect`, because its round ball can also hit a brick's corner, and then the normal is slanted.

## Velocity and acceleration

Position changes by velocity; velocity changes by acceleration. Applied every frame, scaled by the elapsed time, these two lines are the core of nearly all game movement:

```csharp file="snippets/math/MathExamples.cs" region="Physics"
```

Gravity is just a constant downward acceleration. A jump sets an upward velocity and lets gravity bring it back. The numbers above, in pixels and seconds, make a snappy platformer jump about 110 pixels high.

To slow things down smoothly (friction, drag, a spaceship drifting to a stop), multiply the velocity by a factor. Do it per **second**, not per frame:

```csharp file="snippets/math/MathExamples.cs" region="Friction"
```

Tested: starting at 100, after one second the speed was 10.0 both at 60 and at 144 updates per second.

### Circles and waves

Cosine and sine of a growing angle trace a circle, which is all you need for orbits, circular patrols and things arranged in a ring:

```csharp file="snippets/math/MathExamples.cs" region="Orbit"
```

## Randomness

C#'s `Random.Shared` is a ready-made random number generator you can use from anywhere:

```csharp file="snippets/math/MathExamples.cs" region="Random"
```

`Next(min, max)` **includes** the minimum but **excludes** the maximum, so a die is `Next(1, 7)`. In a 60,000-roll test it gave only 1 to 6, about 10,000 times each. Excluding the maximum makes `Next(list.Count)` always a valid index.

A few helpers cover what games need most:

```csharp file="snippets/math/MathExamples.cs" region="RandomHelpers" title="RandomExtensions.cs"
```

```csharp file="snippets/math/MathExamples.cs" region="RandomUse"
```

The square root in `InCircle` matters: picking a random distance from 0 to the radius puts half the points within half the radius, which covers only a quarter of the area, so points clump in the middle.

### Seeds: randomness you can repeat

Random number generators are deterministic: started from the same **seed**, they produce the same sequence. That's how games generate the same level from a level number, or a "daily challenge" that's the same for everyone:

```csharp file="snippets/math/MathExamples.cs" region="Seeds"
```

MonoGame 3.8.5 added its own generator, `MathHelper.Random` (a fast generator called PCG). Testing showed that `new MathHelper.Random()` without arguments produced the same numbers (`10, 24, 59, 95...`) every time, in every run. That's useful for reproducible results but surprising if you expected randomness. Use `Random.Shared` for everyday randomness, and seed `MathHelper.Random` explicitly when you use it.

## MathHelper

`MathHelper` collects small functions you'll use everywhere:

```csharp file="snippets/math/MathExamples.cs" region="MathHelper"
```

`Lerp` (linear interpolation) and easing are covered in depth in [Animation](animation.html#tweening-from-a-to-b-over-time).

## Colors

```csharp file="snippets/math/MathExamples.cs" region="Colors"
```

Colors are structs with four bytes (R, G, B, A), and most operations mirror vectors: `Lerp` blends, and multiplying scales every channel, including alpha.

`Color.FromHSV` builds a colour from **hue** (0 to 360 around the colour wheel), **saturation** and **value** (both 0 to 1), which makes rainbow effects and colour variations easy. Its counterpart `ToHSV` returned wrong hues in MonoGame 3.8.6.1 testing (`Color.Blue` gave a hue of 4 instead of 240), so convert to HSV yourself if you need it. The previews of 3.8.7 fix this.

## Matrices

A `Matrix` stores a combination of moves (**translation**), rotations and scales in one object, and transforms points with `Vector2.Transform`. Multiply matrices to combine them; with MonoGame, they apply **from left to right**:

```csharp file="snippets/math/MathExamples.cs" region="Matrix"
```

Order matters. In the test, scale-rotate-move took `(1, 0)` to `(10, 2)`, while move-scale-rotate took it to `(0, 22)`. You'll use matrices mainly for [cameras](camera.html), where `SpriteBatch.Begin` accepts a transform matrix, and its **inverse** converts mouse positions back into the world. The camera of MonoGame.Extended builds both for you. In [3D](3d-basics.html), they're everywhere.

## Pitfalls

### Integer division

When both sides of `/` are integers, C# does **integer** division and throws the fraction away, even if you store the result in a `float`:

```csharp file="snippets/math/MathExamples.cs" region="Division"
```

### Negative remainders

`%` gives the remainder with the sign of the left side, so `-1 % 5` is `-1`, not 4. When wrapping around a list in both directions, add the count back:

```csharp file="snippets/math/MathExamples.cs" region="Wrap"
```

### Comparing floats

`float` and `double` store binary fractions, which can't represent most decimal fractions exactly. Small errors creep in and `==` stops working:

```csharp file="snippets/math/MathExamples.cs" region="Floats"
```

Never use `==` with computed floats. Compare with a tolerance, or use `<=` and `>=` in game logic (`if (timer <= 0f)`, not `if (timer == 0f)`).

### Points and Vector2s

MonoGame has integer types too: `Point` (X, Y as `int`) and `Rectangle` (X, Y, Width, Height as `int`). They're right for pixels, tiles and screen areas, but keep positions and velocities in `Vector2`, or slow movement gets lost to rounding: moving 0.5 pixels per frame as an integer means never moving at all.

```csharp file="snippets/math/MathExamples.cs" region="Conversions"
```

## Exercises

1. Make a sprite follow the mouse at a constant speed with `MoveTowards`, and rotate it to face the mouse.
2. Spawn 100 small sprites at random points inside a circle with `InCircle`, then try the same without the square root and compare.
3. Make a "guard" that turns slowly towards the player with `TurnTowards`, and changes colour when the player is within its 30-degree view cone (use the dot product).
4. Make a ball that bounces around the window edges, using `Vector2.Reflect` with the normals of the four edges.
5. Give a spaceship thrust (acceleration in the direction it faces) and drag with `MathF.Pow`, and check that it behaves the same with `IsFixedTimeStep = false` and vsync off.
6. Generate a "level" of 20 random platforms from a seed typed by the player, and check that the same seed always gives the same platforms.
