---
title: Publishing
nav: Publishing
description: Getting a finished game to players on Windows, macOS and Linux. Self-contained publishing, a tested packaging script and the community's packaging tools, Mac application bundles and their traps, Native AOT, icons and names, the warnings players see for unsigned games, itch.io with butler, Steam with achievements, and a release checklist.
level: intermediate
---

A game on your computer runs because your computer has the .NET SDK, the right drivers and a `bin` folder full of build output. A game for players has to run on a computer that has none of that. This chapter turns a project into archives that players download, unpack and play, and covers the stores that sell them.

Everything here was tested by publishing the [Brick Breaker](project-brick-breaker.html) project with MonoGame 3.8.6.1 and .NET 10. I worked on Linux, so the Windows and Mac builds were checked by inspecting the files rather than by running them.

## Self-contained publishing

`dotnet publish` makes a folder with everything the game needs to run. MonoGame recommends **self-contained** publishing, which includes the .NET runtime itself, so players don't need to install anything:

```bash
dotnet publish Platforms/DesktopGL -c Release -r win-x64 --self-contained -p:PublishReadyToRun=false -p:TieredCompilation=false
```

- `-c Release` builds with optimizations, without debug-only code.
- `-r win-x64` is the **runtime identifier**: which operating system and processor the build is for.
- `--self-contained` includes the .NET runtime.
- The last two settings are already in the template's project files; MonoGame's documentation repeats them on the command line to be safe. The [Performance](performance.html#build-settings) chapter explains them.

| Runtime identifier | For |
|---|---|
| `win-x64` | Windows on Intel and AMD processors: almost every Windows PC |
| `win-arm64` | Windows on ARM processors |
| `linux-x64` | Linux on Intel and AMD processors, including the Steam Deck |
| `linux-arm64` | Linux on ARM processors |
| `osx-arm64` | Macs with Apple Silicon (M1 and later) |
| `osx-x64` | Older Macs with Intel processors |

Run `dotnet build` once before you publish for the first time. Otherwise, the content project's packages are missing, and publishing stops with `NETSDK1004`.

You can publish for every system from any system: I published all four main targets from Linux, in about 10 seconds each. The ARM targets for Windows and Linux published too, with ARM versions of MonoGame's native libraries.

The result lands in `Platforms/DesktopGL/bin/Release/net10.0/<runtime identifier>/publish/`. For Brick Breaker, each publish folder held 218 files and 84 to 93 MB: the game, MonoGame, the other libraries, the .NET runtime, the native SDL and OpenAL libraries, and the `Content` folder. Packed into archives, they were 35 to 37 MB.

Test the publish folder, not just `dotnet run`: start the game from the folder, and from somewhere else too. I started the Linux build from the root folder of the drive, as a file manager might, and it found its content, because MonoGame looks for `Content` next to the game's files, not in the current folder.

> [!NOTE]
> Linux and macOS only run files that have permission to run, the **executable bit**. Publishing on Linux or macOS sets it, and `.tar.gz` archives keep it. Windows has no such permission, so Linux and Mac builds published there are missing it, and so are `.zip` files made on Windows. Make your Linux and Mac packages on Linux or macOS, or in WSL on Windows.

### Native AOT

**Native AOT** compiles the whole game to native machine code ahead of time, instead of shipping the .NET runtime to compile it while the game runs. The game starts faster, and the files are much smaller. Brick Breaker's Linux build was a 6 MB executable, plus SDL, OpenAL and the content, about 11 MB in all instead of 87. Neon Swarm, with more libraries, was 36 MB instead of 96. Commercial games do this too: *Boo! Greedy Kid* is published this way for all three systems, and [its source code is public](projects-to-explore.html#games-with-source-code).

Set it in the platform project file, not on the command line:

```xml
<PropertyGroup>
  <PublishAot>true</PublishAot>
</PropertyGroup>
```

When I passed `-p:PublishAot=true` to `dotnet publish` instead, the setting also reached the Content Builder project, which then couldn't run, and the build failed with `exited with code 127`. Other things to know:

- Native AOT can't build for a different operating system, so building for all three needs Windows, macOS and Linux, or virtual machines or a build service with them. It also needs a native toolchain: `clang` and zlib's development files on Linux, Xcode's command-line tools on macOS, and Visual Studio's C++ tools on Windows.
- It also writes a large `.dbg` file of debugging symbols (12 MB for Brick Breaker). Keep it to read crash logs, but don't ship it.
- Code that relies on runtime reflection can break: `XmlSerializer`, loading assemblies while the game runs, and code generated at run time. JSON with [source generation](saving.html#json-with-source-generation) works.
- [Custom content readers](content-extensions.html#when-the-reader-cant-be-found) may need registering with `ContentTypeReaderManager.AddTypeCreator`.
- MonoGame's documentation says WindowsDX doesn't support Native AOT or trimming, because it uses Windows Forms.

#### Libraries under Native AOT {#aot-libraries}

The compiler leaves out everything that it can't see being used. That's why the files are so small, and it's also what breaks libraries that look for their own parts by name. While publishing, it warns about them: `IL2104: Assembly 'MonoGame.Extended' produced trim warnings`. Such a library can still work, but test everything it does in your game. I published all three of this guide's games this way, and each of them needed a small change:

**MonoGame.Extended's tweens.** Brick Breaker started, and crashed when the first tween began, with `MissingMethodException: No parameterless constructor defined for type 'MonoGame.Extended.Tweening.LinearTween…'`. One attribute on the game's constructor fixed it. Add a line for each type that you tween, such as `LinearTween<Vector2>` or `ColorTween`:

```csharp file="snippets/publishing/Aot.cs" region="Tweens" title="Game1.cs"
```

**KernSmith, which makes [Gum](ui.html)'s fonts.** Neon Swarm ran, but all of its menus used Gum's built-in font, and the console said `Rasterizer backend 'FreeType' is not registered`. The part that draws the letters was missing. This keeps it, in the platform project file:

```xml
<ItemGroup>
  <TrimmerRootAssembly Include="KernSmith.Rasterizers.FreeType" />
</ItemGroup>
```

**Tiled maps and Aseprite files.** Little Blue Hood stopped while loading, with `Could not find ContentTypeReader Type` and the name `MonoGame.Extended.Tilemaps.Content.TilemapReader`. A built `.xnb` file only contains the *name* of the class that can read it, so the compiler doesn't notice that the game needs that class. Keep both libraries whole:

```xml
<ItemGroup>
  <TrimmerRootAssembly Include="MonoGame.Extended" />
  <TrimmerRootAssembly Include="MonoGame.Aseprite" />
</ItemGroup>
```

That made the executable 4 MB bigger, 35 instead of 31. (Little Blue Hood also needs the KernSmith line from above.)

With these changes, the games ran as they do without Native AOT. Particles, collisions, screens, input and FontStashSharp's text needed nothing.

Consoles require AOT compilation, so a game that works with Native AOT is well prepared for [console ports](mobile-console-web.html).

### Options to avoid

- **`PublishSingleFile`** packs the game into one executable file that unpacks itself when it starts. MonoGame's documentation advises against it: large games start much more slowly, and it can fail where the game isn't allowed to unpack files.
- **ReadyToRun** (`PublishReadyToRun`) precompiles code that is later recompiled during play, which MonoGame's documentation says causes small stutters. The templates turn it off.

## A packaging script

This script publishes the game for Windows, Linux and both kinds of Mac, and packs each one into an archive. Save it as `package.sh` in the folder with the `.sln` file, and run it with `bash package.sh` on Linux or macOS. These are its parts:

```bash file="snippets/publishing/package.sh" region="Settings" title="package.sh"
```

```bash file="snippets/publishing/package.sh" region="Publish"
```

```bash file="snippets/publishing/package.sh" region="Windows"
```

```bash file="snippets/publishing/package.sh" region="Linux"
```

```bash file="snippets/publishing/package.sh" region="Mac"
```

For Brick Breaker, it made these files in `dist`:

| Archive | Size |
|---|---|
| `Brick Breaker 1.0 Windows.zip` | 37 MB |
| `Brick Breaker 1.0 Linux.tar.gz` | 37 MB |
| `Brick Breaker 1.0 macOS Apple Silicon.tar.gz` | 35 MB |
| `Brick Breaker 1.0 macOS Intel.tar.gz` | 37 MB |

Each archive contains a single folder or application, so unpacking it doesn't scatter files. The folders `dist/windows`, `dist/linux`, `dist/mac-arm64` and `dist/mac-x64` contain the same builds unpacked, ready for [butler](#itch-io).

On Windows, you can publish the Windows build with the same `dotnet publish` command and make the `.zip` with PowerShell's `Compress-Archive`.

### Tools that do this for you {#packaging-tools}

MonoGame's [official tutorial](https://docs.monogame.net/articles/tutorials/building_2d_games/25_packaging_game/) recommends two community tools for packaging. Both run on Windows, macOS and Linux, and install with one command. I didn't run them for this guide, so this is what their documentation says:

| | [GameBundle](https://github.com/Ellpeck/GameBundle) | [MonoPack](https://github.com/shyfox-studio/monopack) |
|---|---|---|
| Install | `dotnet tool install --global GameBundle` | `dotnet tool install MonoPack` |
| Windows, Linux and both kinds of Mac at once | `gamebundle -wlmM --mg` (`-m` is for Intel, `-M` for Apple Silicon) | `monopack -rids win-x64,linux-x64,osx-x64,osx-arm64` |
| Archives | With `-z` | Always |
| Mac application | With `-b` | Always. It needs an `Info.plist` and an `Icon.icns` file. |
| Its speciality | Moves most libraries into a `Lib` folder, so that players see a tidy game folder | One application for both kinds of Mac, with `--macos-universal` |

Run them in the folder of the platform project, or name the project with `-s` (GameBundle) or `-p` (MonoPack). GameBundle's `--mg` option is made for DesktopGL: it leaves MonoGame's native libraries where the game can find them. MonoPack also wants to know the name of your game's program with `-e`, because the template's project files are called something else, such as `BrickBreaker.DesktopGL.csproj`.

Whichever way you choose, unpack the result and start it before you upload it.

## Mac application bundles

On a Mac, a game is an **application bundle**: a folder whose name ends in `.app`, which Finder shows as a single icon. The script builds this layout:

```text
Brick Breaker.app/
  Contents/
    Info.plist          the bundle's name, identifier, version and icon
    MacOS/              everything from the publish folder except Content
      Brick Breaker
      ...
    Resources/
      Content/          the game's content
      Icon.icns         the icon
```

- The project template keeps `Info.plist` in `Resources/macOS/`. When you publish for macOS, it fills in the name, identifier and version from `Resources/Identity.props` and writes the result into the publish folder, from where the script moves it into `Contents`.
- **`Content` must move to `Contents/Resources`.** Inside a bundle, MonoGame looks for content in `Contents/Resources` first, and uses that folder whenever it exists. If the icon is in `Resources` but `Content` stays next to the executable, the game won't find its content.
- The template's `Resources/macOS/Icon.icns` is the bundle's icon; `Info.plist` refers to it as `Icon.icns`.

### Apple Silicon and Intel

The script makes a separate application for each kind of Mac. MonoGame's documentation instead makes one **universal** application: it combines the two executables into one with Apple's `lipo` tool and copies everything else from the Intel build. When I published Brick Breaker for both kinds of Mac, only MonoGame's SDL and OpenAL libraries contained both architectures. The .NET runtime's own libraries, such as `libhostfxr.dylib` and `libcoreclr.dylib`, were built for one architecture each, and 172 of the framework's `.dll` files differed between the two builds. A program running natively on Apple Silicon can't load libraries built only for Intel, so combining only the executable isn't enough.

Separate builds are simple and reliable: name them clearly, and players download the one for their Mac (Apple menu, About This Mac shows the chip). Apple has said that macOS 26 is the last version for Intel Macs, so for a new game, an Apple Silicon build alone may be enough. If you want a single universal application, [MonoPack](#packaging-tools) can make one. According to its documentation, it combines the files with `lipo` on a Mac. On Windows and Linux, it puts both builds into the application, with a script that starts the right one.

### Signing and Gatekeeper

Macs check applications downloaded from the internet before running them, with **Gatekeeper**:

- Apple Silicon Macs only run code that has a signature, even an "ad-hoc" one that doesn't identify anyone. The .NET SDK gave the executable an ad-hoc signature even though I published from Linux, and the .NET and MonoGame libraries were signed too.
- That isn't enough for Gatekeeper. An application that isn't signed with an Apple Developer ID and **notarized** by Apple is blocked the first time it's opened. Players can allow it in System Settings, under Privacy & Security, with Open Anyway.
- To avoid the warning, join the paid Apple Developer Program, sign the application with a Developer ID certificate using `codesign`, and send it to Apple's notary service with `xcrun notarytool`. Both need a Mac.

## Windows notes

- The template builds a Windows application (`WinExe`), so no console window opens next to the game.
- **SmartScreen:** Windows warns about downloaded programs that aren't signed and aren't yet widely downloaded, with a "Windows protected your PC" message. Players can continue with More info, then Run anyway. A code signing certificate from a certificate authority makes the warning go away over time.
- MonoGame's documentation says that players of **WindowsDX** builds need the DirectX June 2010 runtime installed for audio and gamepads. DesktopGL and DesktopVK don't.

## Icons and names

Everything that names the game is in `Resources/Identity.props` (see [Your first project](first-project.html#identity-props)):

| Setting | Used for |
|---|---|
| `AssemblyName` | The executable's file name, such as `Brick Breaker.exe`. |
| `ApplicationId` | The identifier in `Info.plist`, and on mobile the package name. The template's `com.companyname...` must be changed before you publish. |
| `ApplicationDisplayVersion` | The version players see, such as `1.0`. |
| `ApplicationVersion` | A build number that goes up with every release. |

The icons are in `Resources/` too:

- `Icon.ico` becomes the Windows executable's icon in File Explorer.
- The platform projects also embed an icon that MonoGame shows in the window's title bar and taskbar: `Icon.bmp` for DesktopGL and `Icon.ico` for DesktopVK.
- `macOS/Icon.icns` is the Mac application's icon.

Replace all of them with your game's icon, at the same sizes.

## itch.io

[itch.io](https://itch.io/) is the easiest place to publish a game: create a project page, set the price, including free or "pay what you want", and upload the archives from the dashboard.

For updates, itch.io's command-line tool **butler** is better. It uploads a folder, and on later uploads only the parts that changed, which saves a lot of time when you publish often. After installing it and running `butler login` once, push each build from the script's folders:

```bash
butler push "dist/windows" yourname/brick-breaker:windows --userversion 1.0
butler push "dist/linux" yourname/brick-breaker:linux --userversion 1.0
butler push "dist/mac-arm64" yourname/brick-breaker:mac-arm64 --userversion 1.0
butler push "dist/mac-x64" yourname/brick-breaker:mac-x64 --userversion 1.0
```

- `yourname/brick-breaker` is your itch.io user name and the game's address, in lower case.
- The part after the colon is the **channel**. Its name sets the platform shown on the page: names containing `win` or `windows`, `linux`, `mac` or `osx`, or `android` are marked as those platforms. You can change that on the game's Edit page.
- `--userversion` sets the version players see. Without it, butler numbers the builds itself.
- butler's documentation says Mac builds should be application bundles, as here.
- `--dry-run` lists what would be uploaded without uploading it.

Players can download the archives from the page, or install and update the game with the itch.io app.

If you offer the game on your own website instead, nobody updates it for your players. [Velopack](https://velopack.io/) is a popular library for that: it makes installers, and lets the game look for a new version, download it and restart.

## Steam

Selling on Steam goes through **Steam Direct**, on [Steamworks](https://partner.steamgames.com/steamdirect):

- **The fee** is US$100 for each game. It isn't refundable, and it's paid back to you once the game has earned US$1,000 on Steam.
- **Paperwork:** you sign Valve's agreements, and give bank and tax information and proof of identity. Valve says the identity checks take between 15 and 30 days.
- **Timing:** for your first games, at least 21 days must pass between paying the fee and releasing, and the game's "coming soon" page must be public for at least two weeks. Valve reviews the store page and the build, which takes 1 to 5 days.

Builds are uploaded with Valve's tools, with a **depot** for each operating system. You upload the same publish folders as above.

### Achievements and other Steam features

To use Steam's features, such as achievements, cloud saves, friends and the overlay, a game calls the **Steamworks API**. Two C# libraries wrap it:

- **[Steamworks.NET](https://github.com/rlabrecque/Steamworks.NET)** stays close to Valve's C++ API, so Valve's documentation applies to it directly. For MonoGame, add the package `Steamworks.NET.AnyCPU`. It brings Steam's own native libraries for Windows, Linux and macOS with it.
- **[Facepunch.Steamworks](https://github.com/Facepunch/Facepunch.Steamworks)** feels more like C#. Its package on NuGet is from 2020, but there are newer versions on its GitHub page.

This is all it takes for achievements, with Steamworks.NET:

```csharp file="snippets/publishing/Steam.cs" region="Steam" title="Steam.cs"
```

Call `Steam.Start()` in `Program.cs` before you create the game, `Steam.Update()` in every `Update`, and `Steam.Stop()` after `game.Run()`. Then `Steam.Unlock("FIRST_WIN")` gives the player the achievement that has this name on the Steamworks website.

- While you develop, Steam doesn't know which game it's talking to. Put a text file called `steam_appid.txt` next to the game's program, with only your game's app ID in it. Valve's documentation uses 480 as the example, the ID of its own sample game. Don't ship this file.
- Always handle the case that Steam isn't there. I could only test this class without Steam, and that's how it should be: it printed the reason, and the program went on.

The **Steam Deck** runs Linux builds directly, and Windows builds through Valve's Proton compatibility layer. Full gamepad support matters most there: every menu has to work without a mouse or keyboard, as described in [Input](input.html#gamepads) and [UI](ui.html).

## Before you release

- Change `ApplicationId` from the template's `com.companyname...`, and set the version in `Identity.props`.
- Replace the template's icons.
- Test the Release build from its publish folder, on a computer that doesn't have the .NET SDK, or in a virtual machine.
- Try fullscreen, other resolutions and a second monitor, a gamepad, and a slow computer if you can.
- Check where [saves and settings](saving.html#where-save-files-go) go, and that the game still works when there are none.
- Add [crash logs](debugging.html#crash-logs-from-players), and tell players where to find them.
- Include the licences of everything you ship: MonoGame (Ms-PL), the native libraries such as SDL, fonts, music and other assets.

## Common mistakes

| Problem | Cause | Fix |
|---|---|---|
| Players are asked to install .NET | A framework-dependent build | Publish with `--self-contained`. |
| The game won't start on Linux or macOS: permission denied | The executable bit was lost, by publishing on Windows or by a `.zip` made on Windows | Package Linux and Mac builds on Linux or macOS, as `.tar.gz`. |
| The Mac application can't find its content | `Content` wasn't moved to `Contents/Resources` | Move it, as the script does. |
| The Mac application fails on Apple Silicon | A universal build that combined only the executable, or an Intel-only build | Ship an `osx-arm64` build. |
| `exited with code 127` while publishing with Native AOT | `-p:PublishAot=true` on the command line also reached the Content Builder | Set `PublishAot` in the platform project file. |
| The archive scatters files when unpacked | The files were archived without a folder around them | Archive a folder named after the game, as the script does. |
| The game crashes for players but not for you | It depends on something only your computer has, or a path that only exists there | Test on a clean computer or virtual machine, and use paths relative to the game or special folders. |

## Exercises

1. Publish your game for your own system, and run it from the publish folder. Then copy the folder to another computer, or a virtual machine without the .NET SDK, and run it there.
2. Run the packaging script on your own game. Unpack each archive somewhere else and check what's inside.
3. Try Native AOT for your system. Compare the size of the publish folder and the time the game takes to start.
4. Replace the template's icons with your own, and check the window, the taskbar and the file's icon.
5. Make an itch.io page for your game, as a draft, and upload a build with butler.
