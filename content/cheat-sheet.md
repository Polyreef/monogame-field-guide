---
title: Cheat sheet
nav: Cheat sheet
description: The MonoGame 3.8.6 commands, code and settings you'll use most, on one page, together with the most common libraries. Each section links to the chapter that explains it, and every C# block compiles.
names: no
---

The snippets use the fields of a typical game class: `_graphics` and `_spriteBatch` from the template, the assets loaded under [Content](#content), and a few more, such as `_position` and `_velocity`, whose names say what they hold. For the words, see the [glossary](glossary.html).

## Commands

```bash
# Once: install the templates (needs the .NET 10 SDK)
dotnet new install MonoGame.Templates.CSharp

# A new game for desktop OpenGL and Vulkan, with the name players see
dotnet new monogame -n MyGame --Platforms gl vk -G "My Game"

# Build, run, and run with hot reload
dotnet build
dotnet run --project Platforms/DesktopGL
dotnet watch --project Platforms/DesktopVK

# Add a library to a platform project (repeat for each platform)
dotnet add Platforms/DesktopGL package MonoGame.Extended --version {{lib:MonoGame.Extended}}

# A release build that includes .NET (also linux-x64, osx-arm64, osx-x64)
dotnet publish Platforms/DesktopGL -c Release -r win-x64 --self-contained
```

`--Platforms` takes `gl`, `vk`, `dx`, `dx12`, `android` and `ios`. More: [Setup](setup.html), [Your first project](first-project.html), [Publishing](publishing.html).

## The solution

| Path | What goes there |
|---|---|
| `Source/` | All your game code, shared by every platform |
| `Content/Assets/` | Your raw images, sounds, music and fonts |
| `Content/Builder/Builder.cs` | The rules that decide how each asset is built |
| `Platforms/<Name>/` | One small project per platform, each with a two-line `Program.cs` |
| `Resources/Identity.props` | The game's file name, title, store ID and version |

## Libraries {#libraries}

What most projects add to MonoGame, in the versions this guide uses. The sections below show how to call them.

| For | Package | `using` |
|---|---|---|
| [Camera](#camera) | `MonoGame.Extended` {{lib:MonoGame.Extended}} | `MonoGame.Extended`, `MonoGame.Extended.ViewportAdapters` |
| [Levels](#levels-from-tiled) | `MonoGame.Extended` | `MonoGame.Extended.Tilemaps`, `MonoGame.Extended.Tilemaps.Rendering` |
| [Tweens](#animation) | `MonoGame.Extended` | `MonoGame.Extended.Tweening` |
| [Animation](#animation) | `MonoGame.Aseprite` {{lib:MonoGame.Aseprite}} | `MonoGame.Aseprite`, `AsepriteDotNet.Aseprite` |
| [Input](#input) | `Apos.Input` {{lib:Apos.Input}} | `Apos.Input` |
| [Text](#text) | `FontStashSharp.MonoGame` {{lib:FontStashSharp.MonoGame}} | `FontStashSharp` |
| [Menus](#menus) | `Gum.MonoGame` {{lib:Gum.MonoGame}} | `Gum`, `Gum.Forms.Controls`, `Gum.Wireframe` |

```csharp file="snippets/cheat-sheet/Libraries.cs" region="Aliases" title=""
```

More: [Adding a library](first-project.html#adding-a-library), [Ecosystem](ecosystem.html).

## The game class

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Skeleton" title="Source/Game1.cs"
```

`Update` runs 60 times a second by default, and `Draw` follows it, unless the game falls behind, when MonoGame skips some draws to catch up. More: [The game loop](game-loop.html).

## Window and time

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Window"
```

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="WindowRuntime"
```

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Time"
```

More: [Window and graphics](window-and-graphics.html), [Delta time](game-loop.html#delta-time-moving-at-the-same-speed-everywhere).

## Content

Rules go in `GetContentCollection` in `Content/Builder/Builder.cs`. Paths are relative to `Content/Assets`, and a later rule overrides an earlier one:

```csharp file="snippets/content-pipeline-builder/Builder.cs" region="Rules"
```

```csharp file="snippets/content-pipeline-builder/Builder.cs" region="Single"
```

| Source files | Load as |
|---|---|
| `.png`, `.jpg`, `.bmp` and other images | `Texture2D` |
| `.spritefont`, or a `.ttf` or `.otf` font directly | `SpriteFont` |
| `.wav` | `SoundEffect` |
| `.ogg`, `.mp3` | `Song` |
| `.fx` | `Effect` |
| `.fbx`, `.gltf`, `.obj` and other models | `Model` |
| `.tmx` maps, with `TiledTilemapImporter` | `Tilemap` (MonoGame.Extended) |
| `.aseprite` files, with `AsepriteFileContentImporter` | `AsepriteFile` (MonoGame.Aseprite) |
| Data copied with `IncludeCopy` | Your own code, through `TitleContainer.OpenStream` |

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Load"
```

More: [The content pipeline](content-pipeline.html), [Text and fonts](text.html).

## Drawing sprites

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Draw"
```

`Begin` takes optional settings; name the ones you need:

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Begin"
```

| Setting | Values |
|---|---|
| `sortMode` | `Deferred`: call order (default). `Texture`: grouped by texture, fewer draw calls, order between textures not kept. `BackToFront`, `FrontToBack`: by `layerDepth`. `Immediate`: no batching, slow. |
| `blendState` | `AlphaBlend`: normal transparency (default). `Opaque`: no transparency. `NonPremultiplied`: textures loaded without premultiplied alpha. For glows, see below. |
| `samplerState` | `LinearClamp`: smooth (default). `PointClamp`: sharp pixel art. `LinearWrap`, `PointWrap`: repeating textures. |
| `effect` | A custom shader. |
| `transformMatrix` | A camera: moves, zooms and rotates everything in the batch. |

For glowing, additive light, a colour with zero alpha adds itself to what's behind it under the default `AlphaBlend`, or you can use a blend state with `Blend.One` for both source and destination. `BlendState.Additive` looks faint with the pipeline's premultiplied textures. More: [Drawing sprites](drawing-sprites.html), [Transparency and blend states](drawing-sprites.html#transparency-and-blend-states).

## Animation

A hero drawn in Aseprite, whose animations are the tags of the file:

```csharp file="snippets/cheat-sheet/Libraries.cs" region="AnimationFields,AnimationLoad,AnimationUpdate,AnimationDraw" title="" usings="all"
```

A tween moves a value from where it is to a new one:

```csharp file="snippets/cheat-sheet/Libraries.cs" region="TweenFields,TweenStart,TweenUpdate" title="" usings="all"
```

More: [Animation](animation.html).

## Text

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Text"
```

Drawing a character the font doesn't contain throws an exception: give the font a `DefaultCharacter`, or add the characters you need. Use `MeasureString` for alignment, and build strings that change only when their value changes.

With FontStashSharp, one `.ttf` file gives you every size, and outlines:

```csharp file="snippets/cheat-sheet/Libraries.cs" region="FontFields,FontLoad,FontDraw" title="" usings="all"
```

More: [Text and fonts](text.html).

## Input

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Keyboard"
```

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Mouse"
```

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="GamePad"
```

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Touch"
```

Read each device once per `Update`, and keep the previous frame's state to tell a press from a hold. Apos.Input does both, and combines devices:

```csharp file="snippets/cheat-sheet/Libraries.cs" region="InputFields,InputSetup,InputUpdate" title="" usings="all"
```

Map keys and buttons to actions such as *jump* in one place, so players can rebind them. More: [Input](input.html).

## Audio

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Audio"
```

Use `SoundEffect` for short sounds and `Song` for music; only one `Song` plays at a time. More: [Audio](audio.html).

## Maths

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Vectors"
```

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="MathHelper"
```

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Colors"
```

| Remember | Because |
|---|---|
| y grows **downwards** on screen | Up is negative y, and positive angles turn clockwise. |
| Angles are in **radians** | A full turn is `MathHelper.TwoPi`, about 6.28. |
| `Vector2.Normalize` of a zero vector gives `NaN` | Check the length first. |
| `Vector2` and `Rectangle` are structs | `list[i].X = 5` doesn't compile, and changing a copy changes nothing: copy out, change, write back. |
| `Color * float` fades | The pipeline's colours are premultiplied, so multiply all four channels. |

More: [Maths for games](math.html), [the struct trap](csharp-primer.html#structs-and-the-copy-trap).

## Collision

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Collision"
```

Fast, small objects can pass through each other between frames: check the path they travelled, or move in smaller steps. Hundreds of objects need a [spatial hash](collision.html#many-objects-spatial-hashing) instead of testing every pair. More: [Collision](collision.html).

## Camera

```csharp file="snippets/cheat-sheet/Libraries.cs" region="CameraFields,CameraSetup,CameraUpdate,CameraDraw" title="" usings="all"
```

Under the hood, a camera is a matrix:

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Camera" title=""
```

More: [Cameras](camera.html).

## Levels from Tiled

```csharp file="snippets/cheat-sheet/Libraries.cs" region="MapFields,MapLoad,MapUpdate,MapDraw" title="" usings="all"
```

More: [Tilemaps](tilemaps.html).

## Menus

```csharp file="snippets/cheat-sheet/Libraries.cs" region="Menu,MenuUpdate,MenuDraw" title="" usings="all"
```

More: [UI](ui.html).

## Render targets

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="RenderTarget"
```

Stretching to the whole window distorts the picture when its shape differs; the chapter shows how to scale by whole numbers and add black bars. More: [Render targets](render-targets.html).

## Shaders

Every effect in this guide starts with a header that works on all platforms:

```hlsl file="snippets/shaders/Effects/Grayscale.fx" region="Header" title="Effects/Grayscale.fx"
```

```hlsl file="snippets/shaders/Effects/Grayscale.fx" region="Grayscale"
```

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Effect"
```

Shader compilers may remove a parameter the shader doesn't use, and `Parameters["Name"]` then returns `null`: hence the `?.`. Parameter names are case-sensitive. Building shaders for DesktopGL on macOS or Linux needs Wine; DesktopVK doesn't. More: [Shaders](shaders.html).

## 3D

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="ThreeD"
```

More: [3D basics](3d-basics.html), [3D models](3d-models.html).

## Saving

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="SaveContext"
```

```csharp file="snippets/cheat-sheet/CheatSheet.cs" region="Save" usings="all"
```

Never save next to the game's files: they may be read-only, signed or replaced by updates. The [Saving](saving.html) chapter adds backups, versions and settings.

## Common errors

| Message | Fix |
|---|---|
| `The GraphicsDevice must not be null when creating new resources` | Create textures, render targets and the `SpriteBatch` in `LoadContent`, not the constructor. |
| `Value cannot be null. (Parameter 'texture')` | The texture was never loaded, or was loaded into a different field. |
| `Begin cannot be called again until End has been successfully called` | Pair every `Begin` with one `End`. |
| `Draw was called, but Begin has not yet been called` | Draw between `Begin` and `End`. |
| `ContentLoadException: The content file was not found` | No extension and no `Content/` in the name; exact capitals; check a build rule includes the file. |
| `Text contains characters that cannot be resolved by this SpriteFont` | Add the characters to the font, or set a default character. |
| `Collection was modified; enumeration operation may not execute` | Collect additions and removals, and apply them after the `foreach`. |

The full list is in [Debugging](debugging.html#monogames-common-error-messages).

## Performance checklist

- **Measure first.** `GraphicsDevice.Metrics` counts draw calls, sprites and texture changes; a profiler shows where the time goes. Measure Release builds.
- **Few draw calls.** One `Begin`/`End` for many sprites; pack images into an atlas; sort by texture when order doesn't matter.
- **No garbage every frame.** Don't create objects, strings or lambdas that capture variables in `Update` and `Draw`; reuse lists and arrays; build strings only when they change.
- **Less work.** Draw and update only what's near the camera; use a spatial hash for many collisions.
- **Load early.** Load content in `LoadContent` or on a loading screen, never in the middle of play.

More: [Performance](performance.html).
