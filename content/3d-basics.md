---
title: 3D basics
nav: 3D basics
description: Drawing in three dimensions with MonoGame. Coordinates, the world, view and projection matrices, your first triangle, BasicEffect, vertex and index buffers, winding order and culling, the depth buffer, textures, lighting and fog, an orbit camera, picking objects with the mouse, and mixing 3D with SpriteBatch.
level: advanced
---

MonoGame has no 3D editor and no scene system, but it has everything needed to draw in 3D: maths types for positions and transformations, vertex and index buffers, a depth buffer, built-in lighting effects and a model loader. This chapter builds a small scene from scratch: textured crates on a checkerboard, lit by a sun and fading into fog, with a camera you can turn and crates you can point at with the mouse.

<figure class="fig"><img src="img/3d-crates.png" alt="Four pixel-art wooden crates on a green checkerboard ground under a blue sky. The ground fades into the sky in the distance. The crate under the mouse pointer is slightly brighter than the others." width="900" height="460" loading="lazy"><figcaption>The scene this chapter builds, rendered by its code. The crate under the pointer glows.</figcaption></figure>

Everything here was tested with MonoGame 3.8.6 on the Vulkan backend. The next chapter, [3D models](3d-models.html), loads models made in programs such as Blender.

## Coordinates in 3D

A position in 3D is a `Vector3` with three coordinates. MonoGame uses the same directions as XNA:

<figure class="fig diagram">
<svg viewBox="0 0 640 250" role="img" aria-label="Three axes from one point. X points right, Y points up, and Z points out of the screen towards the viewer, drawn going down and to the left. A dashed line continues the Z axis into the screen, labelled minus Z, Vector3.Forward.">
<defs><marker id="ax-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<path class="line dash" d="M200 150 L275 95"/>
<text x="282" y="92" class="small">−Z: into the screen (Vector3.Forward)</text>
<path class="line hot" d="M200 150 L340 150" marker-end="url(#ax-arr)"/>
<text x="348" y="155" class="small">+X: right (Vector3.Right)</text>
<path class="line hot" d="M200 150 L200 25" marker-end="url(#ax-arr)"/>
<text x="210" y="30" class="small">+Y: up (Vector3.Up)</text>
<path class="line hot" d="M200 150 L118 210" marker-end="url(#ax-arr)"/>
<text x="20" y="236" class="small">+Z: towards you (Vector3.Backward)</text>
<circle cx="200" cy="150" r="4" fill="currentColor"/>
<text x="212" y="172" class="small">(0, 0, 0)</text>
</svg>
<figcaption>X points right, Y up, and Z out of the screen, towards you. Forward is −Z.</figcaption>
</figure>

- **Y points up**, unlike SpriteBatch, where Y points down the screen.
- **`Vector3.Forward` is (0, 0, −1)**: into the screen. A camera with no rotation looks that way.
- Units are whatever you decide. Most people use **1 unit = 1 metre**, which is also what glTF model files use.

## Three matrices

Getting a 3D point onto the screen takes three steps, each described by a `Matrix`:

| Matrix | Answers | Usually made with |
|---|---|---|
| **World** | Where is this object, how big, which way is it turned? | `CreateScale`, `CreateRotationY`, `CreateTranslation` |
| **View** | Where is the camera, and what is it looking at? | `Matrix.CreateLookAt(position, target, Vector3.Up)` |
| **Projection** | What kind of lens does the camera have? | `Matrix.CreatePerspectiveFieldOfView(...)` |

Every object has its own world matrix; the view and projection belong to the camera. The projection decides what the camera can see:

<figure class="fig diagram">
<svg viewBox="0 0 640 260" role="img" aria-label="Side view of a camera on the left. Two lines open from it towards the right, the field of view. A short line near the camera marks the near plane, and a long line far to the right marks the far plane. A crate between the planes and inside the lines is labelled drawn. A crate below the lower line is labelled not drawn.">
<rect class="box" x="18" y="112" width="36" height="26" rx="4"/>
<path class="line" d="M54 125 L66 116 L66 134 Z"/>
<text x="36" y="160" text-anchor="middle" class="small">Camera</text>
<path class="line" d="M66 125 L600 26 M66 125 L600 224"/>
<path class="line" d="M134 112.4 A70 70 0 0 1 134 137.6"/>
<path class="line" d="M118 190 L133 140"/>
<text x="96" y="206" class="small">Field of view</text>
<path class="line hot" d="M110 114 L110 136"/>
<text x="110" y="96" text-anchor="middle" class="small">Near plane</text>
<path class="line hot" d="M600 26 L600 224"/>
<text x="600" y="248" text-anchor="end" class="small">Far plane</text>
<rect class="box hot" x="380" y="112" width="30" height="30" rx="2"/>
<text x="395" y="102" text-anchor="middle" class="small">Drawn</text>
<rect class="line dash" x="330" y="200" width="30" height="30" rx="2"/>
<text x="370" y="222" class="small">Not drawn</text>
</svg>
<figcaption>Only what lies inside the field of view, between the near and far planes, is drawn.</figcaption>
</figure>

```csharp file="snippets/3d-basics/Projection.cs" region="Projection" title=""
```

Keep the near plane as far out as your game allows. The depth buffer, explained below, has the most precision close to the near plane, and a tiny value such as 0.0001 makes distant surfaces flicker through each other. For strategy games and isometric views, `Matrix.CreateOrthographic(width, height, near, far)` gives a projection without perspective, where far things don't get smaller.

## Your first triangle

This complete game draws a triangle with a different colour at each corner, spinning around the vertical axis:

```csharp file="snippets/3d-basics/TriangleGame.cs" region="All" title="Game1.cs"
```

<figure class="fig"><img src="img/3d-triangle.png" alt="A triangle on a cornflower blue background. Its top corner is red, its bottom right corner green and its bottom left corner blue, with the colours blending smoothly in between." width="480" height="300" loading="lazy"><figcaption>The triangle, before it starts spinning. The graphics card blends the corner colours across it.</figcaption></figure>

- A **vertex** is a corner. `VertexPositionColor` holds a position and a colour; MonoGame also has `VertexPositionTexture`, `VertexPositionColorTexture` and `VertexPositionNormalTexture`.
- **`BasicEffect`** is MonoGame's built-in 3D shader. Set its three matrices, then for each **pass** of its technique, call `Apply` and draw.
- `DrawUserPrimitives` draws vertices from an ordinary array. `PrimitiveType.TriangleList` means every three vertices make a triangle, and the last argument is how many triangles to draw.

The game sets `RasterizerState.CullNone` so that the triangle stays visible from behind. Without it, it disappears for half of every turn, which is the subject of the next section.

## Winding order and culling

A triangle has a front and a back. The graphics card decides which side you're looking at from the order of its corners **on the screen**: if they go round clockwise, you see the front.

<figure class="fig diagram">
<svg viewBox="0 0 600 225" role="img" aria-label="Two triangles. In the left one, corners 1, 2 and 3 go round clockwise: top, bottom right, bottom left. A clockwise arrow is inside it, and it is labelled front face, drawn. In the right one, corners 1, 2 and 3 go round counter-clockwise: top, bottom left, bottom right. It has a dashed outline and a counter-clockwise arrow, and is labelled back face, culled.">
<defs><marker id="wd-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<path class="box hot" d="M150 40 L230 170 L70 170 Z"/>
<path class="line" d="M129.3 117.5 A22 22 0 0 1 172 125" marker-end="url(#wd-arr)"/>
<text x="150" y="28" text-anchor="middle" class="mono">1</text>
<text x="244" y="186" text-anchor="middle" class="mono">2</text>
<text x="56" y="186" text-anchor="middle" class="mono">3</text>
<text x="150" y="214" text-anchor="middle" class="small">Clockwise: front, drawn</text>
<path class="line dash" d="M450 40 L370 170 L530 170 Z"/>
<path class="line" d="M470.7 117.5 A22 22 0 0 0 428 125" marker-end="url(#wd-arr)"/>
<text x="450" y="28" text-anchor="middle" class="mono">1</text>
<text x="356" y="186" text-anchor="middle" class="mono">2</text>
<text x="544" y="186" text-anchor="middle" class="mono">3</text>
<text x="450" y="214" text-anchor="middle" class="small">Counter-clockwise: back, culled</text>
</svg>
<figcaption>With MonoGame's default settings, only triangles whose corners go round clockwise on screen are drawn.</figcaption>
</figure>

By default, MonoGame **culls**, that is skips, triangles whose corners go round counter-clockwise. In a closed shape such as a cube, those are the faces pointing away from the camera, which would be hidden anyway, so culling halves the work. I drew one triangle of each kind with each setting:

| `GraphicsDevice.RasterizerState` | Clockwise triangle | Counter-clockwise triangle |
|---|---|---|
| `RasterizerState.CullCounterClockwise` (the default) | Drawn | Culled |
| `RasterizerState.CullClockwise` | Culled | Drawn |
| `RasterizerState.CullNone` | Drawn | Drawn |

So when you build a shape, list each triangle's corners clockwise as seen from outside. If a shape looks inside-out, or faces vanish as it turns, the winding is reversed. Models from files are converted for you; the [next chapter](3d-models.html) covers the setting for when that goes wrong.

## Vertices and indices: a cube

The rest of this chapter builds the scene from the picture at the top, one part per section. The game runs once you've added every part up to [the camera](#an-orbit-camera). It uses two files from the [starter asset pack](downloads/StarterAssets.zip), `Textures/crate.png` and `Fonts/Hud.spritefont`, so your [builder](content-pipeline.html#writing-build-rules) needs a rule for each of the two folders.

A cube has 8 corners, but this one has 24 vertices: each face needs its own four, because a vertex also carries a **normal**, the direction its surface faces, which lighting needs, and texture coordinates, which differ per face. **Indices** then list which vertices make each triangle, so shared corners aren't repeated: 6 faces × 2 triangles × 3 corners = 36 indices.

```csharp file="snippets/3d-basics/Shapes.cs" region="Cube" title="Shapes.cs"
```

The cube doesn't change, so it goes into a `VertexBuffer` and an `IndexBuffer`, which live on the graphics card. Copying it there once is much faster than sending it with every draw:

```csharp file="snippets/3d-basics/Basics3DGame.cs" region="Load" title="Game1.cs"
```

Each crate is the same cube with its own world matrix:

```csharp file="snippets/3d-basics/Basics3DGame.cs" region="Crate"
```

The order of the multiplication matters. MonoGame applies matrices from left to right, so this scales the cube while it's still around (0, 0, 0), turns it there, and only then moves it into place. Put `CreateTranslation` first and the crate would be moved first and then swung around the world's centre, like a stone on a string.

## Drawing the scene

```csharp file="snippets/3d-basics/Basics3DGame.cs" region="Draw"
```

- The ground is two triangles from `Shapes.Ground`, sent with `DrawUserPrimitives`. With so few vertices, a buffer would gain nothing.
- `SetVertexBuffer` and `Indices` choose the cube, and `DrawIndexedPrimitives` draws its 12 triangles once per crate.
- Each `Apply` sends the effect's current settings to the graphics card, so call it after changing `World` or anything else, and before drawing.
- `Sky` and `_camera` come from the sections on [lighting](#lighting-and-fog) and [the camera](#an-orbit-camera) below.

`Ground` is the second method of `Shapes`:

```csharp file="snippets/3d-basics/Shapes.cs" region="Ground"
```

### Textures in 3D

With `TextureEnabled`, BasicEffect reads the texture at each pixel's texture coordinates. The ground's coordinates go from 0 to 40, past the texture's edge at 1. The `Wrap` in `SamplerState.PointWrap` makes the texture repeat instead of stretching its edge pixels, and `Point` keeps pixel art sharp. For smooth textures, use `LinearWrap`.

Textures far away shimmer when the camera moves, because each screen pixel covers many texture pixels. **Mipmaps**, smaller copies of the texture that the graphics card uses for distant surfaces, fix this. The content pipeline's texture processor doesn't make them by default (`GenerateMipmaps` is `false`); turn them on for 3D textures in your [build rules](content-pipeline.html#processor-settings). Fog, below, also hides the problem.

## The depth buffer

When two things overlap on screen, the nearer one should win, whatever order they're drawn in. The **depth buffer** makes that happen: it stores, for every pixel, how far away the thing drawn there is, and a new pixel is only drawn if it's nearer. I drew a near red square and then a far blue square behind it:

| Setup | Result in the middle |
|---|---|
| Render target with `DepthFormat.Depth24`, `DepthStencilState.Default` | Red: correct |
| Same target, `DepthStencilState.None` | Blue: the far square covered the near one |
| Render target with no depth buffer, `DepthStencilState.Default` | Blue: there was nothing to test against |

The window has a 24-bit depth buffer by default (`GraphicsDeviceManager.PreferredDepthStencilFormat` is `Depth24`), and `GraphicsDevice.Clear` clears it every frame. A [render target](render-targets.html) has none unless you ask for one:

```csharp file="snippets/3d-basics/Projection.cs" region="DepthTarget" title=""
```

Transparent objects need care, because a see-through window drawn first would still hide what's behind it. Draw all solid things first, then the transparent ones from the farthest to the nearest, with `DepthStencilState.DepthRead`, which tests the depth buffer without writing to it.

## Mixing 3D and SpriteBatch

SpriteBatch is the usual way to draw a HUD over a 3D scene, but it changes the graphics device's settings for its own needs. I checked them before and after a batch:

| Setting | MonoGame's default | After `SpriteBatch.Begin()` and `End()` |
|---|---|---|
| `DepthStencilState` | `Default` | `None`: no depth test |
| `BlendState` | `Opaque` | `AlphaBlend` |
| `RasterizerState` | `CullCounterClockwise` | `CullCounterClockwise` |
| `SamplerStates[0]` | `LinearWrap` | `LinearClamp` |

In the first frame the 3D looks fine. From the second frame, after the HUD has been drawn once, objects show through each other because the depth test is off, and repeating textures such as the ground's stop repeating, because `Clamp` stretches their edge pixels instead. That's why `Draw` above sets all four at the start of the 3D drawing, every frame.

For sprites that belong in the 3D world, such as trees in the distance or a health bar over a character's head, draw a textured square that always faces the camera, called a **billboard**: `Matrix.CreateBillboard` makes its world matrix.

## Lighting and fog

BasicEffect can light objects with up to three **directional lights**, light coming from one direction everywhere like sunlight, plus **ambient** light that reaches every surface equally:

```csharp file="snippets/3d-basics/Basics3DGame.cs" region="Lighting"
```

| BasicEffect property | What it does |
|---|---|
| `LightingEnabled` | Turns lighting on. Without it, colours and textures are drawn at full brightness. |
| `EnableDefaultLighting()` | Turns lighting on with a ready-made set of three lights. A quick way to make models look solid. |
| `AmbientLightColor` | Light on every surface, so shadowed sides aren't black. |
| `DirectionalLight0` to `2` | `Enabled`, `Direction` (the way the light travels), `DiffuseColor`, `SpecularColor`. |
| `DiffuseColor`, `Alpha` | The object's own colour, and its opacity. |
| `EmissiveColor` | Light the object gives off itself. The hovered crate uses it to glow. |
| `SpecularColor`, `SpecularPower` | Shiny highlights, and how small and sharp they are. |
| `PreferPerPixelLighting` | Lights every pixel instead of every corner: smoother, a little more work. |
| `FogEnabled`, `FogColor`, `FogStart`, `FogEnd` | Fades things into a colour between two distances from the camera. |

Lighting needs to know which way each surface faces, so the vertices need **normals**. With lighting on and `VertexPositionColor` vertices, which have none, drawing threw:

```text
InvalidOperationException: An error occurred while preparing to draw. This is probably because the current vertex declaration does not include all the elements required by the current vertex shader.
```

Set the fog colour to the colour you clear the screen with, and distant things fade into the sky instead of ending at a hard line. Fog also hides the far plane, so objects don't pop into view.

## An orbit camera

This camera circles around a point, like the camera in a strategy game or a 3D modelling program:

```csharp file="snippets/3d-basics/OrbitCamera.cs" region="OrbitCamera" title="OrbitCamera.cs"
```

- **Yaw** turns around the vertical axis, **pitch** tilts up and down, and **distance** zooms. `Position` turns an offset of `Distance` towards +Z by both angles.
- Pitch stops short of 90 degrees. Looking straight down, the direction of view would be the same as `Vector3.Up`, and `CreateLookAt` couldn't tell which way is up on the screen.
- The projection is recalculated from the viewport each time, so it stays right when the window is resized.

Update it every frame, then hand its matrices to the effect, as `Draw` does:

```csharp file="snippets/3d-basics/Basics3DGame.cs" region="CameraUpdate"
```

Now all the parts are there. Run the game: drag with the right mouse button to turn the camera, and zoom with the wheel.

For a first-person camera, keep the position and the two angles instead, and look from the position in the direction the angles give. The maths is the same as in `Position`, the other way round.

## Picking: what's under the mouse?

To find what the mouse points at, turn the mouse position into a **ray**, a line that starts at the camera and goes into the scene, then test which objects it hits. A new static class does that:

```csharp file="snippets/3d-basics/Picking.cs" region="MouseRay" title="Picking.cs"
```

`Viewport.Unproject` is the opposite of drawing: it turns a screen position back into a world position. Depth 0 gives the point on the near plane under the mouse, depth 1 the point on the far plane, and the ray goes from one to the other. `Ray.Intersects` then tests the ray against a `BoundingBox`, `BoundingSphere` or `Plane`, and returns how far along the ray the hit is, or `null` for a miss.

```csharp file="snippets/3d-basics/Basics3DGame.cs" region="Picking"
```

Call it in `Update`, after the camera has moved:

```csharp file="snippets/3d-basics/Basics3DGame.cs" region="Hover"
```

Then the crate under the mouse can glow. In `Draw`, set its own light before the crate's `Apply`:

```csharp file="snippets/3d-basics/Basics3DGame.cs" region="Glow"
```

`EmissiveColor` is light that comes from the object itself. The effect keeps its settings between draws, which is why `Draw` sets it back to zero for the ground.

Testing against one `BoundingBox` in world coordinates would only be exact for crates that aren't turned, because a `BoundingBox` is always lined up with the axes. Instead, the code moves the ray into each crate's own space with the inverse of its world matrix, where every crate is the same unit cube. I checked both ways:

- For a crate that isn't turned, both gave the same distance: 9.3766.
- For a crate turned 45 degrees, I sampled rays across the screen: of 1,215 rays that hit the axis-aligned box around it, 246 missed the crate itself. With the world box, the game would have picked the crate when the mouse was beside it.
- A crate twice the size and turned 45 degrees was hit at 8.42 units, where its front corner is.

For clicking on the ground, for example to move units in a strategy game, test the ray against a plane:

```csharp file="snippets/3d-basics/Picking.cs" region="GroundPoint"
```

From a camera above and in front of (0, 0.5, 0), the ray through the middle of the screen met the ground at (0, 0, −1.62), and a ray from the top of the screen, pointing at the sky, returned `null`.

## Common mistakes

| Symptom | Cause | Fix |
|---|---|---|
| Nothing appears | The camera is inside the object, it's behind the camera, or it's beyond the far plane | Check the camera position and target; try a larger far plane and a smaller scene. |
| Faces missing, or the shape looks inside-out | The triangles' corners go round the wrong way | List corners clockwise as seen from outside, or use `RasterizerState.CullNone` to check. |
| Objects show through each other from the second frame on | SpriteBatch turned the depth test off | Set `DepthStencilState.Default` and the other states before drawing 3D, every frame. |
| Objects show through each other in a render target | The render target has no depth buffer | Create it with `DepthFormat.Depth24`. |
| Everything is flat and too bright, or completely black | Lighting is off, or there's lighting but no light | `LightingEnabled` with an ambient colour and an enabled light, or `EnableDefaultLighting()`. |
| `InvalidOperationException` when drawing with lighting | The vertices have no normals | Use `VertexPositionNormalTexture`. |
| The object is in the wrong place, or orbits the centre when it should spin | Matrices multiplied in the wrong order | Scale × rotation × translation. |
| Distant surfaces flicker through each other | The near plane is too close to the camera | Use 0.1 or more. |
| The picture is stretched | The projection's aspect ratio doesn't match the window | Use `GraphicsDevice.Viewport.AspectRatio`, and update it on resize. |

## Exercises

1. Make the first triangle a square with two triangles, sharing corners through an index buffer: four vertices and six indices.
2. Add a pyramid to `Shapes`: four triangles and a square base. Check its winding by turning it around with the orbit camera.
3. Make the crate under the mouse react to a click: lift it up, or remove it.
4. Use `GroundPoint` to place a new crate where the player clicks on the ground. Snap it to whole units.
5. Add a first-person camera: WASD to walk, the mouse to look around, with the mouse locked to the window's centre.
6. Draw a HUD with SpriteBatch showing the camera's position, then remove the state reset at the start of `Draw` and watch what happens from the second frame.
7. Turn off fog and set the far plane to 15. Then bring the fog back so that things fade out before they reach the far plane.
