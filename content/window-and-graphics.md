---
title: Windows, resolution and the graphics device
nav: Window and graphics
description: Screen coordinates, the back buffer, choosing and changing resolution, fullscreen, resizable windows, vsync, colours and graphics profiles.
level: beginner
---

Before you draw anything, it helps to understand what you're drawing *on*. This chapter covers the window, the coordinate system, resolution and fullscreen, and the `GraphicsDeviceManager` and `GraphicsDevice` objects that sit between your code and the graphics card.

## Screen coordinates

MonoGame's 2D coordinates are measured in pixels from the **top-left corner**. X grows to the right and **Y grows downwards**, which is the opposite of the graphs you drew at school.

<figure class="fig diagram">
<svg viewBox="0 0 720 330" role="img" aria-label="Screen coordinates. The origin (0, 0) is at the top-left corner of the window. X increases to the right and Y increases downwards. A point at (300, 150) is 300 pixels right and 150 pixels down. The bottom-right corner is at (Width, Height).">
<defs><marker id="wg-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<rect class="box" x="60" y="40" width="560" height="250" rx="4"/>
<path class="line hot" d="M60 40 H200" marker-end="url(#wg-arr)"/>
<path class="line hot" d="M60 40 V150" marker-end="url(#wg-arr)"/>
<text x="184" y="26" class="mono">+X</text>
<text x="26" y="152" class="mono">+Y</text>
<circle cx="60" cy="40" r="5" class="fill-cf"/>
<text x="20" y="28" class="mono">(0, 0)</text>
<path class="line dash" d="M60 130 H330 M330 40 V130"/>
<circle cx="330" cy="130" r="6" class="fill-tomato"/>
<text x="342" y="126" class="mono">(300, 150)</text>
<text x="190" y="122" class="small muted" text-anchor="middle">300 px right</text>
<text x="338" y="88" class="small muted">150 px down</text>
<circle cx="620" cy="290" r="5" class="fill-cf"/>
<text x="610" y="316" class="mono" text-anchor="end">(Width, Height)</text>
</svg>
<figcaption>The top-left pixel is (0, 0). Positions are usually stored as Vector2 floats.</figcaption>
</figure>

When you draw a sprite at `new Vector2(300, 150)`, its top-left corner lands 300 pixels from the left edge and 150 pixels from the top. Positions are stored as floating-point `Vector2` values, so an object can sit between pixels while it moves smoothly.

## The back buffer

You never draw straight to the screen. MonoGame gives you a hidden image called the **back buffer**. Everything in `Draw` paints into it, and when `Draw` returns, MonoGame **presents** it: the finished picture is swapped onto the screen in one go. That's why you never see half-drawn frames, and why every frame starts with `GraphicsDevice.Clear(...)`: you're painting a fresh picture each time.

The size of the back buffer is your game's **resolution**. In a window it's normally the same as the window's drawable area.

## The two graphics objects

| Object | What it is | When you use it |
|---|---|---|
| `GraphicsDeviceManager` (`_graphics`) | Settings: resolution, fullscreen, vsync, multisampling. | Create it in the constructor; change settings and call `ApplyChanges()` later. |
| `GraphicsDevice` | The live connection to the graphics card. | Everything that draws: clearing, `SpriteBatch`, textures, render targets, shaders. Available from `Initialize` onwards. |

## Setting the resolution

Set your preferences in the constructor and MonoGame applies them when it creates the window:

```csharp file="snippets/window-and-graphics/WindowGame.cs" region="Constructor"
```

To change resolution while the game is running (from an options menu, say), set the preferences again and call `ApplyChanges()`:

```csharp file="snippets/window-and-graphics/WindowGame.cs" region="SetResolution"
```

Changing them without `ApplyChanges()` does nothing until something else applies them, which is a common source of confusion.

### Which resolution should you use?

Pick one fixed **design resolution** for your game and make everything fit it. Then decide how to scale it to the player's actual screen, described [below](#resolution-independence). 16:9 is the most common screen shape by far:

| Design resolution | Scales evenly to | Good for |
|---|---|---|
| 320×180 | 1280×720 (×4), 1920×1080 (×6) | Chunky pixel art |
| 480×270 | 960×540 (×2), 1920×1080 (×4) | Pixel art with more detail |
| 640×360 | 1280×720 (×2), 1920×1080 (×3), 3840×2160 (×6) | Detailed pixel art; a very flexible choice |
| 1280×720 | 1920×1080 (×1.5), 2560×1440 (×2) | Smooth, high-resolution art |
| 1920×1080 | 3840×2160 (×2) | High-resolution art and UI |

Pixel art looks best when it's scaled by a **whole number** (×2, ×3, ×4), so every art pixel becomes a neat square of screen pixels. Smooth, painted art can scale by any amount.

## Fullscreen

There are two kinds of fullscreen:

- **Borderless fullscreen** (`HardwareModeSwitch = false`): a borderless window that covers the screen at the monitor's own resolution. Switching in and out is instant, Alt+Tab is painless, and overlays work. This is what most modern PC games default to.
- **Exclusive fullscreen** (`HardwareModeSwitch = true`, MonoGame's default): the monitor actually changes video mode. It can be slightly faster on some systems, but switching is slow and the screen may flicker or go black for a moment.

This method toggles borderless fullscreen and remembers the windowed size:

```csharp file="snippets/window-and-graphics/WindowGame.cs" region="Fullscreen"
```

And this binds it to <kbd>Alt</kbd>+<kbd>Enter</kbd> and <kbd>F11</kbd>, the keys players expect. It compares this frame's keyboard with the previous frame's so that holding the key doesn't toggle sixty times a second; you'll learn this pattern properly in the [input chapter](input.html).

```csharp file="snippets/window-and-graphics/WindowGame.cs" region="AltEnter"
```

`_graphics.ToggleFullScreen()` also exists: it flips `IsFullScreen` and applies the change straight away. The method above does the same job but also controls which resolution each mode uses.

To find the player's screen size, or every mode their monitor supports:

```csharp file="snippets/window-and-graphics/WindowGame.cs" region="DisplayModes"
```

## Resizable windows

Let players drag the window's edges by setting `Window.AllowUserResizing`. When they do, `Window.ClientSizeChanged` fires. This handler keeps the back buffer and your stored preferences in step with the new window size, so a later `ApplyChanges()` (for example when the player toggles vsync) doesn't snap the window back to its old size:

```csharp file="snippets/window-and-graphics/WindowGame.cs" region="Resizable"
```

The guard flag stops the handler reacting to its own changes, and the size check skips minimised windows, which can report a size of zero.

Once the window can change size, your game has to cope with any size. That's the job of resolution independence.

## Resolution independence

Your design resolution and the player's window will rarely match. There are three common strategies:

1. **Fixed size.** Use one window size and don't allow fullscreen or resizing. Simple, and fine for game jams and prototypes.
2. **Scale everything.** Draw at your design resolution, then scale the result up to fit the window, adding black bars (**letterboxing**) when the shapes don't match. This is the standard choice for 2D games, and it's what this guide's projects do.
3. **Show more.** Keep things the same size on screen and let bigger windows show more of the world, while the UI anchors to the window's edges. Common in strategy games and 3D games.

There are two good ways to do strategy 2:

- **A matrix that scales everything you draw.** MonoGame.Extended's `BoxingViewportAdapter` calculates it for you and adds the bars. That's a few lines of code, and [Brick Breaker](project-brick-breaker.html#a-window-of-any-size) and [Neon Swarm](neon-swarm-1.html) both do it. The [Camera](camera.html#one-view-for-every-window-size) chapter explains how it works.
- **A render target.** You draw the whole game into an off-screen image at the design resolution, then draw that image scaled onto the back buffer. This is the way for pixel art that has to stay on its pixel grid, because the image is finished before it's scaled. The [Render targets](render-targets.html) chapter builds a reusable version step by step.

Both can also convert mouse positions back to game coordinates.

## Other window options

```csharp file="snippets/window-and-graphics/WindowGame.cs" region="WindowOptions"
```

`Window.ClientBounds` gives the window's drawable area in screen coordinates, and `GraphicsDevice.Viewport` gives the area you're currently drawing to.

> [!NOTE]
> On Windows, the template's `app.manifest` marks your game as **DPI aware**, so a 1280×720 window really is 1280×720 pixels even when Windows' display scaling is set to 150% or 200%. The window will look smaller on a high-DPI laptop than other apps do. That's why games usually offer bigger window sizes or fullscreen.

## Vsync and frame rate

`SynchronizeWithVerticalRetrace` (vsync, on by default) makes each frame wait for the monitor's next refresh before it's shown. That prevents **tearing**, where the top of the screen shows one frame and the bottom the next. Leave it on. If you turn it off, pair it with a frame-rate limit (the fixed time step already provides one), or your game will run thousands of frames per second, as the [game loop chapter](game-loop.html#the-variable-time-step) showed.

## Drawing: viewport, clear and colour

```csharp file="snippets/window-and-graphics/WindowGame.cs" region="Draw"
```

Colours are the `Color` struct, with red, green, blue and alpha (opacity) channels:

```csharp file="snippets/window-and-graphics/WindowGame.cs" region="Colors"
```

> [!IMPORTANT]
> To make something semi-transparent in MonoGame, **multiply** the colour: `Color.White * 0.5f`. Don't just lower the alpha with `new Color(255, 255, 255, 128)`. MonoGame uses **premultiplied alpha** by default, which expects the colour channels to be scaled down along with the alpha; a colour with full-strength RGB and half alpha comes out too bright. [Drawing sprites](drawing-sprites.html#transparency-and-blend-states) explains why.

## Multisampling

Multisample anti-aliasing (MSAA) smooths the jagged edges of 3D triangles and rotated geometry. Turn it on with `_graphics.PreferMultiSampling = true;` in the constructor. It does nothing for sprites drawn with `SpriteBatch` (their edges come from the texture) and it's wrong for pixel art, so most 2D games leave it off. It matters in the [3D chapters](3d-basics.html).

## Graphics profiles

`_graphics.GraphicsProfile` chooses between **Reach** (the default, matching the capabilities of older and mobile hardware) and **HiDef** (desktop-class features). The profile mainly matters when you're porting XNA games or targeting weak devices. On desktop, MonoGame 3.8.6 doesn't hold you to Reach's traditional limits: in tests on both DesktopGL and DesktopVK, 8192×8192 textures and 32-bit index buffers worked under Reach. Leave it at Reach unless something you use asks for HiDef.

> [!TIP]
> Another flag, `PreferHalfPixelOffset`, exists only for XNA compatibility. Leave it `false` in new projects.

## Exercises

1. Make the game start at 960×540, then switch to 1920×1080 when the player presses <kbd>2</kbd> and back when they press <kbd>1</kbd>.
2. Add the fullscreen toggle and try both values of `HardwareModeSwitch`. Which do you prefer?
3. Make the window resizable and draw a 20-pixel rectangle in each corner of the viewport (you can borrow the 1×1 white texture from the [game loop chapter](game-loop.html#delta-time-moving-at-the-same-speed-everywhere)). Check that they stay in the corners as you resize.
4. Print the desktop resolution and the list of supported display modes. How many does your monitor offer?
5. Fade the background colour from black to `Color.CornflowerBlue` over the first three seconds using `Color.Lerp` and `gameTime.TotalGameTime`.
