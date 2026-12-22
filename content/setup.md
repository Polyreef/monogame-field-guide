---
title: Installing your tools
nav: Installing your tools
description: Install the .NET 10 SDK, a code editor and the MonoGame project templates on Windows, macOS or Linux, and check that everything works.
level: beginner
---

You need three things to make games with MonoGame: the **.NET SDK** (the C# compiler and build tools), a **code editor** and the **MonoGame project templates**. A fourth, **Wine**, is optional and only matters on macOS and Linux in one specific case. This chapter installs them all. Pick your operating system in the tabs below; the guide remembers your choice on later pages.

## What you'll install

| Tool | Why you need it |
|---|---|
| .NET 10 SDK | Compiles C# and runs the build, including the content build. MonoGame 3.8.6 recommends .NET 10 or later. |
| An editor | Visual Studio 2026, Visual Studio Code or JetBrains Rider. Any of them works. |
| MonoGame templates | Lets `dotnet new monogame` create a ready-to-run project. |
| Wine (optional) | Only needed on macOS or Linux to compile shaders for the OpenGL or DirectX 11 targets. |

You do **not** install MonoGame itself. Each project downloads the MonoGame libraries it needs from NuGet, .NET's package repository, the first time it builds.

## Step 1: install the .NET 10 SDK

:::tabs os
@tab Windows
Download the **.NET 10 SDK** installer (not just the runtime) from [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) and run it. If you prefer the command line, Windows' package manager can do it:

```powershell
winget install Microsoft.DotNet.SDK.10
```

If you install Visual Studio 2026 with the **.NET desktop development** workload (step 2), it installs a compatible SDK for you.
@tab macOS
Download the **.NET 10 SDK** installer from [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download). Pick **Arm64** on Apple silicon Macs (M1 and later) or **x64** on Intel Macs, and install only one of them; mixing both architectures causes confusing errors.

Homebrew users can also run:

```bash
brew install --cask dotnet-sdk
```
@tab Linux
Most distributions package the SDK:

```bash
# Ubuntu and Debian-based distributions
sudo apt-get update && sudo apt-get install -y dotnet-sdk-10.0

# Fedora
sudo dnf install dotnet-sdk-10.0

# Arch Linux
sudo pacman -S dotnet-sdk
```

On Ubuntu, if `apt` can't find `dotnet-sdk-10.0`, add Microsoft's backports archive with `sudo add-apt-repository ppa:dotnet/backports` and try again. For other distributions, see Microsoft's [Linux install page](https://learn.microsoft.com/dotnet/core/install/linux).

To run the **DesktopVK** (Vulkan) target, make sure your graphics driver supports Vulkan. On most distributions that means installing the Mesa Vulkan drivers package (for example `mesa-vulkan-drivers`) or your GPU vendor's driver.
:::

Open a **new** terminal window (so it picks up the updated `PATH`) and check the installation:

```bash
dotnet --list-sdks
```

You should see a line that starts with `10.0` (or something newer, such as `11.0`). Newer SDKs can build .NET 10 projects, so you don't need to downgrade.

## Step 2: choose an editor

All three editors below can create, build, run and debug MonoGame projects. If you're unsure, use Visual Studio on Windows and Visual Studio Code everywhere else.

:::tabs os
@tab Windows
**Visual Studio 2026** (the free Community edition is fine). In the Visual Studio Installer, tick the **.NET desktop development** workload. Add **.NET Multi-platform App UI development** only if you plan to build for Android or iOS later.

Use Visual Studio 2026 or newer: it's the first version that officially supports .NET 10, which the current templates target. Visual Studio 2022 isn't supported for .NET 10 projects.

You don't need a MonoGame extension for Visual Studio. The extension you may see in the marketplace only adds the legacy MGCB Editor and old-style templates.
@tab macOS
**Visual Studio Code** with Microsoft's **C# Dev Kit** extension. Install VS Code from [code.visualstudio.com](https://code.visualstudio.com/), open the Extensions view and install *C# Dev Kit*. It brings the *C#* and *.NET Install Tool* extensions along with it.

**JetBrains Rider** is an excellent alternative and is free for non-commercial use.

Visual Studio for Mac was retired in 2024; don't use it.
@tab Linux
**Visual Studio Code** with Microsoft's **C# Dev Kit** extension. Install the official Microsoft build of VS Code from [code.visualstudio.com](https://code.visualstudio.com/) or your distribution's repository (on Arch, the `visual-studio-code-bin` AUR package). Community builds such as *Code - OSS* and *VSCodium* can't use C# Dev Kit.

**JetBrains Rider** is an excellent alternative and is free for non-commercial use.
:::

Useful extras for VS Code:

- **HLSL Tools** (by Tim Jones) adds syntax highlighting for shader files. The MonoGame template recommends it automatically.
- **.NET MAUI** helps with debugging on Android and iOS, if you go mobile later.

> [!TIP]
> In Rider, open **Settings › Build, Execution, Deployment › Toolset and Build** and tick **Invoke BeforeBuild and AfterBuild targets for skipped projects**. MonoGame builds your content in a step that runs before compilation, and this setting makes sure Rider never skips it. If content still doesn't rebuild, turn off **Use ReSharper Build** on the same page.

## Step 3: install the MonoGame templates

The templates are a NuGet package that teaches `dotnet new` how to create MonoGame projects. Install them from any terminal:

```bash
dotnet new install MonoGame.Templates.CSharp
```

Check they arrived:

```bash
dotnet new list monogame
```

You should see a list that includes **MonoGame Empty Game** (`monogame`), along with older templates such as `mgdesktopgl` and `mgwindowsdx`. Run the same install command again at any time to update to the newest version.

Visual Studio and Rider pick up installed templates automatically and show them in their **New Project** dialogs. VS Code's C# Dev Kit shows them under **.NET: New Project** in the command palette.

## Step 4 (optional): Wine, for shaders on macOS and Linux

MonoGame compiles shaders (`.fx` files) while it builds your content. How it does that depends on the platform you're building for:

- **DesktopVK** (Vulkan) and **WindowsDX12** use Microsoft's DirectX Shader Compiler, which runs natively on Windows, macOS and Linux. No Wine needed.
- **DesktopGL** (OpenGL) and **WindowsDX** (DirectX 11) use Microsoft's older shader compiler, which only exists for Windows. On macOS and Linux, MonoGame runs it through **Wine**.

So you only need Wine if you're on macOS or Linux **and** your game uses custom shaders **and** you build the DesktopGL or WindowsDX targets. If you don't write shaders yet, skip this step and come back when you reach the [shaders chapter](shaders.html). The build will tell you if Wine is missing with error **MGFXC0001**.

:::tabs os
@tab Windows
Nothing to do: shader compilation works natively on Windows.
@tab macOS
MonoGame's documentation recommends an Intel build of Wine from the Gcenx project (it runs under Rosetta on Apple silicon). In a terminal:

```bash
brew install wget p7zip curl
brew install --cask xquartz
curl -L -o wine.tar.xz "https://github.com/Gcenx/macOS_Wine_builds/releases/download/11.0_1/wine-stable-11.0_1-osx64.tar.xz"
tar -xJf wine.tar.xz
sudo mv "Wine Stable.app" /Applications/
sudo xattr -dr com.apple.quarantine "/Applications/Wine Stable.app"
echo 'export PATH="/Applications/Wine Stable.app/Contents/Resources/wine/bin:$PATH"' >> ~/.zprofile
source ~/.zprofile
wine --version
```

Then run MonoGame's setup script, which creates a dedicated Wine environment in `~/.winemonogame` with the shader compiler inside it:

```bash
wget -qO- https://monogame.net/downloads/net9_mgfxc_wine_setup.sh | bash
```
@tab Linux
Install Wine 8.0 or newer plus a few helper tools. On Ubuntu, follow [WineHQ's Ubuntu instructions](https://gitlab.winehq.org/wine/wine/-/wikis/Debian-Ubuntu) to get a recent Wine, then:

```bash
sudo apt install wget curl p7zip-full
```

On Fedora, `sudo dnf install wine wget curl p7zip p7zip-plugins`; on Arch, `sudo pacman -S wine wget curl 7zip`.

Then run MonoGame's setup script, which creates a dedicated Wine environment in `~/.winemonogame` with the shader compiler inside it:

```bash
wget -qO- https://monogame.net/downloads/net9_mgfxc_wine_setup.sh | bash
```

If the build still can't find Wine, set the environment variable `MGFXC_WINE_PATH` to that folder (for example add `export MGFXC_WINE_PATH="$HOME/.winemonogame"` to your shell profile) and log out and back in.
:::

> [!NOTE]
> The script's file name says `net9` even though MonoGame 3.8.6 recommends .NET 10. That's expected: it's the current script. MonoGame's documentation keeps an up-to-date [Wine setup page](https://docs.monogame.net/articles/getting_started/tools/wine_setup.html) if these steps change.

## Optional tools for making assets

You don't need any of these to follow the guide, since every example comes with its assets, but you'll want some of them for your own games:

- **Pixel art and sprites:** Aseprite (paid, also buildable from source), LibreSprite or Pixelorama (free).
- **General images:** Krita or GIMP (free).
- **Sound effects:** jsfxr or ChipTone in the browser for retro effects, Audacity for editing recordings.
- **Levels:** Tiled or LDtk, both free tile-map editors.
- **Version control:** Git. Commit early and often; it's the undo button for your whole project.

## Troubleshooting

| Problem | Fix |
|---|---|
| `dotnet: command not found` | Open a new terminal. If it still fails, the SDK's folder isn't on your `PATH`; reinstall with the official installer. |
| `No templates or subcommands found matching: 'monogame'` | The templates aren't installed. Run `dotnet new install MonoGame.Templates.CSharp`. |
| `The current .NET SDK does not support targeting .NET 10.0` | Your SDK is too old, or your IDE is using an old one. Install the .NET 10 SDK and update your IDE (Visual Studio 2026 or newer). |
| Templates show up in the terminal but not in the IDE | Restart the IDE. Visual Studio and Rider read the template list at startup. |
| `MGFXC0001: MGFXC effect compiler requires a valid Wine installation` | You're compiling a shader for DesktopGL or WindowsDX on macOS or Linux. Install Wine (step 4) or build the DesktopVK target instead. |

## Exercises

1. Run `dotnet --info` and find which SDK version and operating system it reports.
2. Run `dotnet new list monogame` and count how many MonoGame templates you have. Read the descriptions of `mgdesktopgl` and `monogame`; the next chapter explains the difference.
3. If you're on macOS or Linux, decide now whether you'll use DesktopVK (no Wine needed for shaders) or DesktopGL (needs Wine for shaders). The next chapter helps you choose.
