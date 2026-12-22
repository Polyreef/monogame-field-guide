---
title: Cameras
nav: Camera
description: A reusable 2D camera for MonoGame. Scrolling worlds bigger than the screen, smooth following, dead zones and look-ahead, keeping the view inside the level, zooming towards the mouse, converting between screen and world coordinates, culling, parallax backgrounds and split screen.
level: intermediate
---

So far, everything you've drawn has had its position given in screen pixels. Most games have a world bigger than the screen: a level that scrolls, an arena you fly around, a map you can zoom. You could subtract a scroll offset from every position by hand, but there's a much better way. `SpriteBatch.Begin` accepts a **transform matrix** that moves, rotates and scales everything drawn in that batch. A camera is just a class that builds that matrix.

## World and screen coordinates

With a camera there are two coordinate systems:

- **World coordinates**: where things are in the game. The player is at (1250, 640) in the level, wherever the camera is.
- **Screen coordinates**: where things appear in the window. The mouse position is in screen coordinates.

Game objects store and update world positions. The camera's matrix converts world to screen when drawing, and its inverse converts screen to world when you need to know what the mouse is pointing at.

<figure class="fig diagram">
<svg viewBox="0 0 760 300" role="img" aria-label="A large world, 1600 by 900 units, with a smaller rectangle inside it showing the area the camera sees. The camera's Position is the world point at the centre of that rectangle. On the right, the same area appears as the screen, 640 by 360 pixels, with the camera's position at the centre of the screen at (320, 180).">
<defs><marker id="cm-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<rect class="box" x="20" y="30" width="400" height="225" rx="4"/>
<text x="28" y="50" class="small">World: (0, 0) to (1600, 900)</text>
<rect class="box hot" x="160" y="105" width="160" height="90" rx="2"/>
<circle cx="240" cy="150" r="4" fill="currentColor"/>
<text x="240" y="172" text-anchor="middle" class="small">Position</text>
<text x="240" y="125" text-anchor="middle" class="small">what the camera sees</text>
<rect class="box hot" x="500" y="60" width="240" height="135" rx="2"/>
<circle cx="620" cy="127" r="4" fill="currentColor"/>
<text x="620" y="150" text-anchor="middle" class="small">(320, 180)</text>
<text x="620" y="215" text-anchor="middle" class="small">Screen: 640 × 360 pixels</text>
<path class="line" d="M330 150 C 400 150, 430 127, 490 127" marker-end="url(#cm-arr)"/>
<text x="410" y="118" text-anchor="middle" class="small mono">Transform</text>
<path class="line dash" d="M490 175 C 430 185, 400 185, 330 180" marker-end="url(#cm-arr)"/>
<text x="410" y="200" text-anchor="middle" class="small mono">Invert(Transform)</text>
<text x="390" y="285" text-anchor="middle" class="small">With Zoom = 4, a 640 × 360 screen shows a 160 × 90 area of the world.</text>
</svg>
<figcaption>The camera's matrix maps the part of the world it sees onto the screen. Its inverse maps back.</figcaption>
</figure>

## A camera class

```csharp file="snippets/camera/Camera2D.cs" region="Camera2D"
```

The `Transform` property builds the matrix in four steps, read top to bottom: move the world so the camera's position is at the origin, rotate around it, scale around it, then move the origin to the middle of the screen. The order matters ([Game math](math.html) explains why); this order makes `Position` the world point at the centre of the screen, and makes zoom and rotation happen around that point.

`WorldToScreen` and `ScreenToWorld` apply the matrix and its inverse to single points. I checked the class with numbers: with the camera at (500, 300), zoom 2 and a 640×360 view, the camera's position lands at the screen centre (320, 180), and the world point (510, 300), 10 units to its right, lands 20 pixels right of centre at (340, 180). `ScreenToWorld` turns (340, 180) back into (510, 300).

Create the camera once you know the size of the area it draws into:

```csharp file="snippets/camera/CameraGame.cs" region="Setup"
```

Then pass its matrix to `Begin`, and draw the world in world coordinates. Anything that should stay put on the screen, like the HUD, goes in a separate batch without the matrix:

```csharp file="snippets/camera/CameraGame.cs" region="Draw"
```

## Following the player

The simplest camera sets `Position = player.Position` every frame. It works, but it feels rigid: every tiny movement of the player moves the whole world. Try the options below; drag on the view (or focus it and use the arrow keys) to walk the red player around.

<div data-demo="camera"></div>

The `Follow` and `FollowDeadZone` methods implement the main techniques:

```csharp file="snippets/camera/Camera2D.cs" region="Follow"
```

- **Smooth following** moves the camera a fraction of the remaining distance each frame. It uses the frame-rate-independent formula from [Animation](animation.html#following-smoothly): in my test, a camera following a target 100 units away with a sharpness of 6 had covered 99.75 units after one second at 30, 60 and 144 frames per second alike. A plain `Vector2.Lerp(Position, target, 0.1f)` would follow faster on faster computers.
- **A dead zone** lets the player move freely inside a box in the middle of the screen, and only scrolls when they push against its edge. Platformers often use a dead zone horizontally and smooth following vertically, so small jumps don't bounce the view.
- **Look-ahead** aims the camera at a point in front of the player, based on their velocity, so they can see where they're going. It matters most in fast games.

These combine freely. The usage example does all three things in order: look ahead, follow smoothly, clamp:

```csharp file="snippets/camera/CameraGame.cs" region="Update"
```

## Staying inside the level

Without limits, the camera happily shows the void beyond the edge of the level. `ClampTo` keeps the visible area inside the world's rectangle, taking the zoom into account, and centres levels that are smaller than the screen:

```csharp file="snippets/camera/Camera2D.cs" region="Clamp"
```

Clamp **after** following, so the clamp has the last word. In my test, a camera at (50, 50) with zoom 2 and a 640×360 view was moved to (160, 90): exactly half the visible area (320×180) from the corner.

## Zooming

`Zoom` scales everything around the screen centre. Zooming with the mouse wheel feels much better when the point under the mouse stays put, the way map apps behave. `ZoomAt` does that by measuring where the mouse points before and after changing the zoom, and moving the camera by the difference:

```csharp file="snippets/camera/Camera2D.cs" region="ZoomAt"
```

Multiply the zoom rather than adding to it (`Zoom * MathF.Pow(1.1f, notches)`), so each wheel notch feels the same at every zoom level, and clamp it to a sensible range.

> [!TIP]
> For pixel art, whole-number zoom levels (1, 2, 3...) keep every art pixel the same size on screen. With zoom 1.5, some art pixels become one screen pixel wide and others two, which looks uneven. The [Render targets](render-targets.html) chapter shows an even better approach for pixel art games.

## The mouse in the world

The mouse position is in screen coordinates. To find out what it's pointing at in the world, convert it:

```csharp
Vector2 mouseWorld = camera.ScreenToWorld(Mouse.GetState().Position.ToVector2());
```

Use `mouseWorld` for anything in the world: aiming, clicking on enemies, placing objects in a level editor. Use the raw mouse position for the HUD and menus, which are drawn without the camera.

## Pixel snapping

When the camera position has a fractional part, sprites are drawn between pixels. With point sampling, each art pixel then rounds to a slightly different screen position each frame, and pixel art shimmers as it scrolls. With `PixelSnap` on, the camera rounds its position to whole screen pixels before building the matrix: in my test, a camera at (10.2, 5.55) with zoom 3 produced a matrix translation of exactly (289, 163).

Snapping the camera doesn't snap the sprites themselves. If a sprite still jitters relative to the background, round its drawing position too, or draw the whole world at its native resolution into a render target.

## Drawing only what's visible

`SpriteBatch` happily accepts sprites far outside the screen and the GPU discards them, but each one still costs time. In a level with 50,000 tiles, drawing all of them every frame is wasteful when only 600 are visible. `VisibleArea` gives the world rectangle the camera sees (larger when rotated), so you can skip everything outside it:

```csharp file="snippets/camera/CameraGame.cs" region="Culling"
```

For tiles, which sit in a grid, the visible range of rows and columns can be computed directly, as above. For free-moving objects, test `camera.VisibleArea.Intersects(enemy.Bounds)`. Draw slightly more than the exact area (a one-tile margin here), so large sprites that hang over the edge don't pop in and out.

## Parallax backgrounds

Distant things seem to move more slowly when you move. Draw a background layer with a camera transform that scrolls at a fraction of the world's speed, and the scene gains depth for free. `GetTransform(0.2f)` builds such a matrix: the layer moves at a fifth of the world's speed. A value of 0 fixes the layer to the screen; values above 1 make foreground layers that move faster than the world.

The hills layer in the example uses the starter asset pack's `hills.png`. Its source rectangle is wider than the texture, and the `PointWrap` sampler repeats the image sideways, so one small image covers any width.

## Split screen

For local multiplayer, give each player their own camera and draw the world twice, into two halves of the window. Setting `GraphicsDevice.Viewport` restricts drawing to a rectangle of the window, and `SpriteBatch` uses the current viewport as its screen:

```csharp file="snippets/camera/CameraGame.cs" region="SplitScreen"
```

## Rotation and shake

`Rotation` turns the view, useful for effects and for some top-down games. Note that rotating a pixel-art game breaks the pixel grid; it looks best with smooth art.

The `Offset` field moves the view without changing `Position`, so following and clamping aren't affected. The [Game feel](game-feel.html) chapter uses it for screen shake, and Neon Swarm, the capstone project, shakes its camera this way.

## Common mistakes

| Problem | Fix |
|---|---|
| The HUD scrolls away with the world | It's drawn in the same batch as the world. Draw it in a second batch without the transform matrix. |
| Clicking selects the wrong thing once the camera moves | Using the mouse position directly in the world. Convert it with `ScreenToWorld`. |
| The camera is offset by half a screen | Forgetting the final translation to the screen centre, or treating `Position` as the top-left corner. |
| Zoom happens around the top-left corner | The matrix order is wrong. Scale after moving the camera to the origin, then move to the screen centre. |
| The camera follows faster on fast computers | Lerping by a constant fraction per frame. Use `Follow`, which takes `dt`. |
| The edge of the world shows when zoomed out | Clamping without taking the zoom into account, or clamping before following. |
| Pixel art shimmers while scrolling | Fractional camera positions. Snap to whole pixels. |

## Exercises

1. Add the camera to a scene with a big level, and make it follow the player with a dead zone horizontally and smooth following vertically.
2. Show the world coordinates of the mouse in the HUD, and draw a small marker at that world position.
3. Add a minimap: draw the world a second time into a small viewport in a corner, with a camera that's zoomed out to show everything.
4. Make the zoom change smoothly: store a `TargetZoom` set by the mouse wheel, and move `Zoom` towards it a little each frame.
5. Build three parallax layers (far hills, near hills, foreground bushes) with factors of 0.2, 0.5 and 1.3.
