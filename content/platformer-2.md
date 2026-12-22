---
title: "Little Blue Hood, part 2: a complete game"
nav: "Part 2: a complete game"
description: Turn the playable levels from part 1 into a finished platformer. Sounds, dust, screen shake and short freezes that react to what happens, a dark mine lit by torches, pixel-art menus and a HUD with Gum, saved results, a program that proves every coin can be reached, and how to draw your own levels with Tiled's terrain brush.
level: intermediate
---

At the end of [part 1](platformer-1.html), you could play three levels from start to finish. It worked, but it was silent, nothing said how many coins you had, and there was no way to pause. This part adds what surrounds a level. The rules don't change by a single line.

> [!TIP]
> The [finished project](downloads/LittleBlueHood.zip) has everything from both parts.

## Step 1: more from the toolkit

Five more classes from earlier chapters go into `Source/Core/`. They get the same `namespace` line as before:

| File | Contents | From |
|---|---|---|
| `ScreenShake.cs` | Shakes the camera, stronger after bigger hits | [Game feel](game-feel.html#screen-shake) |
| `SoundManager.cs` | Volume, pitch variation, overlap limits, music | [Audio](audio.html#a-sound-manager) |
| `UiScreen.cs` | A screen that brings its own UI | [UI](ui.html#ui-and-screens) |
| `ScreenManagerExtensions.cs` | `SwitchTo`: fades from one screen to another | [Architecture](architecture.html#fading-from-one-screen-to-another) |
| `JsonFile.cs` | Writes a file safely and keeps a backup | [Saving](saving.html#saving-without-losing-data) |

## Step 2: particles

Replace the placeholder for `Effects` with the real class, built on [MonoGame.Extended's particles](particles.html):

```csharp file="projects/LittleBlueHood/Source/World/Effects.cs" region="Effects" title="Source/World/Effects.cs"
```

There are two kinds of particles: bits that fly out of things and fall, and dust that stays where it is. Colour, amount and speed are set just before `Trigger`, so one emitter serves the golden bits of a coin, the violet ones of a slime and the red ones of a flag.

`Rotation` is set to zero because the library turns particles at random otherwise. Tilted squares look out of place in a game where every pixel sits on a grid.

## Step 3: light for the mine

The map of the mine has a property of type color, `Darkness`. If a level has one, this part of `LevelView` lays a [light map](render-targets.html#2d-lighting) over the picture. It replaces the placeholder from part 1:

```csharp file="projects/LittleBlueHood/Source/World/LevelView.cs" region="Light" title="Source/World/LevelView.cs"
```

The torches aren't objects. They're ordinary tiles with the class `Torch`, painted on the `Background` layer like any other decoration. The code finds them once, when the level starts. Paint another torch in Tiled, and it shines.

The two sine waves make each flame bigger and smaller by up to four pixels. Their speeds, 9 and 13.7, don't fit together, so the pattern doesn't seem to repeat, and `i` makes sure that the torches don't all flicker at the same time.

> [!IMPORTANT]
> `DrawLight` comes first in `Draw`, before the virtual screen is set. The light map is a render target of its own, and switching between two targets in the middle of a picture [throws away](render-targets.html#the-rules) what was already drawn.

## Step 4: buttons and texts

One class sets up [Gum](ui.html) and decides what buttons and texts look like:

```csharp file="projects/LittleBlueHood/Source/UI/Theme.cs" region="Theme" title="Source/UI/Theme.cs"
```

- **The buttons** use `panel.png`, a frame of 16×16 pixels, as a [nine-slice](ui.html#nine-slice-panels). `BorderScale = 4` draws its border four times as big, because that's the size of the game's own pixels in a 1280×720 window.
- **The texts** are drawn at the full resolution of the window, on top of the finished pixel-art picture. Small text made of big pixels is hard to read.
- **The hard shadow** keeps white text readable in front of white clouds.
- **The last lines** make the fonts of the later screens in advance. Without them, opening the first menu took 80 to 95 milliseconds in my tests, which you'd notice in the middle of a game. With them, it took 7 at most.

The HUD shows the coins and the clock, and for the first two seconds, the name of the level:

```csharp file="projects/LittleBlueHood/Source/UI/Hud.cs" region="Hud" title="Source/UI/Hud.cs"
```

A new text means new work for the layout, so `Update` compares first. The clock needs a new text ten times a second instead of sixty.

## Step 5: the screens

All the menus are a heading over a column of buttons, so that's one class:

```csharp file="projects/LittleBlueHood/Source/Screens/MenuScreen.cs" region="MenuScreen" title="Source/Screens/MenuScreen.cs"
```

The title screen has a button for every level, and behind them, the camera travels slowly through the meadow:

```csharp file="projects/LittleBlueHood/Source/Screens/TitleScreen.cs" region="TitleScreen" title="Source/Screens/TitleScreen.cs"
```

This is where keeping the rules apart pays off for the first time. The title screen creates a `Level` like any other. Nobody presses a key in it, so the hero stands still while the slimes walk about. Showing it takes two lines.

The other two menus lie on top of the game:

```csharp file="projects/LittleBlueHood/Source/Screens/PauseScreen.cs" region="PauseScreen" title="Source/Screens/PauseScreen.cs"
```

```csharp file="projects/LittleBlueHood/Source/Screens/DoneScreen.cs" region="DoneScreen" title="Source/Screens/DoneScreen.cs"
```

## Step 6: remembering the results

The best time and the most coins for every level are saved as [JSON](saving.html):

```csharp file="projects/LittleBlueHood/Source/Progress.cs" region="Progress" title="Source/Progress.cs"
```

```csharp file="projects/LittleBlueHood/Source/Progress.cs" region="ProgressFile"
```

```csharp file="projects/LittleBlueHood/Source/Progress.cs" region="ProgressJson"
```

The results are stored under the names of the levels, not their numbers. If you put a new level between two old ones later, everyone keeps the right results.

## Step 7: the play screen {#the-play-screen}

Now everything comes together. Replace the play screen from part 1:

```csharp file="projects/LittleBlueHood/Source/Screens/PlayScreen.cs" region="Fields" title="Source/Screens/PlayScreen.cs"
```

```csharp file="projects/LittleBlueHood/Source/Screens/PlayScreen.cs" region="Setup"
```

Particles and render targets live in memory that the garbage collector doesn't watch, so `UnloadContent` frees both. I started 300 levels in a row to check: the game used 180 MB after 60 levels, and 184 MB after 300.

### Reacting to events

The level reports what happened. This method decides what that sounds and looks like:

```csharp file="projects/LittleBlueHood/Source/Screens/PlayScreen.cs" region="React"
```

You can read it like a list: a coin makes a sound and golden bits, a slime makes a thud, a bigger burst, a shake and a short freeze. If something doesn't feel right, everything you need to change is in this one place, and you can't break the rules by accident.

### The frame

```csharp file="projects/LittleBlueHood/Source/Screens/PlayScreen.cs" region="Update"
```

When the hero lands on a slime, the level stands still for 0.06 seconds, about four frames. That's [hitstop](game-feel.html#hitstop-and-slow-motion), and it makes a hit feel heavy. But a player who presses jump exactly then would lose that jump, because `Pressed` is only true for one frame. `_jumpPressed |= …` collects the press, and the next real update gets it.

`MoveCamera` stays as it was, and `Draw` gets the shake, the effects and the HUD:

```csharp file="projects/LittleBlueHood/Source/Screens/PlayScreen.cs" region="Draw"
```

## Step 8: the game class

The finished game class has only a few new lines: the sounds and the results, the UI, music, and keys that work on every screen.

```csharp file="projects/LittleBlueHood/Source/LittleBlueHoodGame.cs" region="Game" title="Source/LittleBlueHoodGame.cs" hl="13-14,42-44,50,52-57,59"
```

`ToggleFullscreen` is the method from [Window and graphics](window-and-graphics.html#fullscreen). `FirstScreen` has a small extra that saves a lot of time:

```csharp file="projects/LittleBlueHood/Source/LittleBlueHoodGame.cs" region="FirstScreen"
```

While you work on the third level, you don't want to click through a menu every time you start the game:

```bash
dotnet run --project Platforms/DesktopGL -- --level 3
```

And that's the whole game. On my computer, an update takes 0.02 to 0.05 milliseconds and drawing takes about 0.1, with at most 41 draw calls, so there's room for much bigger levels.

## Can every coin be reached? {#can-every-coin-be-reached}

Is that gap too wide? Can the hero still get to the coin above the spikes? You can find out by playing, but you'd have to do it again after every change to a level, and after every change to the jump.

The rules are a class that takes a `HeroInput` and moves on by one frame. That's all another program needs. So I wrote one that tries *everything*:

```text
start with a list that holds only the beginning of the level
for every situation in the list:
    for each of the six things a player can do (left, right or stay, with or without jump):
        put the hero into the situation, and play four frames
        if the hero reached the door or a coin, or died: write it down
        if this situation is new: add it to the end of the list
```

A *situation* is the hero's position and speed, the timers of the controller, and the place of the platforms. Two situations that are almost the same count as one, or the list would never end. This is called a **breadth-first search**. It finds the shortest way first, and when the list is finished, it has seen every place where the hero can be.

| Level | Situations | Fastest way to the door | All coins, then the door |
|---|---|---|---|
| The Meadow | 598,050 | 21.7 s | 30.5 s |
| The Old Mine | 1,581,971 | 20.3 s | 30.1 s |
| The Tower | 4,063,897 | 17.3 s | 38.1 s |

Together, that's more than six million situations in under 20 seconds, because nothing has to be drawn. The search also knows which situations can't lead to the door, or at least to a new start at the last flag: there are none, so there's no pit where a player is stuck. And it never found the hero inside a wall.

It was worth it. In my first version of the mine, the search reported three coins that nobody could ever have reached: they hung too high above a moving platform. In the picture of the level, they'd looked fine.

The times in the table are a challenge, not a record. The program only changes its mind 15 times a second, and it treats places a few pixels apart as the same. You may well be faster.

> [!NOTE]
> The program is called `LevelCheck`, and it's in [the guide's repository](https://github.com/Polyreef/monogame-field-guide/tree/main/tools/LevelCheck), about 500 lines long. It uses the game's own `Level` class, so it always tests the rules that the game really has.

## Your own level

You can change every level in Tiled, or add one:

1. **Copy a level.** Open `meadow.tmx` and choose **File → Save As…**, in the same folder, for example as `river.tmx`. That way, you keep the layers and the backdrops. The backdrops are placed for a height of 20 tiles, so change only the width at first, with **Map → Resize Map…**.
2. **Name it.** In **Map → Map Properties**, change the property `Title`. For a dark level, add a property `Darkness` of type color.
3. **Paint the ground.** Choose the layer `Ground`, open the **Terrain Sets** view and pick one of the three. With the **Terrain Brush**, hold <kbd>Ctrl</kbd> while you paint: each tile then becomes solid ground, and Tiled chooses the right one of 16 pieces for every edge and corner.
4. **Place single tiles**, such as planks, spikes, crates and torches, with the **Stamp Brush**. Planks and spikes belong on `Ground`, and torches on `Background`.
5. **Place the objects** on the layer `Objects`. Copy existing ones with <kbd>Ctrl</kbd>+<kbd>D</kbd> to keep their class and properties. Every level needs one `PlayerStart` and one `Exit`.
6. **Add the file's name** to `LevelNames` in `Assets.cs`, then start the game with `--level 4`.

As a rule of thumb for this hero: steps of up to three tiles, gaps of up to four, and less when there's both.

> [!TIP]
> A level that teaches is better than a level that tests. Show each new thing where little can go wrong: the meadow's first plank hangs above solid ground, and the first moving platform waits right behind a flag.

## If something doesn't work

| Problem | Fix |
|---|---|
| The buttons don't react | `GumService.Default.Update(gameTime)` must run in every frame, before the screens. |
| The mine is completely black, but the HUD is there | `DrawLight` runs after `BeginDraw`. It must come first. |
| The lights are far away from the torches | The camera's matrix scales for the window. Use the `FixedViewportAdapter`. |
| The game stops for a moment when a menu opens | A font in a new size. Add it to the list at the end of `Theme.SetUp`. |
| The hero doesn't move, and the menus do | The window lost the focus and the game is paused, or `InputHelper.UpdateSetup` is missing. |

## Exercises

1. **An options screen** for the volume, and for people who don't like screen shake. [Neon Swarm](neon-swarm-1.html) has one that you can adapt.
2. **A ghost.** The rules always do the same thing with the same input. Write down the `HeroInput` of every frame, save the list along with the best time, and replay it in a second `Level` while the player plays. Draw that hero half transparent.
3. **A key and a locked door.** The exit only opens once the hero has found a key. Which class do you have to change, and which ones not?
4. **Wall jumps.** `Body.HitWall` already knows when the hero touches a wall. Slide down slowly, and jump away from it. Then check your levels again: which coins are suddenly easy?
5. **A fourth level** that needs only things that already exist. Let someone else play it, watch, and say nothing.

Other platformers whose code you can read are in [Games and projects to explore](projects-to-explore.html#games-with-source-code): *Arid Arnold* turns whole levels around, and MonoGame's own *Platformer 2D* sample is a good comparison to this one.

This game reacts to one player in handmade levels. The [capstone](neon-swarm-1.html) at the end of this guide goes the other way: hundreds of things at once, in an arena that fills itself.
