---
title: Particles
nav: Particles
description: Fire, smoke, explosions, sparks and trails with MonoGame.Extended's particle system. Emitters, profiles, modifiers and interpolators, glowing with additive blending, a live playground that writes the C# for you, the Ember editor, and what 10,000 particles cost.
level: intermediate
---

Fire, smoke, explosions, sparks, rain, magic, dust under a running character's feet: all of them are made the same way, from many small pictures that each live for a short time. A **particle system** creates, moves and draws them.

You could write one yourself, and it's a nice exercise. But [MonoGame.Extended](https://www.monogameextended.net/) already has a good one, based on the Mercury Particle Engine from the XNA days, and there's even a visual editor for it. This chapter uses that.

## How a particle system works

- **Particles.** Each has a position, a velocity and an age. Every frame, its age grows, forces like gravity change its velocity, and the velocity moves it. When it's too old, it's removed. Its colour and size usually change as it ages.
- **Emitters.** An emitter creates particles, either steadily (a torch) or many at once (an explosion), and holds the rules for how they behave.
- **An effect.** One or more emitters that belong together. An explosion might have one emitter for the fireball and another for the flying debris.

The variety comes from randomness. Every new particle gets a random speed and direction within a range, so no two are alike.

## Your first effect {#the-settings}

If you don't have MonoGame.Extended in your project yet, [add it](first-project.html#adding-a-library). The particle system is spread over a few namespaces:

```csharp file="snippets/particles/Effects.cs" region="Usings" title="Effects.cs"
```

This method creates a fire. It looks long, but it's a list of settings, and you'll rarely type one from scratch: the [playground](#the-playground) below writes it for you.

```csharp file="snippets/particles/Effects.cs" region="Fire" title="Effects.cs"
```

An effect releases particles each time it's **triggered**. By default it triggers itself, once a second; here it's 30 times a second with 4 particles each, so 120 particles per second. Each lives 0.8 seconds, so there are always 120 × 0.8 = 96 of them alive. That's exactly what I counted, at 30, 60 and 144 frames per second.

### Profiles: where particles start

The **profile** decides where a new particle appears and which way it goes:

| Profile | Particles start | Good for |
|---|---|---|
| `Profile.Point()` | At one point, going in every direction | Small bursts |
| `Profile.Spray(direction, spread)` | At one point, going out in a cone | Smoke, sparks, jets |
| `Profile.Circle(radius, …)` | Anywhere inside a circle | Explosions |
| `Profile.Ring(radius, …)` | On the edge of a circle | Shockwaves, shields |
| `Profile.Line(axis, length, …)` | Along a line | Fire, rain, waterfalls |
| `Profile.BoxFill(width, height)` | Anywhere inside a rectangle | Fog, falling leaves |

`Profile.Box` uses only the edges of the rectangle. Circles and rings also take a `CircleRadiation`: `Out`, `In` (towards the centre, for charging up an attack) or `None` for random directions.

<figure class="fig diagram">
<svg viewBox="0 0 600 260" role="img" aria-label="An emitter at the bottom. A cone opens upwards from it: an arrow straight up is labelled direction, and an arc between the cone's two edges is labelled spread. Four particles inside the cone fly outwards along it. Beside it, the code: Profile.Spray of minus Vector2.UnitY and MathHelper.ToRadians of 70.">
<defs><marker id="pt-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<path class="line dash" d="M200 210 L114 87.1 M200 210 L286 87.1"/>
<path class="line" d="M145.5 132.2 A95 95 0 0 1 254.5 132.2"/>
<text x="140" y="152" text-anchor="end" class="small">spread</text>
<path class="line hot" d="M200 210 L200 52" marker-end="url(#pt-arr)"/>
<text x="208" y="60" class="small">direction</text>
<circle cx="200" cy="210" r="4" fill="currentColor"/>
<text x="200" y="236" text-anchor="middle" class="small">Position</text>
<circle class="fill-tomato" cx="179.5" cy="153.6" r="4"/><path class="line" d="M179.5 153.6 L171.6 132" marker-end="url(#pt-arr)"/>
<circle class="fill-tomato" cx="213" cy="136.1" r="4"/><path class="line" d="M213 136.1 L217 113.5" marker-end="url(#pt-arr)"/>
<circle class="fill-tomato" cx="216.9" cy="173.8" r="4"/><path class="line" d="M216.9 173.8 L225.4 155.6" marker-end="url(#pt-arr)"/>
<circle class="fill-tomato" cx="189.5" cy="90.5" r="4"/><path class="line" d="M189.5 90.5 L187.9 72.5" marker-end="url(#pt-arr)"/>
<text x="320" y="92" class="mono">Profile.Spray(-Vector2.UnitY,</text>
<text x="320" y="116" class="mono">    MathHelper.ToRadians(70f))</text>
<text x="320" y="156" class="small">Each particle flies off at a random angle</text>
<text x="320" y="176" class="small">inside the cone, at a random speed</text>
<text x="320" y="196" class="small">between the two values of Speed.</text>
</svg>
<figcaption>How <code>Profile.Spray</code> sends particles out.</figcaption>
</figure>

Directions are vectors, and Y points down in MonoGame, so straight up is `-Vector2.UnitY`. The spread is an angle in radians. [Game math](math.html) explains both.

### Parameters: how each particle begins

`Parameters` holds the values a particle is born with: `Quantity` per trigger, `Speed`, `Opacity`, `Scale`, `Rotation`, `Color` and `Mass`. With one number, a parameter is always the same. With two, each particle gets a random value between them, as with `Speed` above.

Every parameter you don't set has a default, and some of the defaults are random: the opacity is anywhere from 0 to 1, and the quantity from 5 to 100. Set the ones that matter to you.

### Modifiers: what happens to it later

`Modifiers` change particles while they live. The ones you'll use most:

| Modifier | What it does |
|---|---|
| `LinearGravityModifier` | Pulls particles in a direction, in pixels per second per second. Upwards works too. |
| `DragModifier` | Slows them down, like air. |
| `RotationModifier` | Spins them. |
| `VortexModifier` | Pulls them towards a point and around it. |
| `RectangleContainerModifier` | Keeps them inside a rectangle and lets them bounce off its sides. |
| `AgeModifier` | Changes them as they get older, with **interpolators** for colour, scale, opacity and rotation. |

An interpolator goes from its `StartValue` at birth to its `EndValue` at death. Colours are given as hue, saturation and lightness, and `HslColor.FromRgb` converts an ordinary `Color`. The change goes through the numbers in between, so from orange (hue 34) to a pinkish red (hue 331), it takes the long way round, through green and blue. Choose two hues that are close, or use two emitters.

## Rules worth knowing {#the-emitter}

- **One life span per emitter.** All of its particles live equally long. For more variety, put two emitters with different life spans in the effect.
- **The capacity is a limit.** When an emitter is full, it doesn't release any more. In my test, 80 particles into a capacity of 50 gave 50.
- **At most one trigger per update.** At 60 updates per second, asking for 120 triggers a second gave me 60. For more particles, raise the `Quantity`.
- **Trigger first, then update.** A new particle gets its colour, scale and opacity from the interpolators during the next `Update`. If you trigger *after* updating, the particles are drawn once with their starting values, as a white flash.
- **It's made for 60 updates per second**, MonoGame's default. Gravity and drag are applied in steps of 1/60 second. At 30 updates per second, an explosion with strong drag spread 37% too far, because it got half the drag. If you've turned off the [fixed time step](game-loop.html), collect the elapsed time and update your effects in steps of 1/60 second. That gave the same result at 30, 60 and 144 frames per second.

## Drawing and glowing

For smoke and dust, new particles cover what's behind them: that's ordinary **alpha blending**. For fire, sparks, lasers and magic, overlapping particles should add up to brighter light. That's **additive blending**, one of the [blend states](drawing-sprites.html#transparency-and-blend-states). So draw the two kinds in separate batches. This is the whole game class, with a torch, its smoke, and an explosion at every click:

```csharp file="snippets/particles/ParticleGame.cs" region="Usage" title="Game1.cs"
```

> [!WARNING]
> Don't leave out the line that sets `GraphicsDevice.BlendState`. The library looks at the graphics device to decide how to fade a particle, and `SpriteBatch` only changes the device's blend state later, in `End`. Without the line, your effects look different depending on what was drawn before them. In my test, grey smoke turned into a solid white blob.

Additive colours add up quickly: a few overlapping orange particles are already yellow, and many are white. That's what gives the fire its bright core. If an effect becomes a white blob, use darker colours, smaller particles or fewer of them.

The texture should be a white, soft-edged circle, like `glow.png` in the [starter asset pack](downloads/StarterAssets.zip). Because it's white, the particle's colour decides everything, and one texture serves every effect. For pixel-art games, use a small square and draw with `SamplerState.PointClamp`, so particles look like the rest of the game.

## Four presets

Here are three more effects for the same class. They share a small helper method, because the structure is always the same:

```csharp file="snippets/particles/Effects.cs" region="Presets" title="Effects.cs"
```

<figure class="fig"><img src="img/particles-presets.png" alt="Four dark panels. Fire: a small flame, bright yellow at the bottom, breaking up into red embers. Smoke: a soft grey plume that widens as it rises. Explosion: a glowing orange fireball with small bright sparks flying out of it. Sparks: a fan of small yellow dots flying up and outwards." width="1050" height="250" loading="lazy"><figcaption>The four presets, rendered in MonoGame with the starter pack's <code>glow.png</code>.</figcaption></figure>

## The playground

Designing effects is mostly trial and error, and it's faster with a live preview. Pick a preset and change one setting at a time to see what it does. The code below the canvas changes to match, ready to paste into your game. Drag on the canvas to move the emitter. For the explosion and sparks, a click or tap triggers them.

<div data-demo="particles"></div>

The playground follows the library's rules, but it's drawn by your browser, so expect small differences.

## Ember, the visual editor

For effects with several emitters, use [Ember](https://github.com/MonoGame-Extended/Ember), the particle editor made for MonoGame.Extended. It's free and runs on Windows, macOS and Linux. It saves an effect as an `.ember` file, which the pipeline package you may know from [Tilemaps](tilemaps.html) can build:

```csharp file="snippets/particles-builder/Builder.cs" region="Usings" title="Builder.cs"
```

```csharp file="snippets/particles-builder/Builder.cs" region="Rule" title=""
```

Put the effect's texture in the same folder, `Particles`. The second rule is needed: when I left it out, the build succeeded, but the game couldn't find the texture. Then load the finished effect like any other content:

```csharp file="snippets/particles/ParticleGame.cs" region="Ember" title=""
```

`Content.Load` returns the **same** effect each time you ask for it. For several torches, load it once, turn `AutoTrigger` off, and call `Trigger` with the position of each torch.

## Using it in a game

You don't need a new effect for every explosion. `Trigger(position)` releases particles there, and the ones already in flight carry on, so one effect can show many explosions at once.

An effect that triggers itself does so at its `Position`. Move it along with a rocket, and the particles stay behind as a **trail**. If the rocket is fast, you'll see gaps, because it moves far between two triggers. Triggering along a line fills them. `_trail` is an effect with `AutoTrigger` turned off, and the two positions are `Vector2` fields:

```csharp file="snippets/particles/ParticleGame.cs" region="Trail" title=""
```

Draw effects with the [camera](camera.html)'s matrix, as you do with the rest of the world, by passing `transformMatrix` to `Begin` in `DrawEffects`. Draw dust and smoke before the characters, so they appear behind, and explosions after them.

An effect holds memory that the garbage collector doesn't see. When a level ends, call `Dispose` on the effects you created for it.

## Performance

Particles are cheap because they're simple and share one texture. In my test on desktop OpenGL, 10,000 particles with gravity and all three interpolators took 0.25 ms to update and 1.45 ms to draw, in 2 draw calls.

One setting is worth knowing for big effects. By default, an emitter draws its newest particles first, and with more than 1,024 particles, that allocates memory in every frame: 80 KB for 10,000 of them. With `RenderingOrder = ParticleRenderingOrder.BackToFront`, there was no such garbage, and drawing took 0.63 ms. With additive blending, the order makes no visible difference anyway.

Most effects need far fewer particles than you'd guess: 20 to 100 for an explosion is plenty. Big numbers are better spent on many small effects than on one huge one.

## Effect ideas

- **Landing dust:** 6 to 10 slow grey particles at the player's feet when they land, with a little gravity and a lot of drag.
- **Hit sparks:** a small spray pointing away from the surface that was hit. Create the profile again with the new direction before you trigger.
- **Pickup sparkle:** a few slow particles from a ring, fading out.
- **Engine trail:** an effect behind a ship, whose `Quantity` grows with the ship's speed.
- **Rain and snow:** a `Profile.Line` as wide as the screen, above the top edge, with `LineRadiation.Directional` pointing down.
- **Confetti:** one emitter per colour, with a square texture, gravity, drag and a `RotationModifier`.

## Writing your own {#libraries}

If you're curious, a small particle system is a great weekend project. Keep the particles as structs in one fixed array, so that a running effect creates no garbage. Remove a dead one by moving the last one into its place. And update them through a `ref`, because changing a copy of a struct changes nothing. Compare your result with the numbers above.

## Common mistakes

| Problem | Fix |
|---|---|
| An effect goes off by itself every second, in the corner of the screen | `AutoTrigger` is on by default. Set it to `false` for effects you trigger yourself. |
| Nothing appears | The emitter has no `TextureRegion`, or the effect isn't updated. |
| Smoke is solid white, or effects change their look depending on other drawing | Set `GraphicsDevice.BlendState` before drawing effects. |
| New explosions flash white for a moment | `Trigger` is called after `Update`. Call it before. |
| Fire is a white blob | Too many bright additive particles overlap. Use darker colours, smaller particles or a lower opacity. |
| Colours go through the whole rainbow | The two hues are far apart. Pick closer ones. |
| Particles are squares | The texture has no soft edges, or you're drawing `pixel.png`. Use a soft circle like `glow.png`. |
| Explosions stay put on screen when the camera moves | They're drawn without the camera's matrix. Draw them with the world. |
| `ContentLoadException` for a texture named in an `.ember` file | The texture isn't built. Add a rule for the pictures in the `Particles` folder. |

## Exercises

1. Combine the [Tilemaps](tilemaps.html) chapter's player with landing dust: trigger a few particles at the player's feet on the frame `OnGround` changes from false to true.
2. Attach an effect to the mouse, for a trail that follows it. Use a `LineSegment`, so that fast movements don't leave gaps.
3. Build an explosion with three emitters: a flash that lasts a tenth of a second, a fireball, and smoke that lingers for two seconds.
4. Make it rain across the top of the screen, and let the wind blow with a second gravity modifier that points sideways.
5. Make a magic portal: particles that start on a ring and move inwards, with a `VortexModifier`.
6. Design an effect in Ember and load it in your game.
