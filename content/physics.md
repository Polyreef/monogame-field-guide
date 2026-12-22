---
title: Physics
nav: Physics
description: Realistic 2D physics in MonoGame with Aether.Physics2D. A world of bodies measured in meters, piles of crates, throwing and breaking things, sensors, joints and bridges, dragging with the mouse, explosions, ray casts, player characters, and solid ground made from tiles.
level: intermediate
---

A **physics engine** moves things for you. You describe each object once: its shape, how heavy it is, how much it bounces. From then on, the engine makes it fall, roll, topple, stack and swing.

That's perfect for a game *about* physics, such as knocking down towers, building bridges or driving over hills. For most platformers and shooters, it's more trouble than help, because you give up exact control over the movement. For those, the techniques in [Collision](collision.html) are better.

This chapter uses [Aether.Physics2D](https://github.com/nkast/Aether.Physics2D), which is written in C# and works with MonoGame's own `Vector2`. It continues Farseer Physics, an engine from the XNA days that was based on Box2D. Add the package `Aether.Physics2D.MG` ([how to add a library](first-project.html#adding-a-library)). The one whose name ends in `.MG` is for MonoGame.

## A world, in meters

Everything lives in a `World`. The things in it are **bodies**, and each body has one or more **fixtures**: shapes with a weight and a surface.

```csharp file="snippets/physics/PhysicsGame.cs" region="Usings" title="Game1.cs"
```

```csharp file="snippets/physics/PhysicsGame.cs" region="World" title=""
```

There are three kinds of bodies:

| `BodyType` | Moves? | Good for |
|---|---|---|
| `Static` (the default) | Never | Ground, walls |
| `Dynamic` | The engine moves it | Crates, balls, debris |
| `Kinematic` | You set its speed, and nothing can stop it | Lifts, moving platforms |

Two things about this world surprise most people:

- **It's measured in meters, not in pixels.** The engine is made for things between about 10 centimeters and 10 meters. Choose a scale, here 16 pixels for a meter, and convert only when you draw or read the mouse. In my test with pixels as meters, a crate took 7.35 seconds to fall 270 pixels. More gravity doesn't solve it, because nothing can move further than 2 meters in one step. That's 120 meters per second, which is plenty, but 120 *pixels* per second is a crawl.
- **Its default gravity points up.** `new World()` uses -9.8, for games where positive Y is up. In MonoGame, positive Y is down, so pass your own gravity, as above. Without it, a ball was 5 meters *above* its starting point after a second.

## Stepping and drawing

`Step` moves the world forward by a moment. Call it once per `Update`:

```csharp file="snippets/physics/PhysicsGame.cs" region="Step" title=""
```

The step should have the **same length every time**, which MonoGame's [fixed time step](game-loop.html#the-fixed-time-step-the-default) gives you: 1/60 of a second. When I let a ball drop with steps of 1/30, 1/60 and 1/144 of a second, it bounced back to 2.93, 3.16 and 3.01 meters. If your game uses a variable time step, give the physics [its own fixed step](game-loop.html#your-own-fixed-step).

To draw a body, multiply its position by your scale and use its rotation:

```csharp file="snippets/physics/PhysicsGame.cs" region="Draw" title=""
```

The camera and the viewport are the ones from the [Camera](camera.html) chapter.

:::details The rest of this example
The fields, the content and the constructor. With `Throw` from the next section, you have a complete game class that you can run. Until you get to them, leave out the lines with `BreakOnImpact`, `RemoveBrokenCrates`, `DragWithMouse`, `LoadDebugView` and `DrawDebugView`.

```csharp file="snippets/physics/PhysicsGame.cs" region="Rest" usings="all"
```
:::

<figure class="fig"><img src="img/physics-crates.png" alt="Two pictures of the same scene. On the left, a tower of grey crates, three wide and six high, stands on the ground, and a small ball flies towards it. On the right, the ball has knocked the tower over: crates lie in a heap at all angles." width="1200" height="380" loading="lazy"><figcaption>Three columns of crates, before and after a ball hits them. I've added the grass, because the ground of the physics world is only an invisible line.</figcaption></figure>

## Pushing things

```csharp file="snippets/physics/PhysicsGame.cs" region="Throw" title=""
```

There are three ways to make a body move:

- **`ApplyLinearImpulse`** is a sudden push, for throwing, jumping and recoil. The push needed is the speed you want multiplied by the body's `Mass`.
- **`ApplyForce`** pushes for one step, so call it in every `Update` for as long as an engine burns or the wind blows.
- **`LinearVelocity`** sets the speed directly, whatever the weight.

Don't move a body by setting its `Position` in every frame. That's teleporting: it ends up inside other things, and the engine throws them apart.

`IsBullet` prevents [tunnelling](collision.html#tunnelling). Static walls are safe without it, but fast bodies can pass through other *dynamic* bodies. In my test, a ball at 60 meters per second flew through a thin dynamic wall in 26 of 50 tries, and never with `IsBullet`. It costs extra time, so set it only for the few things that are really fast.

## Reacting to collisions

A fixture tells you when it touches another one. `AfterCollision` also says how hard they pushed each other, so crates can break when something heavy hits them:

```csharp file="snippets/physics/PhysicsGame.cs" region="Impact" title=""
```

Print the values in your own game to find a good limit. The crates resting in the tower pushed with less than 0.7, and the ball hit with about 16.

> [!WARNING]
> These methods run in the middle of `Step`, while the world is locked. Removing or adding a body there throws `InvalidOperationException: The World is locked.` Remember what should happen in a list, and do it after `Step`.

### Sensors

A **sensor** notices what touches it, but nothing bounces off it. That's right for coins, goals and trigger areas:

```csharp file="snippets/physics/PhysicsGame.cs" region="Sensor" title=""
```

`body.OnCollision` runs once, when two things start to touch, and `OnSeparation` when they part. For normal bodies, returning `false` from `OnCollision` lets the two pass through each other, for example to make a platform that you can jump through from below.

### What collides with what

Every fixture belongs to a **category**, and can choose the categories it collides with:

```csharp file="snippets/physics/PhysicsGame.cs" region="Categories" title=""
```

## Joints

A **joint** connects two bodies. A hinge between each pair of planks makes a bridge that sags and swings when something lands on it:

```csharp file="snippets/physics/PhysicsGame.cs" region="Bridge" title=""
```

`JointFactory` creates the others in the same way:

| Joint | What it does |
|---|---|
| `RevoluteJoint` | A hinge. It can have limits and a motor: doors, flippers, wheels. |
| `WheelJoint` | A wheel with suspension and a motor: cars. |
| `PrismaticJoint` | Slides along one line: pistons, lifts. |
| `DistanceJoint` | Keeps two points a fixed distance apart, or springs back to it. |
| `RopeJoint` | Lets two points come closer, but not move further apart. |
| `WeldJoint` | Glues two bodies together. |
| `FixedMouseJoint` | Pulls a body towards a point. |

The last one is great fun, because it lets the player pick things up:

```csharp file="snippets/physics/PhysicsGame.cs" region="Drag" title=""
```

When you remove a body, its joints disappear with it. Removing such a joint again throws an exception, which is why this code checks first.

## Explosions and rays

An explosion is a push away from its centre, and the library has one ready:

```csharp file="snippets/physics/PhysicsGame.cs" region="ExplosionUsing" title="Game1.cs"
```

```csharp file="snippets/physics/PhysicsGame.cs" region="Explosion" title=""
```

With these numbers, boxes of 1 kilogram got a speed of 11.3 meters per second at a distance of 1 meter, 7.5 at 2 meters, 3.8 at 3 meters, and nothing at 5 meters. Heavier boxes move less.

A **ray cast** finds what's on the line between two points, for lines of sight and laser beams:

```csharp file="snippets/physics/PhysicsGame.cs" region="RayCast" title=""
```

The number you return decides what happens next: -1 ignores this fixture, 0 stops, and `fraction` shortens the ray to this point, so that you end up with the nearest hit.

## A player among the crates

If your hero has to push crates and stand on them, the hero needs a body too. A capsule that can't fall over, and whose sideways speed you set yourself, is a good start:

```csharp file="snippets/physics/PhysicsGame.cs" region="Player" title=""
```

In my test, this hero stopped at a wall, slid down it after a jump instead of sticking to it, and jumped 3.1 meters high. It's still hard to get the exact feel of a good platformer this way. Many games therefore move the hero with [their own code](collision.html#movement-that-slides-along-walls), and use the engine only for the debris.

## Solid ground from tiles

One box for each solid [tile](tilemaps.html) seems the obvious way to build a level, but it has a nasty side effect. Things that slide over the ground catch on the seams between the boxes. I let crates, balls and heroes land on such a floor with a sideways speed of 8 meters per second. Of 40 crates, 4 stopped dead, although the floor had no friction at all, and most of the heroes lost some speed.

Make one long box from all neighbouring tiles instead. In the same test, nothing stopped or slowed down any more:

```csharp file="snippets/physics/PhysicsGame.cs" region="Tiles" title=""
```

`CreateEdge` lines, as in the first example, work just as well for flat ground, and `CreateChainShape` makes hills from a list of points.

## Seeing what the engine sees

When something behaves strangely, look at the real shapes. The package `Aether.Physics2D.Diagnostics.MG` draws them over your game, here while <kbd>F1</kbd> is held:

```csharp file="snippets/physics/PhysicsGame.cs" region="DebugUsing" title="Game1.cs"
```

```csharp file="snippets/physics/PhysicsGame.cs" region="DebugView" title=""
```

It needs a SpriteFont called `DiagnosticsFont` at the top of your content folder. Any [`.spritefont` file](text.html#getting-a-font) with that name will do.

## How much is too much?

500 falling and tumbling crates took 1 to 1.4 milliseconds per step on my computer, and up to 6 in the worst step. Half a minute later, nearly all of them lay still, and a step took 0.04 milliseconds, because bodies that haven't moved for half a second go to **sleep** until something touches them. So the number of *moving* things matters, and even big levels are fine. Remove what falls out of the world, because it would fall forever.

## Other engines

- **Box2D 3** is the newest version of the engine that most others are based on. [Box2D.NET](https://github.com/ikpil/Box2D.NET) is a C# port of it.
- For **3D physics**, look at [BepuPhysics 2](https://github.com/bepu/bepuphysics2) or [Jitter 2](https://jitterphysics.com/). Both are written in C#.

## Common mistakes

| Symptom | Cause |
|---|---|
| Everything falls in slow motion | Pixels used as meters. Choose a scale. |
| Things fall upwards | `new World()` without your own gravity. |
| `The World is locked.` | A body was added or removed in a collision method. Do it after `Step`. |
| Sprites are drawn half a crate away from where they collide | A body's position is its centre. Use the centre of the sprite as its origin. |
| Things get stuck on flat ground | The ground consists of many boxes next to each other. Merge them. |
| The hero sticks to walls | Friction. Set it to 0 for the hero's fixtures. |
| Fast things fly through others | Set `IsBullet = true` on them. |
| The physics behaves differently on every computer | The steps don't have the same length. |

## Exercises

1. Build a tower of your own and find the fewest balls that knock everything off it.
2. Give the balls a `Restitution` of 0.9, and the crates a `Friction` of 0. What changes?
3. Add coins to the level and count the ones that the ball touches.
4. Hang a wrecking ball from a chain: a row of small bodies with hinges, and a heavy circle at the end.
5. Build a car from a box and two circles, with two `WheelJoint`s. Drive it with `MotorSpeed` over hills made with `CreateChainShape`.
6. Let a broken crate leave four small pieces behind that fly apart. Give them a category so that they don't hit each other.
