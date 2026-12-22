---
title: Your first project
nav: Your first project
description: Create a MonoGame solution from the template, run it, understand every file it contains, and make your first changes to Game1.
level: beginner
---

In this chapter you'll create a MonoGame project, run it, find out what every file in it is for, and change the code for the first time. By the end you'll have a window that cycles smoothly through the colours of the rainbow, which is not much of a game yet, but every game in this guide starts from exactly this point.

## Choose your platforms

A MonoGame solution can target several platforms at once. Each one is a small project that shares all of your game code. For desktop games you'll pick at least one of these:

| Option | Project | Runs on | Choose it when |
|---|---|---|---|
| `gl` | DesktopGL | Windows, macOS, Linux | You want the most mature and widely compatible target. It's the template's default. |
| `vk` | DesktopVK | Windows, macOS, Linux | You want the new Vulkan back end, or you write shaders on macOS or Linux without Wine. Needs a Vulkan-capable graphics driver. |
| `dx` | WindowsDX | Windows | You only ship on Windows and want DirectX 11. |
| `dx12` | WindowsDX12 | Windows | You're targeting the Microsoft Store or PC Game Pass. |
| `android`, `ios` | Android, iOS | Phones and tablets | Covered in [Mobile, consoles and the web](mobile-console-web.html). |

This guide uses **DesktopGL and DesktopVK together**. Both run on all three desktop operating systems, so whatever computer you're on, you can run every example, and you can compare the two back ends whenever you like. The game code is identical for both.

## Create the solution

Open a terminal in the folder where you keep your projects and run:

```bash
dotnet new monogame -n HelloMonoGame --Platforms gl vk
cd HelloMonoGame
```

`-n` sets the name of the solution and its folder. `--Platforms` (or `-P`) takes one or more of the options above; leave it out to get DesktopGL only. You can also pass `--GameTitle "Hello MonoGame"` to set the name players see, which defaults to the project name.

:::details Creating the project in an IDE instead
- **Visual Studio 2026:** *File › New › Project*, search for **MonoGame Empty Game**, name it, then choose the platforms in the template's options panel.
- **Rider:** *File › New Solution*, pick **MonoGame Empty Game** from the template list (installed templates appear alongside the built-in ones).
- **VS Code:** open the command palette (<kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>P</kbd>, or <kbd>Cmd</kbd>+<kbd>Shift</kbd>+<kbd>P</kbd> on a Mac), run **.NET: New Project...**, pick **MonoGame Empty Game** and follow the prompts.

The result is the same solution the command line creates. If an IDE doesn't let you choose platforms, add them later by creating a second project with the platforms you want and copying its `Platforms/` folder across.
:::

## Build and run it

Build the whole solution once, then run the platform you want:

```bash
dotnet build
dotnet run --project Platforms/DesktopGL
```

The first build takes a while: .NET downloads MonoGame and its tools from NuGet. Later builds take a few seconds. When the game starts you'll see an 800×480 window filled with a soft blue colour called **CornflowerBlue**. It's a MonoGame tradition: if you see that blue, everything works. Press <kbd>Esc</kbd> to quit.

Try the Vulkan version too:

```bash
dotnet run --project Platforms/DesktopVK
```

> [!IMPORTANT]
> Always build the **whole solution** at least once before running a single platform. The content project is a separate program that each platform project runs during its build, and it needs the solution-wide restore to exist first. If you see an error about a missing `Content` program or assets file, run `dotnet build` in the solution folder.

In Visual Studio, Rider or VS Code you can instead pick a platform project (or a launch profile such as **HelloMonoGame (DesktopGL)**) and press <kbd>F5</kbd> to run it with the debugger attached.

## A tour of the solution

Here is everything the template created:

```text title="HelloMonoGame/"
HelloMonoGame.sln             the solution: open this in your IDE
HelloMonoGame.slnLaunch       Visual Studio launch profiles, one per platform
Directory.Packages.props      shared build properties
README.md                     the template's own notes
.vscode/                      build tasks and launch profiles for VS Code
Source/
  Game1.cs                    YOUR GAME: shared by every platform
Content/
  Assets/                     your raw art, audio and fonts go here
  Builder/Builder.cs          rules that decide how each asset is built
  Content.csproj              the content builder program
  BuildContent.targets        runs the content builder during each build
Platforms/
  DesktopGL/                  one small project per platform
    HelloMonoGame.DesktopGL.csproj
    Program.cs                the entry point: creates Game1 and runs it
    app.manifest              Windows settings (DPI awareness and so on)
  DesktopVK/                  the same three files, for Vulkan
Resources/
  Identity.props              your game's name, ID and version
  Icon.ico, Icon.bmp          the window and executable icon
  macOS/                      files for packaging a macOS .app bundle
```

The key idea: **all of your game code lives in `Source/`**, and every platform project compiles that same folder. The platform projects themselves stay tiny. When you add a class, put it in `Source/` (in any subfolder you like) and every platform picks it up automatically.

### Program.cs

Each platform has a two-line entry point:

```csharp title="Platforms/DesktopGL/Program.cs"
using HelloMonoGame;

using var game = new Game1();
game.Run();
```

It creates your game and calls `Run`, which opens the window and starts the game loop. `Run` only returns when the game exits. The `using` makes sure the game's resources are released afterwards.

### The platform project file

Open `Platforms/DesktopGL/HelloMonoGame.DesktopGL.csproj` and you'll find a few lines worth knowing about:

```xml title="HelloMonoGame.DesktopGL.csproj (excerpt)"
<TargetFramework>net10.0</TargetFramework>
<MonoGamePlatform>DesktopGL</MonoGamePlatform>
...
<Compile Include="..\..\Source\**\*.cs" />
...
<PackageReference Include="MonoGame.Framework.DesktopGL" Version="3.8.6.1" />
...
<Import Project="..\..\Content\BuildContent.targets" />
```

- `MonoGamePlatform` tells the content builder which platform to build assets for.
- The `Compile` line pulls in everything under `Source/`.
- The `PackageReference` is MonoGame itself. DesktopVK references `MonoGame.Framework.Native` plus small runtime packages for each operating system instead.
- The `Import` runs the content builder before your code compiles.

To upgrade MonoGame later, change the version number on every MonoGame `PackageReference` (in the platform projects and in `Content/Content.csproj`). `Directory.Packages.props` defines a `MonoGameVersion` property, but the generated projects don't use it yet, so editing it alone changes nothing.

### Identity.props

`Resources/Identity.props` is the one place that names your game:

| Property | Meaning |
|---|---|
| `AssemblyName` | The executable's file name. |
| `ApplicationTitle` | The name players see (for example on the iOS home screen). |
| `ApplicationId` | A unique reverse-domain ID such as `com.yourname.hellomonogame`. Change it before publishing to any store. |
| `ApplicationVersion` | A build number that goes up with every store submission. |
| `ApplicationDisplayVersion` | The version string players see, such as `1.0`. |

### Content

`Content/` is where your art, sounds and fonts go: raw files in `Assets/`, and rules for building them in `Builder/Builder.cs`. The template's builder has no rules yet, so nothing is built. The [content pipeline chapter](content-pipeline.html) covers it in depth; you'll add your first image in [Drawing sprites](drawing-sprites.html).

## Reading Game1.cs

Open `Source/Game1.cs`. This class **is** your game. Here it is with comments explaining each part:

```csharp title="Source/Game1.cs (as generated, with comments added)"
using Microsoft.Xna.Framework;           // core types: Game, Vector2, Color, Rectangle...
using Microsoft.Xna.Framework.Graphics;  // drawing: SpriteBatch, Texture2D...
using Microsoft.Xna.Framework.Input;     // Keyboard, Mouse, GamePad...

namespace HelloMonoGame;

public class Game1 : Microsoft.Xna.Framework.Game   // your game inherits from Game
{
    private GraphicsDeviceManager _graphics;  // creates and configures the graphics device
    private SpriteBatch _spriteBatch;         // draws 2D images and text

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";    // where built assets are loaded from
        IsMouseVisible = true;                // show the OS mouse cursor over the window
    }

    protected override void Initialize()
    {
        // Runs once, after the graphics device exists but before LoadContent.
        base.Initialize();                     // this call triggers LoadContent
    }

    protected override void LoadContent()
    {
        // Runs once: load textures, sounds and fonts here.
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        // Runs every frame (60 times a second by default): game logic goes here.
#if !__IOS__
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();                            // quit on Esc or the gamepad's Back button
#endif
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // Runs every frame after Update: drawing goes here.
        GraphicsDevice.Clear(Color.CornflowerBlue);
        base.Draw(gameTime);
    }
}
```

A few details worth knowing now:

- **The four overrides** are called by MonoGame, never by you. `Initialize` and `LoadContent` run once at startup; `Update` and `Draw` then run in a loop until the game exits. The [game loop chapter](game-loop.html) explains the timing exactly.
- **`base.Initialize()` calls `LoadContent()`.** Code you put before it in `Initialize` runs before your content loads; code after it runs after.
- **`GameTime`** tells you how much time has passed. You'll use it in every `Update` to make movement independent of frame rate.
- **`GraphicsDevice`** is your connection to the graphics card. It isn't available in the constructor; use it from `Initialize` onwards.
- **`#if !__IOS__`** removes the exit code from iOS builds, because Apple doesn't allow apps to quit themselves.
- **The `_underscore` names** are private fields. That's just the template's naming style; C# doesn't require it.

## Make it yours

Time to change something. Replace the contents of `Source/Game1.cs` with this version, which opens a bigger window with a title and slowly cycles the background through every hue:

```csharp file="snippets/first-project/Game1.cs" region="Full" title="Source/Game1.cs" hl="11,16-17,24,42-44,51"
```

Run it again (`dotnet run --project Platforms/DesktopGL`) and you'll see the window fade through the rainbow, one full cycle every six seconds.

What changed:

- **Window size.** `PreferredBackBufferWidth` and `PreferredBackBufferHeight` set the size of the drawing area. Setting them in the constructor applies them when the window is created; later you'd also call `_graphics.ApplyChanges()`. The [window and graphics chapter](window-and-graphics.html) covers resolutions and fullscreen.
- **Window title.** `Window.Title` can be changed at any time, even every frame. `Initialize` is a tidy place for the starting title.
- **State.** `_hue` is a field: data that survives from one frame to the next. Games are mostly fields that `Update` changes and `Draw` reads.
- **Frame-rate independence.** `gameTime.ElapsedGameTime.TotalSeconds` is the time since the last update, about 0.0167 seconds at 60 frames per second. Multiplying a speed (60 degrees per second) by it gives the change for this frame. This pattern appears in almost every `Update` you'll write.
- **Colour from HSV.** `Color.FromHSV(hue, saturation, value)` takes a hue in degrees (0 to 360) and saturation and value from 0 to 1. It was added in MonoGame 3.8.5. The `% 360f` keeps the hue wrapping round.

> [!TIP]
> MonoGame's `Color` has more than 140 named colours, such as `Color.Tomato`, `Color.MediumSeaGreen` and `Color.Gold`. Type `Color.` in your editor to browse them, or build your own with `new Color(255, 99, 71)` (red, green, blue from 0 to 255).

## The classic templates

You'll find many tutorials, including a lot of good older ones, that use **single-project templates** such as `mgdesktopgl` and `mgwindowsdx`. Those templates still ship with MonoGame 3.8.6:

```bash
dotnet new mgdesktopgl -n OldStyleGame
```

They differ from the new template in a few ways:

| | `dotnet new monogame` (new) | `mgdesktopgl` and friends (classic) |
|---|---|---|
| Projects | Shared `Source/`, one project per platform | One project per platform, code included |
| .NET version | .NET 10 | .NET 9 |
| Content | `Content/Builder/Builder.cs`, built by the Content Builder | `Content/Content.mgcb`, edited with the MGCB Editor |
| Extra tools | None | `dotnet tool restore` installs `mgcb` and `mgcb-editor` |

Everything about the game code in this guide (`Game1`, `SpriteBatch`, input, audio and so on) is the same in both. Only the project layout and the content build differ, and the [content pipeline chapter](content-pipeline.html) covers both ways of building content.

MonoGame also ships **2D starter kits**: `mg2dstartkit` (a small complete game, used by MonoGame's official 2D tutorial) and `mgblank2dstartkit` (the same structure with no game), plus variants of both that use the older MGCB content tools. They're worth opening once you've finished this guide's first few parts, to see another way of organizing a project.

## Troubleshooting

| Symptom | Likely cause and fix |
|---|---|
| `Couldn't find a project to run` | You ran `dotnet run` in the solution folder. Add `--project Platforms/DesktopGL`. |
| Errors about the content builder or `project.assets.json` | Build the whole solution once with `dotnet build` in the solution folder, then run the platform again. |
| DesktopVK exits at once, or reports that it can't create a Vulkan instance or device | Your graphics driver doesn't support Vulkan, or its Vulkan driver isn't installed. Update or install the driver, or use DesktopGL. |
| A black or white window that never turns blue | Usually an outdated graphics driver. Update it and try the other back end. |
| macOS refuses to open the game | Run it from the terminal with `dotnet run` during development. Distributing games to other Macs needs signing; see [Publishing](publishing.html). |

## Exercises

1. Change the starting window size to 960×540 and the title to your own game's name.
2. Make the colour cycle twice as fast. Then make it cycle only while the <kbd>Space</kbd> key is held down (`Keyboard.GetState().IsKeyDown(Keys.Space)`).
3. Change the saturation passed to `Color.FromHSV` from 0.55 to 1.0, then to 0.2. What happens?
4. Add a `Console.WriteLine` in `Initialize`, `LoadContent`, `Update` and `Draw` and run the game from a terminal. In what order do the messages appear? Remove them afterwards; printing every frame slows the game down.
5. Open `Resources/Identity.props` and change `ApplicationId` to a reverse-domain name you own (or `com.yourname.hellomonogame`).
