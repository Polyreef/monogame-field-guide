---
title: "Neon Swarm, part 1: the plan and the foundations"
nav: "Part 1: foundations"
description: The first of three chapters that build Neon Swarm, a twin-stick arena shooter with waves of enemies. The plan and folder layout, reusing code from earlier chapters, tuning values in one place, a glowing look built on premultiplied alpha, the game class with scenes and a virtual screen, menus, pausing and a high score table.
level: advanced
---

Brick Breaker fitted on one screen, in one class that ran the rules. Neon Swarm is the kind of game where that stops working: an arena bigger than the screen, a camera that follows the ship, hundreds of bullets and particles, enemies that each move their own way, several screens, and a table of high scores. Over three chapters you'll build it with the structure from [Architecture](architecture.html), and most of the techniques from the rest of the guide.

<figure class="fig"><img src="img/neon-swarm.png" alt="Neon Swarm during wave 11. Beside a cyan arrow-shaped ship in the centre, trailing a dotted cyan line, a green ring has just burst into bright white and green streaks, releasing small green shards. At the upper left, a pink square explodes into pink streaks around two more pink squares, next to a blue square. Green rings and shards drift around the ship, a group of blue diamonds gathers at the bottom left, and faint teal sparks from earlier explosions fade in between. The HUD shows a score of 319,875, a multiplier of x10, Wave 11 and five ship icons for lives." width="1280" height="720" loading="lazy"><figcaption>The finished game, captured with its F12 screenshot key while a test program played it.</figcaption></figure>

The game's own code is about 1,360 lines of C# in 16 files, not counting comments and blank lines. Another 640 lines come unchanged from earlier chapters.

> [!TIP]
> **[Download the finished project](downloads/NeonSwarm.zip)** (about 860 KB) and play it before you start: unzip it, open a terminal in the folder and run `dotnet run --project Platforms/DesktopGL`. You can type the game in as you read, or read the finished code beside the chapters. Each part ends with a version that runs.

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
├── NeonSwarmGame.cs      the Game class: the window, shared services, scenes
├── Assets.cs             every texture, font and sound, loaded once
├── Tuning.cs             every number that changes how the game plays
├── Neon.cs               the colours, and helpers for the glowing look
├── MenuInput.cs          the buttons all the menus understand
├── Core/                 nine classes copied from earlier chapters
├── Data/
│   └── HighScores.cs     the high score table, saved as JSON
├── Scenes/
│   ├── TitleScene.cs
│   ├── PlayScene.cs      the game itself
│   ├── PauseScene.cs
│   └── GameOverScene.cs
└── World/                the things in the arena
    ├── Arena.cs
    ├── Ship.cs
    ├── Bullets.cs
    ├── Enemies.cs
    ├── Waves.cs
    └── Effects.cs
```

The three chapters build it in this order:

1. **This part:** the project, the reused code, the look, the game class, and every screen except the game itself.
2. **[Part 2](neon-swarm-2.html):** the ship, bullets, enemies, waves, camera and the play scene.
3. **[Part 3](neon-swarm-3.html):** collisions, scoring, losing lives, testing the game with a program that plays it, and ideas to take it further.

## Step 1: the project

Create the project with both cross-platform desktop targets:

```bash
dotnet new monogame -n NeonSwarm --Platforms gl vk -G "Neon Swarm"
cd NeonSwarm
```

Delete `Source/Game1.cs` and `Content/Assets/readme.txt`. Then copy these files from the [starter asset pack](downloads/StarterAssets.zip) into `Content/Assets`:

```text
Content/Assets/
├── Fonts/     Hud, Logo and Title (.spritefont), SpaceGrotesk-Bold and SpaceGrotesk-Medium (.ttf), OFL.txt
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

Earlier chapters built nine classes that don't know anything about a particular game. Copy each into `Source/Core/` and change its `namespace` line to `namespace NeonSwarm;`. Nothing else changes.

| File | Contents | From |
|---|---|---|
| `Input.cs` | The static `Input` helper: keys, mouse and gamepads, this frame and last | [Input](input.html#a-reusable-input-helper) |
| `Camera2D.cs` | `Camera2D` with `Follow` and `ClampTo` | [Camera](camera.html#a-camera-class) |
| `ScreenShake.cs` | `ScreenShake`, driven by trauma | [Game feel](game-feel.html#screen-shake) |
| `SpatialHash.cs` | `SpatialHash<T>` | [Collision](collision.html#many-objects-spatial-hashing) |
| `Particles.cs` | `ParticleSettings` and `ParticleEmitter` | [Particles](particles.html#the-emitter) |
| `VirtualScreen.cs` | `VirtualScreen`: draws at a fixed size, scales to the window | [Render targets](render-targets.html#resolution-independence) |
| `Scenes.cs` | `Scene` and `SceneManager`, with fades | [Architecture](architecture.html#a-scene-manager) |
| `SoundManager.cs` | `SoundManager`: volume, pitch variation, overlap limits, music | [Audio](audio.html#a-sound-manager) |
| `JsonFile.cs` | `JsonFile`: writes through a temporary file, keeps a backup | [Saving](saving.html#saving-without-losing-data) |

This is the toolkit the Architecture chapter talked about: each class was written and tested once, and now a new game gets cameras, scenes and particles for the cost of a copy. The downloadable project has all nine, ready to use.

## Step 3: tuning values

Every number that changes how the game plays goes in one class:

```csharp file="projects/NeonSwarm/Source/Tuning.cs" title="Source/Tuning.cs" region="Tuning"
```

Balancing a game means changing these numbers over and over, so it helps to have them in one place, with names, rather than scattered through the code as unexplained literals. A `const` costs nothing at run time: the compiler copies the value wherever it's used. Once you find yourself tweaking values often, the next step is loading them from a file, as [Data-driven design](architecture.html#data-driven-design) describes.

## Step 4: colours and the glowing look

The colours have names too:

```csharp file="projects/NeonSwarm/Source/Neon.cs" title="Source/Neon.cs" region="Palette"
```

Neon Swarm's look comes from one idea: on a dark background, everything **adds light**. Where two glows overlap, the result is brighter than either, like real light, instead of one covering the other. You saw the trick in [Particles](particles.html#drawing-and-glowing): textures from the content pipeline have premultiplied alpha, and with premultiplied alpha, a colour whose alpha is zero is added to what's behind it by the ordinary `BlendState.AlphaBlend`. So glowing and normal sprites can share one `SpriteBatch.Begin`:

```csharp file="projects/NeonSwarm/Source/Neon.cs" title="Source/Neon.cs" region="Glowing"
```

`DrawGlowing` draws every object in the game twice: first `glow.png`, a soft white circle, stretched to almost three times the object's size and tinted with its colour at 60% brightness; then the shape itself at full brightness. `Neon.cs` also has three small text and line helpers that the menus use: `DrawLine` stretches a one-pixel texture, `DrawCentered` places text on whole pixels so it stays sharp, and `DrawGlowingText` draws text eight times around itself, faintly, to give it a halo.

> [!NOTE]
> Adding light has a useful side effect: the result is the same in any order. Part 2 uses that to cut the number of draw calls from over a hundred to about ten.

## Step 5: assets

Every scene uses the same fonts, textures and sounds, so they're loaded once, when the game starts, into one class:

```csharp file="projects/NeonSwarm/Source/Assets.cs" title="Source/Assets.cs" region="Assets"
```

The scene manager from the Architecture chapter gives each scene its own `ContentManager`, so a level can unload its own assets when it ends. That's the right design for assets that belong to one scene. These belong to the whole game, so they use the game's `Content` and stay loaded until it closes.

## Step 6: the game class

```csharp file="projects/NeonSwarm/Source/NeonSwarmGame.cs" title="Source/NeonSwarmGame.cs" region="Game"
```

The game class is short because it only does what's shared:

- **It owns the services every scene needs**: the virtual screen, the scene manager, the assets, the sound manager and the high scores. Each scene receives the game in its constructor and uses these properties. That's a direct reference, the simplest option from [Communication](architecture.html#communication): every scene's dependencies are visible in its constructor.
- **It draws everything at 1280×720.** Scenes draw into the virtual screen, which scales the picture to the window, adding bars if the shapes differ. The scenes never need to know the window's real size, and the player can resize the window or go fullscreen without anything moving.
- **It handles the keys that work everywhere:** <kbd>F11</kbd> or <kbd>Alt</kbd>+<kbd>Enter</kbd> for fullscreen, and <kbd>F12</kbd> for a screenshot.

`LoadContent` asks a `FirstScene` method which scene to start with. For now, it's always the title screen; add this method below `Draw`, and part 3 gives it a second choice:

```csharp
private Scene FirstScene() => new TitleScene(this);
```

The fullscreen toggle is the one from [Window and graphics](window-and-graphics.html#fullscreen):

```csharp file="projects/NeonSwarm/Source/NeonSwarmGame.cs" title="Source/NeonSwarmGame.cs" region="Fullscreen"
```

The screenshot code at the end of the file works like Brick Breaker's: it draws one frame a second time into a render target and saves it two frames later (see [Render targets](render-targets.html#more-uses)).

## Step 7: the arena

The arena is a rectangle with a grid inside and a glowing border. The title and game-over screens use it as a background, and in part 2 it becomes the battlefield:

```csharp file="projects/NeonSwarm/Source/World/Arena.cs" title="Source/World/Arena.cs" region="Arena"
```

The arena is 2,000×1,250 pixels, but only the part inside the camera's view is drawn. The grid lines start at the first multiple of 50 inside the visible area, so lines outside the screen aren't sent to the graphics card at all. Every fourth line is brighter, which helps the eye judge distances and speeds. The border is drawn three times, wide and faint, then narrower, then sharp, which makes a simple glow without a shader.

## Step 8: the menus

Every menu accepts the same buttons, so they're defined once:

```csharp file="projects/NeonSwarm/Source/MenuInput.cs" title="Source/MenuInput.cs" region="MenuInput"
```

Without the `AltDown` check, <kbd>Alt</kbd>+<kbd>Enter</kbd> would switch to fullscreen *and* start a game.

The title screen drifts slowly over the arena while it waits:

```csharp file="projects/NeonSwarm/Source/Scenes/TitleScene.cs" title="Source/Scenes/TitleScene.cs" region="TitleScene"
```

The camera is the same `Camera2D` that follows the ship in the game; here it just moves in a slow loop. The game's name uses the 72-point `Logo` font: the 36-point `Title` font drawn twice as large would look blocky (see [Crisp text](text.html#crisp-text)). The "Press Enter" prompt blinks once a second, which keeps it well away from the flashing rates that can be uncomfortable or dangerous (see [Keep it comfortable](game-feel.html#keep-it-comfortable)). The best score's text is built once, in `LoadContent`, instead of formatting a number 60 times a second.

The pause screen is an **overlay**: the scene manager keeps drawing the game below it, but only updates the scene on top, so the game freezes behind a dark veil:

```csharp file="projects/NeonSwarm/Source/Scenes/PauseScene.cs" title="Source/Scenes/PauseScene.cs" region="PauseScene"
```

The music pauses and resumes with the game. In part 2, the game also pauses itself when its window loses focus; while the window is in the background, the pause screen ignores input, and it's still there when the player comes back, so they can continue when they're ready.

## Step 9: high scores

The table holds the five best scores, each with the wave reached and the date:

```csharp file="projects/NeonSwarm/Source/Data/HighScores.cs" title="Source/Data/HighScores.cs" region="HighScores"
```

Some details worth noticing:

- **`[JsonIgnore]` on `Best`.** System.Text.Json saves every public property with a getter, including read-only ones that are calculated from others. Without the attribute, the file would contain a `"Best"` value that's never read back.
- **`Load` tidies the file.** A player can edit the JSON by hand, so the loaded list is sorted and trimmed instead of trusted.
- **`Save` never crashes the game.** The `catch` with a `when` filter catches only the two exceptions a full disk or a read-only folder cause, and the worst outcome is a lost high score.
- **`Folder` can be changed.** The automated tests in part 3 point it at a temporary folder, so testing never touches a player's real scores.

The file uses `JsonFile` from the Saving chapter, so a crash while writing can't damage it. A saved table looks like this:

```json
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

```csharp file="projects/NeonSwarm/Source/Scenes/GameOverScene.cs" title="Source/Scenes/GameOverScene.cs" region="GameOverScene"
```

The optional `recordScore` parameter lets part 3's self-playing mode skip the table. All the numbers are formatted with `CultureInfo.InvariantCulture`. In French, `ToString("N0")` separates thousands with a narrow no-break space, which Space Grotesk doesn't have (see [Numbers and the player's language](text.html#numbers-and-the-players-language)). The date uses the invariant culture too, so it's always `2026-12-21`, whatever the player's calendar settings. The scores are right-aligned by measuring each one, because in this font a 1 is narrower than the other digits. The first 0.8 seconds ignore input, so a player who was pressing buttons when the game ended doesn't skip the screen by accident.

## Try it

The title screen creates a `PlayScene`, which you'll write in part 2. To run what you have now, add a placeholder in `Source/Scenes/PlayScene.cs`:

```csharp
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NeonSwarm;

// A placeholder: part 2 replaces this file.
public class PlayScene : Scene
{
    public PlayScene(NeonSwarmGame game) { }

    public override void Draw(GameTime gameTime, SpriteBatch batch) =>
        GraphicsDevice.Clear(Color.Black);
}
```

Then run `dotnet run --project Platforms/DesktopGL`. The title drifts over the arena with the music playing; <kbd>Enter</kbd> fades to the empty play scene; <kbd>F11</kbd> switches to fullscreen; <kbd>F12</kbd> saves a screenshot to your Pictures folder. Resize the window and notice that the picture scales and gains bars without anything moving.

In [part 2](neon-swarm-2.html), the arena gets a ship, bullets and a swarm.
