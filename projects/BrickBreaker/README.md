# Brick Breaker

The first complete game from the **MonoGame Field Guide**. Bounce the ball off
your paddle, break every brick, and clear all three levels.

Built with MonoGame 3.8.6.1 and .NET 10, from the official `dotnet new monogame`
template, with two desktop platforms: DesktopGL (OpenGL) and DesktopVK (Vulkan).
Input, text, collisions, tweens and particles come from the community's
libraries, listed below.

## Run it

You need the .NET 10 SDK. From this folder:

```bash
dotnet build
dotnet run --project Platforms/DesktopGL
```

Use `Platforms/DesktopVK` instead to run the Vulkan version.

## Controls

| Action | Keyboard | Mouse | Gamepad |
|---|---|---|---|
| Move the paddle | Left/Right arrows or A/D | Move | Left stick or D-pad |
| Start, launch the ball | Space or Enter | Left click | A or Start |
| Pause | P or Escape | | Start |
| Mute music | M | | |
| Fullscreen | F11 | | |
| Quit, on the title screen | Escape | | |
| Screenshot (saved to your Pictures folder) | F12 | | |

The game pauses itself when its window loses focus.

## Where things are

| Path | What it is |
|---|---|
| `Source/BrickBreakerGame.cs` | The game: states, rules, collisions, drawing |
| `Source/Controls.cs` | Which keys and buttons do what |
| `Source/Paddle.cs`, `Source/Ball.cs` | The paddle and the ball |
| `Source/Bricks.cs` | Bricks and the three level layouts |
| `Source/Sparks.cs` | The sparks when a brick breaks |
| `Source/HighScore.cs` | Saves the best score between sessions |
| `Content/Assets/` | Sprites, sounds, music and font |
| `Content/Builder/Builder.cs` | The rules that build the assets |
| `Platforms/Directory.Build.props` | The libraries, for both platforms |
| `Resources/Identity.props` | The game's name, version and app ID |

The guide's "Project: Brick Breaker" chapter explains every part of the code.

## Libraries

NuGet downloads them the first time you build.

| Library | What it does here | Licence |
|---|---|---|
| [MonoGame.Extended](https://www.monogameextended.net/) | Collisions, tweens, sparks, shapes, fitting the picture to the window | MIT |
| [Apos.Input](https://github.com/Apostolique/Apos.Input) | Keyboard, mouse and gamepads | MIT |
| [FontStashSharp](https://github.com/FontStashSharp/FontStashSharp) | Text | zlib |

If you publish a game that uses them, include the text of their licences.

## Licence

The code is licensed under the MIT License: see `LICENSE`. The sprites, sounds
and music were generated for the guide and are dedicated to the public domain
(CC0 1.0). The font is Space Grotesk, licensed under the SIL
Open Font License 1.1: see `Content/Assets/Fonts/OFL.txt`.
