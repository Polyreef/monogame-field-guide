---
title: What is MonoGame?
nav: What is MonoGame?
description: Where MonoGame came from, what it gives you and what it leaves to you, the platforms it runs on, games made with it, and what changed in 2026.
level: beginner
---

MonoGame is a free, open-source framework for making games in C#. It gives you a window, a game loop, fast 2D and 3D rendering, input, audio, math types and a pipeline that turns your art and sound into game-ready files. You supply the game itself: the rules, the objects, the levels and the feel. Everything else in this guide follows from that one idea.

## The short version

When you create a MonoGame project you get a single class, `Game1`, with four methods already filled in: one to set things up, one to load assets, one to **update** the game a little bit every frame and one to **draw** it. MonoGame calls `Update` and `Draw` about sixty times a second until the player quits. That loop is the heartbeat of every game in this guide.

Out of the box, MonoGame provides:

- **Graphics:** `SpriteBatch` for drawing 2D images and text quickly, plus a full 3D API (vertex buffers, cameras, models, lighting) and custom shaders.
- **Input:** keyboard, mouse, gamepads (up to eight), joysticks and touch screens.
- **Audio:** short sound effects, streamed music and positional 3D sound.
- **Content pipeline:** a build step that converts PNGs, WAVs, fonts, shaders and 3D models into optimized files for each platform.
- **Math:** `Vector2`, `Vector3`, `Matrix`, `Quaternion`, `Rectangle`, `Color`, bounding volumes and helpers in `MathHelper`.
- **Platforms:** one code base that runs on Windows, macOS, Linux, Android, iOS and the major consoles.

What it does **not** give you is just as important to understand:

- No visual editor. You build levels in code or in external tools such as Tiled or LDtk.
- No scene graph or entity system. You decide how game objects are organized.
- No physics engine, UI toolkit, tilemap renderer or animation system. For most of these, there's a library that many MonoGame projects share. This guide uses the common ones, and shows how they work underneath.

## A framework, not an engine

Unity and Godot are **engines**: you work inside their editor, place objects in scenes and attach scripts to them, and the engine runs a game loop you never see. MonoGame is a **framework**: a library that your own program calls. You open a code editor, not a level editor, and you write the loop's contents yourself.

| | MonoGame | A typical engine |
|---|---|---|
| Where you work | Your code editor or IDE | The engine's editor |
| The game loop | Yours: you write `Update` and `Draw` | Hidden; scripts receive callbacks |
| Levels and scenes | You choose the structure | Built-in scene system |
| Physics, UI, animation | Libraries that you choose, or your own code | Built in |
| Typical sweet spot | 2D games, custom tech, learning how games work | Large teams, 3D, designer-heavy workflows |

Neither approach is better in general. A framework asks you to write more code, and in exchange nothing is hidden: when something goes wrong, the answer is in code you can read, and the skills you gain transfer to any engine you use later.

## A short history

MonoGame's API comes from Microsoft's **XNA Framework**, a C# game toolkit for Windows and Xbox 360 that Microsoft announced at GDC in 2004.

- **2009:** José Antonio Leal de Farias creates *XNA Touch*, an implementation of the XNA API for the iPhone. It grows into MonoGame.
- **2011:** the project is renamed MonoGame, moves to GitHub and ships version 2.0.
- **2013:** MonoGame 3.0 arrives in January, and the same year Microsoft confirms that XNA development has ended. MonoGame becomes the way to keep XNA games alive and to bring them to new platforms.
- **2014:** Tom Spilman and Steve Williams take over stewardship of the project.
- **2016 to 2022:** console support grows, with PlayStation Vita, Nintendo Switch and PlayStation 5 versions available to licensed developers.
- **2023:** the **MonoGame Foundation**, a US non-profit (501(c)(3)), is formed in September to fund and direct the framework.
- **2026:** MonoGame 3.8.5 (July) introduces new native Vulkan and DirectX 12 back ends and a code-first Content Builder. 3.8.6 (October) makes the Content Builder the recommended way to build content and adds Nintendo Switch 2 support. 3.8.6.1, a bug-fix release, is the current version as this guide is written.

Because MonoGame keeps the XNA API, a huge amount of XNA-era knowledge still applies. Class names such as `SpriteBatch`, `Texture2D` and `GraphicsDeviceManager` have meant the same thing for almost twenty years.

## Where it runs

| Platform | Target | Notes |
|---|---|---|
| Windows, macOS, Linux | **DesktopGL** | OpenGL, SDL2 and OpenAL. The long-standing cross-platform target. |
| Windows, macOS, Linux | **DesktopVK** | Vulkan, SDL2 and FAudio. New in 3.8.5 and intended to replace DesktopGL eventually. |
| Windows | **WindowsDX** | DirectX 11. Windows only. |
| Windows | **WindowsDX12** | DirectX 12. New in 3.8.5; suitable for the Microsoft Store and PC Game Pass. |
| Android | **Android** | Built with .NET for Android. |
| iOS and iPadOS | **iOS** | Built with .NET for iOS. Requires a Mac with Xcode. |
| Xbox, PlayStation, Nintendo Switch | Private | Available to developers approved by each console maker. See [Mobile, consoles and the web](mobile-console-web.html). |
| Web browsers | **WebGL2** | In preview: planned for 3.8.7. See [The web](mobile-console-web.html#the-web). |

3.8.6 also added **DesktopGL4**, a native OpenGL 4.1 back end, the desktop companion of the WebGL2 target. You'll choose a target when you [create your first project](first-project.html); the guide explains the trade-offs there.

## Games made with MonoGame

MonoGame has shipped hit games on every major platform. A few from the [official showcase](https://monogame.net/showcase): **Stardew Valley**, **Celeste**, **Streets of Rage 4**, **Axiom Verge** and **Axiom Verge 2**, **Barotrauma**, **Carrion**, **TowerFall**, **Bastion**, **Fez**, **Teenage Mutant Ninja Turtles: Shredder's Revenge**, **Chasm** and **Tooth and Tail**.

Some of these started life on XNA and use MonoGame for some or all of their platforms. Either way, the code they're built on is the API you'll learn here.

For many other games, you can read the complete source code, or write mods in C#. [Games and projects to explore](projects-to-explore.html) has a selection.

## Is MonoGame right for you?

MonoGame is a great fit when:

- you enjoy programming and want to understand how a game works underneath;
- you're making a 2D game, which is MonoGame's sweet spot;
- you want full control over performance, structure and file sizes;
- you like C# and the .NET ecosystem (NuGet packages, great tooling, fast iteration);
- you may want to ship on consoles later;
- you want to own your tech, with no runtime fees or royalties.

Consider an engine instead when:

- your team includes artists or designers who need a visual editor;
- you're building a large 3D world and want modern lighting, shadows and materials out of the box;
- you need a physics-heavy prototype tomorrow and don't want to choose libraries.

You can also start with MonoGame to learn the fundamentals and move to an engine later. Nothing you learn here is wasted.

## Relatives: XNA, FNA and KNI

You'll meet these names in forums and tutorials:

- **XNA**: Microsoft's original framework (2006 to 2013). Discontinued, but its API lives on.
- **FNA**: a separate, accuracy-focused reimplementation of XNA 4.0, popular for porting existing XNA games to new desktop platforms.
- **KNI**: a fork of MonoGame that adds a web browser target (Blazor and WebGL) among other changes.

All three share the XNA API, so most game code moves between them with few changes. This guide targets MonoGame itself.

## What changed in 2026

If you used MonoGame before 2026, or you're following an older tutorial, these are the differences that matter most:

- **New project template.** `dotnet new monogame` creates one solution with shared game code in `Source/`, a content project, and one small project per platform under `Platforms/`. It targets .NET 10. The older single-project templates (`mgdesktopgl`, `mgwindowsdx` and friends) still exist and still work.
- **The Content Builder.** Instead of a `Content.mgcb` file edited with the MGCB Editor, you list your content rules in C# in `Content/Builder/Builder.cs`. The MGCB Editor is now documented as *legacy*. See [The content pipeline](content-pipeline.html).
- **New back ends.** DesktopVK (Vulkan) and WindowsDX12 (DirectX 12) run on a new native library that replaces the older C# wrappers.
- **Shaders.** The Vulkan and DirectX 12 targets need Shader Model 6 profiles (`vs_6_0`, `ps_6_0`) and slightly more modern HLSL. A Vulkan build also compiles shaders natively on macOS and Linux, without Wine. See [Shaders](shaders.html).
- **Libraries.** MonoGame.Extended 6, from 2026, replaced its tilemaps and collisions, so older code examples for it no longer compile. This guide uses the new version.
- **Smaller additions.** A seedable PCG random generator (`MathHelper.Random`), HSL and HSV colour conversion (`Color.FromHSV`), support for up to eight gamepads, ARM packages (including Raspberry Pi), and the XNA `StorageContainer` API back in preview on the new native targets.

## How this guide works

The chapters are designed to be read in order. Each one explains a concept, shows working code, points out common mistakes and ends with exercises. Three complete projects, **Brick Breaker**, **Little Blue Hood** and **Neon Swarm**, pull the chapters together into real games.

Conventions used throughout:

- Code blocks show the file they belong to in their title bar. Use the **Copy** button to copy one.
- Notes, tips and warnings appear in boxes like this:

> [!TIP]
> Type the examples instead of pasting them when you can. Your fingers learn the API faster than your eyes do.

- Every C# example was compiled against MonoGame 3.8.6.1, except one in the C# primer that shows a compiler error on purpose, and the three projects were built and run on Linux with the Vulkan and OpenGL targets.

MonoGame itself is released under the **Microsoft Public License (Ms-PL)**: you can use it for free and commercial games, with no fees or royalties.

## Made entirely with AI {#made-with-ai}

This guide is an experiment. Claude, an AI model made by Anthropic, did the research and made the text, the code, the three games, the pictures and the sounds. A person gave the directions. The libraries and the font are other people's work.

So when a chapter says "I tested" or "I measured", the AI ran that code and checked the result. It can still get things wrong. If something doesn't work or looks wrong to you, please [report it on GitHub](https://github.com/Polyreef/monogame-field-guide/issues).

## Exercises

1. Pick one game from the showcase list above and find out which platforms it shipped on.
2. Write down a small game idea you'd like to build by the end of this guide: one screen, one mechanic. Keep it in mind as you read; most chapters will give you a piece of it.
3. Read the [MonoGame Foundation's about page](https://monogame.net/about/) to see who maintains the framework and how it is funded.
