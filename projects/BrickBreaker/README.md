# Brick Breaker

The first complete game from the **MonoGame Field Guide**. Bounce the ball off
your paddle, break every brick, and clear all three levels.

Built with MonoGame 3.8.6.1 and .NET 10, from the official `dotnet new monogame`
template, with two desktop platforms: DesktopGL (OpenGL) and DesktopVK (Vulkan).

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
| Screenshot (saved to your Pictures folder) | F12 | | |

## Where things are

| Path | What it is |
|---|---|
| `Source/BrickBreakerGame.cs` | The game: states, rules, collisions, drawing |
| `Source/Paddle.cs`, `Source/Ball.cs` | The paddle and the ball |
| `Source/Bricks.cs` | Bricks and the three level layouts |
| `Source/Particles.cs` | The sparks when a brick breaks |
| `Source/HighScore.cs` | Saves the best score between sessions |
| `Source/Input.cs` | The Input helper from the guide's Input chapter |
| `Content/Assets/` | Sprites, sounds, music and font |
| `Content/Builder/Builder.cs` | The rules that build the assets |
| `Resources/Identity.props` | The game's name, version and app ID |

The guide's "Project: Brick Breaker" chapter explains every part of the code.

## Licence

The code is licensed under the MIT License: see `LICENSE`. The sprites, sounds
and music were generated for the guide and are dedicated to the public domain
(CC0 1.0). The font is Pixelify Sans, licensed under the SIL
Open Font License 1.1: see `Content/Assets/Fonts/OFL.txt`.
