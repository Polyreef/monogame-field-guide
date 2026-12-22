---
title: Games and projects to explore
nav: Projects to explore
description: Games made with MonoGame and XNA, from Celeste and Stardew Valley to a forerunner of Minecraft. Commercial and open-source games whose complete source code you can read, official samples, games you can write mods for in C#, engines, tools, and how to find your way around a big project.
level: beginner
---

XNA appeared in 2006, and MonoGame turned fifteen in 2026. That's twenty years of games, tools and experiments that all use the classes from this guide, and you can look inside many of them. Reading how others solved a problem is one of the best ways to get better, right after solving it yourself.

I read each project's own page, licence and build files for this chapter in December 2026. I haven't built or played all of them.

## Games you may have played

These all come from MonoGame's [official showcase](https://monogame.net/showcase/) or from its video series, [MonoGame Spotlight](https://monogame.net/blog/2026-02-17-MonoGame-Spotlight-Ep1/). If you know one of them, play it again with a developer's eyes:

| Game | Look for |
|---|---|
| *Celeste* | How forgiving the controls are. You can jump just after leaving a ledge, and [Game feel](game-feel.html) shows how that's done. |
| *Stardew Valley* | How much one person can do. It began on XNA and [moved to MonoGame](https://stardewvalleywiki.com/Modding:Migrate_to_Stardew_Valley_1.5.5) in version 1.5.5, years after its release. |
| *Streets of Rage 4*, *Marvel Cosmic Invasion*, *Teenage Mutant Ninja Turtles: Shredder's Revenge*, *Absolum*, *Scott Pilgrim EX* | What happens in the moment of a hit: freeze, flash, shake, sound. Modern beat 'em ups are a stronghold of MonoGame. |
| *Axiom Verge*, *Fez*, *TowerFall* | Pixel art on big screens: how do the camera and the backgrounds move? |
| *Carrion*, *Barotrauma* | Physics as the heart of a game. |
| *Infinite Flight*, *Sweet Transit*, *TAMASHIKA* | MonoGame in 3D: a flight simulator for phones, a city builder about trains, and a first-person shooter. |

There are many smaller ones on [itch.io](https://itch.io/games/made-with-monogame).

## Whole games with their source code {#games-with-source-code}

Samples are tidy, because they only have to show one thing. In a finished game, you see what's missing from every tutorial: the menus, the special cases, the level editor, and the parts that weren't tidied up because the game had to be released.

| Game | What it is | What you may do with it |
|---|---|---|
| [Boo! Greedy Kid](https://github.com/FlyingOakGames/GreedyKid) | A commercial game by Flying Oak Games, on MonoGame 3.8.4, with its level editor, Steam achievements and [Native AOT](publishing.html#native-aot). **Start here** to see how professionals finish a small game. | Learn from it. No other use. |
| [Old School Adventure](https://github.com/ZenithMoonStudios/OldSchoolAdventure) | From the Xbox 360's marketplace for indie games, moved from XNA to MonoGame with few changes | Learn from it. No other use. |
| [Arid Arnold](https://github.com/AugsEU/arid-arnold) | A puzzle platformer with nine worlds, made by one person, who also wrote [a document that explains the code](https://github.com/AugsEU/arid-arnold/blob/master/Docs/Bible/Arid%20Arnold%20Bible-1.pdf) | MIT |
| [Zombusters](https://github.com/retrowax/Zombusters) | A zombie shooter with isometric pixel art, on an older MonoGame | Code: Apache 2.0. Art and sound: not in commercial projects. |
| [Quaver](https://github.com/Quaver/Quaver) | A rhythm game on Steam that's still being developed. Timing is everything in it. Its own layer on top of MonoGame, [Wobble](https://github.com/Quaver/Wobble), is a project of its own. | MPL 2.0; the assets have their own licence |
| [Barotrauma](https://github.com/FakeFishGames/Barotrauma) | An online submarine game with 2D physics, a network layer and support for mods. Big. | Read its EULA first |
| [Open Rails](https://github.com/openrails/openrails) | A 3D train simulator with a history of many years | GPL 3 |
| [FreeSO](https://github.com/riperiperi/FreeSO) | The Sims Online, written again from scratch. Needs the original game's files to run. | MPL 2.0 |
| [ClassicUO](https://github.com/ClassicUO/ClassicUO) | A new client for Ultima Online, on FNA. Needs the original game's files too. | BSD |
| [AnodyneSharp](https://github.com/PixieCatSupreme/AnodyneSharp) | Anodyne, a dreamlike adventure from 2013, rewritten by fans from the source code that its developers published | Read its licence first |

And one for the history books: [Infiniminer](https://github.com/gibbed/Infiniminer) by Zach Barth, a multiplayer mining game made with XNA in 2009. A world of cubes that you dig up and build with: [it inspired *Minecraft*](https://en.wikipedia.org/wiki/Infiniminer). You'd need the tools of 2009 to build it, but you can still read its 37 source files (MIT).

> [!IMPORTANT]
> "The code is public" doesn't mean "you can use it". Without a licence that allows it, you may read the code, but not copy it into your own game. Even with a permissive licence, the pictures and sounds often have a different one.

## One file from Celeste

The developers of *Celeste* published [the class that controls its hero](https://github.com/NoelFB/Celeste/tree/master/Source/Player) as a resource for learning (MIT, without the game around it). It's a single file with 5,471 lines, and a good part of what makes the game feel right is in its first hundred: a long list of constants.

Open `Player.cs` and look for `JumpGraceTime`. That's [coyote time](game-feel.html#responsive-controls) under another name, and it's a tenth of a second.

## Samples made for learning {#samples}

- **[MonoGame's own samples](https://github.com/MonoGame/MonoGame.Samples)**: a 2D platformer, the twin-stick shooter *NeonShooter*, *Ship Game* in 3D, Pong in 300 lines, and the source code of the official tutorials.
- **[3D Platformer Starter Kit](https://github.com/MonoGame/Starter-Kit-3D-Platformer)**: a small 3D game with shadows, falling platforms and a camera that orbits the hero. The levels are made in Blender. Code under MIT, art under CC0, so you can build your own game on it. A good next step after [3D models](3d-models.html).
- **[CartBlanche's collection](https://github.com/CartBlanche/MonoGame-Samples)**: Microsoft's old XNA samples and many more, updated so that they build with today's MonoGame on five systems.
- **[XNA Game Studio's education library](https://github.com/SimonDarksideJ/XNAGameStudio)**: more than a hundred of Microsoft's original articles and samples about shaders, physics, AI, networking and more. Most of the code is still for XNA, and needs changes before it builds with MonoGame.
- **[Neo City Express](https://github.com/isadorasophia/neocityexpress)**: a finished game from Ludum Dare 53, a game jam that lasts a weekend, made with the [Murder](https://github.com/isadorasophia/murder) engine.

## Write mods in C# {#modding}

A mod is the shortest way from knowing C# to something that other people play. The game, its art and its players are already there. You add an item, an enemy or a machine, with the `SpriteBatch`, `Vector2` and `Texture2D` that you know.

| Game | Start here |
|---|---|
| *Terraria* | [tModLoader](https://github.com/tModLoader/tModLoader), free on Steam. It comes with a large example mod. |
| *Stardew Valley* | [SMAPI](https://smapi.io/), and the [modding pages of the game's wiki](https://stardewvalleywiki.com/Modding:Index), which explain how to make your first mod. |
| *Celeste* | [Everest](https://github.com/EverestAPI/Everest). Many mods are new levels, and some add new mechanics in C#. |
| *Tiny Life* | The [example mod](https://github.com/Ellpeck/TinyLifeExampleMod) by the game's developer, who also makes the MLEM libraries and GameBundle. |

## Engines and frameworks

If you want to know how things work underneath, read these:

- **[MonoGame](https://github.com/MonoGame/MonoGame)** itself. `SpriteBatcher.cs` has fewer than 300 lines, and they show exactly how sprites become [draw calls](performance.html#draw-calls-and-batching).
- **[Monocle](https://github.com/JamesMcMahon/monocle-engine)**, the small engine behind *TowerFall* and *Celeste*.
- **[SadConsole](https://github.com/Thraka/SadConsole)**, which draws whole worlds from text characters.

[Ecosystem](ecosystem.html#frameworks-built-on-monogame) lists more of them, for when you'd rather use one than read it.

## Not only games

MonoGame opens a window and draws quickly. That's useful for more than games:

- **[Mitten](https://github.com/Apostolique/Mitten)** (MIT): a drawing program with an endless canvas, by the author of Apos.Input. It also runs in the browser, on the [new WebGL2 platform](mobile-console-web.html#the-web).
- **[World-Altering Editor](https://github.com/CnCNet/WorldAlteringEditor)** (GPL 3): a map editor for the classic *Command & Conquer* games.
- **[CnCNet's client](https://github.com/CnCNet/xna-cncnet-client)** (GPL 3): the lobby where people still find opponents for those games.
- **[DS Anim Studio](https://github.com/Meowmaritus/DSAnimStudio)** (GPL 3): shows and edits the animations of the *Dark Souls* games.
- **[Intersect](https://github.com/AscensionGameDev/Intersect-Engine)**: a construction kit for online role-playing games.

## How to read a big project {#how-to-read-a-big-project}

A repository with a thousand files looks hopeless at first. Nobody reads it from top to bottom. This works better:

1. **Know the game.** Play it, or watch a video. You can only find the code for the dash if you know that there's a dash.
2. **Check the licence,** before you grow fond of a piece of code.
3. **Get it to run.** Follow the README. If the project needs old tools and refuses to build, don't fight it for a whole evening: you can still read it on GitHub.
4. **Start where the program starts.** Find `Program.cs`, then the class that inherits from `Game`, then what its `Update` and `Draw` call. After ten minutes, you'll know how the project is organised.
5. **Follow one thing.** Take a single question, such as "what happens when I press jump?", and follow the calls with **F12** (Go to Definition) and **Shift+F12** (Find All References) until you know the answer. Ignore everything else.
6. **Look at how it draws.** Search for `Begin(`. Every hit is one layer of the picture: the world, the lights, the menus.
7. **Use the debugger.** A [breakpoint](debugging.html#the-debugger) in the interesting method shows you who calls it, and with which values.
8. **Take one idea home.** Write down the best thing you found, and try it in a project of your own the same day.

## When your own game is ready

Show it! The [community forum](https://community.monogame.net/) has a category for games, finished or not. And once players can get it, [suggest it for the official showcase](https://github.com/MonoGame/monogame.github.io/issues/new?labels=showcase&template=01_Showcase_Submission.yml): anyone can, with a form on GitHub.

## Exercises

1. Open the source code of MonoGame's `SpriteBatch.cs` on GitHub and find out what `Begin` does with the arguments you don't pass.
2. Pick a game with source code from this page and follow one question through it, as described above. Write down the names of the files you came through.
3. Install tModLoader or SMAPI and make the smallest mod that you can: one item with a new name and a picture of your own.
4. Read the first hundred lines of Celeste's `Player.cs`. Which constants do you know from [Game feel](game-feel.html), and which ones can you guess from their names?
