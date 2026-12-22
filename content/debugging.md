---
title: Debugging
nav: Debugging
description: Finding and fixing bugs in a MonoGame game. Reading exceptions and stack traces, the debugger, drawing hitboxes and freezing frames, tuning values live with Dear ImGui, logging and assertions, automated tests with xUnit, hot reload, crash logs from players, frame debugging with RenderDoc, and a table of MonoGame's common error messages with their causes.
level: intermediate
---

Every game has bugs, and finding them is a skill like any other. Most of the time, it comes down to one question: what is the program *actually* doing, compared with what you think it does? This chapter covers the tools that answer it, from reading an error message to stepping through a frame on the graphics card.

## Reading an exception

When something goes wrong that the code can't handle, .NET throws an **exception**, and if nothing catches it, the game ends and prints it. This one came from a test where `Update` wrote past the end of an array (only the folder names are changed):

```text
System.IndexOutOfRangeException: Index was outside the bounds of the array.
   at PixelQuest.Game1.Update(GameTime gameTime) in /home/ada/PixelQuest/Source/Game1.cs:line 66
   at Microsoft.Xna.Framework.Game.DoUpdate(GameTime gameTime)
   at Microsoft.Xna.Framework.Game.Tick()
   at Microsoft.Xna.Framework.NativeGamePlatform.RunLoop()
   at Program.<Main>$(String[] args) in /home/ada/PixelQuest/Platforms/DesktopVK/Program.cs:line 11
```

- The first line is the exception's **type** and **message**: what went wrong.
- The rest is the **stack trace**: where. The top line is where it happened, and each line below called the one above it. Read from the top until you reach your own code: here, line 66 of `Game1.cs`, in `Update`.
- Some exceptions wrap another, the **inner exception**, which often has the more useful detail. A failed `Content.Load` says only `The content file was not found`, but its inner exception names the exact file it looked for, such as `Error loading "Content/Content/Fonts/Hud.xnb"`. The doubled `Content/` shows the mistake at once.

The [table at the end](#monogames-common-error-messages) lists the messages you're most likely to meet and what usually causes them.

## The debugger

A **debugger** pauses the running game at a line you choose and lets you look at every variable. Visual Studio, VS Code with the C# Dev Kit and Rider all have one, and all work with MonoGame projects; start the game with the debugger (F5 in Visual Studio and VS Code) instead of `dotnet run`.

- **Breakpoints** stop the game when it reaches a line. Click left of the line number, or press F9 on it. When the game stops, hover over a variable to see its value, or look in the Locals and Watch panels.
- **Stepping** runs one line at a time: F10 runs the line, F11 goes into the method it calls, Shift+F11 finishes the current method. F5 continues.
- **Conditional breakpoints** only stop when a condition is true, such as `enemy.Health < 0`. This matters in games, where `Update` runs 60 times a second and an ordinary breakpoint stops every frame. Right-click the breakpoint to add a condition.
- **Logpoints**, called tracepoints in Visual Studio, print a message instead of stopping, without changing the code.
- **Stopping on exceptions:** by default, the debugger stops where an exception isn't caught, with the line highlighted. You can also make it stop wherever an exception is thrown, even if it's caught later, in Visual Studio's Exception Settings or VS Code's Breakpoints panel.

Two things are different about debugging a game:

- **Time jumps after a pause.** While the game sits at a breakpoint, real time passes. MonoGame catches up on at most half a second: in my test with a variable time step, the first frame after a 2-second pause had an `ElapsedGameTime` of exactly 500 ms. Fast objects can jump through walls in that frame. The [game loop](game-loop.html#when-the-game-cant-keep-up) chapter explains this limit.
- **Debug in a window.** A fullscreen game that stops at a breakpoint can stay in front of the debugger, which makes it hard to reach.

## Seeing inside the game

Many game bugs are about positions and shapes: a hitbox in the wrong place, an enemy aiming at the wrong point. Drawing them is faster than reading numbers in a debugger. This class collects shapes from anywhere in the game and draws them on top. The `DrawRectangle` and `DrawLine` methods come from MonoGame.Extended ([how to add a library](first-project.html#adding-a-library)):

```csharp file="snippets/debugging/DebugView.cs" region="DebugView" title="DebugView.cs"
```

Any code can add to it while it updates. This shows a player's hitbox and velocity:

```csharp file="snippets/debugging/DebugGame.cs" region="DebugUse"
```

Draw it after the game and before the HUD, with the same camera:

```csharp file="snippets/debugging/DebugGame.cs" region="DebugDraw"
```

Things worth drawing: hitboxes and the tiles they touch, velocities as lines, the objects that a [collision world](collision.html#many-objects-spatial-hashing) finds near the player, the camera's dead zone, an enemy's target and line of sight. If your game uses Aether.Physics2D, it comes with a [debug view of its own](physics.html#seeing-what-the-engine-sees).

### Freezing and stepping frames

A bug that happens in a fraction of a second is easier to see one frame at a time. These keys freeze the game and step it forward. `UpdateGame` is the method that you move your game's own update code to. The keys are read with [Apos.Input](input.html#a-reusable-input-helper), which needs `InputHelper.Setup(this);` in `LoadContent`:

```csharp file="snippets/debugging/DebugGame.cs" region="FrameStep"
```

The shapes are cleared just before the game updates, not after they're drawn. That way they stay on the screen while the game is frozen, which is when you need them most.

It helps to use the same debug keys in all your games. Here, F1 is the debug view, F2 freezes and F4 steps. F3 is for the [statistics overlay](performance.html#a-statistics-overlay) from the Performance chapter, and F5 for the panel in the next section.

## Changing values while the game runs

How high should the hero jump? You could change a number, start the game, try it out, and do that twenty times. Sliders are much faster. [Dear ImGui](https://github.com/ocornut/imgui) is the library that most game developers use for such tools, and [ImGui.NET](https://github.com/ImGuiNET/ImGui.NET) makes it available in C#.

<figure class="fig"><img src="img/debugging-tuning.png" alt="A pixel-art level with a hero in the middle of a jump. Green outlines show the hitboxes of the hero and a slime, and a yellow line shows the hero's velocity. On top of the game is a dark panel called Tuning, with sliders for run speed, jump speed and coyote time, a checkbox for slow motion, and a button that says Back to the start." width="1200" height="540" loading="lazy"><figcaption>This chapter's debug view and tuning panel, drawn over a level.</figcaption></figure>

It takes three steps to set up:

1. Add the package `ImGui.NET`.
2. Copy two files into your `Source` folder: [ImGuiRenderer.cs](https://github.com/ImGuiNET/ImGui.NET/blob/6c558f4a3b61ccede36be59663cac73a3c55e3eb/src/ImGui.NET.SampleProgram.XNA/ImGuiRenderer.cs) and [DrawVertDeclaration.cs](https://github.com/ImGuiNET/ImGui.NET/blob/6c558f4a3b61ccede36be59663cac73a3c55e3eb/src/ImGui.NET.SampleProgram.XNA/DrawVertDeclaration.cs). They're part of ImGui.NET's own example, and draw its panels with MonoGame.
3. Allow **unsafe code** in your projects. It sounds worse than it is: those files use pointers to hand over their data quickly, and C# only accepts that if you ask for it.

```xml title="Platforms/Directory.Build.props" hl="2-4"
<Project>
  <PropertyGroup>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="ImGui.NET" Version="{{lib:ImGui.NET}}" />
  </ItemGroup>
</Project>
```

Then create the renderer when the game starts:

```csharp file="snippets/debugging/TuningGame.cs" region="TuningUsings" title="Game1.cs"
```

```csharp file="snippets/debugging/TuningGame.cs" region="TuningSetup" title=""
```

And this is the whole panel:

```csharp file="snippets/debugging/TuningGame.cs" region="TuningPanel" title=""
```

There are no slider objects to create or keep. In every frame, your code says which controls exist, and each call draws one of them and reacts to the mouse at the same time. That's called an **immediate-mode** interface. `ref` lets the slider change the field directly, so the very next jump uses the new number.

A key opens and closes the panel. Put it behind `#if DEBUG` if your players shouldn't find it:

```csharp file="snippets/debugging/TuningGame.cs" region="TuningKey" title=""
```

A click on a slider shouldn't fire the hero's gun as well, so ask Dear ImGui whether it's using the mouse:

```csharp file="snippets/debugging/TuningGame.cs" region="TuningMouse" title=""
```

`WantCaptureKeyboard` tells you the same about the keyboard, while someone types into a text box. Both are only updated in `BeforeLayout`, which is why `DrawTuning` has to run in every frame, even when the panel is closed. In my test, it took about 0.15 milliseconds.

A few more things to know:

- The sliders change the values in memory only. When you like what you feel, copy the numbers into your code, or save the `MoveSettings` with the [Saving](saving.html) chapter's `JsonFile`.
- The panel remembers where you moved it, in a file called `imgui.ini` in the folder the game runs in. Add that name to your `.gitignore`.
- If the text is too small on your screen, `ImGui.GetIO().FontGlobalScale = 2f;` makes everything twice as big.
- `ImGui.ShowDemoWindow()` opens a window with every kind of control there is: colour pickers, lists, graphs, tables and more.

## Logging

Printing what the game does is the oldest debugging technique, and still one of the best for bugs that build up over many frames.

- `Console.WriteLine` writes to the terminal that started the game, such as the one running `dotnet run`.
- `Debug.WriteLine` writes to the debugger's output, such as Visual Studio's Output window or VS Code's Debug Console. In my test, started from a terminal without a debugger, it printed nothing; on Linux and macOS, setting the environment variable `DOTNET_DebugWriteToStdErr=1` sends it to the terminal too.
- A game started by double-clicking has no terminal at all. For anything a player may need to send you, write a file, as in [crash logs](#crash-logs-from-players) below.

Messages for your own debugging shouldn't slow the finished game. A method marked with `[Conditional("DEBUG")]` disappears from Release builds, calls and all:

```csharp file="snippets/debugging/DebugGame.cs" region="Conditional"
```

### Assertions

`Debug.Assert(condition, message)` checks something that must always be true, such as `Debug.Assert(lives >= 0, "Lives can't be negative.")`. With a debugger, a failed assertion stops at that line. Without one, my test ended the program at once:

```text
Process terminated.
Assertion failed.
Lives can't be negative.
   at Program.<Main>$(String[] args) in /home/ada/Test/Program.cs:line 12
```

Like `[Conditional("DEBUG")]` methods, assertions are removed from Release builds, so they cost nothing in the finished game. Use them for "this can't happen" checks; use ordinary `if` statements for things that can legitimately happen, such as a missing save file.

## Tests that play for you {#automated-tests}

Does jumping still work three frames after the hero has run off a ledge? That's hard to try by hand, and you'd have to try it again after every change. A **test** is a small program that checks it for you, in exactly the same way each time. [xUnit](https://xunit.net/) is one of the most widely used test libraries for C#, and .NET has a template for it.

Run this in the folder with the `.sln` file:

```bash
dotnet new xunit -o Tests
dotnet sln add Tests
dotnet add Tests package MonoGame.Framework.DesktopGL --version 3.8.6.1
```

Then open `Tests/Tests.csproj` and add the game's code below the first line. Delete the line with `<Nullable>`, or you'll get warnings about that code:

```xml title="Tests/Tests.csproj" hl="2-5"
<Project Sdk="Microsoft.NET.Sdk">
  <Import Project="../Platforms/Directory.Build.props" />
  <ItemGroup>
    <Compile Include="../Source/**/*.cs" />
  </ItemGroup>
```

The `Import` line gives the tests the same libraries as the game. Leave it out if you don't have that file. Now you can replace `UnitTest1.cs` with tests of your own. This one runs the controller from the [Game feel](game-feel.html#responsive-controls) chapter, without a window:

```csharp file="snippets/debugging-tests/JumpTests.cs" region="JumpTests" title="Tests/JumpTests.cs"
```

A `[Theory]` runs once for each `[InlineData]` line, with those values. `dotnet test Tests` runs everything, which took two seconds in my case, most of it for starting up. When I lowered the coyote time to 0.03 seconds, the test noticed:

```text
Failed Tests.JumpTests.JumpAfterALedge(framesLate: 3, jumps: True) [5 ms]
Error Message:
 Assert.Equal() Failure: Values differ
Expected: True
Actual:   False
```

This was easy to write because the controller gets its input as parameters, and never touches the screen or the keyboard. It's one more reason to keep the rules of your game apart from the drawing.

Code that reads the keyboard itself can be tested too, if it uses Apos.Input. `SimulatedInput` pretends that a key is down. Here it checks the `Controls` class from the [Input](input.html#actions-not-keys) chapter:

```csharp file="snippets/debugging-tests/JumpTests.cs" region="InputTests" title="Tests/InputTests.cs"
```

> [!NOTE]
> xUnit runs different test classes at the same time, but there's only one `InputHelper` for the whole program. Keep all the tests that use it in one class, so that they run one after another.

You don't need a test for everything. Write them for what breaks easily and isn't noticed quickly: loading old saves, rules for damage and scores, jumps at the last moment. Whether the game is fun, you can only find out by playing.

## Hot reload

**Hot reload** applies changes to the code while the game keeps running. It works with MonoGame games:

```bash
dotnet watch --project Platforms/DesktopVK
```

In my test, I changed the value a method returned while the game ran. `dotnet watch` reported `C# and Razor changes applied in 577ms`, and the running game used the new value from the next frame on, without restarting. Visual Studio and Rider also offer hot reload while debugging.

Hot reload is great for tuning: speeds, jump heights, colours, enemy behaviour. Its limits:

- Code that has already run doesn't run again. A change to the constructor, `Initialize` or `LoadContent` only takes effect after a restart.
- Some changes can't be applied to a running program, such as changing a class's base class. `dotnet watch` then offers to restart the game.
- Content files aren't reloaded.

So keep values you want to tune in code that runs every frame, such as a method or property, rather than copying them into fields when the game starts.

## Crash logs from players

When the game crashes on a player's computer, there's no debugger and usually no terminal. A crash log gives you the same information as the exception printed above:

```csharp file="snippets/debugging/CrashLog.cs" region="CrashLog" title="CrashLog.cs"
```

```csharp file="snippets/debugging/Program.cs" region="Program" title="Program.cs"
```

The game still ends after a crash, as before; the log is written first. My test crash produced this file:

```text
Time: 2026-12-21 17:47:28
System: Fedora Linux 45 (Workstation Edition)
.NET: 10.0.16
MonoGame: 3.8.6.1

System.IndexOutOfRangeException: Index was outside the bounds of the array.
   at PixelQuest.Game1.Update(GameTime gameTime) in /home/ada/PixelQuest/Source/Game1.cs:line 66
   at Microsoft.Xna.Framework.Game.DoUpdate(GameTime gameTime)
   ...
```

The file names and line numbers in the stack trace come from the `.pdb` file that the build puts next to the game's `.dll`. Ship it with the game, and crash logs from players point at the exact line.

`LocalApplicationData` is a different folder on each system; the [Saving](saving.html#where-save-files-go) chapter lists them. Tell players where to find the logs, or show the path in the game's settings screen.

## Graphics debugging with RenderDoc

When the picture is wrong but the code looks right, a **frame debugger** shows what the graphics card actually received. [RenderDoc](https://renderdoc.org/) is free and runs on Windows and Linux. It records one frame of the game and lists every draw call, with the textures, render targets, shaders, states and vertices each one used.

RenderDoc supports Vulkan, Direct3D 11 and 12, and OpenGL from version 3.2 with a core profile. MonoGame's DesktopGL asks for an OpenGL 2.1 context without a core profile, which RenderDoc can't record. Use the DesktopVK or WindowsDX project for frame debugging. Since the game code is the same, most bugs show up in every back end.

1. In RenderDoc, open Launch Application. Choose the game's executable from its build folder, such as `Platforms/DesktopVK/bin/Debug/net10.0/`, and set the working directory to that folder, so the game finds its `Content`.
2. Launch it, get to the moment you want to look at, and press F12 or Print Screen to capture a frame.
3. Open the capture. The Event Browser lists every draw call. Select one to see its textures and output in the Texture Viewer, and its states in the Pipeline State view.

Questions RenderDoc answers quickly: is this sprite drawn at all? Is it drawn but hidden behind something, or outside the screen? Which texture and render target did it use? How many draw calls does a frame really take?

### Nothing on the screen?

Before reaching for tools, check the usual suspects:

- Is there a `Begin` and `End` around the drawing, and does `Draw` actually run? A breakpoint or a log line answers that.
- Is the position on the screen? Print it, or draw it with the debug view. A camera matrix can move everything off the screen.
- Is the colour fully transparent? `Color.White * 0f`, or a fade value stuck at zero, draws nothing.
- Is a [render target](render-targets.html) still set? Drawing goes into it until `SetRenderTarget(null)`.
- Is something drawn on top? `Clear` after drawing, or a full-screen background drawn last, hides everything before it.
- In 3D: is the camera looking at the object, is it inside the near and far planes, and is it facing the camera? See [3D basics](3d-basics.html).

## MonoGame's common error messages

All of these were produced in tests with MonoGame 3.8.6.

| Message | Usual cause | Fix |
|---|---|---|
| `NullReferenceException: Object reference not set to an instance of an object.` | Something was never created or loaded, such as a texture used before `LoadContent` ran | The stack trace's top line shows which line; check which variable on it is `null`. |
| `ArgumentNullException: The GraphicsDevice must not be null when creating new resources. (Parameter 'graphicsDevice')` | A texture, `SpriteBatch` or render target created in the game's constructor, before the graphics device exists | Create them in `LoadContent`. |
| `ArgumentNullException: Value cannot be null. (Parameter 'texture')` | Drawing a texture that hasn't been loaded | Load it in `LoadContent`, and check the field you load into is the one you draw. |
| `InvalidOperationException: Begin cannot be called again until End has been successfully called.` | A second `Begin` before `End`, often from a method that draws with its own `Begin` | Pair every `Begin` with an `End`. |
| `InvalidOperationException: Draw was called, but Begin has not yet been called.` | Drawing outside `Begin`/`End`. `DrawString` and `End` have matching messages | Move the call between `Begin` and `End`. |
| `ContentLoadException: The content file was not found.` | A wrong name: the inner exception shows the path tried | No extension and no `Content/` at the start; exact capitals; check the file was built. See [the content pipeline](content-pipeline.html). |
| `InvalidCastException: Unable to cast object of type 'Microsoft.Xna.Framework.Graphics.SpriteFont' to type 'Microsoft.Xna.Framework.Graphics.Texture2D'.` | `Content.Load<T>` with the wrong type for that file | Use the type the processor makes. |
| `ContentLoadException: Could not find ContentTypeReader Type.` | A custom type's reader name doesn't match | See [Content extensions](content-extensions.html#when-the-reader-cant-be-found). |
| `ArgumentException: Text contains characters that cannot be resolved by this SpriteFont.` | Drawing or measuring a character that isn't in the font | Add it to the font, or set a default character. See [Text](text.html#characters-the-font-doesnt-have). |
| `ArgumentException: elementCount is not the right size, elementCount * sizeof(T) is 40, but data size is 64.` | `SetData` with an array that doesn't match the texture's size | Use an array of `width * height` elements. |
| `ArgumentOutOfRangeException: Texture width must be greater than zero (Parameter 'width')` | A texture or render target of size zero, for example computed from a size that wasn't set yet | Check the size before creating it. |
| `InvalidOperationException: Collection was modified; enumeration operation may not execute.` | Adding to or removing from a list inside a `foreach` over it | See [Architecture](architecture.html). |
| `KeyNotFoundException: The given key 'Run' was not present in the dictionary.` | Asking for a name that doesn't exist, such as an animation called `run`. Capitals matter | Copy the name exactly, or keep names in constants. |
| `IndexOutOfRangeException: Index was outside the bounds of the array.` | An index past the end, such as a tile position outside the map | Check the bounds before using the index. |
| `InvalidOperationException: An error occurred while preparing to draw...` | 3D vertices without the data the effect needs, such as normals for lighting | See [3D basics](3d-basics.html). |
| `MGFXC0001: MGFXC effect compiler requires a valid Wine installation...` | Building shaders for DesktopGL on macOS or Linux | Install Wine, as in [Setup](setup.html), or use DesktopVK. |
| `Process terminated. Assertion failed.` | A `Debug.Assert` that failed | The message and stack trace show which one. |

One trap that produces no error at all: names in `Content.Load` are case-sensitive on Linux, but the content manager's cache isn't. In my test, `Content.Load<SpriteFont>("Fonts/hud")` failed on Linux, but worked when the same font had already been loaded as `"Fonts/Hud"`, because it was returned from the cache. Such a mistake can hide until the loading order changes, so copy names exactly.

## Common mistakes

| Mistake | Better |
|---|---|
| Changing code at random until the bug goes away | Find out what actually happens first, with the debugger, a log line or the debug view. |
| Catching exceptions and ignoring them, `catch { }` | Let the exception happen, or log it: an ignored error becomes a mysterious bug later. |
| Testing only Debug builds | Test the Release build before publishing; timing and optimizations differ. |
| Breakpoints in `Update` that stop every frame | Add a condition, or use a logpoint. |
| Leaving debug keys in the finished game | Put them behind `#if DEBUG`, or a setting players can't change by accident. |
| Passing a property to a slider, which gives the error `CS0206` | `ref` needs a field or a local variable. |
| Testing the same thing by hand after every change | Write a [test](#automated-tests) for it. |

## Exercises

1. Make a deliberate `NullReferenceException` by drawing a texture before it's loaded. Read the stack trace and find the line from it alone.
2. Add `DebugView` to a game with collisions, and draw every hitbox in a colour that shows whether it's touching something.
3. Add the freeze and step keys, and use them to watch a collision frame by frame.
4. Add the tuning panel, and find the run speed and jump speed you like best. Then add a slider for the time scale from [Game feel](game-feel.html#hitstop-and-slow-motion).
5. Start your game with `dotnet watch`, and change how an enemy moves while the game is running.
6. Write a test for jump buffering: a jump pressed 3 frames before landing works, and one pressed 8 frames before doesn't.
7. Add the crash log to your game. Make it crash on purpose with a key, and find the log file.
8. If you're on Windows or Linux, capture a frame with RenderDoc and find the draw call for your player sprite.
