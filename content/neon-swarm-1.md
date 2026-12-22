---
title: "Neon Swarm, part 1: the plan and the foundations"
nav: "Part 1: foundations"
description: The first of three chapters that build Neon Swarm, a twin-stick arena shooter with waves of enemies, on the libraries of the MonoGame community. The plan and folder layout, the libraries and the classes from earlier chapters, tuning values in one place, a glowing look built on premultiplied alpha, the game class with its screens, menus with options, pausing and a high score table.
level: advanced
---

Brick Breaker fitted on one screen, in one class that ran the rules. Neon Swarm is the kind of game where that stops working: an arena bigger than the screen, a camera that follows the ship, hundreds of bullets and particles, enemies that each move their own way, menus with options, and a table of high scores. Over three chapters you'll build it with the structure from [Architecture](architecture.html), the libraries this guide has introduced, and most of the techniques from its other chapters.

<figure class="fig"><img src="img/neon-swarm.png" alt="Neon Swarm during wave 15. In the middle, a cyan arrow-shaped ship fires yellow bullets to the left, past a bright white and green burst with the points +125. Above it, pink streaks from several explosions fly apart around pink squares, and the points +400 and +500 float over them. More pink squares, blue squares and green rings are spread over a dark grid. At the left, three larger, fainter pink squares show where the next enemies will arrive. The HUD shows a score of 494,650, a multiplier of x5, Wave 15 and one ship icon for the last life." width="1280" height="720" loading="lazy"><figcaption>The finished game, captured with its own screenshot code while it played itself.</figcaption></figure>

The game's own code is about 1,770 lines of C# in 23 files, not counting comments and blank lines. Another 320 lines come from earlier chapters, and the libraries do the rest.

> [!TIP]
> **[Download the finished project](downloads/NeonSwarm.zip)** (about {{size:NeonSwarm.zip}}) and play it before you start: unzip it, open a terminal in the folder and run `dotnet build`, then `dotnet run --project Platforms/DesktopGL`. You can type the game in as you read, or read the finished code beside the chapters. Each part ends with a version that runs.

## The game

You fly a ship around a walled arena. Move with <kbd>W</kbd><kbd>A</kbd><kbd>S</kbd><kbd>D</kbd> or the left stick; aim with the mouse or the right stick. Hold the left mouse button to fire, or push the right stick in any direction to fire that way.

Enemies arrive in waves, and each one flickers in place for almost a second before it becomes dangerous, so nothing appears on top of you without warning:

| Enemy | Looks like | Behaviour | Hits | Points |
|---|---|---|---|---|
| Wanderer | Blue diamond | Drifts around, swinging from side to side, and bounces off the walls | 1 | 50 |
| Chaser | Pink square | Hunts the ship, but turns slowly, so a quick dodge makes it miss | 2 | 100 |
| Splitter | Green ring | Weaves slowly towards the ship; when destroyed, breaks into three fast shards | 5 | 150 |
| Shard | Small green ring | Chases the ship straight away | 1 | 25 |

Every 20 kills raise the score multiplier by one, up to ×10. Touching an enemy costs a life, resets the multiplier, and destroys the enemies around you so you can respawn safely. You earn an extra life every 100,000 points, up to five. The game ends when the last life is gone, and the five best scores are saved.

## The plan

The project follows the folder layout from [Architecture](architecture.html#a-folder-layout):

```text
Source/
├── NeonSwarmGame.cs          the Game class: the window and what all screens share
├── Assets.cs                 every texture, font and sound, loaded once
├── Tuning.cs                 every number that changes how the game plays
├── Neon.cs                   the colours, and helpers for the glowing look
├── Core/                     seven classes from earlier chapters
├── Data/                     saved as JSON
│   ├── SaveFolder.cs
│   ├── Settings.cs           the player's options
│   └── HighScores.cs
├── Screens/
│   ├── MenuScreen.cs         what all the menus have in common
│   ├── TitleScreen.cs
│   ├── OptionsScreen.cs
│   ├── PlayScreen.cs         the game itself
│   ├── PauseScreen.cs
│   ├── GameOverScreen.cs
│   └── AutoPilotScreen.cs    the game playing itself
├── UI/
│   ├── Theme.cs              the look of the menus
│   └── Hud.cs
└── World/                    the things in the arena
    ├── Arena.cs
    ├── Ship.cs
    ├── Bullets.cs
    ├── Enemies.cs
    ├── Waves.cs
    ├── Effects.cs            the particle effects
    └── ScorePopups.cs
```

The three chapters build it in this order:

1. **This part:** the project, the reused code, the look, the game class, and every screen except the game itself.
2. **[Part 2](neon-swarm-2.html):** the ship, bullets, enemies, waves, camera, HUD and the play screen.
3. **[Part 3](neon-swarm-3.html):** collisions, scoring, losing lives, testing the game with a program that plays it, and ideas to take it further.

## Step 1: the project

Create the project with both cross-platform desktop targets:

```bash
dotnet new monogame -n NeonSwarm --Platforms gl vk -G "Neon Swarm"
cd NeonSwarm
```

Then add the libraries. As in [your first project](first-project.html#adding-a-library), they go into one file that both platforms use:

```xml file="projects/NeonSwarm/Platforms/Directory.Build.props" title="Platforms/Directory.Build.props"
```

| Library | What it does in Neon Swarm | Chapter |
|---|---|---|
| **MonoGame.Extended** | The camera, the screens, the particles, the collisions, and lines and rectangles | [Camera](camera.html), [Architecture](architecture.html), [Particles](particles.html), [Collision](collision.html) |
| **Apos.Input** | Keyboard, mouse and gamepads | [Input](input.html) |
| **Gum**, with KernSmith | The menus and the HUD, with their font | [UI](ui.html) |
| **FontStashSharp** | The points that float up from destroyed enemies | [Text](text.html) |

`AllowUnsafeBlocks` is for one small class in part 2, a particle modifier that works on the library's memory directly.

Delete `Source/Game1.cs` and `Content/Assets/readme.txt`. Then copy these files from the [starter asset pack](downloads/StarterAssets.zip) into `Content/Assets`:

```text
Content/Assets/
├── Fonts/     SpaceGrotesk-Bold.ttf, SpaceGrotesk-Medium.ttf and OFL.txt
├── Music/     theme.ogg
├── Neon/      bullet, chaser, glow, particle, ship, splitter and wanderer (.png)
└── Sounds/    click, explosion, hit, lose, powerup, select and shoot (.wav)
```

The `Neon` images are white shapes on transparent backgrounds. The game tints them in code, so one image serves any colour. Replace `Content/Builder/Builder.cs` with rules for the four folders:

```csharp file="projects/NeonSwarm/Content/Builder/Builder.cs" title="Content/Builder/Builder.cs"
```

The textures keep the default settings, including premultiplied alpha, which the glowing look depends on. Finally, point both `Program.cs` files at the game class you'll write in step 6:

```csharp file="projects/NeonSwarm/Platforms/DesktopGL/Program.cs" title="Platforms/DesktopGL/Program.cs and Platforms/DesktopVK/Program.cs"
```

## Step 2: the toolkit

The libraries cover the big jobs. Seven small classes from earlier chapters fill the gaps between them. Copy each into `Source/Core/`. All files of the game start with their `using` lines and then `namespace NeonSwarm;` ([how to add a file](first-project.html#adding-files)):

| File | Contents | From |
|---|---|---|
| `Controls.cs` | `Controls`: what each key and button means | [Input](input.html#actions-not-keys) |
| `CameraExtensions.cs` | `Follow` and `GetShakenViewMatrix` for the library's camera | [Camera](camera.html#following-the-player) |
| `ScreenShake.cs` | `ScreenShake`, driven by trauma | [Game feel](game-feel.html#screen-shake) |
| `ScreenManagerExtensions.cs` | `SwitchTo`: fades from one screen to another | [Architecture](architecture.html#fading-from-one-screen-to-another) |
| `UiScreen.cs` | A screen that brings its own UI | [UI](ui.html#ui-and-screens) |
| `SoundManager.cs` | Volume, pitch variation, overlap limits, music | [Audio](audio.html#a-sound-manager) |
| `JsonFile.cs` | Writes through a temporary file, keeps a backup | [Saving](saving.html#saving-without-losing-data) |

Each one was written and tested once, and a new game gets it for the cost of a copy. Six of them don't change at all. The exception is `Controls`, because every game has its own actions:

```csharp file="projects/NeonSwarm/Source/Core/Controls.cs" title="Source/Core/Controls.cs" region="Controls"
```

The rest of that class is the same as in the Input chapter, and goes inside it, before the last `}`. That's how all the bigger classes work here: the first block shows the class, and later blocks with the same file name add to it. There's one change to the Input chapter's code. Firing also works with the left mouse button, so `CreateConditions` adds that to the action's keys and gamepad button:

```csharp file="projects/NeonSwarm/Source/Core/Controls.cs" title="Source/Core/Controls.cs" region="Conditions" hl="12-13"
```

## Step 3: tuning values

Every number that changes how the game plays goes in one class:

```csharp file="projects/NeonSwarm/Source/Tuning.cs" title="Source/Tuning.cs" region="Tuning"
```

Balancing a game means changing these numbers over and over, so it helps to have them in one place, with names, rather than scattered through the code as unexplained literals. A `const` costs nothing at run time: the compiler copies the value wherever it's used. Once you find yourself tweaking values often, the next steps are sliders that [change them while the game runs](debugging.html#changing-values-while-the-game-runs), or a file they're loaded from, as [Data-driven design](architecture.html#data-driven-design) describes.

## Step 4: colours and the glowing look

The colours have names too:

```csharp file="projects/NeonSwarm/Source/Neon.cs" title="Source/Neon.cs" region="Palette"
```

Neon Swarm's look comes from one idea: on a dark background, everything **adds light**. Where two glows overlap, the result is brighter than either, like real light, instead of one covering the other. The trick for that is small. Textures from the content pipeline have [premultiplied alpha](drawing-sprites.html#transparency-and-blend-states), and with it, a colour whose alpha is zero is *added* to what's behind it, even by the ordinary `BlendState.AlphaBlend`. So glowing and normal sprites can share one `SpriteBatch.Begin`:

```csharp file="projects/NeonSwarm/Source/Neon.cs" title="Source/Neon.cs" region="Glowing"
```

`DrawGlowing` draws every object in the game twice: first `glow.png`, a soft white circle, stretched to almost three times the object's size and tinted with its colour at 60% brightness; then the shape itself at full brightness.

> [!NOTE]
> Adding light has a useful side effect: the result is the same in any order. Part 2 uses that to cut the number of draw calls from almost 150 to about 20.

## Step 5: assets

Every screen uses the same textures and sounds, so they're loaded once, when the game starts, into one class:

```csharp file="projects/NeonSwarm/Source/Assets.cs" title="Source/Assets.cs" region="Assets"
```

A level's own pictures and sounds belong in [a `ContentManager` of their own](architecture.html#content-per-level), so that the memory is free again when the level ends. These belong to the whole game, so they use the game's `Content` and stay loaded until it closes.

There are two kinds of text in the game, and each has the library that suits it. The menus and the HUD are UI, so Gum draws them. The points that float up from destroyed enemies are part of the arena: they move with the camera, and there can be a dozen of them. FontStashSharp draws those with the `SpriteBatch`, like any other sprite.

## Step 6: the game class

```csharp file="projects/NeonSwarm/Source/NeonSwarmGame.cs" title="Source/NeonSwarmGame.cs" region="Game"
```

The game class is short because it only does what's shared:

- **It owns the things every screen needs**: the view, the assets, the sound manager, the controls, the player's settings and the high scores. Each screen receives the game in its constructor and uses these properties. That's a direct reference, the simplest option from [Communication](architecture.html#communication): what a screen depends on is visible in its constructor.
- **It fixes the size of the view.** With a [`BoxingViewportAdapter`](camera.html#one-view-for-every-window-size), a camera always shows 1280 × 720 *units* of the arena, whatever the window's size, with bars if the shapes differ. Nobody sees more of the arena because they have a bigger monitor. A unit becomes as many pixels as the window has room for, so lines and text are still sharp in fullscreen.
- **It handles the keys that work everywhere:** <kbd>F11</kbd> or <kbd>Alt</kbd>+<kbd>Enter</kbd> for fullscreen, and <kbd>F12</kbd> for a screenshot.

The order inside `Update` matters. `UpdateSetup` reads the devices, so it comes first, and `UpdateCleanup` comes last, as Apos.Input wants it. The view comes before anything that uses the mouse, and Gum comes before the screens, as in [UI and screens](ui.html#ui-and-screens). The active screen runs inside `base.Update`, because the `ScreenManager` is one of the game's components, and MonoGame updates and draws those by itself.

The last line of `Initialize` asks a `FirstScreen` method which screen to start with. For now, it's always the title screen; add this method below `Draw`, and part 3 gives it a second choice:

```csharp file="snippets/neon-swarm-1-checkpoint/FirstScreen.cs" region="FirstScreen" title="Source/NeonSwarmGame.cs"
```

The settings come from a file that you'll write in step 9. This part of the game class puts them into effect. The fullscreen toggle is the one from [Window and graphics](window-and-graphics.html#fullscreen):

```csharp file="projects/NeonSwarm/Source/NeonSwarmGame.cs" title="Source/NeonSwarmGame.cs" region="Settings"
```

The screenshot code at the end of the file works like [the one in Brick Breaker](project-brick-breaker.html#step-13-a-screenshot-key): it draws one frame a second time, into a render target, and saves it a few frames later. Copy it from the finished project, with `using System;` and `using System.IO;` at the top of the file, or leave it out together with the lines that use it.

## Step 7: the arena

The arena is a rectangle with a grid inside and a glowing border. The title and game-over screens use it as a background, and in part 2 it becomes the battlefield:

```csharp file="projects/NeonSwarm/Source/World/Arena.cs" title="Source/World/Arena.cs" region="Arena"
```

`FillRectangle` and `DrawRectangle` come from MonoGame.Extended, which adds them to `SpriteBatch`. You don't need a one-pixel texture for them any more.

The arena is 2,000 × 1,250 units, but only the part that the camera sees is drawn. The grid lines start at the first multiple of 50 inside the visible area, so lines outside the screen aren't sent to the graphics card at all. Every fourth line is brighter, which helps the eye judge distances and speeds. The border is drawn three times, wide and faint, then narrower, then sharp, which makes a simple glow without a shader.

## Step 8: the menus

### The theme

The first class for the menus sets up Gum and decides how everything looks:

```csharp file="projects/NeonSwarm/Source/UI/Theme.cs" title="Source/UI/Theme.cs" region="Theme"
```

Most of `SetUp` is known from the [UI](ui.html) chapter. These parts are new:

- **`defaultZoom`.** Gum counts the size that the window has at the first `EnableZoomToWindow` call as 100%. This game may start in fullscreen, where 100% would mean tiny menus on a big monitor. So it says what 100% should be: a window that's 720 pixels high.
- **The glow around headings** is a drop shadow, but in the text's own colour, blurred, and without an offset.
- **`SuspendLayout`.** Gum makes a new font as soon as a property that affects it changes, and `GlowingText` changes several. Without this call, one heading made four fonts, three of which were never used, and took 0.14 seconds. With the layout suspended until everything is set, it makes one, in 0.045.
- **The last two lines of `SetUp`** make the fonts that the game needs later. Without them, the game stood still for 0.13 seconds when it was over, because that's when the first "Game over" was made. While the game loads, nobody notices.
- **`Height = 14`** doesn't mean 14 pixels. A button's height is measured from its text: this one is 14 units higher than the text inside it.

### What all menus have in common

Every menu is a heading above a column of controls, and in every menu, <kbd>Escape</kbd> and the gamepad's B button go back. That's worth a base class:

```csharp file="projects/NeonSwarm/Source/Screens/MenuScreen.cs" title="Source/Screens/MenuScreen.cs" region="MenuScreen"
```

It builds on `UiScreen`, which adds the UI when the screen opens, removes it when it closes, and remembers which button had the focus.

### The title screen {#the-title-screen}

The title screen drifts slowly over the arena while it waits:

```csharp file="projects/NeonSwarm/Source/Screens/TitleScreen.cs" title="Source/Screens/TitleScreen.cs" region="TitleScreen"
```

The camera is the same `OrthographicCamera` that follows the ship in the game; here it just moves in a slow loop. A different action for each button is all that's left to write, because the keys, the gamepad, the mouse and the click sound are taken care of.

`SwitchTo` fades to black, closes all screens and opens the next one. `ShowScreen` puts a screen on top of the current one. The title screen has set `DrawWhenInactive`, so the arena stays visible behind the options. `MenuScreen` hides its buttons for as long as they're covered.

### Pausing

The pause menu opens on top of the game. The screen manager keeps drawing the game below it, because the play screen will set `DrawWhenInactive` too, but it only updates the screen on top. So the game freezes behind a dark veil:

```csharp file="projects/NeonSwarm/Source/Screens/PauseScreen.cs" title="Source/Screens/PauseScreen.cs" region="PauseScreen"
```

The music pauses and resumes with the game. In part 2, the game also pauses itself when its window loses focus, so the menu is there when the player comes back, and they can continue when they're ready.

`Update` checks `IsActive` because <kbd>Escape</kbd> means both "back" and "pause". Without the check, one press would close the menu twice, and the second time it would be the game that closes.

### Options

The options open from the title screen and from the pause menu, and it's the same screen both times:

```csharp file="projects/NeonSwarm/Source/Screens/OptionsScreen.cs" title="Source/Screens/OptionsScreen.cs" region="OptionsScreen"
```

Every slider takes effect while you move it, because a volume is something you set by ear. For the same reason, the music plays on while this screen is open, even if the pause menu had stopped it. The settings are saved once, when the screen closes.

Screen shake has a slider because it makes some players feel sick. Together with the volume, it's one of the options from [Keep it comfortable](game-feel.html#keep-it-comfortable) that cost almost nothing to offer.

## Step 9: settings and high scores {#step-9-high-scores}

Two things survive from one session to the next: the player's settings and the high scores. Both are JSON files in the same folder:

```csharp file="projects/NeonSwarm/Source/Data/SaveFolder.cs" title="Source/Data/SaveFolder.cs" region="SaveFolder"
```

`JsonFile` from the Saving chapter does the reading and writing, so a crash in the middle of it can't damage a file. This class adds the folder, and it makes sure that a missing or unreadable file never stops the game: you get the defaults. When saving fails, the `catch` with its `when` filter lets the game go on after the two exceptions that a full disk or a read-only folder cause. The worst outcome is a lost high score.

`Location` can be changed. The automated tests in part 3 point it at a temporary folder, so testing never touches a player's real scores.

The settings are the simplest class in the game:

```csharp file="projects/NeonSwarm/Source/Data/Settings.cs" title="Source/Data/Settings.cs" region="Settings"
```

The keys are part of them, so they're ready for a screen where players can change them. The table of high scores holds the five best, each with the wave reached and the date:

```csharp file="projects/NeonSwarm/Source/Data/HighScores.cs" title="Source/Data/HighScores.cs" region="HighScores"
```

Two details are worth noticing:

- **`[JsonIgnore]` on `Best`.** System.Text.Json saves every public property with a getter, including read-only ones that are calculated from others. Without the attribute, the file would contain a `"Best"` value that's never read back.
- **`Load` tidies the file.** A player can edit the JSON by hand, so the loaded list is sorted and trimmed instead of trusted.

A saved table looks like this:

```json title="highscores.json"
{
  "Entries": [
    {
      "Score": 408100,
      "Wave": 12,
      "Date": "2026-12-21T22:28:34.0036769+01:00"
    }
  ]
}
```

The game-over screen adds the score to the table, saves it, and shows the result:

```csharp file="projects/NeonSwarm/Source/Screens/GameOverScreen.cs" title="Source/Screens/GameOverScreen.cs" region="GameOverScreen"
```

- **The buttons appear 0.8 seconds late.** The player was firing and dodging a moment ago. A button that's there immediately would be pressed by accident, and the scores would be gone before anyone has seen them.
- **Each row is a horizontal `StackPanel`** with three texts of a fixed width. The scores are aligned to the right inside theirs, so their last digits are below each other, although a 1 is narrower than the other digits in this font.
- **Numbers and dates use `CultureInfo.InvariantCulture`.** In French, `ToString("N0")` separates thousands with a narrow no-break space, which Space Grotesk doesn't have (see [Numbers and the player's language](text.html#numbers-and-the-players-language)). The date is always written as `2026-12-21`, whatever the player's calendar settings are.
- **The optional `recordScore` parameter** lets part 3's self-playing mode skip the table.

## Try it

The title screen creates a `PlayScreen`, which you'll write in part 2. To run what you have now, add a placeholder in `Source/Screens/PlayScreen.cs`:

```csharp file="snippets/neon-swarm-1-checkpoint/PlayScreen.cs" title="Source/Screens/PlayScreen.cs"
```

Then run `dotnet build` and `dotnet run --project Platforms/DesktopGL`. The title drifts over the arena with the music playing, and the arrow keys, the mouse and a gamepad all move through the menu. **Play** fades to the placeholder, where <kbd>Escape</kbd> opens the pause menu. Change the music's volume in the options, quit, and start the game again: it remembers. <kbd>F11</kbd> switches to fullscreen; <kbd>F12</kbd> saves a screenshot to your Pictures folder. Resize the window and notice that the view of the arena keeps its shape, while the menus stay sharp at any size.

In [part 2](neon-swarm-2.html), the arena gets a ship, bullets and a swarm.
