---
title: Mobile, consoles and the web
nav: Mobile, consoles, web
description: Taking a MonoGame game beyond the desktop. Android and iOS projects, an on-screen joystick and buttons, the Back button, pausing and saving when the player switches away, the on-screen keyboard, orientation, publishing to the app stores, how console access works and what console ports need, and the state of MonoGame in web browsers.
level: advanced
---

The game code in `Source/` is the same on every platform: phones, consoles and desktops all run the same `Game1`. What changes is the world around it: fingers instead of a mouse, a system that can stop the game at any moment, stores with their own rules. This chapter covers those differences.

I couldn't build for Android, iOS or consoles while writing this guide. The touch controls below were tested on desktop with simulated touches, and the platform details come from MonoGame's project templates, documentation and source code.

## Phones and tablets

### Setting up

Choose the mobile platforms when you create the solution:

```bash
dotnet new monogame -n MyGame --Platforms gl android ios
```

This adds `Platforms/Android` and `Platforms/iOS` next to the desktop project. Both compile the shared `Source/` folder and build the same content, as the desktop project does.

**Android** projects target `net10.0-android`, with Android 5.0 as the oldest supported version, and use the `MonoGame.Framework.Android` package. To build them, install the .NET for Android workload, then let it install the Android SDK and a Java JDK. Microsoft's documentation recommends Microsoft OpenJDK 21, and says the paths must be absolute and best without spaces:

```bash
dotnet workload install android
dotnet build Platforms/Android -t:InstallAndroidDependencies -f net10.0-android -p:AndroidSdkDirectory=/home/ada/android-sdk -p:JavaSdkDirectory=/home/ada/jdk -p:AcceptAndroidSDKLicenses=True
```

Run the game on a phone with USB debugging turned on, or in an Android emulator, from Visual Studio or Rider, or with `dotnet build -t:Run` in the Android project's folder.

**iOS** projects target `net10.0-ios`, for iOS 12.2 and later. They need `dotnet workload install ios` and, as for every iPhone app, a Mac with Xcode to build and sign the app.

### Touch controls

The [Input](input.html#touch) chapter shows how to read fingers with `TouchPanel` and how to test touch code with a mouse. The hard part on mobile is designing the controls. Games that the player controls by touching the world directly, tapping a destination, dragging a piece or swiping, usually feel best. Action games that need continuous movement use **virtual controls**: a joystick and buttons drawn on the screen.

<figure>
<img src="img/touch-controls.png" alt="A small platformer level scaled up to fill a phone-shaped screen. In the lower left corner, a large translucent circle with a smaller circle pushed towards its right edge: the on-screen joystick being pushed right. In the lower right, two translucent round buttons labelled A and B; A is brighter because it is held. A pause button with two bars is in the top right corner." width="960" height="540" loading="lazy">
<figcaption>The controls below, drawn over a game: the stick pushed right, the A button held.</figcaption>
</figure>

This joystick appears wherever the player's thumb lands in its area, so the player doesn't have to hit an exact spot:

```csharp file="snippets/mobile/VirtualStick.cs" region="VirtualStick" title="VirtualStick.cs"
```

The key detail is the touch `Id`. The stick remembers which finger started it and follows only that finger, so the other thumb can press buttons at the same time. The buttons accept any finger, and a touch a little outside the circle, because fingers are imprecise:

```csharp file="snippets/mobile/TouchButton.cs" region="TouchButton" title="TouchButton.cs"
```

Lay the controls out from the screen's size, so they're the same physical size on small and large screens:

```csharp file="snippets/mobile/MobileGame.cs" region="Layout"
```

```csharp file="snippets/mobile/MobileGame.cs" region="Setup"
```

Then update them every frame, and draw them over the game:

```csharp file="snippets/mobile/MobileGame.cs" region="ControlsUpdate"
```

```csharp file="snippets/mobile/MobileGame.cs" region="ControlsDraw"
```

I tested both classes with simulated touches on a 960 × 540 screen, where the stick's radius was 70 pixels:

| Touches | Result |
|---|---|
| Thumb down in the stick's area | Stick active, direction (0, 0) |
| Thumb moved 60 pixels right and 30 up | Direction (0.855, −0.427) |
| Thumb moved far to the right | Direction (1, 0): never longer than 1 |
| Thumb moved 5 pixels | Direction (0, 0): inside the dead zone |
| A second finger put down in the stick's area | Ignored; the stick keeps following the first |
| First finger lifted | Stick released, direction (0, 0) |
| Finger down on the A button, then held | `WasPressed` true on the first frame only, `IsDown` true on both |
| Finger down 1.2 radii from the button's centre | Counts as a press; at 1.3 radii it doesn't |

Some advice for touch controls:

- **Size.** Apple recommends touch targets of at least 44 points, and Android at least 48 dp: about 7 to 8 millimetres. Controls for thumbs should be larger. Sizing from the screen's height, as above, keeps them in proportion.
- **Edges.** Phones have rounded corners, camera cut-outs and system gesture areas at the edges. Keep controls a little away from them.
- **Only when needed.** `TouchPanel.GetCapabilities().IsConnected` was false on my desktop computer without a touch screen, so the code above shows the controls only on touch devices. Also support gamepads: many players connect one to their phone or tablet.
- **Positions in the game.** Touch positions are in window pixels. If the game draws at a fixed resolution and scales it up, convert taps on the game world with the [VirtualScreen](render-targets.html#resolution-independence)'s `WindowToGame`. Controls drawn after the scaling, as here, use window pixels directly.

### Orientation and screen sizes

The templates make games that are held sideways, in landscape. Three places decide this, and they should agree:

```csharp file="snippets/mobile/MobileGame.cs" region="Orientation"
```

- On Android, the `ScreenOrientation` setting of the activity in `Platforms/Android/MainActivity.cs`. The template uses `SensorLandscape`.
- On iOS, `UISupportedInterfaceOrientations` in `Resources/iOS/Info.plist`. The template lists the two landscape orientations.

For a portrait game, change all three. Screen shapes vary much more on mobile than on desktop, from 4:3 tablets to phones over twice as wide as they are tall. Use the techniques from [Render targets](render-targets.html#resolution-independence) and [UI at different screen sizes](ui.html#ui-at-different-screen-sizes), and lay out again when the size changes.

### When the player switches away

On a phone, the player can switch to another app at any moment, and the system may close the game while it's in the background, without warning. The `Deactivated` event is the last reliable moment to save:

```csharp file="snippets/mobile/MobileGame.cs" region="Lifecycle"
```

When the player returns, `Activated` is raised. Don't resume play automatically: come back to the pause screen, so the player has a moment to get ready.

### The Back button

Android phones have a Back button or gesture. MonoGame reports it as the **Back button of player one's gamepad**, and only for a single call of `GamePad.GetState`. So read the gamepad once per frame, and decide what Back means in your game:

```csharp file="snippets/mobile/MobileGame.cs" region="BackButton"
```

The template's `Update` exits the game when Back is pressed, which on Android would close the game the moment the player presses Back. Replace it with your own handling, as above: Android players expect Back to close menus and pause the game. iOS apps aren't allowed to close themselves, which is why the template's exit code is inside `#if !__IOS__`, and why the code above doesn't exit on iOS.

### The on-screen keyboard

Phones have no physical keyboard. `KeyboardInput.Show` asks the system for text: on Android and iOS, MonoGame opens a dialog with a text field and the system keyboard. It returns a `Task<string>` that completes when the player is done, with `null` if they cancelled:

```csharp file="snippets/mobile/MobileGame.cs" region="NameEntry"
```

Checking the task in `Update` keeps the result on the game's own thread, whatever thread the system finishes it on. On desktop computers, use the window's [text input](input.html#typing-text) or a [text box](ui.html#a-text-box) instead: in my test on DesktopGL, the task failed with `NotImplementedException: KeyboardInput is not implemented on this platform.`

`MessageBox.Show(title, text, buttons)` works similarly: it asks a question with the buttons you name and returns a `Task<int?>` with the index of the chosen button. On the desktop it opens a real system dialog, and the game stops until the player answers it.

### Performance and battery

Phones are slower than desktop computers, and they slow down further when they get warm. The [Performance](performance.html) chapter applies even more on mobile:

- **Pixels are expensive** on mobile graphics chips. Large transparent sprites drawn over each other and full-screen effects cost the most.
- **Avoid garbage** in code that runs every frame.
- **Choose the frame rate.** A calm puzzle game doesn't need 60 frames per second: `TargetElapsedTime = TimeSpan.FromSeconds(1 / 30.0)` halves the work and saves battery.
- **Test on a real, inexpensive phone**, not only an emulator or a new flagship.

### The app stores

- **Google Play** needs a developer account, with a one-time US$25 fee, and the game as an **Android App Bundle** (`.aab`), signed with your own key. `dotnet publish` for the Android project makes it once the signing settings are in the project; Microsoft's .NET for Android documentation describes them.
- **The App Store** needs a membership in the Apple Developer Program, which costs US$99 a year. The app is built and signed on a Mac and uploaded through App Store Connect, where Apple reviews it.

Both stores ask for a privacy policy, screenshots and age ratings, and both review updates too.

## Consoles

MonoGame runs on Xbox, PlayStation and Nintendo Switch, but the code for consoles is private. Console makers only give their development tools and documentation to approved developers, under non-disclosure agreements, so MonoGame can only share its console versions with developers that the console maker has approved. MonoGame's documentation describes the process:

| Console | Steps |
|---|---|
| Nintendo Switch and Switch 2 | Register as a [Nintendo developer](https://developer.nintendo.com/register). Then fill in the MonoGame authorization form in the program's middleware list. MonoGame's documentation says Nintendo has no open registration for Switch 2 at the moment. |
| PlayStation 4 and 5 | Register as a [PlayStation Partner](https://partners.playstation.net/), then request access in the PlayStation developer forums. |
| Xbox One and Xbox Series | Join [ID@Xbox](https://developer.microsoft.com/games/publish), then email `idsetup@xbox.com`, with `console@monogame.net` in copy, asking for access to MonoGame for Xbox. |

Questions go to `console@monogame.net`.

### Preparing a game for consoles

MonoGame's console versions use their own .NET runtime with **ahead-of-time compilation**, as with [Native AOT](publishing.html#native-aot) on desktop. MonoGame's documentation lists what that rules out and what else to watch for:

- **No runtime reflection, no code generated at run time** (`System.Reflection.Emit`), and no loading assemblies with `Assembly.Load`.
- **Third-party libraries** must work with AOT. JSON and XML libraries are the most common problem; the documentation names Newtonsoft JSON as unsupported. `System.Text.Json` with [source generation](saving.html#json-with-source-generation) avoids reflection.
- **Native libraries** need versions built for each console.
- **LINQ** works but is slow, and it creates garbage. The garbage collector is slower on consoles too, so stutters show more: see [Performance](performance.html#garbage).
- **Saving, loading and achievements are asynchronous** on consoles. Design the game so that saving can take a while without freezing it.

You can check most of this on your own computer. Publish the game with Native AOT and play through all of it, every menu, level and transition, not just the start. Also add `<EnableTrimAnalyzer>true</EnableTrimAnalyzer>` to the platform project, **rebuild**, and fix the warnings it reports in your code. When I did that with this guide's games, two of their libraries needed [a small fix](publishing.html#aot-libraries).

Each console maker also has a list of requirements a game must meet before release, covering things like saving, user accounts and disconnected controllers. You'll get those with the development tools.

## The web

MonoGame games are on their way into web browsers. Version 3.8.7 adds a **WebGL2** platform: your C# code is compiled to WebAssembly, and the finished game is an ordinary website, which you can upload to itch.io or GitHub Pages. Its first preview came out on 5 December 2026. I haven't built a game with it yet, so this section summarises [MonoGame's own guide](https://docs.monogame.net/articles/getting_started/web.html).

Install the WebAssembly tools for .NET 10 and the templates of the preview, and create a game with two platforms:

```bash
dotnet workload install wasm-tools
dotnet new install MonoGame.Templates.CSharp@3.8.7-preview.1
dotnet new monogame -n WebGame --Platforms gl4 web
```

Work on the game with **DesktopGL4**, where the debugger works as usual. `dotnet run --project Platforms/WebGL2` shows it in the browser, but slowly, because the code is interpreted there. To see how fast it really is, publish it:

```bash
dotnet publish Platforms/WebGL2 -c Release -o publish
```

The website is in `publish/wwwroot`. It needs a web server, so opening `index.html` from your disk doesn't work. For itch.io, zip the *contents* of that folder and upload them as an HTML game.

A browser has rules of its own:

- **Sound starts after the first click or key press.** Music that you start earlier plays silently. A title screen that says "Click to start" solves this.
- **Players wait for the whole `Content` folder** before the game starts. Keep it small, or split it into *asset packs* that are loaded later.
- **There's no ordinary file system for saves.** What you save with MonoGame's `StorageContainer` goes into the browser's storage, which holds about 5 MB for each website.
- **The page decides the size.** The game gets the size of its place on the page, so use a [virtual resolution](render-targets.html#resolution-independence) or a [viewport adapter](camera.html#one-view-for-every-window-size).
- **Libraries have to survive Native AOT and trimming**, as described in [Publishing](publishing.html#aot-libraries).
- **Gamepads don't rumble**, and their triggers are either fully pressed or not at all.

Until 3.8.7 is finished, [KNI](https://github.com/kniengine/kni) is the proven way to run XNA-style games in browsers. It's an open-source fork of MonoGame with a Blazor WebAssembly platform that draws with WebGL (`nkast.Kni.Platform.Blazor.GL`, version 4.3.9001 from August 2026). Most game code carries over, since the `Game` class, `SpriteBatch` and the input classes work the same way; the project setup and packages are KNI's own.

## Common mistakes

| Problem | Cause | Fix |
|---|---|---|
| Back closes the game on Android | The template's exit check is still in `Update` | Handle Back yourself: close menus, pause, and exit only from the top menu. |
| Progress lost after switching apps | The system closed the game in the background before it saved | Save in `Deactivated`. |
| The stick jumps to another finger | Controls that follow any touch instead of one touch `Id` | Remember the `Id` of the finger that started the control. |
| Controls too small or hidden by the system | Sizes in pixels, or placed at the very edge | Size them from the screen, and keep them away from the edges. |
| Taps hit the wrong place in a scaled game | Window positions used as game positions | Convert with `WindowToGame`. |
| The game gets stuck waiting for text on desktop | `KeyboardInput` isn't supported there | Use text input or a text box on desktop. |
| A library breaks on consoles or with Native AOT | It uses reflection or generates code | Check AOT warnings early, and choose AOT-compatible libraries. |

## Exercises

1. Add the joystick and buttons to a platformer, and play it with `TouchPanel.EnableMouseTouchPoint` on a desktop. Then try it on a phone if you can.
2. Make the joystick fixed instead of floating, so it always starts at `RestPosition`. Which do you prefer?
3. Add a pause button in the top right corner, and make Back on Android open the same pause menu.
4. Ask for the player's name with `KeyboardInput.Show` on mobile and with a text box on desktop, behind one method.
5. Publish your game with Native AOT and play through all of it. Note any warnings and crashes, and fix their causes.
