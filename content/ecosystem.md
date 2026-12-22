---
title: Libraries, tools and resources
nav: Ecosystem
description: What most MonoGame projects use for each job in December 2026, from cameras, tilemaps and menus to physics, multiplayer and Steam, with download numbers, alternatives and what to check before you add a library. Plus engines, tools, free assets, learning resources and places to ask for help.
level: intermediate
---

MonoGame gives you the building blocks: drawing, sound, input and content. For most of the rest, there's a library that many projects share, and you've already met the most important ones in this guide. This chapter is the overview: what's common for which job, what the alternatives are, and how to judge a library yourself.

All versions and numbers are from December 2026. Check for newer ones before you start.

## What most projects use

There's no official standard. For this table, I compared what the [official tutorial](https://docs.monogame.net/articles/tutorials/building_2d_games/) uses, the [list of libraries](https://github.com/Apostolique/MonoGameLibraries) that the community keeps for MonoGame's Discord server, how often each package was downloaded, and whether somebody still works on it.

| Job | Common choice | Downloads | In this guide |
|---|---|---|---|
| Camera and window sizes | MonoGame.Extended | 377,000 | [Camera](camera.html) |
| Levels | [Tiled](https://www.mapeditor.org/), loaded with MonoGame.Extended | | [Tilemaps](tilemaps.html) |
| Screens | MonoGame.Extended | | [Architecture](architecture.html) |
| Particles, tweens | MonoGame.Extended | | [Particles](particles.html), [Animation](animation.html) |
| Pixel-art animation | [Aseprite](https://www.aseprite.org/), loaded with MonoGame.Aseprite | 32,000 | [Animation](animation.html#animations-from-aseprite) |
| Menus and HUD | Gum | 112,000 | [UI](ui.html) |
| Text in any size | FontStashSharp | 247,000 | [Text](text.html) |
| Key presses, gamepads, rebinding | Apos.Input | 57,000 | [Input](input.html) |
| 2D physics | Aether.Physics2D | 161,000 | [Physics](physics.html) |
| Entity component system | Arch | 213,000 | [Architecture](architecture.html#entity-component-systems) |
| Debug panels | ImGui.NET | 6.8 million | [Debugging](debugging.html#changing-values-while-the-game-runs) |
| Tests | xUnit | 1.2 billion | [Debugging](debugging.html#automated-tests) |
| Online multiplayer | LiteNetLib | 991,000 | |
| Steam | Steamworks.NET | 424,000 | [Publishing](publishing.html#steam) |
| Packages for players | GameBundle | 55,000 | [Publishing](publishing.html#packaging-tools) |

The numbers count every version and every automatic build, so they show how widespread something is, not how good. ImGui.NET, xUnit, LiteNetLib, Arch and Steamworks.NET also have many users outside of MonoGame.

You don't need all of this. A small game with one screen gets by without a single library, and [Brick Breaker](project-brick-breaker.html) needs three. My rule of thumb: use a library for problems that every game has, and write what makes your game special yourself.

## Adding a library

[Your first project](first-project.html#adding-a-library) shows how, for one platform or for all of them at once.

### Choosing a library

- **Is somebody still working on it?** Look at the date of the last release, and at how the last few bug reports were answered. A library without a release for years may still work, but nobody fixes what breaks.
- **Which MonoGame does it need?** Most libraries depend on no MonoGame package and use whichever your project has. A few depend on `MonoGame.Framework.DesktopGL`. When I added such a library to a DesktopVK project, the build quietly picked one of the two `MonoGame.Framework.dll` files, the right one in my test, and also copied DesktopGL's SDL and OpenAL libraries into the output. It worked, but check the output folder when you mix them.
- **Does it bring its own shaders?** They must have been compiled for every platform you want to support. Penumbra, for example, a popular library for 2D lighting, has them for DesktopGL and WindowsDX only.
- **Does it work with AOT?** Libraries that use reflection can fail with [Native AOT](publishing.html#aot-libraries) and on [consoles](mobile-console-web.html#preparing-a-game-for-consoles).
- **What does its licence allow?** Most libraries here use permissive licences (MIT, Ms-PL, Zlib, Apache 2.0). They allow commercial games, and usually ask you to include the text of the licence.
- **Could you get rid of it again?** Keep the calls to a library in a few classes of your own, like `Controls` or `Theme` in this guide's games. If you ever have to replace it, those are the only files that change.

## Libraries by topic

The common choices again, and what else is worth a look.

### UI and text

| Library | Version | What it's good for |
|---|---|---|
| [Gum.MonoGame](https://www.nuget.org/packages/Gum.MonoGame) | {{lib:Gum.MonoGame}} | Menus and HUDs, in code or with a visual editor. The official tutorial uses it too. See [UI](ui.html). |
| [Myra](https://www.nuget.org/packages/Myra) | 1.6.8 | Tools and editors: it has trees, menus, property grids and file dialogs. Layouts in C# or XML. |
| [MLEM.Ui](https://www.nuget.org/packages/MLEM.Ui) | 8.1.0 | Games that also run on phones: it works with touch, mouse, keyboard and gamepads. |
| [Apos.Gui](https://www.nuget.org/packages/Apos.Gui) | 3.1.0 | If you like Dear ImGui's way of writing UI, but want it for players. Brings MonoGame.Extended along. |
| [ImGui.NET](https://www.nuget.org/packages/ImGui.NET) | {{lib:ImGui.NET}} | Debug panels and editors, not menus for players. See [Debugging](debugging.html#changing-values-while-the-game-runs) for the best way to connect it. |
| [FontStashSharp.MonoGame](https://www.nuget.org/packages/FontStashSharp.MonoGame) | {{lib:FontStashSharp.MonoGame}} | `.ttf` fonts in any size, effects and rich text. See [Text](text.html). |

### Graphics, animation and maps

| Library | Version | What it's good for |
|---|---|---|
| [MonoGame.Aseprite](https://www.nuget.org/packages/MonoGame.Aseprite) | {{lib:MonoGame.Aseprite}} | Aseprite files with their animations. See [Animation](animation.html#animations-from-aseprite). |
| [Apos.Shapes](https://www.nuget.org/packages/Apos.Shapes) | {{lib:Apos.Shapes}} | Circles, lines and rounded rectangles with smooth edges, drawn by a shader. |
| [LDtkMonogame](https://www.nuget.org/packages/LDtkMonogame) | 1.8.3 | LDtk levels, with C# classes generated from your entities. Depends on DesktopGL. See [Tilemaps](tilemaps.html#other-options). |
| [Spine](https://github.com/EsotericSoftware/spine-runtimes) | | Characters with bones, made in a commercial editor. |
| [Penumbra](https://github.com/discosultan/penumbra) | 3.0.0 | 2D lights with soft shadows. From 2022, for DesktopGL and WindowsDX. The guide's own [light map](render-targets.html#2d-lighting) has no shadows, but runs everywhere. |
| [H073.HxGLTF.MonoGame](https://www.nuget.org/packages/H073.HxGLTF.MonoGame) | 2.0.0 | glTF models with animations, loaded while the game runs. Depends on DesktopGL. See [3D models](3d-models.html). |

### Physics, structure and input

| Library | Version | What it's good for |
|---|---|---|
| [Aether.Physics2D.MG](https://www.nuget.org/packages/Aether.Physics2D.MG) | {{lib:Aether.Physics2D.MG}} | 2D physics with MonoGame's own types. See [Physics](physics.html). |
| [Box2D.NET](https://www.nuget.org/packages/Box2D.NET) | 3.1.654 | The newer Box2D 3, translated to C#. |
| [BepuPhysics](https://www.nuget.org/packages/BepuPhysics) | 2.4.0 | 3D physics, written in C# and very fast. |
| [Jitter2](https://www.nuget.org/packages/Jitter2) | 2.15.1 | 3D physics with a smaller, friendlier API. |
| [Arch](https://www.nuget.org/packages/Arch) | {{lib:Arch}} | A fast entity component system. See [Architecture](architecture.html#entity-component-systems). |
| [Friflo.Engine.ECS](https://www.nuget.org/packages/Friflo.Engine.ECS) | {{lib:Friflo.Engine.ECS}} | Another one, with relations and a hierarchy of entities. |
| [Apos.Input](https://www.nuget.org/packages/Apos.Input) | {{lib:Apos.Input}} | Conditions for keys, buttons and combinations. See [Input](input.html). |
| [MLEM](https://www.nuget.org/packages/MLEM) | 8.1.0 | A collection of helpers: input, text formatting, animations, cameras and more. |

### Sound, stories and multiplayer {#sound-stories-and-multiplayer}

| Library | Version | What it's good for |
|---|---|---|
| [FMOD](https://www.fmod.com/), with [FmodForFoxes](https://www.nuget.org/packages/FmodForFoxes) | 3.2.0 | A professional sound system with its own editor. Commercial, so read its licence. See [Audio](audio.html#beyond-monogames-audio). |
| [MonoSound](https://www.nuget.org/packages/MonoSound) | 1.8.1.1 | Sound filters from the SoLoud library, and streaming from files. Depends on DesktopGL. |
| [Yarn Spinner](https://www.nuget.org/packages/YarnSpinner) | 3.3.2 | Dialogues with choices, in a language made for writers. |
| [ink](https://github.com/inkle/ink) | 1.2.1 | The same idea, for stories with many branches. Written in C#. |
| [LiteNetLib](https://www.nuget.org/packages/LiteNetLib) | {{lib:LiteNetLib}} | Messages between players over UDP, reliable or fast. |
| [Riptide](https://www.nuget.org/packages/RiptideNetworking.Riptide) | 2.2.1 | An alternative with a simple API, built around a server and its clients. |

### Platforms and publishing

| Library or tool | Version | What it's good for |
|---|---|---|
| [Steamworks.NET.AnyCPU](https://www.nuget.org/packages/Steamworks.NET.AnyCPU) | {{lib:Steamworks.NET.AnyCPU}} | Steam's features in C#. The package brings Steam's own files for Windows, Linux and macOS. See [Publishing](publishing.html#steam). |
| [Facepunch.Steamworks](https://github.com/Facepunch/Facepunch.Steamworks) | 2.5.2 | The same with an API that feels more like C#. Take it from GitHub: the package on NuGet is from 2020. |
| [GameBundle](https://www.nuget.org/packages/GameBundle), [MonoPack](https://www.nuget.org/packages/MonoPack) | 1.9.1, 2.0.4 | Make packages for Windows, Linux and macOS in one go. See [Publishing](publishing.html#packaging-tools). |
| [Velopack](https://www.nuget.org/packages/Velopack) | {{lib:Velopack}} | An installer, and updates that install themselves, if you don't sell in a store. |

> [!NOTE]
> Older lists often recommend Contentless, TiledSharp or SpriteFontPlus. The first adds files to a `Content.mgcb` file, which a [wildcard rule](content-pipeline.html#wildcards) does today. The other two have had no release for years, and MonoGame.Extended and FontStashSharp have taken their place.

## MonoGame.Extended

[MonoGame.Extended](https://www.monogameextended.net/) ({{lib:MonoGame.Extended}}, MIT) is the largest library for MonoGame, and all three games in this guide use it. It doesn't depend on a particular platform. Its main parts:

| Namespace | What it offers | Where the guide uses it |
|---|---|---|
| `MonoGame.Extended` | `OrthographicCamera`, rectangles and sizes with decimals, simple shapes, a frame-rate counter | [Camera](camera.html), [Collision](collision.html) |
| `.ViewportAdapters` | Window sizes, such as `BoxingViewportAdapter` for black bars | [Camera](camera.html) |
| `.Graphics` | Texture atlases, sprite sheets, `AnimatedSprite`, nine-patch panels | [Animation](animation.html) |
| `.Tweening` | `Tweener` and easing functions | [Animation](animation.html), [Game feel](game-feel.html) |
| `.Particles` | A complete particle system, with an editor of its own called [Ember](https://github.com/MonoGame-Extended/Ember) | [Particles](particles.html) |
| `.Tilemaps` | Maps from Tiled, LDtk and Ogmo | [Tilemaps](tilemaps.html) |
| `.Collisions` | Shapes, and a collision world for hundreds of objects | [Collision](collision.html) |
| `.Screens` | A screen manager with transitions | [Architecture](architecture.html) |
| `.Collections` | Object pools and other collections | [Performance](performance.html#object-pools) |
| `.ECS` | A simple entity component system | [Architecture](architecture.html#entity-component-systems) |
| `.BitmapFonts` | Fonts made with BMFont and similar tools | |
| `.Input`, `.Timers`, `.Serialization.Json` | More about keyboard and mouse, timers, MonoGame's types in JSON | |

Maps and bitmap fonts are prepared by a second package, `MonoGame.Extended.Content.Pipeline`.

> [!WARNING]
> Version 6, from 2026, replaced the tilemaps and the collisions with new ones. Tutorials and answers from before use classes that no longer exist, such as `TiledMap` and `CollisionComponent`.

## Engines on top of MonoGame {#frameworks-built-on-monogame}

Some projects add a whole layer on top: scenes, entities, components, sometimes an editor. Consider one of them if you'd like more structure than MonoGame gives you.

| Project | What it is |
|---|---|
| [FlatRedBall](https://github.com/vchelaru/FlatRedBall) | A 2D engine with an editor, refined for more than twenty years. Its author also makes Gum. |
| [Nez](https://github.com/prime31/Nez) | Scenes, entities, components, physics, lighting and AI tools for 2D games. Used from its source code. |
| [Murder](https://github.com/isadorasophia/murder) | A pixel-art engine with an editor, built around entities and components, on FNA. In development, so expect changes. |
| [Monofoxe](https://github.com/Martenfur/Monofoxe) | Inspired by GameMaker: makes MonoGame quicker to use, without hiding it. |
| [SadConsole](https://github.com/Thraka/SadConsole) | Text and tiles, as on an old computer. With [GoRogue](https://github.com/Chris3606/GoRogue) for maps, fields of view and pathfinding, it's a popular base for roguelikes. |

**FNA** and **KNI** aren't built on MonoGame, but share its API: see [Relatives: XNA, FNA and KNI](introduction.html#relatives-xna-fna-and-kni).

## Tools for making assets

| Asset | Tools |
|---|---|
| Pixel art and animation | [Aseprite](https://www.aseprite.org/) (paid, or build it from source), LibreSprite, Pixelorama |
| Painting and photos | Krita, GIMP |
| 3D models | [Blender](https://www.blender.org/) |
| Levels | [Tiled](https://www.mapeditor.org/), [LDtk](https://ldtk.io/) |
| Particles | [Ember](https://github.com/MonoGame-Extended/Ember), for MonoGame.Extended's particle effects |
| Menus | [Gum's editor](https://docs.flatredball.com/gum/gum-tool/setup) |
| Many small pictures in one | [TexturePacker](https://www.codeandweb.com/texturepacker/monogame) (paid) |
| Retro sound effects | jsfxr, ChipTone |
| Sound editing | Audacity |
| Music | LMMS, BeepBox, or any digital audio workstation |

To try an idea without creating a project, open [XnaFiddle](https://xnafiddle.net/): it compiles and runs MonoGame code in your browser.

## Free assets

- **[Kenney](https://kenney.nl/)** has thousands of sprites, tiles, UI elements, models and sounds under CC0: you can use them in any game, and credit is optional.
- **[Quaternius](https://quaternius.com/)** makes low-poly 3D models, many of them animated, that you can use in commercial games without credit. Each pack comes with its licence.
- **OpenGameArt** collects art and sound from many artists. Licences vary per item, so read each one; some require credit, and some require you to share changes.
- **itch.io** has free and paid asset packs, each with its own licence.
- **Fonts:** fonts under the SIL Open Font Licence (OFL), such as most of Google Fonts, can be used in games. Include the licence file.

Keep a file listing every asset you use, its author and its licence. You'll need it for your credits screen, and it saves a lot of searching later.

## Learning resources and help

**From MonoGame itself**

- **[Documentation](https://docs.monogame.net/)**: the official guides, and the API reference for every class.
- **[Building 2D Games](https://docs.monogame.net/articles/tutorials/building_2d_games/)**: the official step-by-step tutorial, which builds a complete game. **[2D Shaders](https://docs.monogame.net/articles/tutorials/advanced/2d_shaders/)** continues it with effects.
- **[Resources](https://monogame.net/resources/)**: books, courses, tools and libraries that the team recommends.
- **[The source code](https://github.com/MonoGame/MonoGame)**: when the documentation leaves a question open, the source answers it. This guide checked many of its claims there.

**From others**

- **[RB Whitaker's Wiki](http://rbwhitaker.wikidot.com/monogame-tutorials)**: a classic of the XNA days, with tutorials about 2D, 3D and [shaders](http://rbwhitaker.wikidot.com/hlsl-tutorials). The project setup is out of date, the explanations aren't.
- **[Game Programming Patterns](https://gameprogrammingpatterns.com/)** by Robert Nystrom: a book about the structure of games, free to read online.
- **[Red Blob Games](https://www.redblobgames.com/)**: interactive explanations of pathfinding, hexagonal maps, visibility and more. The code is in other languages, the ideas fit everywhere.
- **[Celeste & TowerFall Physics](https://maddymakesgames.com/articles/celeste_and_towerfall_physics/)** by Maddy Thorson: how two famous MonoGame platformers handle collisions and moving platforms, in two small classes.

**People to ask**

- **[The community forum](https://community.monogame.net/)** for questions that need a longer answer. Search first: it goes back many years.
- **[MonoGame's Discord server](https://discord.gg/monogame)** for quick questions. It has a channel for libraries, where many of their authors answer themselves.

> [!TIP]
> A question gets better answers with your MonoGame version, the platform (DesktopGL, DesktopVK…), the whole error message, and the smallest piece of code that shows the problem.

### Games made with MonoGame

The next chapter is about them: [games you may have played, whole games whose source code you can read, and games you can write mods for](projects-to-explore.html).

## Exercises

1. Pick one library from this chapter that matches a game you want to make. Find the date of its last release, its licence, and whether it depends on a particular MonoGame platform.
2. Take the game you built last and list the libraries it uses. For each one, find the files of yours that would change if you had to replace it.
3. Start a credits file for your game, listing every library and asset with its licence.
