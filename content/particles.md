---
title: Particles
nav: Particles
description: Particle effects in MonoGame. Fire, smoke, explosions and sparks built from hundreds of small sprites. A reusable emitter that creates no garbage, the settings that shape an effect, additive glow, an interactive playground that writes the C# for you, and how far you can push the particle count.
level: intermediate
---

Fire, smoke, explosions, dust, rain, magic, sparks: most of these are **particles**, hundreds of small, short-lived sprites that each follow a simple rule. Any one particle is just a soft dot that moves and fades. Hundreds of them, each slightly different, look like flames or a cloud of smoke. Particles are also one of the cheapest ways to make a game feel alive, which the [Game feel](game-feel.html) chapter builds on.

## How a particle system works

A particle system has three parts:

- **Particles.** Each has a position, a velocity, an age and a lifetime. Every frame, its age grows, forces like gravity change its velocity, and the velocity moves it. When its age reaches its lifetime, it's removed. When it's drawn, its colour and size depend on how far through its life it is.
- **An emitter.** It creates particles at its position, either a steady number per second (a torch) or many at once (an explosion).
- **Settings.** The numbers that make fire look different from smoke: how fast particles move, in which direction, how long they live, and how their colour and size change.

The variety comes from randomness. Every new particle gets a random lifetime, speed and direction within a range, so no two are alike.

## The settings

```csharp file="snippets/particles/Particles.cs" region="Settings" title="Particles.cs"
```

<figure class="fig diagram">
<svg viewBox="0 0 600 260" role="img" aria-label="An emitter at the bottom with a dashed circle around it labelled Radius. A cone opens upwards from it: an arrow straight up is labelled Direction, and an arc between the cone's two edges is labelled Spread. Four particles inside the cone fly outwards along it. Beside it, the code: Direction equals minus MathHelper.PiOver2, Spread equals MathHelper.ToRadians of 70, Radius equals 24.">
<defs><marker id="pt-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<path class="line dash" d="M200 210 L114 87.1 M200 210 L286 87.1"/>
<path class="line" d="M145.5 132.2 A95 95 0 0 1 254.5 132.2"/>
<text x="140" y="152" text-anchor="end" class="small">Spread</text>
<path class="line hot" d="M200 210 L200 52" marker-end="url(#pt-arr)"/>
<text x="208" y="60" class="small">Direction</text>
<circle class="line dash" cx="200" cy="210" r="24"/>
<path class="line" d="M200 210 L224 210"/>
<text x="232" y="214" class="small">Radius</text>
<circle cx="200" cy="210" r="4" fill="currentColor"/>
<text x="200" y="252" text-anchor="middle" class="small">Position</text>
<circle class="fill-tomato" cx="179.5" cy="153.6" r="4"/><path class="line" d="M179.5 153.6 L171.6 132" marker-end="url(#pt-arr)"/>
<circle class="fill-tomato" cx="213" cy="136.1" r="4"/><path class="line" d="M213 136.1 L217 113.5" marker-end="url(#pt-arr)"/>
<circle class="fill-tomato" cx="216.9" cy="173.8" r="4"/><path class="line" d="M216.9 173.8 L225.4 155.6" marker-end="url(#pt-arr)"/>
<circle class="fill-tomato" cx="189.5" cy="90.5" r="4"/><path class="line" d="M189.5 90.5 L187.9 72.5" marker-end="url(#pt-arr)"/>
<text x="320" y="76" class="mono">Direction = -MathHelper.PiOver2;</text>
<text x="320" y="100" class="mono">Spread = MathHelper.ToRadians(70);</text>
<text x="320" y="124" class="mono">Radius = 24f;</text>
<text x="320" y="164" class="small">Each particle starts somewhere inside the</text>
<text x="320" y="184" class="small">circle and flies off at a random angle inside</text>
<text x="320" y="204" class="small">the cone, at a random speed between</text>
<text x="320" y="224" class="small">SpeedMin and SpeedMax.</text>
</svg>
<figcaption>How <code>Direction</code>, <code>Spread</code> and <code>Radius</code> decide where particles start and which way they go.</figcaption>
</figure>

Angles are in radians, measured from the positive X axis, and Y points down in MonoGame, so straight up is −π/2 (`-MathHelper.PiOver2`). The [Math](math.html) chapter explains angles and directions in detail.

## The emitter

```csharp file="snippets/particles/Particles.cs" region="Emitter"
```

A few details in this class matter more than they look:

- **Structs in a fixed array.** The particles live in one array created up front, and spawning one just fills in the next slot, so a running effect allocates no memory at all. If each particle were a class created with `new`, a busy effect would create thousands of objects a second for the garbage collector to clean up. In my test, 10,000 live particles allocated 0 bytes per frame.
- **Removing by swapping.** The order of particles doesn't matter, so a dead particle is removed by moving the last one into its slot. That takes the same time however many particles there are. The loop runs backwards, from the end of the array, so the particle moved into slot `i` has already been updated this frame and is neither skipped nor updated twice.
- **`ref Particle p = ref _particles[i]`.** Structs are copied when assigned. Without `ref`, `p` would be a copy, every change would be made to the copy, and the particles would never move. `ref` makes `p` another name for the element in the array.
- **Fractions of a particle.** At 50 particles per second and 60 frames per second, each frame should spawn 0.83 particles. `_toEmit` keeps the fraction until it adds up to a whole particle. In my test, an emitter with a rate of 50 had exactly 100 particles after two seconds, both at 60 and at 144 frames per second.
- **Drag that ignores the frame rate.** Multiplying the velocity by `MathF.Exp(-Drag * dt)` slows particles by the same amount per second at any frame rate, like the smoothing in [Following smoothly](animation.html#following-smoothly). With a drag of 3, a particle launched at 100 pixels per second was moving at 4.98 pixels per second one second later, at 30, 60 and 144 frames per second alike.
- **A fixed capacity.** When the array is full, new particles are skipped. In a test, bursting 80 particles into an emitter with room for 50 gave exactly 50. It's a safety limit: pick a capacity a little above what the effect needs.

## Drawing and glowing

`Draw` works out how far through its life each particle is, from 0 at birth to 1 at death, and uses that to blend the colour and size between their start and end values.

For fire, sparks, lasers and magic, overlapping particles should add up to brighter light, not cover each other. The emitter does this with the trick from [Transparency and blend states](drawing-sprites.html#transparency-and-blend-states): a colour with zero alpha. With premultiplied alpha and the default `BlendState.AlphaBlend`, a zero-alpha colour is added to what's already drawn instead of covering it. Because of this, glowing and ordinary particles can be drawn in the same `Begin`/`End`, with no special blend state.

Additive colours add up quickly. Four overlapping particles of (200, 110, 40) already give (255, 255, 160), nearly white. That's why the fire preset uses darker colours than you might expect: the bright core comes from particles overlapping.

The texture should be a white, soft-edged circle, like `glow.png` in the [starter asset pack](downloads/StarterAssets.zip). Because it's white, the tint colour decides the particle's colour, and one texture serves every effect. For pixel-art games, use a small square or `particle.png` and draw with `SamplerState.PointClamp`, so particles stay crisp like the rest of the game.

For sparks, `AlignToVelocity` turns each particle to face the way it's moving and stretches it according to its speed, so fast sparks become streaks that shorten as they slow down.

## Four presets

Here are four effects as `ParticleSettings`, using only the options above:

```csharp file="snippets/particles/Particles.cs" region="Presets"
```

<figure class="fig"><img src="img/particles-presets.png" alt="Four dark panels rendered with the ParticleEmitter class. Fire: a bright yellow-orange flame with red embers rising from it, 87 particles. Smoke: a soft grey plume widening as it rises, 72 particles. Explosion: a round cloud of orange glowing dots, 90 particles. Sparks: thin yellow streaks flying up and outwards, 45 particles." width="1050" height="250" loading="lazy"><figcaption>The four presets, rendered by the <code>ParticleEmitter</code> class in MonoGame with the starter pack's <code>glow.png</code>.</figcaption></figure>

## The playground

Designing effects is mostly trial and error, and it's faster with a live preview. Pick a preset and change one setting at a time to see what it does. The code below the canvas changes to match, ready to paste into your game. Drag on the canvas to move the emitter. For the explosion and sparks, which don't emit continuously, a click or tap fires a burst.

<div data-demo="particles"></div>

The playground runs the same rules as the C# class, written in JavaScript and drawn with the browser's canvas instead of MonoGame, so the results match closely but not to the pixel.

## Using it in a game

```csharp file="snippets/particles/ParticleGame.cs" region="Usage"
```

You don't need a new emitter for every explosion. Keep one emitter per kind of effect, and for each explosion, move its `Position` and call `Burst`. Particles already in flight stay where they are, so many explosions can be in progress at once.

The same idea gives you **trails**. Set an emitter's `Position` to a rocket's position every frame, before calling `Update`, and leave `Emitting` on. Each particle starts where the rocket was at that moment and stays there, so they form a trail behind it. Particles that move *with* their owner, like a shield's sparkle, need positions relative to the emitter instead: store the offset from the emitter, and add the emitter's position when drawing.

Draw particles in the same `SpriteBatch` as the world, with the [camera](camera.html) transform, so they scroll with everything else. Draw them before the characters for dust and smoke behind them, or after for explosions and sparks in front.

## Performance

Particles are fast because they're simple and share one texture. In my test on desktop OpenGL, 10,000 particles took 0.07 ms to update and between 1.5 and 2.1 ms of CPU time to draw with `SpriteBatch`, with no garbage at all. Since every particle uses the same texture, `SpriteBatch` sends them to the GPU in very few draw calls: in the [Performance](performance.html) chapter's test, 10,000 sprites with one texture took 2 draw calls.

Most effects need far fewer particles than you'd guess: 20 to 100 for an explosion is plenty. Big numbers are better spent on many small effects than on one huge one. Draw all particles that share a texture inside one `Begin`/`End` to keep the draw calls down.

If you ever need hundreds of thousands of particles, `SpriteBatch` becomes the bottleneck, and the next step is to update and draw them on the GPU with a custom vertex buffer and shader. That's rarely needed in 2D games.

## Effect ideas

- **Landing dust:** a burst of 6 to 10 slow grey particles at the player's feet when they land, with a little gravity and a lot of drag.
- **Hit sparks:** a small burst pointing away from the surface that was hit: set `Direction` to the angle of the surface's normal, `MathF.Atan2(normal.Y, normal.X)`.
- **Pickup sparkle:** a few slow, spinning star-shaped particles that fade out.
- **Engine trail:** an emitter behind a ship whose `Rate` grows with the ship's speed.
- **Rain and snow:** a wide emitter above the screen with a very long `Radius` (or a rectangular spawn area: one of the exercises), particles falling straight down.
- **Confetti:** square particles in several colours, with spin, gravity and drag.

## Libraries

[MonoGame.Extended](https://www.nuget.org/packages/MonoGame.Extended) includes a full particle system in its `MonoGame.Extended.Particles` namespace. It's ported from the Mercury Particle Engine, an XNA-era library, and has emitter shapes (point, circle, box, ring, spray, line), modifiers for gravity, drag and vortexes, and interpolators that change colour, opacity, scale and rotation over a particle's life. I confirmed these types are in version 6.1.1. Writing your own, as in this chapter, is a good way to learn how such a system works, and it's often all a game needs.

## Common mistakes

| Problem | Fix |
|---|---|
| Particles never move | `foreach` over an array of structs, or a struct copied into a local variable, changes a copy. Use `ref` or index the array directly. |
| Effects run faster at higher frame rates | Multiply speeds and forces by `dt`, and use `MathF.Exp` for drag. |
| Glowing particles look faint | `BlendState.Additive` multiplies by alpha a second time with premultiplied textures. Use a zero-alpha colour, or a One + One blend state. |
| Fire is a white blob | Too many bright additive particles overlap. Use darker colours, smaller sizes or a lower rate. |
| Particles are squares | The texture has no soft edges, or you're drawing `pixel.png`. Use a soft circle like `glow.png`. |
| The game hitches during big explosions | Allocating a new object per particle. Use a fixed array of structs. |
| Explosions stay put on screen when the camera moves | They're drawn in the HUD's `SpriteBatch` without the camera transform. Draw them with the world. |

## Exercises

1. Combine the [Tilemaps](tilemaps.html) chapter's player with landing dust: burst a few particles at the player's feet on the frame `OnGround` changes from false to true.
2. Attach an emitter to the mouse and make its `Rate` depend on how fast the mouse moves, for a trail that appears only when moving.
3. Use an easing function from the [Animation](animation.html#tweening-from-a-to-b-over-time) chapter for the size, so particles grow quickly and then shrink slowly.
4. Add a rectangular spawn area (`Rectangle? Area` in the settings) and use it to make rain across the top of the screen.
5. Give each particle a random frame from a sprite sheet of four debris pieces. You'll need a frame index in the `Particle` struct.
6. When the emitter is full, replace the oldest particle instead of skipping the new one. Which effects look better that way?
