---
title: Drawing sprites
nav: Drawing sprites
description: Textures and SpriteBatch, every parameter of SpriteBatch.Draw, origins and rotation, crisp pixel art, tinting and fading, blend states, draw order, sprite sheets and drawing simple shapes.
level: beginner
---

A **sprite** is a 2D image drawn on screen: a character, a bullet, a tile, a button. In MonoGame, images are `Texture2D` objects and you draw them with a `SpriteBatch`. This chapter covers everything `SpriteBatch.Draw` can do, which is a lot: most 2D games never need another drawing API.

## Textures and the SpriteBatch

A **texture** is an image stored on the graphics card. You load one through the content pipeline (see [the previous chapter](content-pipeline.html)) and keep it in a field:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Fields"
```

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Load"
```

The examples in this chapter use `hero.png`, a 16×16 pixel character from the guide's free [starter asset pack](downloads/StarterAssets.zip), but any PNG works. Copy the pack's `Sprites` folder into `Content/Assets/`; [Your first asset](content-pipeline.html#your-first-asset) shows how it gets built. Later examples also use `coin.png` (as `_coinSheet`) and `Neon/glow.png` (as `_glow`), which are loaded in the same way.

Drawing happens between `Begin` and `End`:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Draw"
```

Why the `Begin`/`End` pair? Sending each image to the graphics card separately would be slow. `SpriteBatch` **batches** your `Draw` calls: it collects them, and at `End` it sends them to the GPU in as few large groups as possible. That's how a 2D game can draw tens of thousands of sprites per frame. The consequences:

- Every `Draw` must sit between a `Begin` and an `End`. Calling `Draw` outside throws `InvalidOperationException`, and so does calling `Begin` twice without an `End` in between.
- Settings such as blending and filtering are chosen once per batch, in `Begin`. To change them, `End` the batch and `Begin` another. Several batches per frame are normal.
- Batching works best when consecutive draws use the **same texture**, which is why games pack many images into one texture (see [sprite sheets](#sprite-sheets-and-source-rectangles)).

## The Draw overloads

`Draw` has several overloads. These three cover most needs:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Overloads"
```

The **color** argument is a **tint**: each pixel of the texture is multiplied by it. `Color.White` multiplies by one, leaving the image unchanged. It's the most common colour you'll pass.

The full overload gives you everything:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Full"
```

| Parameter | Meaning |
|---|---|
| `texture` | The image to draw. |
| `position` | Where on screen the **origin** point of the sprite is placed. |
| `sourceRectangle` | Which part of the texture to draw, in texture pixels; `null` for all of it. |
| `color` | Tint, multiplied with every pixel. Also controls transparency. |
| `rotation` | Angle in **radians**, clockwise, around the origin. Use `MathHelper.ToRadians(degrees)` to convert. |
| `origin` | The pivot point, in **texture pixels** (not screen pixels), measured from the top-left of the source rectangle. |
| `scale` | A `float` to scale evenly, or a `Vector2` for separate horizontal and vertical scale. |
| `effects` | `SpriteEffects.FlipHorizontally` and/or `FlipVertically` mirror the image. |
| `layerDepth` | A number from 0 to 1 used for sorting, when you ask for it (see [draw order](#draw-order)). |

<figure class="fig"><img src="img/sprites-params.png" alt="Six copies of the hero sprite: at a position with a red dot at its top-left corner; rotated 30 degrees around its top-left corner; rotated 30 degrees around its centre; tinted red and green; flipped horizontally; faded to 40 percent." width="1100" height="340" loading="lazy"><figcaption>The red dots mark the <code>position</code> argument. Rendered by MonoGame.</figcaption></figure>

Try the parameters yourself. The C# below the picture updates as you change them:

<div data-demo="sprite-draw" data-src="img/hero.png"></div>

## Origin: the point everything happens around

The origin is the single most misunderstood parameter. It does two things at once:

1. **Positioning.** The origin point of the sprite is placed exactly at `position`. With the default origin `(0, 0)`, `position` is the top-left corner. With an origin at the centre, `position` is the middle of the sprite.
2. **Rotation and scaling** happen around the origin.

So to spin a sprite on the spot, set the origin to its centre. `_angle` is a `float` field that grows a little in every `Update`, with `_angle += 2f * dt;` for example:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Centered"
```

Many games use a centre origin for everything that moves and rotates (ships, bullets, enemies), and a **bottom-centre** origin for characters standing on the ground, so `position` is where their feet touch the floor.

> [!NOTE]
> The origin is measured in **texture pixels**, before scaling. A 16×16 sprite drawn at scale 4 still has its centre at `(8, 8)`, not `(32, 32)`.

## Crisp pixel art

Scale up a small sprite and MonoGame, by default, smooths it with **linear filtering**, blending neighbouring pixels. That's right for photos and painted art but turns pixel art into mush. Ask for **point** (nearest-neighbour) sampling in `Begin`:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="PixelArt"
```

<figure class="fig"><img src="img/sprites-sampling.png" alt="The same 16 by 16 sprite scaled 12 times: on the left with linear filtering, blurry; on the right with point sampling, sharp square pixels." width="900" height="300" loading="lazy"><figcaption>Linear filtering (left) versus point sampling (right).</figcaption></figure>

For the sharpest results, also scale pixel art by **whole numbers** (2, 3, 4...) and draw it at whole-pixel positions. A sprite at x = 10.5 scaled by 2.5 can't line up with the screen's pixel grid, and some art pixels will come out one screen pixel wider than others. The [camera](camera.html) and [render target](render-targets.html) chapters show how to render a whole pixel-art game at low resolution and scale it up cleanly.

The four built-in sampler states are `PointClamp`, `PointWrap`, `LinearClamp` (the default) and `LinearWrap`. The *wrap* versions repeat the texture when a source rectangle extends beyond its edges, which is useful for scrolling backgrounds; *clamp* stretches the edge pixels instead.

## Tinting and fading

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Tint"
```

A white or grey sprite tinted in code is a great way to get many variations from one image: the bricks in Brick Breaker are a single grey texture drawn in six colours.

To fade, **multiply** the colour by a number from 0 (invisible) to 1 (opaque). Don't build a colour with low alpha, like `new Color(255, 255, 255, 128)`; the next section explains why that looks wrong.

## Transparency and blend states

PNG images store each pixel's colour and its **alpha** (opacity) separately. When the content pipeline builds a texture, it **premultiplies** the alpha: each colour channel is multiplied by the alpha, so a half-transparent pure red pixel (255, 0, 0, 128) is stored as (128, 0, 0, 128). This was confirmed by reading a built texture back in testing. MonoGame's default blending, `BlendState.AlphaBlend`, expects exactly that, and premultiplied alpha avoids the dark fringes that appear around scaled sprites with straight alpha.

This is why fading works by multiplying: `Color.White * 0.5f` is (128, 128, 128, 128), a correctly premultiplied half-strength white. `new Color(255, 255, 255, 128)` is not premultiplied, and the sprite comes out brighter than it should.

`Begin` takes a `BlendState` to control how each sprite combines with what's already drawn:

| Blend state | Effect | Use for |
|---|---|---|
| `BlendState.AlphaBlend` (default) | Normal transparency, for premultiplied colours. | Almost everything. |
| `BlendState.NonPremultiplied` | Normal transparency, for textures with straight alpha. | Textures loaded with `Texture2D.FromStream` without premultiplying. |
| `BlendState.Additive` | Adds the colour, scaled by alpha, to what's below. | Designed for straight-alpha textures; with premultiplied ones it scales by alpha twice and looks faint. |
| `BlendState.Opaque` | Ignores alpha completely. | Backgrounds and tiles with no transparency (slightly faster). |

Additive blending makes light: overlapping glows get brighter instead of covering each other, perfect for fire, lasers, sparks and explosions. With the premultiplied textures the pipeline produces, a blend state that simply adds the colours gives the strongest result:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="AddBlend"
```

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Glow"
```

<figure class="fig"><img src="img/sprites-blend.png" alt="Three groups of overlapping blue, red and green glows on a dark background. With AlphaBlend, later glows cover earlier ones. With BlendState.Additive they are small and faint. With One plus One additive blending they are large and bright, and brighter where they overlap." width="1200" height="320" loading="lazy"><figcaption>The same three glow sprites with three blend states, drawn with premultiplied textures.</figcaption></figure>

## Draw order

By default (`SpriteSortMode.Deferred`), sprites are drawn **in the order you call `Draw`**, each one on top of the previous ones, like a painter layering paint. Draw the background first and the HUD last. For most games, ordering your code this way is all you need.

When order is hard to control in code, `Begin` can sort sprites for you by `layerDepth`:

| Sort mode | Behaviour |
|---|---|
| `Deferred` (default) | Call order. Fast. |
| `BackToFront` | Sorted by `layerDepth`: 1 is drawn first (furthest back), 0 last (in front). |
| `FrontToBack` | The opposite. |
| `Texture` | Grouped by texture for speed; order between textures is undefined. |
| `Immediate` | Each `Draw` is sent at once, with no batching. Only needed with some custom shaders. Slow. |

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Sorting"
```

A classic use is **y-sorting** in top-down games, so characters further down the screen appear in front:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="YSort"
```

`layerDepth` is ignored unless the batch uses `BackToFront` or `FrontToBack`.

## Sprite sheets and source rectangles

Games rarely keep each image in its own file. A **sprite sheet** (or **texture atlas**) packs many images into one texture, and you choose which one to draw with a `sourceRectangle`:

<figure class="fig"><img src="img/sprites-atlas.png" alt="A coin sprite sheet with six 8 by 8 frames side by side, each outlined and numbered 0 to 5. Frame 2 is highlighted, labelled new Rectangle(16, 0, 8, 8)." width="900" height="260" loading="lazy"><figcaption>Frame <i>n</i> of a horizontal strip of 8×8 frames is <code>new Rectangle(n * 8, 0, 8, 8)</code>.</figcaption></figure>

Sprite sheets are faster, because consecutive draws from the same texture batch together, and tidier: one file per character or tileset instead of hundreds. The [animation chapter](animation.html) uses them to play frame-by-frame animations, and the [tilemaps chapter](tilemaps.html) to draw levels. Tools such as Aseprite, TexturePacker and the free Free Texture Packer can pack individual images into sheets and export the rectangles as data.

> [!TIP]
> When sprites in a sheet touch each other, linear filtering can pull in a sliver of the neighbouring frame at the edges ("bleeding"). Leave one or two pixels of transparent padding between frames, or use point sampling.

## Rectangles, lines and bars

MonoGame has no built-in "draw a rectangle" call for 2D, but a 1×1 white texture stretched with the rectangle overload does the job:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Pixel"
```

Wrap it in [extension methods](csharp-primer.html#extension-methods), in a static class, and they read like built-in features. A line is the same pixel, stretched to the line's length and rotated to its angle:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="Shapes" title="SpriteBatchShapes.cs"
```

Use them as `_spriteBatch.DrawRectangle(_pixel, hitbox, Color.Red);` for debug hitboxes, health bars, UI panels, fades to black and screen flashes. Many projects take such methods from [MonoGame.Extended](first-project.html#adding-a-library) instead: `FillRectangle`, `DrawRectangle`, `DrawLine`, `DrawCircle` and `DrawPolygon` need no pixel texture of your own. For large circles and rounded corners with smooth edges, there's [Apos.Shapes](ecosystem.html#graphics-animation-and-maps).

## Begin's other parameters

`Begin` has more options. You'll meet them in later chapters; use named arguments to set only the ones you need:

```csharp file="snippets/drawing-sprites/BeginOptions.cs" region="BeginOptions" title=""
```

## A Sprite class

As your game grows, bundling a sprite's settings into a class keeps the drawing code short:

```csharp file="snippets/drawing-sprites/SpritesGame.cs" region="SpriteClass" title="Sprite.cs"
```

## Common mistakes

| Symptom | Cause |
|---|---|
| `InvalidOperationException: Begin cannot be called again until End has been successfully called.` | A missing `End()`, often in a method that returns early or throws. |
| `InvalidOperationException: Draw was called, but Begin has not yet been called. Begin must be called successfully before you can call Draw.` | Drawing outside a `Begin`/`End` pair. |
| The sprite rotates around its corner | The origin is `(0, 0)`. Set it to the centre. |
| The sprite is offset by half its size | You set a centre origin but kept the position you'd use for a top-left origin. |
| Pixel art is blurry | `Begin(samplerState: SamplerState.PointClamp)`, and scale by whole numbers. |
| Fading makes the sprite brighter | Use `Color.White * alpha`, not a colour with a low alpha value. |
| Rotation goes crazy | You passed degrees. Rotation is in radians: `MathHelper.ToRadians(45)`. |
| A sprite is drawn behind another one | Draw order: draw it later, or use a sort mode with `layerDepth`. |
| Thin lines between tiles when scrolling | Fractional positions with linear filtering. Round positions or use point sampling, and add padding in the sheet. |

## Exercises

1. Draw the hero at the centre of the window, scaled 4 times with point sampling. Make it rotate slowly around its centre.
2. Draw a row of ten heroes with tints from `Color.FromHSV(i * 36f, 0.6f, 1f)`.
3. Make the hero face the direction it's moving: flip it horizontally when moving left.
4. Draw a health bar above the hero with `FillRectangle`: a dark background bar and a green front bar whose width shows the remaining health.
5. Draw a few glows with additive blending, following the mouse (`Mouse.GetState().Position.ToVector2()`), and compare `BlendState.Additive` with the One + One blend state.
