---
title: Render targets
nav: Render targets
description: Drawing into textures with RenderTarget2D. The rules that trip everyone up (discarded contents, cleared back buffers, missing depth), a reusable virtual screen for pixel-perfect scaling to any window with letterboxing and mouse conversion, 2D lighting with a light map, post-processing, trails and screenshots.
level: intermediate
---

Normally everything you draw goes straight to the window. A **render target** is a texture you can draw into instead. Once you've drawn into it, it's an ordinary texture: you can draw it to the screen, scaled, tinted, rotated or through a shader, as many times as you like.

That one idea unlocks a lot:

- Drawing a pixel-art game at 320×180 and scaling it up perfectly to any window size.
- Lighting: draw the lights into one texture, and use it to darken the scene.
- Post-processing: blur, colour grading or a retro CRT effect applied to the whole screen.
- Minimaps, screenshots, mirrors, and caching drawings that don't change.

## The basics

`RenderTarget2D` is a subclass of `Texture2D`. Create it once, with the size you want:

```csharp file="snippets/render-targets/RenderTargetGame.cs" region="Create"
```

To draw into it, make it the current target with `SetRenderTarget`, draw as usual, then switch back to the window with `SetRenderTarget(null)`:

```csharp file="snippets/render-targets/RenderTargetGame.cs" region="Draw"
```

Everything between the two `SetRenderTarget` calls, including `Clear`, affects the render target. Its coordinates go from (0, 0) to its own size, whatever the size of the window.

## The rules

Render targets have a few behaviours that surprise everyone once. I checked each of these with MonoGame 3.8.6 on DesktopGL and DesktopVK.

**Setting a target throws away what was in it.** The default usage, `RenderTargetUsage.DiscardContents`, lets the GPU forget the contents whenever the target is set again. In my tests, a target that was filled with red, switched away from and then set again came back cleared to opaque black. If you want to keep drawing on top of last frame's contents, ask for `PreserveContents`:

```csharp file="snippets/render-targets/RenderTargetGame.cs" region="Preserve"
```

(Older tutorials talk about a **purple screen**. XNA, and earlier versions of MonoGame, cleared discarded targets to purple rather than black, to make the mistake obvious.)

**The window is discarded too.** The window's back buffer also uses `DiscardContents`. In my test, I drew to the window, switched to a render target and back, and the window had been cleared to black. So within a frame, **render into your targets first, then draw to the window**. Don't draw half of the world, render a minimap, then draw the other half.

**There's no depth buffer by default.** A new render target has `DepthFormat.None` (the window has `Depth24`). That doesn't matter for 2D, but 3D drawn into a render target needs a depth buffer, or faces draw in the wrong order:

```csharp file="snippets/render-targets/RenderTargetGame.cs" region="Depth"
```

**Render targets are your responsibility.** They aren't loaded through the `ContentManager`, so call `Dispose()` when you no longer need one. If its size depends on the window, dispose and recreate it when the window size changes.

## Resolution independence

Players use every screen size imaginable: 1366×768 laptops, 1920×1080 monitors, 2560×1440, ultrawide 3440×1440, 4K. If you place things in pixels for one size, the game is tiny on some screens and cut off on others.

The cleanest solution, especially for pixel art, is to draw the whole game at a fixed **virtual resolution** into a render target, then scale that up to fill the window, adding bars (**letterboxing**) where the window's shape doesn't match. The game's code then only ever deals with one size.

```csharp file="snippets/render-targets/VirtualScreen.cs" region="VirtualScreen"
```

Use it like this. The game draws at 320×180 between `BeginDraw` and `EndDraw`, and converts the mouse position into game coordinates:

```csharp file="snippets/render-targets/RenderTargetGame.cs" region="VirtualGame"
```

I tested this class on DesktopGL, resizing the window the way a player dragging its corner would:

| Window | Integer scaling | Where the game appears | Mouse at the window's centre |
|---|---|---|---|
| 1280 × 720 | on | (0, 0), 1280 × 720 (4×) | (160, 90) |
| 1000 × 700 | on | (20, 80), 960 × 540 (3×), with black bars | (160, 90) |
| 1000 × 700 | off | (0, 69), 1000 × 562 (3.125×) | (160, 90) |

After the resize, the back buffer had followed the window to 1000×700 by itself; `EndDraw` reads its size every frame, so the class needs no resize events.

**Integer or fractional scaling?** With whole-number scaling, every art pixel becomes an identical square of screen pixels, but the bars can be thick: a 320×180 game in a 1000×700 window leaves a 20-pixel border at the sides and 80 at the top and bottom. Fractional scaling fills the window better, but some art pixels end up a screen pixel wider than others, which shows on fine patterns. Many pixel-art games offer both as an option.

Pick a virtual resolution that divides common screens evenly. **320×180**, **384×216**, **480×270** and **640×360** are all 16:9 and scale by a whole number to 1920×1080. 640×360 also scales by exactly 4 to 2560×1440 and by 6 to 3840×2160.

### A camera in the virtual screen

A [camera](camera.html) asks its viewport adapter how big the view is, and how much to scale. The ready-made adapters scale for the window, but here `VirtualScreen` does that already. So give the camera an adapter that always has the virtual screen's size and never scales:

```csharp file="snippets/render-targets/FixedViewportAdapter.cs" region="FixedViewportAdapter"
```

Create the camera with `new OrthographicCamera(new FixedViewportAdapter(GraphicsDevice, 320, 180))`, and use it like any other, between `BeginDraw` and `EndDraw`. The [platformer project](platformer-1.html) combines the two that way.

> [!TIP]
> For games with smooth, high-resolution art you don't need a render target: the [Camera](camera.html#one-view-for-every-window-size) chapter's `BoxingViewportAdapter` scales the picture straight in the window, cheaper and with full detail at any size. Use this class when you want every art pixel to stay a perfectly even square, or when you need the finished picture as a texture, for lighting and post-processing below.

## 2D lighting

A classic render target technique: draw the lights into a texture of their own, the **light map**, then multiply the scene by it. Where the light map is white, the scene is unchanged; where it's dark blue, the scene becomes dark blue.

<figure class="fig"><img src="img/render-targets-lighting.png" alt="Three panels. The first shows a small pixel-art level in daylight: a hero, crates, spikes, a brick platform with three coins, and a purple slime. The second shows the light map: a dark blue background with an orange glow, a blue glow, three small yellow dots and a green glow. The third, larger panel shows the level at night: everything is dark blue except where the glows are, so the hero stands in torchlight, the platform and coins are lit blue, and the slime glows green." width="1040" height="470" loading="lazy"><figcaption>Rendered with the <code>LightMap</code> class below, at 320×180, scaled up 2× for the result.</figcaption></figure>

```csharp file="snippets/render-targets/Lighting.cs" region="Lighting" title="LightMap.cs"
```

Two custom blend states do the work. `AddLight` adds the light colours together, so overlapping lights get brighter. `Multiply` multiplies the colour already on screen by the light map's colour: the formula is *source × destination colour + destination × zero*.

The lights are drawn with the camera's matrix, so they stay attached to the world as the camera moves. The `glow` texture is a soft white circle; the starter pack's `Neon/glow.png` works well. Because of the discard rule, the order within the frame matters. In this example, `_lights` is a `LightMap`, `DrawWorld` is your own drawing code, and `_camera` is the matrix that it passes to `Begin`:

```csharp file="snippets/render-targets/Lighting.cs" region="LightingDraw"
```

The `Ambient` colour sets the mood: dark blue for night, dim orange for a cave lit by lava, white to turn lighting off. Lights that flicker (vary the radius a little each frame with noise), lights that pulse with music, and day–night cycles (lerp the ambient colour over time) are all small additions to this class.

## Post-processing

Once the whole scene is in a render target, you can draw it to the window through a **shader** that changes every pixel: turning the game grey while it's paused, a blur behind a menu, a damage flash, a CRT screen effect. The [Shaders](shaders.html) chapter writes several of these; the render target part is exactly the `VirtualScreen` pattern above, with an `effect:` passed to the final `SpriteBatch.Begin`.

## More uses

- **Trails and paint.** With `PreserveContents`, a render target keeps everything drawn into it. Draw a translucent black rectangle over it each frame before drawing the moving objects, and they leave fading trails. Without the rectangle, it becomes a painting program.
- **Caching.** A complicated drawing that rarely changes, such as a static background made of thousands of tiles, can be drawn once into a render target and then drawn every frame as a single sprite.
- **Minimaps.** Draw the level, zoomed out, into a small target, then draw that in a corner of the HUD.
- **Generated textures.** Draw shapes and sprites into a target at load time to build textures in code.
- **Screenshots.** Save any render target as an image:

```csharp file="snippets/render-targets/RenderTargetGame.cs" region="Save"
```

Brick Breaker's F12 key uses this: it draws one frame a second time into a render target and saves it. On DesktopVK, reading a target back immediately after drawing into it gave me an empty image; saving it two frames later worked every time.

> [!NOTE]
> On some platforms, such as DirectX when the graphics device is reset, a render target's contents can be lost. Most games redraw their targets every frame, so it doesn't matter. If you draw into one only once (a cache), check `IsContentLost` or handle its `ContentLost` event, and draw it again.

## Common mistakes

| Problem | Fix |
|---|---|
| Part of the scene disappears, leaving black | Switching render targets in the middle of drawing the window. Draw all render targets first, then the window. |
| A render target loses last frame's drawing | `DiscardContents`, the default. Create it with `RenderTargetUsage.PreserveContents`. |
| 3D in a render target draws faces in the wrong order | The target has no depth buffer. Create it with `DepthFormat.Depth24`. |
| Nothing appears in the window at all | Forgot `SetRenderTarget(null)` before drawing the result. |
| Pixel art looks blurry when scaled up | Drawing the render target with the default `LinearClamp` sampler. Use `PointClamp`. |
| The mouse hits the wrong things after resizing | Using the raw mouse position. Convert it with `WindowToGame`. |
| Memory grows every time the window is resized | Creating new render targets without disposing the old ones. |

## Exercises

1. Brick Breaker scales with a `BoxingViewportAdapter`. Convert it to a 320×180 virtual resolution with the `VirtualScreen` class, and compare the two in a window that isn't a multiple of 960×540.
2. Add an option that switches between integer and fractional scaling with the I key.
3. Add the `LightMap` to a level: make a light follow the mouse (converted with `WindowToGame`), and let the left button place permanent coloured lights.
4. Make the ambient light cycle between day and night over one minute.
5. Make a drawing program: a `PreserveContents` render target that you paint into with the mouse, with a key that saves the picture as a PNG.
