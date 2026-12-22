---
title: Libraries, tools and resources
nav: Ecosystem
description: The libraries, editors and learning resources around MonoGame, with the versions current in December 2026. How to add a library to a multi-platform project, how to judge one, and a catalogue of libraries for everything from UI and physics to Steam, plus asset sources and where to get help.
level: intermediate
---

MonoGame is a framework, not an engine: it gives you the building blocks and leaves the rest to you. That's why this guide builds its own cameras, tilemaps, particles and UI, which teaches you how they work. For a larger game, the community's libraries can save a lot of time. This chapter is a map of them.

The versions below are the latest stable releases on NuGet when this guide was written, in December 2026. Check for newer ones before you start.

## Adding a library

Libraries come from [NuGet](https://www.nuget.org/), .NET's package library. Add one to a platform project from the folder with the `.sln` file:

```bash
dotnet add Platforms/DesktopGL package MonoGame.Extended --version 6.1.1
```

This adds a line like `<PackageReference Include="MonoGame.Extended" Version="6.1.1" />` to that project file. Because each platform project compiles the shared `Source/` folder for itself, **add the library to every platform project** you build, or the code that uses it won't compile for the others. Visual Studio and Rider have package managers that do the same.

### Choosing a library

- **When was it last released?** A library without a release for years may still work, but nobody fixes what breaks.
- **Which MonoGame does it need?** Most libraries depend on no MonoGame package at all and use whichever your project has. A few depend on `MonoGame.Framework.DesktopGL`. When I added such a library to a DesktopVK project, the build quietly picked one of the two `MonoGame.Framework.dll` files, the right one in my test, and also copied DesktopGL's SDL and OpenAL libraries into the output. It worked, but check the output folder when you mix them.
- **Does it work with AOT?** Libraries that use reflection can fail with [Native AOT](publishing.html#native-aot) and on [consoles](mobile-console-web.html#preparing-a-game-for-consoles).
- **What does its licence allow?** Most libraries here use permissive licences (MIT, Ms-PL, Zlib, Apache 2.0) that allow commercial games, usually requiring you to include the licence text.

## MonoGame.Extended

[MonoGame.Extended](https://www.nuget.org/packages/MonoGame.Extended) (6.1.1, MIT) is the largest general-purpose library for MonoGame. It doesn't depend on a particular MonoGame platform. Its main parts, as found in version 6.1.1:

| Namespace | What it offers |
|---|---|
| `MonoGame.Extended` | `OrthographicCamera`, float rectangles and circles, shape drawing (`ShapeExtensions`), a frame-rate counter |
| `.ViewportAdapters` | Resolution independence, such as `BoxingViewportAdapter` for letterboxing |
| `.Graphics` | Texture atlases, sprite sheets, `AnimatedSprite`, nine-patch panels |
| `.BitmapFonts` | Fonts made with BMFont and similar tools |
| `.Tweening` | `Tweener` and easing functions |
| `.Particles` | A complete particle system, ported from the Mercury Particle Engine |
| `.Tilemaps` | Loading and drawing Tiled, LDtk and Ogmo maps |
| `.Collisions` | A collision world with a spatial hash and layers |
| `.Screens` | A screen manager with transitions |
| `.ECS` | An entity component system |
| `.Input`, `.Timers`, `.Serialization.Json` | Extended keyboard and mouse state, countdown timers, JSON converters for MonoGame types |

Content such as its bitmap fonts and Tiled maps is built with the separate `MonoGame.Extended.Content.Pipeline` package.

## Libraries by topic

### UI and text

| Library | Version | What it is |
|---|---|---|
| [Gum.MonoGame](https://www.nuget.org/packages/Gum.MonoGame) | 2026.12.2.1 | Layout system with ready-made controls and a visual editor, used by the official MonoGame tutorial. See [UI](ui.html#libraries-for-larger-interfaces). |
| [Myra](https://www.nuget.org/packages/Myra) | 1.6.8 | Widget library, with layouts in code or XML and the MyraPad editor. |
| [MLEM.Ui](https://www.nuget.org/packages/MLEM.Ui) | 8.1.0 | UI system from the MLEM library collection, with gamepad and keyboard navigation. |
| [Apos.Gui](https://www.nuget.org/packages/Apos.Gui) | 3.1.0 | Immediate-mode UI for games, built on MonoGame.Extended. |
| [ImGui.NET](https://www.nuget.org/packages/ImGui.NET) | 1.91.6.1 | Dear ImGui for C#: debug panels and editors rather than player-facing UI. Connecting packages such as [MonoGame.ImGuiNet](https://www.nuget.org/packages/MonoGame.ImGuiNet) (1.0.5, from 2023) are older; check them against your MonoGame version. |
| [FontStashSharp.MonoGame](https://www.nuget.org/packages/FontStashSharp.MonoGame) | 1.6.2 | Draws `.ttf` fonts at any size while the game runs. See [Text](text.html#beyond-spritefont). |

### Graphics, animation and maps

| Library | Version | What it is |
|---|---|---|
| [MonoGame.Aseprite](https://www.nuget.org/packages/MonoGame.Aseprite) | 6.4.1 | Loads Aseprite files with their animations. See [Animation](animation.html#tools-and-libraries). |
| [Apos.Shapes](https://www.nuget.org/packages/Apos.Shapes) | 0.11.1 | Smooth, anti-aliased shapes drawn with shaders. |
| [LDtkMonogame](https://www.nuget.org/packages/LDtkMonogame) | 1.8.3 | Loads and draws LDtk levels. Depends on `MonoGame.Framework.DesktopGL`. See [Tilemaps](tilemaps.html#other-options). |
| [H073.HxGLTF.MonoGame](https://www.nuget.org/packages/H073.HxGLTF.MonoGame) | 2.0.0 | Loads glTF models with skeletal animation while the game runs. Depends on `MonoGame.Framework.DesktopGL`. See [3D models](3d-models.html). |
| [Spine runtime](https://github.com/EsotericSoftware/spine-runtimes) | | Skeletal 2D animation from the commercial Spine editor; the MonoGame runtime is in Esoteric Software's repository. |

### Physics, structure and input

| Library | Version | What it is |
|---|---|---|
| [Aether.Physics2D.MG](https://www.nuget.org/packages/Aether.Physics2D.MG) | 2.2.0 | 2D physics engine based on Box2D, with MonoGame types. See [Collision](collision.html#physics-engines). |
| [Box2D.NET.Release](https://www.nuget.org/packages/Box2D.NET.Release) | 3.1.0 | A C# version of Box2D 3. |
| [Arch](https://www.nuget.org/packages/Arch) | 3.2.0 | Fast entity component system. See [Architecture](architecture.html#entity-component-systems). |
| [Friflo.Engine.ECS](https://www.nuget.org/packages/Friflo.Engine.ECS) | 3.6.0 | Another fast entity component system. |
| [MLEM](https://www.nuget.org/packages/MLEM) | 8.1.0 | Collection of helpers: input handling, text formatting, sprite animations, cameras and more. |
| [Apos.Input](https://www.nuget.org/packages/Apos.Input) | 3.2.2 | Input library with conditions for keys, buttons and combinations, for rebindable controls. |

### Platforms and publishing

| Library or tool | Version | What it is |
|---|---|---|
| [Steamworks.NET.AnyCPU](https://www.nuget.org/packages/Steamworks.NET.AnyCPU) | 2026.165.3 | Steam's API for C#. Bring Steam's native library from the Steamworks SDK. See [Publishing](publishing.html#steam). |
| [Facepunch.Steamworks](https://www.nuget.org/packages/Facepunch.Steamworks) | 2.3.3 | A more C#-like Steam API. The NuGet package dates from 2020. |
| [MonoPack](https://www.nuget.org/packages/MonoPack) | 2.0.4 | Command-line tool that packages MonoGame games for Windows, macOS and Linux. Not tested for this guide. |
| [KNI](https://github.com/kniengine/kni) | 4.3.9001 | A framework derived from MonoGame, with a web browser platform. See [The web](mobile-console-web.html#the-web). |

## Frameworks built on MonoGame

Some projects add a whole engine layer on top of MonoGame: scenes, entities, components, editors. **FlatRedBall** is a 2D engine on MonoGame, from the author of Gum. **Nez** is a 2D framework with scenes, components, physics and AI tools, usually used from its GitHub source rather than NuGet. Consider them if you want MonoGame's flexibility with more structure provided.

## Tools for making assets

| Asset | Tools |
|---|---|
| Pixel art and animation | Aseprite (paid, or build it from source), LibreSprite, Pixelorama |
| Painting and photos | Krita, GIMP |
| 3D models | [Blender](https://www.blender.org/) |
| Levels | [Tiled](https://www.mapeditor.org/), [LDtk](https://ldtk.io/) |
| Retro sound effects | jsfxr, ChipTone |
| Sound editing | Audacity |
| Music | LMMS, BeepBox, or any digital audio workstation |

## Free assets

- **[Kenney](https://kenney.nl/)** has thousands of sprites, tiles, UI elements, models and sounds under CC0: you can use them in any game, and credit is optional.
- **OpenGameArt** collects art and sound from many artists. Licences vary per item, so read each one; some require credit, and some require you to share changes.
- **itch.io** has free and paid asset packs, each with its own licence.
- **Fonts:** fonts under the SIL Open Font Licence (OFL), such as most of Google Fonts, can be used in games. Include the licence file.

Keep a file listing every asset you use, its author and its licence. You'll need it for your credits screen, and it saves a lot of searching later.

## Learning resources and help

- **[MonoGame documentation](https://docs.monogame.net/)**: the official guides and the API reference for every class.
- **[Building 2D Games](https://docs.monogame.net/articles/tutorials/building_2d_games/)**: the official step-by-step tutorial, which builds a complete game.
- **[MonoGame samples](https://github.com/MonoGame/MonoGame.Samples)**: complete official sample games to read and run.
- **[The MonoGame community forum](https://community.monogame.net/)** for questions; the MonoGame website also links to the community's Discord server.
- **[The MonoGame source code](https://github.com/MonoGame/MonoGame)**: when the documentation leaves a question open, the source answers it. This guide checked several of its claims there.

### Games made with MonoGame

Studying finished games shows what the framework can carry: MonoGame's showcase lists games such as *Celeste*, *Stardew Valley*, *Streets of Rage 4*, *Bastion*, *Fez*, *TowerFall*, *Axiom Verge*, *Barotrauma*, *Carrion* and *Teenage Mutant Ninja Turtles: Shredder's Revenge*. Some came from large teams, but *Stardew Valley* and *Axiom Verge* were each made by one person.

## Exercises

1. Add MonoGame.Extended to both platform projects of a test game, and draw a circle with its `ShapeExtensions`.
2. Pick one library from this chapter that matches a game you want to make. Check its last release date, its licence and its MonoGame dependency on NuGet.
3. Start a credits file for your game, listing every library and asset with its licence.
