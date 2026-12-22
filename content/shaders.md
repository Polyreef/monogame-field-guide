---
title: Shaders
nav: Shaders
description: Writing your own shaders for MonoGame in HLSL. How pixel shaders work, one effect file that builds for every platform, using effects with SpriteBatch, parameters and their traps, six complete effects (grayscale, flash, dissolve, wave, outline and a CRT filter), post-processing, and the error messages you'll meet.
level: advanced
---

A **shader** is a small program that runs on the graphics card. Everything MonoGame draws already goes through shaders: `SpriteBatch` uses a built-in one that reads the texture and multiplies it by the tint colour. Writing your own lets you decide the colour of every pixel, which makes possible effects that sprites alone can't do: flashing white, dissolving, outlines, wobbling water, retro screen filters, lighting.

This chapter is about **pixel shaders** for 2D games, the kind you'll write most. Every shader here was compiled and run on MonoGame 3.8.6 with the Vulkan backend, and the pictures were rendered by them. Their OpenGL branch follows MonoGame's own effect template, but I couldn't build it myself, for the reason in the warning below.

## How a pixel shader works

When you draw a sprite, the GPU works in two steps:

<figure class="fig diagram">
<svg viewBox="0 0 700 150" role="img" aria-label="Three boxes connected by arrows. First, SpriteBatch.Draw, with a texture, a position and a tint. Second, the vertex shader, which is SpriteBatch's own and places the sprite's four corners. Third, highlighted, the pixel shader, which is yours: it runs once for every pixel the sprite covers and returns that pixel's colour.">
<defs><marker id="sh-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<rect class="box" x="10" y="30" width="190" height="90" rx="8"/>
<text x="105" y="62" text-anchor="middle">SpriteBatch.Draw</text>
<text x="105" y="88" text-anchor="middle" class="small">texture, position, tint</text>
<path class="line" d="M206 75 L248 75" marker-end="url(#sh-arr)"/>
<rect class="box" x="255" y="30" width="190" height="90" rx="8"/>
<text x="350" y="62" text-anchor="middle">Vertex shader</text>
<text x="350" y="86" text-anchor="middle" class="small">SpriteBatch's own:</text>
<text x="350" y="104" text-anchor="middle" class="small">places the four corners</text>
<path class="line" d="M451 75 L493 75" marker-end="url(#sh-arr)"/>
<rect class="box hot" x="500" y="30" width="190" height="90" rx="8"/>
<text x="595" y="62" text-anchor="middle">Pixel shader</text>
<text x="595" y="86" text-anchor="middle" class="small">yours: runs once per pixel</text>
<text x="595" y="104" text-anchor="middle" class="small">and returns its colour</text>
</svg>
<figcaption>With SpriteBatch, you only write the pixel shader.</figcaption>
</figure>

The pixel shader is a function that the GPU calls for every pixel the sprite covers, often hundreds of thousands of times per frame, all in parallel. Each call receives:

- the **texture coordinates** of that pixel: where in the texture it is, from (0, 0) at the texture's top-left corner to (1, 1) at its bottom-right, whatever the texture's size;
- the **colour** passed to `Draw`, the tint.

It returns one thing: the pixel's colour, as four numbers from 0 to 1 for red, green, blue and alpha, premultiplied like everything else in MonoGame. Each call knows nothing about its neighbours' results, which is what lets the GPU run so many at once.

## Effect files and platforms

MonoGame shaders are written in **HLSL**, the shader language of DirectX, in `.fx` files called **effects**. The content builder compiles them for the platform you build for, which is why one source file has to satisfy several compilers:

| Platform | Compiler | Shader model | Defined symbols |
|---|---|---|---|
| DesktopGL | Microsoft's FXC, then converted to GLSL | 3 | `OPENGL` |
| WindowsDX | FXC | 4 | `SM4` |
| WindowsDX12 | DXC | 6 | `SM6` |
| DesktopVK | DXC, to SPIR-V | 6 | `SM6`, `VULKAN` |

Add the files to the content builder like any other asset:

```csharp file="snippets/shaders-builder/Builder.cs" region="EffectRule" title=""
```

> [!WARNING]
> Building **OpenGL** shaders on Linux or macOS needs **Wine**, because the compiler that MGFXC relies on only runs on Windows. Without it, the build fails with `MGFXC0001: MGFXC effect compiler requires a valid Wine installation to be able to compile shaders.` The [MGFXC0001 page](https://docs.monogame.net/errors/mgfx0001?tab=linux) explains how to set Wine up. Vulkan shaders compile with DXC, which runs natively on Linux, macOS and Windows: on my Linux machine, the Vulkan build needed nothing extra.

## A template for every platform

Every effect in this chapter starts with the same header. It adapts the code to each compiler:

```hlsl file="snippets/shaders/Effects/Grayscale.fx" region="Header" title="Effects/Grayscale.fx"
```

- The `#if` block picks the **shader model** for each platform and renames a few things the old OpenGL compiler spells differently. MonoGame's own effect template has the same OpenGL branch, and writes `COLOR` where newer compilers want `SV_TARGET`: the extra `#define` lets the rest of the file use the new name everywhere.
- The texture is declared in two ways, because Shader Model 6 dropped the old `sampler2D` and `tex2D`. The `SAMPLE_SPRITE` macro hides the difference, so the rest of the file is the same everywhere.
- `VertexShaderOutput` must match what SpriteBatch's vertex shader produces: a position, the tint colour and the texture coordinates.

The rest of the file is the effect itself. Here is a complete grayscale effect:

```hlsl file="snippets/shaders/Effects/Grayscale.fx" region="Grayscale"
```

`MainPS` reads the texture at this pixel's coordinates and multiplies by `input.Color`, exactly as SpriteBatch's own shader does, so tinting and fading still work. Then it changes the colour. The `technique` at the end tells MonoGame which function to use. It sets only a pixel shader, so SpriteBatch keeps using its own vertex shader, and a camera's transform matrix still works: in a test, a sprite drawn with this effect and a translation matrix moved as it should.

### A little HLSL

HLSL looks like C#, with types and functions made for graphics:

| HLSL | Meaning |
|---|---|
| `float`, `float2`, `float3`, `float4` | One to four numbers. A `float4` is a colour (r, g, b, a) or a position. |
| `color.rgb`, `color.a`, `gray.xxx` | **Swizzling**: pick or repeat components. `gray.xxx` makes a `float3` from one number. |
| `dot(a, b)` | Multiply component by component and add up: a weighted sum. |
| `lerp(a, b, t)` | Blend from `a` to `b` by `t` (0 to 1), like `MathHelper.Lerp`. |
| `saturate(x)` | Clamp to the range 0 to 1. |
| `frac(x)` | The part after the decimal point: `frac(2.75)` is 0.75. |
| `smoothstep(a, b, x)` | 0 below `a`, 1 above `b`, and a smooth curve in between. |
| `sin`, `cos`, `floor`, `abs`, `min`, `max`, `pow` | The usual maths functions. |

## Using an effect

Load the effect, find its parameters once, and pass it to `Begin`:

```csharp file="snippets/shaders/ShaderGame.cs" region="Load" title="Game1.cs"
```

```csharp file="snippets/shaders/ShaderGame.cs" region="Draw"
```

Every sprite drawn between that `Begin` and `End` goes through the effect. To draw other sprites normally, start a new batch without it.

## Parameters and their traps

Global variables in the effect, such as `Amount`, are **parameters**. Set them from C# with `SetValue`. A `float` takes a `float`, a `float2` a `Vector2`, a `float4` a `Vector4` (`Color.ToVector4()` converts colours), a `float4x4` a `Matrix`, and a texture a `Texture2D`. Parameter names are case-sensitive: `Parameters["amount"]` returned `null` for a parameter called `Amount`.

Values stay set until you change them. Set constant values once, after loading. `_wave` and `_outline` are two more `Effect` fields, for effects from [further down](#six-effects), and `_waveTime` is another `EffectParameter`:

```csharp file="snippets/shaders/ShaderGame.cs" region="SetUp"
```

and values that change every frame, such as time, in `Draw`:

```csharp file="snippets/shaders/ShaderGame.cs" region="Time"
```

Three things about parameters surprised me in testing:

- **Initial values in the `.fx` file are ignored** with Shader Model 6. A test effect declared `float Amount = 1.0;`. It was never set from C#, and drew as though `Amount` were 0. DXC does warn about it, with `warning: Initializer of external global will be ignored`, but warnings are easy to miss in a build log. Always set every parameter from C#.
- **One value per batch.** SpriteBatch normally draws everything when `End` is called, so it uses whatever values the parameters have *then*. In a test that set `Amount` to 0, drew a sprite, set it to 1 and drew another, both sprites came out fully white. With `SpriteSortMode.Immediate`, which draws each sprite at once, the first stayed red and the second was white, but every sprite then costs a separate draw call. Usually the answer is a batch per value:

  ```csharp file="snippets/shaders/ShaderGame.cs" region="OneValuePerBatch"
  ```

- **Unused parameters can disappear.** Shader compilers may remove a parameter that the code never uses, and then `Parameters["Name"]` returns `null`, so `SetValue` throws a `NullReferenceException`. This often happens while experimenting, when you comment out the line that used it. In my Vulkan test, an unused parameter was kept, so don't rely on either behaviour. If a parameter might be unused, write `?.SetValue(...)`.

## Six effects

<figure class="fig"><img src="img/shaders-gallery.png" alt="A slime and the hero drawn six times with different effects: unchanged; in grey; almost completely white; dissolving, with random pixels missing and orange pixels at the edges of the holes; wobbling, with each row of pixels shifted sideways; and with a yellow outline around their shapes." width="1100" height="250" loading="lazy"><figcaption>The six effects from this chapter, rendered by MonoGame on Vulkan.</figcaption></figure>

### Grayscale

Shown above. `Amount` blends between the original and grey, so you can fade the colour out, for example while the game is paused or when the player loses.

### Flash

The shader version of the [Game feel](game-feel.html#hit-flashes) chapter's hit flash, with no extra texture:

```hlsl file="snippets/shaders/Effects/Flash.fx" region="Flash"
```

Because colours are premultiplied, white at a pixel's opacity is `(a, a, a)`, not `(1, 1, 1)`. Using `color.aaa` keeps the soft edges of the sprite correct.

### Dissolve

A random number for every texture pixel decides when that pixel disappears. As `Amount` goes from 0 to 1, more and more pixels vanish, and the ones about to go are drawn in the edge colour, like burning paper:

```hlsl file="snippets/shaders/Effects/Dissolve.fx" region="Dissolve"
```

`TextureSize` must be the size of the texture being drawn, because the noise is made of one cell per texture pixel. When I first made the gallery picture, I set it once for the slime's sprite sheet and then drew the hero with the same values: the hero dissolved in tall stripes instead of single pixels. Set parameters that depend on the texture for each texture you draw.

### Wave

Shifting the texture coordinates, instead of the colour, distorts the image. Here each row is shifted sideways by a sine wave that moves over time:

```hlsl file="snippets/shaders/Effects/Wave.fx" region="Wave"
```

Distortion works best on whole images, such as water reflections, heat haze or a dream sequence. On a sprite from a sprite sheet, the shifted coordinates can reach into the neighbouring frame, so leave transparent space between frames. `Amplitude` is a fraction of the whole texture's width.

### Outline

A see-through pixel with an opaque neighbour is just outside the shape, so it becomes part of the outline:

```hlsl file="snippets/shaders/Effects/Outline.fx" region="Outline"
```

`TexelSize` is the size of one texture pixel in texture coordinates, so `uv + float2(TexelSize.x, 0)` is the pixel to the right. Like `TextureSize`, it must match the texture being drawn. The outline can only be drawn on pixels inside the sprite's rectangle, so the sprite needs at least one transparent pixel of space around it in its texture.

## Post-processing

**Post-processing** applies an effect to the whole finished image instead of to single sprites. Draw the game into a [render target](render-targets.html), then draw the render target to the screen through the effect. Here, `_gameImage` is a `RenderTarget2D` of 320 × 180 pixels, and `DrawGame` stands for all your drawing code:

```csharp file="snippets/shaders/ShaderGame.cs" region="PostProcess"
```

This CRT filter imitates an old television. It darkens the bottom of every row of game pixels to draw scanlines, and darkens the corners:

```hlsl file="snippets/shaders/Effects/Crt.fx" region="Crt"
```

<figure class="fig"><img src="img/shaders-crt.png" alt="The same platformer level twice. On the left, unchanged. On the right, with thin dark horizontal lines across the whole image and slightly darker corners." width="1310" height="380" loading="lazy"><figcaption>A 320 × 180 game image drawn at twice its size, without and with the CRT effect.</figcaption></figure>

The same structure gives colour grading, screen-wide flashes, pixelating transitions and, with several passes, bloom: extract the bright parts into another render target, blur it, and add it back.

## When things go wrong

Shader errors appear when the content is built, with the file, line and column. For example, using `sampler2D` with Shader Model 6 gave:

```text
Broken.fx:14:1: error: unknown type name 'sampler2D'; did you mean 'sampler'?
```

| Message or symptom | Cause | Fix |
|---|---|---|
| `MGFXC0001: MGFXC effect compiler requires a valid Wine installation` | Building OpenGL shaders on Linux or macOS | Set up Wine (see the link above), build that content on Windows, or use the Vulkan backend. |
| `Invalid Vulkan pixel profile 'ps_4_0_level_9_1'! Requires ps_6_0.` | An effect without the Shader Model 6 branch | Use the header from this chapter. |
| `unknown type name 'sampler2D'` | `sampler2D` and `tex2D` with Shader Model 6 | Use `Texture2D`, `SamplerState` and `.Sample`, through the `SAMPLE_SPRITE` macro. |
| `NullReferenceException` on `SetValue` | The parameter's name is misspelt, or the compiler removed an unused parameter | Check the spelling and case; use `?.SetValue` for parameters that may be unused. |
| Every sprite in the batch gets the same value | Parameters are applied when the batch is drawn | One batch per value, or `SpriteSortMode.Immediate`. |
| The effect does nothing, or seems stuck at its starting value | The parameter was never set; initial values in the file are ignored on Shader Model 6 | Set every parameter from C#. |
| Tinting and fading stop working | The shader doesn't multiply by `input.Color` | Multiply the texture colour by `input.Color`. |

The best debugging tool is the output itself: return an intermediate value as a colour. `return float4(input.TextureCoordinates, 0, 1);` shows the texture coordinates as red and green, which immediately shows where a sprite sheet frame sits in the texture. For deeper problems, a graphics debugger such as RenderDoc can show every draw call and texture (see [Debugging](debugging.html)).

MonoGame's published plans for version 3.9 include a unified shader compiler, which should make the platform differences in this chapter's header unnecessary.

## Learning more

- MonoGame's own tutorial has a [chapter on shaders](https://docs.monogame.net/articles/tutorials/building_2d_games/24_shaders/) and an [advanced 2D shaders tutorial](https://docs.monogame.net/articles/tutorials/advanced/2d_shaders/).
- [The Book of Shaders](https://thebookofshaders.com/) teaches pixel-shader thinking step by step. It uses GLSL, but the ideas, and most functions, carry over to HLSL directly.
- [Shadertoy](https://www.shadertoy.com/) has thousands of shaders to read and modify in the browser.

## Exercises

1. Use the flash effect for an enemy that's hit: set `Amount` to 1 and fade it to 0 over 0.15 seconds, drawing that enemy in its own batch.
2. Dissolve an enemy when it dies by animating `Amount` from 0 to 1 over 0.6 seconds, then remove it.
3. Add an `Effect` parameter to the [render targets](render-targets.html) chapter's `VirtualScreen.EndDraw`, and use it to apply the CRT effect to a whole game.
4. Make a water reflection: draw the level a second time, flipped upside down below the waterline, through the wave effect, tinted blue.
5. Write a "damage" post-processing effect that tints the screen's edges red, with a strength you can animate.
6. Visualise texture coordinates with `return float4(input.TextureCoordinates, 0, 1);` for a whole texture and for one frame of a sprite sheet. Explain the difference.
