# Neon Swarm

The capstone game of the **MonoGame Field Guide**: a twin-stick arena shooter.
Fly a ship around a glowing arena and survive wave after wave of wanderers,
chasers and splitters. Every 20 kills without dying raise your score multiplier,
and every 100,000 points earn an extra life, up to five.

Built with MonoGame 3.8.6.1 and .NET 10, from the official `dotnet new monogame`
template, with two desktop platforms: DesktopGL (OpenGL) and DesktopVK (Vulkan).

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
| Move | WASD or the arrow keys | Left stick |
| Aim | Mouse | Right stick |
| Fire | Left mouse button or Space | Push the right stick, or hold the right trigger |
| Pause | Escape or P | Start |
| Start, continue | Enter or Space | A or Start |
| Back to the title, from the pause menu | Q | Back |
| Quit, from the title screen | Escape | B or Back |
| Fullscreen | F11 or Alt+Enter | |
| Screenshot (saved to your Pictures folder) | F12 | |

The game pauses itself when its window loses focus.

## Where things are

| Path | What it is |
|---|---|
| `Source/NeonSwarmGame.cs` | The game class: scenes, fullscreen and screenshots |
| `Source/Tuning.cs` | Every number that sets the game's speed and difficulty |
| `Source/Scenes/` | The title, play, pause and game-over scenes, and the autopilot |
| `Source/World/` | The arena, ship, bullets, enemies, waves and particle effects |
| `Source/Data/HighScores.cs` | The high score table, saved as JSON |
| `Source/Core/` | Reusable classes copied from the guide's chapters: input, camera, scenes, particles, sound and more |
| `Content/Assets/` | Sprites, sounds, music and fonts |
| `Content/Builder/Builder.cs` | The rules that build the assets |
| `Resources/Identity.props` | The game's name, version and app ID |

The guide's three "Neon Swarm" chapters explain every part of the code.

## Licence

The code is licensed under the MIT License: see `LICENSE`. The sprites, sounds
and music were generated for the guide and are dedicated to the public domain
(CC0 1.0). The font is Pixelify Sans, licensed under the SIL
Open Font License 1.1: see `Content/Assets/Fonts/OFL.txt`.
