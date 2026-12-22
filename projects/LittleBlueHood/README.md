# Little Blue Hood

The platformer of the **MonoGame Field Guide**. Run and jump through a meadow, an
old mine and a tower, on planks and moving platforms, past slimes and spikes, to
grandmother's house. There are 84 coins to find, and the best time for every
level is saved.

Built with MonoGame 3.8.6.1 and .NET 10, from the official `dotnet new monogame`
template, with two desktop platforms: DesktopGL (OpenGL) and DesktopVK (Vulkan).
The levels were made for the Tiled editor and the characters for Aseprite. The
community's libraries, listed below, do the common jobs.

## Run it

You need the .NET 10 SDK. From this folder:

```bash
dotnet build
dotnet run --project Platforms/DesktopGL
```

Use `Platforms/DesktopVK` instead to run the Vulkan version. To start with a
certain level, which is handy while you change it:

```bash
dotnet run --project Platforms/DesktopGL -- --level 2
```

## Controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Run | Left and right arrow, or A and D | Left stick or D-pad |
| Jump (hold for a higher jump) | Space, W or the up arrow | A |
| Pause | Escape or P | Start |
| Move through a menu | Up and down arrow, W and S, or Tab; or the mouse | Left stick or D-pad |
| Press a button | Enter or Space; or the mouse | A |
| Leave a menu (on the title screen: quit) | Escape | B |
| Fullscreen | F11 or Alt+Enter | |
| Music on and off | M | |

The game pauses itself when its window loses focus.

## Where things are

| Path | What it is |
|---|---|
| `Content/Assets/Hood/Maps/` | The levels, as Tiled maps, with their tileset and backdrops |
| `Content/Assets/Hood/` | The characters and things, most of them as Aseprite files |
| `Content/Builder/Builder.cs` | The rules that build the assets |
| `Source/World/` | The rules of the game (`Level`, `Body`, `Hero`, `Slime`, `Platform`), and `LevelView`, which draws it |
| `Source/Screens/` | The title, play, pause and "well done" screens |
| `Source/UI/` | The look of the menus, and the HUD |
| `Source/Core/` | Reusable classes, most of them copied from the guide's chapters |
| `Source/Progress.cs` | The best results, saved as JSON |
| `Platforms/Directory.Build.props` | The libraries, for both platforms |
| `Resources/Identity.props` | The game's name, version and app ID |

The guide's two "Little Blue Hood" chapters explain every part of the code, and
how to add your own levels.

## Libraries

NuGet downloads them the first time you build.

| Library | What it does here | Licence |
|---|---|---|
| [MonoGame.Extended](https://www.monogameextended.net/) | Loads and draws the levels; camera, screens, particles | MIT |
| [MonoGame.Aseprite](https://monogameaseprite.net/) | Loads and plays the animations | MIT |
| [Apos.Input](https://github.com/Apostolique/Apos.Input) | Keyboard and gamepads | MIT |
| [Gum](https://github.com/vchelaru/Gum), with KernSmith for its fonts | Menus and HUD | MIT |

If you publish a game that uses them, include the text of their licences.

## Licence

The code is licensed under the MIT License: see `LICENSE`. The graphics, levels,
sounds and music were generated for the guide and are dedicated to the public
domain (CC0 1.0). The font is Space Grotesk, licensed under the SIL Open Font
License 1.1: see `Content/Assets/Fonts/OFL.txt`.
