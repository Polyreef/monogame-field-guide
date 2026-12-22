---
title: 3D models
nav: 3D models
description: Loading and drawing 3D models made in programs such as Blender. File formats, content builder rules (and a glTF trap in MonoGame 3.8.6), ModelProcessor settings, how a Model is organised into bones, meshes and parts, moving parts of a model, lighting, skipping what the camera can't see, and the options for skeletal animation.
level: advanced
---

Building shapes vertex by vertex, as in [3D basics](3d-basics.html), works for cubes and ground planes. Anything more interesting is made in a 3D modelling program such as [Blender](https://www.blender.org/) (free) and loaded as a **model**. This chapter loads a windmill whose sails turn, and a textured crate.

<figure class="fig"><img src="img/3d-models.png" alt="A windmill with a cream tower, a brown door, a red pointed roof and four sails, standing on a green checkerboard ground. Three pixel-art wooden crates stand near it, two of them stacked." width="900" height="460" loading="lazy"><figcaption>The windmill and crate models from the starter assets, drawn by MonoGame 3.8.6 with the code in this chapter.</figcaption></figure>

Both models are in the guide's starter assets, in `Models`. They were made by a script, `tools/make_models.py`, which writes glTF files the same way Blender does, so everything here applies to models you make or download.

## File formats

| Format | Files | Notes |
|---|---|---|
| **glTF binary** | `.glb` | One file with everything. The modern standard; Blender exports it. |
| **glTF separate** | `.gltf`, `.bin` and image files | The same data, with the textures as ordinary image files. |
| **FBX** | `.fbx` | Common in commercial tools and asset stores. |
| **OBJ** | `.obj` and `.mtl` | Old and simple: shapes and materials, no parts that move. |

MonoGame reads models with the Open Asset Import Library (Assimp), which knows over 40 formats, so other files usually work too. Prefer glTF: it's an open standard, uses metres, and has Y pointing up like MonoGame. In Blender, use **File → Export → glTF 2.0**; its exporter turns Blender's Z-up world into Y-up for you.

Free models to practise with are easy to find. [Kenney](https://kenney.nl/) publishes many 3D packs under the CC0 licence, which lets you use them in any game, and [Quaternius](https://quaternius.com/) has many animated characters.

## Building models

The content builder's `"*"` rule finds model files on its own, but for glTF that isn't enough. In my tests with MonoGame 3.8.6, the default importer for `.glb` and `.gltf` files built the windmill without any error, and then `Content.Load<Model>` failed:

```text
ContentLoadException: Could not find ContentTypeReader Type. Please ensure the name of the Assembly that contains the Type matches the assembly in the full type name: Microsoft.Xna.Framework.Content.ReflectiveReader`1[[Microsoft.Xna.Framework.Content.Pipeline.Graphics.MaterialContent, ...
```

The model file contained the model's materials in a form only the builder understands. With the **FBX importer**, which uses the same library, both models built and loaded, with their colours and textures. MonoGame's own content builder template uses it for a `.glb` file in its example rule. So choose it explicitly:

```csharp file="snippets/3d-models-builder/Builder.cs" region="Rules" title="Content/Builder/Builder.cs"
```

The two `Exclude` rules matter for the glTF separate format. Without them, the builder warned `Importer: Not found` for `crate.bin`, and built `crate_color.png` twice: once for the model, as `crate_color.7adc788a.xnb`, and once on its own, as `crate_color.xnb`. If a texture had the same name as its model, the two outputs would both be called `crate.xnb`.

### Textures inside a .glb file

A `.glb` file can carry its textures inside it. MonoGame 3.8.6 can't read those: building a textured `.glb` failed with

```text
TextureImporter failed to load '.../Models/*0': The file was not found.
```

because the library names the first embedded texture `*0`, and the builder looked for a file with that name. Export textured models in the **glTF separate** format (in Blender: Format, glTF Separate), or as FBX with the textures as files next to it, and keep the image files next to the model. Models without textures, which use only material colours like the windmill, work fine as `.glb`.

### Processor settings

`ModelProcessor` can fix a model's size and orientation while building, so the game doesn't have to every frame:

```csharp file="snippets/3d-models-builder/Builder.cs" region="Settings"
```

| Setting | Default | What it does |
|---|---|---|
| `Scale` | 1 | Multiplies every size. A model made in centimetres needs 0.01. |
| `RotationX`, `RotationY`, `RotationZ` | 0 | Turns the model, in degrees. |
| `SwapWindingOrder` | `false` | Turns the model's triangles inside out, for models whose faces are missing. |
| `GenerateMipmaps` | `true` | Smaller copies of the textures, for distant surfaces. |
| `TextureFormat` | `Compressed` | Compresses textures to save memory. `Color` keeps every pixel exact. |
| `PremultiplyTextureAlpha` | `true` | Prepares textures for MonoGame's blending, as for sprites. |
| `DefaultEffect` | `BasicEffect` | The effect each part gets. Also `SkinnedEffect`, `AlphaTestEffect`, `DualTextureEffect`, `EnvironmentMapEffect`. |
| `GenerateTangentFrames` | `false` | Adds data that normal-mapping shaders need. |

I checked the direction of rotation: with `RotationX = -90` and `Scale = 2`, the middle of the windmill's roof moved from (0, 4.06, 0) to (0, 0, −8.12). Turning by −90 degrees around X sends +Y to −Z, and so +Z to +Y: that's the setting that stands up a model made in a program where Z points up.

## Loading and drawing

```csharp file="snippets/3d-models/ModelGame.cs" region="Load" title="Game1.cs"
```

The camera's two matrices are explained in [3D basics](3d-basics.html#three-matrices), where there's also a camera that you can move. The simplest way to draw the model is one line in `Draw`:

```csharp file="snippets/3d-models/ModelGame.cs" region="DrawSimple"
```

Every part of a model gets its own `BasicEffect`, already holding the part's colour and texture from the file. In the windmill, the walls' effect had a `DiffuseColor` of (0.93, 0.89, 0.80), exactly the colour in the file, and the crate's effect had its 16 × 16 texture. glTF's other material values, such as how metallic a surface is, have no equivalent in BasicEffect and are ignored.

Lighting, however, was **off** in every effect, so models look flat, like cut-out shapes, until you turn it on. That's why the loading code calls `EnableDefaultLighting` on each effect once. You can set any other BasicEffect property there too, such as fog, or your own lights from [3D basics](3d-basics.html#lighting-and-fog).

Remember the 3D settings when SpriteBatch is used too: [3D basics](3d-basics.html#mixing-3d-and-spritebatch) explains why `DepthStencilState.Default` has to be set again every frame.

## Bones, meshes and parts

A `Model` is organised like this:

<figure class="fig diagram">
<svg viewBox="0 0 680 250" role="img" aria-label="A tree. At the top, the bone Windmill, the root. Below it, three bones: Tower, Roof and Blades, which is highlighted. Each carries one mesh. Under Tower are two mesh parts, Walls and Door. Under Roof is one part, Roof. Under Blades are two parts, Arms and Sails.">
<path class="line" d="M340 54 L120 96 M340 54 L340 96 M340 54 L560 96"/>
<path class="line" d="M120 148 L75 196 M120 148 L165 196 M340 148 L340 196 M560 148 L515 196 M560 148 L605 196"/>
<rect class="box" x="265" y="6" width="150" height="48" rx="6"/>
<text x="340" y="27" text-anchor="middle">Windmill</text>
<text x="340" y="46" text-anchor="middle" class="small">bone 0, the root</text>
<rect class="box" x="40" y="96" width="160" height="52" rx="6"/>
<text x="120" y="117" text-anchor="middle">Tower</text>
<text x="120" y="137" text-anchor="middle" class="small">bone 1, with a mesh</text>
<rect class="box" x="260" y="96" width="160" height="52" rx="6"/>
<text x="340" y="117" text-anchor="middle">Roof</text>
<text x="340" y="137" text-anchor="middle" class="small">bone 2, with a mesh</text>
<rect class="box hot" x="480" y="96" width="160" height="52" rx="6"/>
<text x="560" y="117" text-anchor="middle">Blades</text>
<text x="560" y="137" text-anchor="middle" class="small">bone 3, with a mesh</text>
<rect class="box warm" x="40" y="196" width="70" height="30" rx="4"/>
<text x="75" y="216" text-anchor="middle" class="small">Walls</text>
<rect class="box warm" x="130" y="196" width="70" height="30" rx="4"/>
<text x="165" y="216" text-anchor="middle" class="small">Door</text>
<rect class="box warm" x="305" y="196" width="70" height="30" rx="4"/>
<text x="340" y="216" text-anchor="middle" class="small">Roof</text>
<rect class="box warm" x="480" y="196" width="70" height="30" rx="4"/>
<text x="515" y="216" text-anchor="middle" class="small">Arms</text>
<rect class="box warm" x="570" y="196" width="70" height="30" rx="4"/>
<text x="605" y="216" text-anchor="middle" class="small">Sails</text>
<text x="340" y="246" text-anchor="middle" class="small">Mesh parts: one per material, each with its own BasicEffect</text>
</svg>
<figcaption>The windmill as MonoGame loaded it: a tree of bones, a mesh on three of them, and one part per material.</figcaption>
</figure>

- **Bones** (`Model.Bones`) form a tree. Each has a `Transform`: its position, rotation and size **relative to its parent**. Each named object in the modelling program becomes a bone. Despite the name, they're not only for skeletons.
- **Meshes** (`Model.Meshes`) are the shapes. Each is attached to a bone, its `ParentBone`, and moves with it.
- **Mesh parts** (`ModelMesh.MeshParts`) are the pieces of a mesh that share a material. Each has its own `Effect`, plus the vertex and index buffers and ranges to draw it with.

I listed what MonoGame made of the windmill: 4 bones, `Windmill` (the root), `Tower`, `Roof` and `Blades`, whose `Transform` moves it up 3.7 and forward 1, onto the front of the tower. The tower mesh has two parts, walls and door, because they use different materials. Asking for a bone that doesn't exist, as in `Bones["Nope"]`, throws a `KeyNotFoundException`.

## Moving parts of a model

Because the sails are a separate bone, the game can turn them without touching the rest. Call `LoadBones();` at the end of `LoadContent`, once the model is loaded:

```csharp file="snippets/3d-models/ModelGame.cs" region="Bones"
```

The rotation comes first, so the sails spin around their own centre, and then the bone's original transform puts them back on the tower. The same technique opens doors, turns a tank's turret or spins a car's wheels: give the moving piece its own object, with its origin at the hinge or axle, in the modelling program.

`Model.Draw` takes bones into account. Drawing the meshes yourself makes the steps visible, and lets you set up each effect as you like:

```csharp file="snippets/3d-models/ModelGame.cs" region="DrawMeshes"
```

`CopyAbsoluteBoneTransformsTo` multiplies each bone's transform with all its parents', giving each bone's position relative to the model as a whole. Each mesh is then drawn with its bone's transform, followed by the model's world matrix.

To use your own shader on a model, replace the parts' effects (`part.Effect = myEffect`) and set its parameters yourself in this loop, instead of BasicEffect's `World`, `View` and `Projection`.

## Skipping what the camera can't see

Each mesh comes with a `BoundingSphere`, a ball that contains all of it. Testing it against the camera's view, a `BoundingFrustum`, is very fast, and lets you skip meshes that are completely off screen:

```csharp file="snippets/3d-models/ModelGame.cs" region="Culling"
```

I tested the windmill against a camera in front of it:

| Windmill position | Meshes drawn |
|---|---|
| In front of the camera | Tower, Roof, Blades |
| Behind the camera | none |
| Far to the side | none |
| Just past the right edge of the view | Tower, Roof, Blades |

The last row is expected. A sphere is bigger than the shape inside it, so the test sometimes draws a mesh that's just off screen, but it never skips one that's visible. With many objects, test a whole model's sphere first, or whole groups of objects, before testing meshes.

## Animated characters

Animated characters use **skeletal animation**: the mesh is attached to many bones at once, with each vertex following a mix of nearby bones, and an animation changes the bones' transforms over time. MonoGame has part of what's needed: `SkinnedEffect` draws such meshes on the graphics card (up to 72 bones, `SkinnedEffect.MaxBones`), and the content pipeline imports the animation data. What it doesn't include is the rest: the standard `ModelProcessor` doesn't give you the animations at runtime, and there's no class that plays them.

The options:

- **Write a processor and a player.** This is the classic XNA approach: a custom processor stores the skeleton and the animation keyframes in `Model.Tag`, and a small player class calculates the bone transforms each frame and passes them to `SkinnedEffect.SetBoneTransforms`. The [content extensions](content-extensions.html) chapter shows how to write processors.
- **Use a library.** [Aether.Extras](https://github.com/nkast/Aether.Extras) has GPU and CPU animated-model processors. It's now developed for KNI, another XNA-style framework, and its README points MonoGame users to older releases. [HxGLTF.MonoGame](https://www.nuget.org/packages/H073.HxGLTF.MonoGame) loads glTF files with skeletal animation and morph targets at runtime, without the content pipeline. It depends on the DesktopGL package and leaves the drawing to you. Check that any library matches your MonoGame version and platform before you build on it.
- **Avoid it.** Many good-looking 3D games use only rigid parts moved as above, or 2D characters in a 3D world.

## Common mistakes

| Symptom | Cause | Fix |
|---|---|---|
| `ContentLoadException` mentioning `ReflectiveReader` and `MaterialContent` | A glTF model built with the default importer | Build `.glb` and `.gltf` with `new FbxImporter()`. |
| `TextureImporter failed to load '.../*0'` | Textures embedded in a `.glb` | Export as glTF separate, with the images next to the model. |
| `Importer: Not found` for a `.bin` file, or textures built twice | The `"*"` rule also matches the model's own files | Exclude `Models/*.bin` and the model textures. |
| The model is invisible | Its scale is far too big (you're inside it) or too small | Check `mesh.BoundingSphere.Radius`; use the processor's `Scale`. |
| The model lies on its back or its face | Made with Z pointing up | `RotationX = -90`. |
| The model looks flat, like a silhouette | Lighting is off in its effects | `EnableDefaultLighting()` on each effect after loading. |
| Faces missing, or seen from inside | Reversed winding | `SwapWindingOrder = true`. |
| A moving part swings around the wrong point | Its origin isn't at the hinge | Move the object's origin in the modelling program. |
| Pixel-art textures look smudged | Compression and mipmaps | `TextureFormat = TextureProcessorOutputFormat.Color` and `GenerateMipmaps = false`. |

## Exercises

1. Load the windmill and draw it with `Model.Draw`. Then turn its sails, and make them speed up while the player holds a key.
2. Draw twenty windmills in a field with different positions and turns, each with its own sail speed. Remember that the bone transforms belong to the model, so set the sails' transform before drawing each windmill.
3. Add fog to the models' effects, matching the [3D basics](3d-basics.html) scene, and put the windmills and crates in it.
4. Count how many meshes are drawn each frame with the culling code, and show the number with SpriteBatch while you turn the camera.
5. Make a model in Blender: a tree, with the trunk and the leaves as separate objects. Export it as glTF, build it with the rules above, and make the leaves sway with a small rotation.
6. Pick models with the mouse: test the ray from [3D basics](3d-basics.html#picking-whats-under-the-mouse) against each mesh's bounding sphere, moved into the world as in the culling code.
