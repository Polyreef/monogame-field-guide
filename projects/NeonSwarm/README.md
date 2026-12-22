# Neon Swarm

The capstone game of the **MonoGame Field Guide**: a twin-stick arena shooter.
Fly a ship around a glowing arena and survive wave after wave of wanderers,
chasers and splitters. Every 20 kills without dying raise your score multiplier,
and every 100,000 points earn an extra life, up to five.

Built with MonoGame 3.8.6.1 and .NET 10, from the official `dotnet new monogame`
template, with two desktop platforms: DesktopGL (OpenGL) and DesktopVK (Vulkan).
The camera, screens, particles, collisions, input and menus come from the
community's libraries, listed below.

## Run it

You need the .NET 10 SDK. From this folder:

```bash
dotnet build
dotnet run --project Platforms/DesktopGL
```

Use `Platforms/DesktopVK` instead to run the Vulkan version. To watch the game
play itself, which is how it was tested:

```bash
dotnet run --project Platforms/DesktopGL -- --autoplay
```

## Controls

| Action | Keyboard and mouse | Gamepad |
|---|---|---|
| Move | WASD or the arrow keys | Left stick or D-pad |
| Aim | Mouse | Right stick |
| Fire | Left mouse button or Space | Push the right stick, or hold the right trigger or right shoulder button |
| Pause | Escape or P | Start |
| Move through a menu | Arrow keys, W and S, or Tab; or the mouse | Left stick or D-pad |
| Press a button | Enter or Space; or the mouse | A |
| Leave a menu (on the title screen: quit) | Escape | B |
| Fullscreen | F11 or Alt+Enter | |
| Screenshot (saved to your Pictures folder) | F12 | |

The game pauses itself when its window loses focus.

## Where things are

| Path | What it is |
|---|---|
| `Source/NeonSwarmGame.cs` | The game class: what the screens share, fullscreen and screenshots |
| `Source/Tuning.cs` | Every number that sets the game's speed and difficulty |
| `Source/Screens/` | The title, options, play, pause and game-over screens, and the autopilot |
| `Source/World/` | The arena, ship, bullets, enemies, waves, particle effects and score pop-ups |
| `Source/UI/` | The look of the menus, and the HUD |
| `Source/Data/` | The player's options and the high score table, saved as JSON |
| `Source/Core/` | Reusable classes copied from the guide's chapters: controls, camera, screen shake, sound and more |
| `Content/Assets/` | Sprites, sounds, music and fonts |
| `Content/Builder/Builder.cs` | The rules that build the assets |
| `Platforms/Directory.Build.props` | The libraries, for both platforms |
| `Resources/Identity.props` | The game's name, version and app ID |

The guide's three "Neon Swarm" chapters explain every part of the code.

## Libraries

NuGet downloads them the first time you build.

| Library | What it does here | Licence |
|---|---|---|
| [MonoGame.Extended](https://www.monogameextended.net/) | Camera, screens, particles, collisions, shapes | MIT |
| [Apos.Input](https://github.com/Apostolique/Apos.Input) | Keyboard, mouse and gamepads | MIT |
| [Gum](https://github.com/vchelaru/Gum), with KernSmith for its fonts | Menus and HUD | MIT |
| [FontStashSharp](https://github.com/FontStashSharp/FontStashSharp) | The points that float up from destroyed enemies | zlib |

If you publish a game that uses them, include the text of their licences.

## Licence

The code is licensed under the MIT License: see `LICENSE`. The sprites, sounds
and music were generated for the guide and are dedicated to the public domain
(CC0 1.0). The font is Space Grotesk, licensed under the SIL
Open Font License 1.1: see `Content/Assets/Fonts/OFL.txt`.
