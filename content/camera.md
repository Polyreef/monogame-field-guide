---
title: Cameras
nav: Camera
description: A 2D camera with MonoGame.Extended, the community's standard library. Scrolling worlds bigger than the screen, one resolution for every window, smooth following, dead zones and look-ahead, staying inside the level, zooming towards the mouse, converting between screen and world coordinates, culling, parallax and split screen.
level: intermediate
---

So far, everything you've drawn has had its position given in screen pixels. Most games have a world bigger than the screen: a level that scrolls, an arena you fly around, a map you can zoom. You could subtract a scroll offset from every position by hand, but there's a much better way. `SpriteBatch.Begin` accepts a **transform matrix** that moves, rotates and scales everything drawn in that batch. A camera is an object that builds that matrix.

MonoGame has no camera of its own. Most MonoGame projects use the one in **[MonoGame.Extended](https://www.monogameextended.net/)**, the community's largest library, and so does this guide. If you haven't added a library to a project before, see [Adding a library](first-project.html#adding-a-library):

```bash
dotnet add Platforms/DesktopGL package MonoGame.Extended --version {{lib:MonoGame.Extended}}
dotnet add Platforms/DesktopVK package MonoGame.Extended --version {{lib:MonoGame.Extended}}
```

## World and screen coordinates

With a camera there are two coordinate systems:

- **World coordinates**: where things are in the game. The player is at (1250, 640) in the level, wherever the camera is.
- **Screen coordinates**: where things appear in the window. The mouse position is in screen coordinates.

Game objects store and update world positions. The camera's matrix converts world to screen when drawing, and its inverse converts screen to world when you need to know what the mouse is pointing at.

<figure class="fig diagram">
<svg viewBox="0 0 760 252" role="img" aria-label="A large world, 1600 by 900 units, with a smaller rectangle inside it showing the area the camera sees. The camera's Position is the world point at the centre of that rectangle. On the right, the same area appears as the screen, 640 by 360 pixels, with the camera's position at the centre of the screen at (320, 180).">
<defs><marker id="cm-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<rect class="box" x="20" y="16" width="340" height="191" rx="4"/>
<text x="30" y="37" class="small">World: (0, 0) to (1600, 900)</text>
<rect class="box hot" x="140" y="74" width="160" height="90" rx="2"/>
<circle cx="220" cy="119" r="4" fill="currentColor"/>
<text x="220" y="141" text-anchor="middle" class="small">Position</text>
<text x="220" y="94" text-anchor="middle" class="small">what the camera sees</text>
<rect class="box hot" x="516" y="48" width="224" height="126" rx="2"/>
<circle cx="628" cy="111" r="4" fill="currentColor"/>
<text x="628" y="133" text-anchor="middle" class="small">(320, 180)</text>
<text x="628" y="196" text-anchor="middle" class="small">Screen: 640 × 360 pixels</text>
<path class="line" d="M310 119 C 390 119, 430 106, 506 106" marker-end="url(#cm-arr)"/>
<text x="438" y="92" text-anchor="middle" class="small mono">Transform</text>
<path class="line dash" d="M506 148 C 440 158, 400 158, 310 153" marker-end="url(#cm-arr)"/>
<text x="438" y="178" text-anchor="middle" class="small mono">Invert(Transform)</text>
<text x="380" y="240" text-anchor="middle" class="small">With Zoom = 4, a 640 × 360 screen shows a 160 × 90 area of the world.</text>
</svg>
<figcaption>The camera's matrix maps the part of the world it sees onto the screen. Its inverse maps back.</figcaption>
</figure>

## The camera {#a-camera-class}

Two objects work together. The **viewport adapter** decides how many world units fit on the screen, whatever size the window is. The **`OrthographicCamera`** decides which part of the world that is:

```csharp file="snippets/camera/CameraGame.cs" region="Setup" title="Game1.cs"
```

`_world` is a `Rectangle` with the size of the level. Then pass the camera's matrix to `Begin`, and draw the world in world coordinates. Anything that should stay put on the screen, like the HUD, goes in a separate batch without the camera:

```csharp file="snippets/camera/CameraGame.cs" region="Draw"
```

The HUD's batch uses only the adapter's scale, so the text keeps its place and its share of the screen at every window size.

> [!IMPORTANT]
> `Position` is **not** the point the camera looks at. It's the top-left corner of the view at zoom 1. A new camera has its `Position` at (0, 0), but its `Center` at (240, 135). To point the camera at something, call `LookAt`, and read `Center` to find out where it's looking.

### One view for every window size

`BoxingViewportAdapter` scales the 480 × 270 view to fill the window and keeps its shape. If the window has another shape, it leaves bars at the sides or at the top and bottom. In a 1000 × 700 window, the view became 1000 × 563 pixels, starting 69 pixels from the top. The bars get the colour you pass to `GraphicsDevice.Clear`.

The adapter works by setting `GraphicsDevice.Viewport`, the part of the window that drawing goes to. But MonoGame sets the viewport back to the whole window in several situations: in `base.Initialize()`, after `ApplyChanges`, and whenever a render target is switched off. That's why the example creates the adapter *after* `base.Initialize()`, and calls `_viewport.Reset()` at the start of both `Update` and `Draw`, which costs next to nothing.

MonoGame.Extended has other adapters with the same methods:

| Adapter | When the window has another shape |
|---|---|
| `BoxingViewportAdapter` | Keeps the view's shape and adds bars. The usual choice. |
| `ScalingViewportAdapter` | Stretches the view to fill the window, so circles become ovals. |
| `WindowViewportAdapter` | No scaling: a bigger window shows more of the world. When the window's size changes, set the camera's `Origin` to half the new size. Otherwise, zooming is off-centre: in my test, by 200 pixels. |

For pixel art, there's another way that keeps every art pixel exactly the same size: see [Render targets](render-targets.html).

## Following the player

The simplest camera calls `_camera.LookAt(player.Position)` every frame. It works, but it feels rigid: every tiny movement of the player moves the whole world. Try the options below; drag on the view (or focus it and use the arrow keys) to walk the red player around.

<div data-demo="camera"></div>

The library leaves following to you, because it depends on the game. Two short [extension methods](csharp-primer.html#extension-methods) cover the main techniques, and because they extend `OrthographicCamera`, you call them as if they were part of it:

```csharp file="snippets/camera/CameraExtensions.cs" region="Follow" title="CameraExtensions.cs"
```

- **Smooth following** moves the camera a fraction of the remaining distance each frame. It uses the frame-rate-independent formula from [Animation](animation.html#following-smoothly): in my test, a camera following a target 100 units away with a sharpness of 6 had covered 99.75 units after one second at 30, 60 and 144 frames per second alike. A plain `Vector2.Lerp(center, target, 0.1f)` would follow faster on faster computers.
- **A dead zone** lets the player move freely inside a box in the middle of the screen, and only scrolls when they push against its edge. Platformers often use a dead zone horizontally and smooth following vertically, so small jumps don't bounce the view.
- **Look-ahead** aims the camera at a point in front of the player, based on their velocity, so they can see where they're going. It matters most in fast games.

These combine freely. Here is the whole `Update`, which looks ahead, follows smoothly, and handles the mouse, using [Apos.Input](input.html) for the input:

```csharp file="snippets/camera/CameraGame.cs" region="Update"
```

:::details The rest of this example
The fields, the content and the player's movement. Together with `Initialize` and `Draw` above, and `DrawVisibleCrates` [from further down](#drawing-only-whats-visible), it's a complete game class that you can run. The pictures and the font come from the [starter asset pack](downloads/StarterAssets.zip).

```csharp file="snippets/camera/CameraGame.cs" region="Rest" usings="all"
```
:::

## Staying inside the level

Without limits, the camera happily shows the void beyond the edge of the level. `EnableWorldBounds`, called once in `Initialize` above, keeps the visible area inside a rectangle, whatever the zoom. In a 3200 × 1800 world, looking at (50, 50) put the camera's centre at (240, 135) at zoom 1 and at (120, 67.5) at zoom 2: in both cases, the corner of the view was exactly at the corner of the world. `DisableWorldBounds` turns it off again.

Two related settings are worth knowing. `MinimumZoom` and `MaximumZoom` limit the zoom, and `IsZoomClampedToWorldBounds` stops the player from zooming out until the view is bigger than the world.

> [!WARNING]
> If the world is smaller than the view in **one** direction, the camera centres on the world in **both**, and stops scrolling. In my test, a level 1600 units wide but only 176 high, in a view 270 high, stayed locked to its middle however far the player walked. The fix is to make the bounds at least as high as the view. For that level, `new Rectangle(0, 176 - 270, 1600, 270)` adds the missing 94 units above it, as sky, and scrolling works.

## Zooming

`Zoom` scales everything around the centre of the view. Zooming with the mouse wheel feels much better when the point under the mouse stays put, the way map apps behave. `ZoomIn` takes that point as its second argument, and it must be a **world** position: in my test, the world point under the mouse stayed under the mouse exactly.

`ZoomIn` and `ZoomOut` *add* to the zoom. The code above multiplies instead (`_camera.Zoom * MathF.Pow(1.1f, notches)`) and passes the difference, so each wheel notch feels the same at every zoom level.

> [!TIP]
> For pixel art, whole-number zoom levels (1, 2, 3...) keep every art pixel the same size on screen. With zoom 1.5, some art pixels become one screen pixel wide and others two, which looks uneven.

## The mouse in the world

The mouse position is in screen coordinates. `_camera.ScreenToWorld` converts it, as in the `Update` above, and `WorldToScreen` converts the other way, for example to draw a name tag in the HUD above an enemy.

Use the converted position for anything in the world: aiming, clicking on enemies, placing objects in a level editor. For the HUD and menus, use the raw mouse position. If you use [Gum](ui.html) for them, it does that for you.

`ScreenToWorld` uses the viewport that's active when you call it, which is the second reason for `_viewport.Reset()` at the start of `Update`. When I left the whole window's viewport active, a mouse position in that 1000 × 700 window came out 11 world units away from the right place. It's an easy mistake to miss, because in a window with the same shape as the view, everything is correct.

## Pixel snapping

When the camera position has a fractional part, sprites are drawn between pixels. With point sampling, each art pixel then rounds to a slightly different screen position each frame, and pixel art shimmers as it scrolls. The matrix keeps its movement in two of its numbers, `M41` and `M42`, so rounding those to whole screen pixels stops the shimmer:

```csharp file="snippets/camera/CameraGame.cs" region="PixelSnap"
```

Snapping the camera doesn't snap the sprites themselves. If a sprite still jitters relative to the background, round its drawing position too, or draw the whole world at its native resolution into a render target.

With both rounded, watch the hero that the camera follows. While it runs, the two are rounded at different moments, so the distance between them jumps back and forth by one pixel, and the hero seems to shiver. The cure is to round the *distance* instead of the camera's position. [Little Blue Hood](platformer-1.html#following-the-hero) does that, with numbers.

## Drawing only what's visible

`SpriteBatch` happily accepts sprites far outside the screen and the GPU discards them, but each one still costs time. In a level with 50,000 tiles, drawing all of them every frame is wasteful when only 600 are visible. `BoundingRectangle` gives the world rectangle the camera sees, so you can skip everything outside it:

```csharp file="snippets/camera/CameraGame.cs" region="Culling"
```

For things in a grid, the visible range of rows and columns can be computed directly, as above. For free-moving objects, test `camera.BoundingRectangle.Intersects(enemy.Bounds)`. You don't have to do this for [tilemaps](tilemaps.html): MonoGame.Extended's tilemap renderer already draws only the tiles the camera sees.

> [!WARNING]
> Don't cull with `BoundingRectangle` when the camera is rotated. In version {{lib:MonoGame.Extended}}, turning the camera by 0.3 radians gave a rectangle 116 units high for a view that covers about 400, so objects near the top and bottom of the screen would disappear.

## Parallax backgrounds

Distant things seem to move more slowly when you move. Draw a background layer with a camera matrix that scrolls at a fraction of the world's speed, and the scene gains depth for free. `GetViewMatrix(new Vector2(0.2f))` builds such a matrix: when the camera moved 100 units, the layer moved 20. A value of 0 fixes the layer to the screen, and values above 1 make foreground layers that move faster than the world. The two parts of the vector are separate, so `new Vector2(0.2f, 1f)` slows only the sideways movement.

The hills layer in the example uses the starter asset pack's `hills.png`. Its source rectangle is wider than the texture, and the `PointWrap` sampler repeats the image sideways, so one small image covers any width.

If you make your levels in [Tiled](tilemaps.html), you don't need any code for this. An **image layer** there has a parallax factor, a tint colour and a "Repeat X" setting, and MonoGame.Extended's renderer draws it that way. The backdrops of [Little Blue Hood](platformer-1.html#step-3-a-level-in-tiled) are made like that.

## Split screen

For local multiplayer, give each player their own camera and draw the world twice, into two halves of the window. Setting `GraphicsDevice.Viewport` restricts drawing to a rectangle of the window, and a camera created from the graphics device, without an adapter, takes its size from the viewport at that moment:

```csharp file="snippets/camera/CameraGame.cs" region="SplitScreen"
```

If the window can be resized, call `SetUpSplitScreen` again when its size changes. And before converting a mouse position with one of these cameras, subtract its half's `X`: a camera without an adapter doesn't know that its view doesn't start at the window's left edge.

## Rotation and shake

`Rotation` turns the view, in radians, useful for effects and for some top-down games. Note that rotating a pixel-art game breaks the pixel grid; it looks best with smooth art.

For screen shake, move and turn the matrix after the camera has done its own work, instead of changing the camera. That way, the shake doesn't disturb following or the world bounds. One more method for `CameraExtensions` does it:

```csharp file="snippets/camera/CameraExtensions.cs" region="Shake" title="CameraExtensions.cs"
```

The offset is multiplied by the adapter's scale, so a shake that moves the picture by a hundredth of its width in a small window also does in a big one. In my tests, that was exact in four window sizes and at two zoom levels.

The [Game feel](game-feel.html#screen-shake) chapter shows how to calculate a good shake, and Neon Swarm, the capstone project, shakes its camera this way.

## How it works underneath

There's no magic in the camera. Its matrix is four simple steps multiplied together:

```csharp file="snippets/camera/ViewMatrix.cs" region="ViewMatrix" title="ViewMatrix.cs"
```

The order matters ([Game math](math.html#matrices) explains why). This order puts the camera's centre in the middle of the screen, and makes rotation and zoom happen around that point. Multiplied by the adapter's scale, it gave exactly the same 16 numbers as `GetViewMatrix` in my tests, with rotation and zoom. `ScreenToWorld` applies the inverse of the same matrix.

Knowing this helps when something looks wrong, and it means you can always write your own camera if you need one that does something unusual.

## Common mistakes

| Problem | Fix |
|---|---|
| The HUD scrolls away with the world | It's drawn in the same batch as the world. Draw it in a second batch without the camera's matrix. |
| The view is off by half a screen | `Position` was set to the player's position. Use `LookAt`. |
| Clicking selects the wrong thing once the camera moves | Using the mouse position directly in the world. Convert it with `ScreenToWorld`. |
| Clicks are only wrong in some window sizes | The whole window's viewport was active. Call the adapter's `Reset` at the start of `Update`. |
| The picture is stretched, and there are no bars | The same cause, in `Draw`: call the adapter's `Reset` first. |
| The camera won't scroll in a level that fits the screen in one direction | The world bounds are smaller than the view. Make them at least as big. |
| The camera follows faster on fast computers | Lerping by a constant fraction per frame. Use `Follow`, which takes `dt`. |
| Pixel art shimmers while scrolling | Fractional camera positions. Snap to whole pixels. |

## Exercises

1. Add the camera to a game with a big level, and make it follow the player with a dead zone horizontally and smooth following vertically.
2. Show the world coordinates of the mouse in the HUD, and draw a small marker at that world position. Then resize the window to an odd shape and check that they still match.
3. Add a minimap: draw the world a second time into a small viewport in a corner, with a camera that's zoomed out to show everything.
4. Make the zoom change smoothly: store a target zoom set by the mouse wheel, and move `Zoom` towards it a little each frame.
5. Build three parallax layers (far hills, near hills, foreground bushes) with factors of 0.2, 0.5 and 1.3.
