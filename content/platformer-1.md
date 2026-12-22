---
title: "Little Blue Hood, part 1: a level you can play"
nav: "Part 1: the level"
description: Build a complete platformer with the tools that MonoGame developers commonly use. Levels as Tiled maps, characters as Aseprite files, and five community libraries. Part 1 makes three levels you can play, with collisions against tiles, planks and moving platforms, a hero that's fun to control, slimes, coins, checkpoints, and a camera with backdrops that scroll at different speeds.
level: intermediate
---

The chapters before this one each covered one subject: cameras, tilemaps, particles, menus, saving. This project puts them together into a platformer with three levels. It's set up the way many MonoGame games are: the levels are Tiled maps, the characters are Aseprite files, libraries do the common jobs, and your own code is what makes the game *yours*. (For this guide, a script wrote the levels and pictures in the formats of these two programs.)

<figure class="fig"><img src="img/platformer.png" alt="The first level of Little Blue Hood, in pixel art. A small hero in a blue hood and a red scarf jumps above a wooden plank and has just collected a coin. Two more planks with coins hang lower at the sides. Two purple slimes walk on the grass below, next to a red mushroom. Behind them are green trees, blue mountains and clouds. The HUD shows 27 of 33 coins and a time of 24.2 seconds." width="1280" height="720" loading="lazy"><figcaption>The meadow, the first of three levels.</figcaption></figure>

The game's own code is about 1,340 lines of C# in 19 files, not counting comments and blank lines. Another 400 lines come from earlier chapters.

> [!TIP]
> **[Download the finished project](downloads/LittleBlueHood.zip)** (about {{size:LittleBlueHood.zip}}) and play it first: unzip it, open a terminal in the folder and run `dotnet build`, then `dotnet run --project Platforms/DesktopGL`. You can type the game in as you read, or read the finished code beside the chapters. Each of the two parts ends with a version that runs.

## The game

Run with the arrow keys, <kbd>A</kbd> and <kbd>D</kbd> or the left stick, and jump with <kbd>Space</kbd>, <kbd>W</kbd>, <kbd>Up</kbd> or the A button. Hold the button for a higher jump. Every level ends at a door.

| Thing | What it does |
|---|---|
| Coins | There are 84 in the three levels, and some are hard to reach. |
| Planks | Jump up through them, and land on top. |
| Moving platforms | Go back and forth, and take you along. |
| Slimes | Walk around. Jump on them, but don't touch them from the side. |
| Spikes | Don't touch them at all. |
| Flags | Checkpoints: after a mistake, you start again at the last one you touched. |

There are no lives. A mistake costs you the way back from the last flag, while the clock keeps running, and the best time for every level is saved. For a small game about running and jumping, that's punishment enough.

<figure class="fig"><img src="img/platformer-levels.png" alt="Two more levels. Left: a dark cave in blue tones, lit only around the hero, who stands on a moving platform, and around a torch on the wall. Right: a brick tower at dusk, with a small house with a red roof and a door on top, and the hero running towards it." width="1296" height="360" loading="lazy"><figcaption>The old mine and the tower.</figcaption></figure>

## The plan

The most important decision comes before the first line of code: **the rules know nothing about pictures and sounds**. A class called `Level` moves everything, decides what touches what, and reports what happened. Others listen and react:

<figure class="fig diagram">
<svg viewBox="0 0 760 250" role="img" aria-label="The play screen is in the middle. It sends the player's input to the level, on the right, which holds the rules. The level sends events back, such as a coin was taken or the hero died. The play screen passes those on as sounds, particles and screen shake, on the left. Below, the level view reads the level and draws it.">
<rect class="box hot" x="290" y="40" width="180" height="58" rx="8"/><text x="380" y="66" text-anchor="middle" class="mono">PlayScreen</text><text x="380" y="85" text-anchor="middle" class="small">connects everything</text>
<rect class="box" x="570" y="40" width="170" height="58" rx="8"/><text x="655" y="66" text-anchor="middle" class="mono">Level</text><text x="655" y="85" text-anchor="middle" class="small">the rules</text>
<rect class="box" x="20" y="40" width="170" height="58" rx="8"/><text x="105" y="66" text-anchor="middle" class="small">sounds, particles,</text><text x="105" y="84" text-anchor="middle" class="small">screen shake</text>
<rect class="box" x="290" y="170" width="180" height="58" rx="8"/><text x="380" y="196" text-anchor="middle" class="mono">LevelView</text><text x="380" y="215" text-anchor="middle" class="small">camera and drawing</text>
<path class="line hot" d="M470 58 H566" marker-end="url(#p1-arr)"/><text x="520" y="34" text-anchor="middle" class="small">input</text>
<path class="line" d="M570 82 H474" marker-end="url(#p1-arr)"/><text x="520" y="118" text-anchor="middle" class="small">events</text>
<path class="line" d="M290 69 H194" marker-end="url(#p1-arr)"/>
<path class="line dash" d="M655 98 V199 H474" marker-end="url(#p1-arr)"/><text x="565" y="190" text-anchor="middle" class="small">reads what's where</text>
<path class="line" d="M380 98 V166" marker-end="url(#p1-arr)"/>
<defs><marker id="p1-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
</svg>
<figcaption>The level doesn't know who is listening, or whether anyone is watching.</figcaption>
</figure>

You'll feel the benefit in part 2: a program plays millions of moves in seconds, to prove that every coin can be reached, by using the level without its view.

```text
Source/
├── LittleBlueHoodGame.cs   the window, and what all screens share
├── Assets.cs               every level, picture and sound, loaded once
├── Progress.cs             part 2: the best results, saved as JSON
├── Core/                   ten small classes, nine from earlier chapters
├── World/
│   ├── Level.cs            the rules
│   ├── LevelTiles.cs       what each tile does
│   ├── Body.cs             running, falling and landing
│   ├── Platform.cs         moving platforms
│   ├── Hero.cs
│   ├── Slime.cs
│   ├── LevelView.cs        the camera and the drawing
│   └── Effects.cs          part 2: particles
├── Screens/
│   ├── PlayScreen.cs       the game itself
│   └── ...                 part 2: title, pause and "well done"
└── UI/                     part 2: the look of the menus, and the HUD
```

## Step 1: the project

Create the project with both desktop platforms:

```bash
dotnet new monogame -n LittleBlueHood --Platforms gl vk -G "Little Blue Hood"
cd LittleBlueHood
```

The libraries for the game go into [one file for both platforms](first-project.html#adding-a-library):

```xml file="projects/LittleBlueHood/Platforms/Directory.Build.props" title="Platforms/Directory.Build.props"
```

| Library | What it does in this game | Chapter |
|---|---|---|
| **MonoGame.Extended** | Loads and draws the levels; the camera, the screens and the particles | [Tilemaps](tilemaps.html), [Camera](camera.html) |
| **MonoGame.Aseprite** | Loads and plays the animations | [Animation](animation.html#animations-from-aseprite) |
| **Apos.Input** | Keyboard and gamepads | [Input](input.html) |
| **Gum**, with KernSmith | The menus and the HUD (part 2) | [UI](ui.html) |

Two of them also have a part that works while the content is built:

```bash
dotnet add Content package MonoGame.Extended.Content.Pipeline --version {{lib:MonoGame.Extended.Content.Pipeline}}
dotnet add Content package MonoGame.Aseprite.Content.Pipeline --version {{lib:MonoGame.Aseprite.Content.Pipeline}}
```

Delete `Source/Game1.cs` and `Content/Assets/readme.txt`. Then copy these from the [starter asset pack](downloads/StarterAssets.zip) into `Content/Assets`:

```text
Content/Assets/
├── Fonts/     SpaceGrotesk-Bold.ttf, SpaceGrotesk-Medium.ttf and OFL.txt
├── Hood/      the whole folder, with its Maps folder
├── Music/     theme.ogg
└── Sounds/    click, coin, hit, jump, lose, powerup and win (.wav)
```

The rules in `Builder.cs` name the importers for the maps and the animations. Everything else uses the defaults:

```csharp file="projects/LittleBlueHood/Content/Builder/Builder.cs" title="Content/Builder/Builder.cs"
```

The pictures next to the maps have no rule of their own. The importer finds them through the maps, and builds them along with them.

Both `Program.cs` files start the game class that you'll write in step 8:

```csharp file="projects/LittleBlueHood/Platforms/DesktopGL/Program.cs" title="Platforms/DesktopGL/Program.cs and Platforms/DesktopVK/Program.cs"
```

## Step 2: the toolkit

Four classes from earlier chapters go into `Source/Core/`. Copy each one there. All files of the game start with their `using` lines and then `namespace LittleBlueHood;` ([how to add a file](first-project.html#adding-files)):

| File | Contents | From |
|---|---|---|
| `VirtualScreen.cs` | Draws the game at 320×180 and scales it to the window | [Render targets](render-targets.html#resolution-independence) |
| `FixedViewportAdapter.cs` | Tells the camera the size of that small picture | [Render targets](render-targets.html#a-camera-in-the-virtual-screen) |
| `LightMap.cs` | Darkness and lights, for the mine in part 2 | [Render targets](render-targets.html#2d-lighting) |
| `PlatformerController.cs` | Running and jumping that feels good, and its settings | [Game feel](game-feel.html#responsive-controls) |

The fifth class is new, because every game has its own controls:

```csharp file="projects/LittleBlueHood/Source/Core/Controls.cs" title="Source/Core/Controls.cs" region="Controls"
```

`AnyCondition` is Apos.Input's way of saying "any of these". The stick isn't a button, so `Movement` reads it on its own: pushed halfway, it makes the hero run at half speed.

## Step 3: a level in Tiled

Open `Content/Assets/Hood/Maps/meadow.tmx` in [Tiled](https://www.mapeditor.org/) and look around. If you don't have Tiled yet, you can still follow along: here's the beginning of the level, with the names that the game looks for.

<figure class="fig"><img src="img/platformer-map.png" alt="The first 40 columns of the meadow with a grid over them. Labels in dark blue name the objects: PlayerStart at the hero's feet, and Coin above a hill, above a plank, above a pit and above some crates. Labels in yellow name the properties of tiles: Solid for the ground, OneWay for a wooden plank and Deadly for the spikes in the pit." width="1280" height="384" loading="lazy"><figcaption>Dark labels are the classes of objects, and yellow labels are the properties of tiles.</figcaption></figure>

**The layers**, from back to front:

| Layer | Kind | What it's for |
|---|---|---|
| `Sky`, `Clouds`, `Mountains`, `Trees` | Image layers | The backdrop. Each has its own **parallax factor**: 0 stands still, 1 moves with the level, and the trees are at 0.4. **Repeat X** makes a small picture as wide as the level. |
| `Walls`, `Background` | Tile layers | Things to look at behind the hero: the walls of houses, signs, torches, the door |
| `Ground` | Tile layer | The only layer with collisions |
| `Objects` | Object layer | Where everything starts |
| `Front` | Tile layer | Grass and mushrooms *in front of* the hero |

The mountains and trees are drawn in light grey, and each map colours them with the layer's **Tint Color**: green trees in the meadow, violet ones at dusk at the tower. The game never mentions the backdrops at all. The library draws image layers with their parallax, tint and repetition by itself.

**The objects** have a class, and some have properties:

| Class | Shape | Properties |
|---|---|---|
| `PlayerStart`, `Coin`, `Checkpoint` | Point | |
| `Slime` | Point | `Speed`, in pixels per second |
| `Platform` | Rectangle, where it starts | `MoveX` and `MoveY`, how far it goes, in pixels; `Seconds`, for one way |
| `Exit` | Rectangle, the door | |

**The tiles** have three properties of type bool: `Solid`, `OneWay` for planks and `Deadly` for spikes. In code, that's an enum with the same names:

```csharp file="projects/LittleBlueHood/Source/World/LevelTiles.cs" region="Kinds" title="Source/World/LevelTiles.cs"
```

The [Tilemaps](tilemaps.html#colliding-with-tiles) chapter had a class that collected all the solid tiles around the player in a list. Now there are three kinds of tiles, and a simpler question will do: *is there a tile of this kind in this area?*

```csharp file="projects/LittleBlueHood/Source/World/LevelTiles.cs" region="LevelTiles" title="Source/World/LevelTiles.cs"
```

- **The constructor** looks up the properties once. `kind.ToString()` gives `"Solid"`, `"OneWay"` or `"Deadly"`, so the names in Tiled and in the enum have to match exactly.
- **The indexer** answers for places outside the map too: walls at the sides, nothing above and below.
- **`Find`** has to be careful with edges. Someone who stands on the ground touches it without being *in* it, and a tile that's only touched must not count. That's why the right and bottom sides are rounded up before subtracting one.

## Step 4: running and landing

The hero and the slimes share one class for movement. It knows a position, a speed and a size, and how to move through a level without going through walls. Like most of the bigger classes, it comes in several parts. The first part is the class itself. The later ones, with the same file name above them, go inside it, before its last `}`:

```csharp file="projects/LittleBlueHood/Source/World/Body.cs" region="Body" title="Source/World/Body.cs"
```

The position is the middle of the feet, not a corner. That's the point that stands on things, it's the point you place in Tiled, and a sprite of any size can be drawn from there.

```csharp file="projects/LittleBlueHood/Source/World/Body.cs" region="Move"
```

This is the method from [Collision](collision.html#movement-that-slides-along-walls), adapted to tiles: move sideways and fix that, then move up or down and fix that. `is { } wall` means "if it's not null, call it `wall`".

One tile is enough to fix each step, even if the body overlaps two of them at once. Both belong to the same wall, so both have their edge in the same place. That's only true as long as nothing moves further than a tile in one frame. The hero never falls faster than 300 pixels per second, which is 5 pixels per frame, so there's plenty of room.

### Planks

You can jump up through a plank, and land on it from above. The rule for that sounds simple, but one word in it matters: a plank catches you if your feet *were* above it before this frame, and are below it now.

<figure class="fig diagram">
<svg viewBox="0 0 760 220" role="img" aria-label="Three small scenes with a plank and a hero's body before and after one frame. Falling: the feet were above the plank and are now below it, so the plank catches the body. Rising: the feet were below the plank, so nothing happens. Falling past the end: the feet were already below the plank's top before, so the body keeps falling, although it overlaps the plank.">
<text x="125" y="24" text-anchor="middle" class="small">Falling: lands</text>
<rect class="line dash" x="106" y="40" width="38" height="52"/><rect class="box hot" x="106" y="80" width="38" height="52"/>
<path class="line" d="M45 112 H205" stroke-width="6"/><path class="line hot" d="M160 92 V130" marker-end="url(#p1-arr2)"/>
<text x="125" y="160" text-anchor="middle" class="small muted">feet were above it</text>
<text x="380" y="24" text-anchor="middle" class="small">Rising: passes through</text>
<rect class="line dash" x="361" y="112" width="38" height="52"/><rect class="box hot" x="361" y="72" width="38" height="52"/>
<path class="line" d="M300 112 H460" stroke-width="6"/><path class="line hot" d="M415 160 V122" marker-end="url(#p1-arr2)"/>
<text x="380" y="190" text-anchor="middle" class="small muted">feet were below it</text>
<text x="635" y="24" text-anchor="middle" class="small">Falling past the end: falls on</text>
<rect class="line dash" x="566" y="76" width="38" height="52"/><rect class="box hot" x="584" y="84" width="38" height="52"/>
<path class="line" d="M600 112 H740" stroke-width="6"/><path class="line hot" d="M560 142 L596 158" marker-end="url(#p1-arr2)"/>
<text x="635" y="190" text-anchor="middle" class="small muted">feet were already below its top</text>
<defs><marker id="p1-arr2" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="var(--cf)"/></marker></defs>
</svg>
<figcaption>Dashed: before this frame. Filled: after it. The question is always where the feet <em>were</em>.</figcaption>
</figure>

If you only ask whether the body overlaps the plank while falling, you get the classic bug: the hero jumps, doesn't quite make it, and is pulled up onto the plank as soon as the fall begins.

```csharp file="projects/LittleBlueHood/Source/World/Body.cs" region="Planks"
```

### Moving platforms

A platform follows the same rule, with one difference: it has moved in this frame too. So it remembers where its top was before:

```csharp file="projects/LittleBlueHood/Source/World/Platform.cs" region="Platform" title="Source/World/Platform.cs"
```

A body that lands on a platform keeps it in `_carrier`, and adds the platform's `Step` to its own movement in the next frame. That's all it takes to ride along, sideways and upwards. For this to work, the platforms have to move *before* everyone who stands on them, and `Level` takes care of that.

> [!NOTE]
> These platforms are only solid from above. If you want solid blocks that push the hero aside, or squash them against a wall, read [Celeste & TowerFall Physics](https://maddymakesgames.com/articles/celeste_and_towerfall_physics/) by Maddy Thorson. In those games, everything moves in whole pixels, one at a time, and the blocks know who's riding on them.

## Step 5: the hero

The player's wishes for one frame fit into a small struct:

```csharp file="projects/LittleBlueHood/Source/World/Hero.cs" region="HeroInput" title="Source/World/Hero.cs"
```

The hero doesn't ask the keyboard. It's told what to do, and it doesn't matter whether that comes from a key, a stick or a program that tests the levels.

```csharp file="projects/LittleBlueHood/Source/World/Hero.cs" region="Hero" title="Source/World/Hero.cs"
```

The numbers in `Settings` and the shapes of the levels belong together. I measured a jump with these: it's 54 pixels high and covers 72 pixels at full speed. So in the levels, steps are at most three tiles high, and gaps are up to four tiles wide. If you change the numbers, measure again before you draw a level.

The five animations are tags in one Aseprite file, `hero.aseprite`: `Idle`, `Run`, `Jump`, `Fall` and `Hurt`. The library turns each into an `AnimatedSprite`.

```csharp file="projects/LittleBlueHood/Source/World/Hero.cs" region="HeroUpdate"
```

The controller from [Game feel](game-feel.html#responsive-controls) decides how fast the hero *wants* to go, with coyote time, jump buffering and short hops. The body finds out where that leads. The speed is handed from one to the other and back, so a wall that stops the body also stops the controller.

`Play` starts an animation at its first frame, but does nothing if it's already playing. That's why `Show` stops the old animation first: the next jump then starts at the beginning, and not where the last one ended.

```csharp file="projects/LittleBlueHood/Source/World/Hero.cs" region="HeroDeath"
```

```csharp file="projects/LittleBlueHood/Source/World/Hero.cs" region="HeroDraw"
```

`_stretch` makes the hero tall and thin when jumping and flat when landing, as in [Squash and stretch](game-feel.html#squash-and-stretch). The origin is at the feet, so they stay on the ground.

## Step 6: slimes

A slime has a body too, so there isn't much left to write:

```csharp file="projects/LittleBlueHood/Source/World/Slime.cs" region="Slime" title="Source/World/Slime.cs"
```

It turns around when it runs into a wall, or when the tile in front of its feet is empty. A squashed slime stays for half a second, so that you can enjoy it.

## Step 7: the rules

`Level` reads the objects from the map and creates what they stand for:

```csharp file="projects/LittleBlueHood/Source/World/Level.cs" region="Level" title="Source/World/Level.cs"
```

The coins and flags are only positions. They don't do anything by themselves, so they don't need a class.

```csharp file="projects/LittleBlueHood/Source/World/Level.cs" region="LevelUpdate"
```

The order is deliberate: platforms before the bodies that stand on them, and all movement before anyone checks what touches what. The door comes last. Someone who reaches it and touches a spike in the same frame has *not* made it.

```csharp file="projects/LittleBlueHood/Source/World/Level.cs" region="Collect"
```

The loop over the coins runs backwards, because removing an item moves all the later ones forward by one. `?.Invoke` calls an event only if someone is listening.

```csharp file="projects/LittleBlueHood/Source/World/Level.cs" region="TouchSlimes"
```

Falling onto a slime squashes it, and anything else costs you. Checking only the direction of the movement is generous: you can hit a slime with the side of a foot, as long as you're on your way down. Players don't notice this kind of generosity, but they do notice when it's missing.

```csharp file="projects/LittleBlueHood/Source/World/Level.cs" region="TouchDanger"
```

The box for spikes is even kinder: 6 by 2 pixels, in the middle of a hero who's 14 pixels high.

## Step 8: showing the level

`LevelView` has the camera and does all the drawing:

```csharp file="projects/LittleBlueHood/Source/World/LevelView.cs" region="LevelView" title="Source/World/LevelView.cs"
```

The names of the layers aren't in the code. Everything below `Objects` in Tiled is behind the hero, and everything above it is in front. You can add, rename or move layers in Tiled, and the game follows.

### Following the hero

```csharp file="projects/LittleBlueHood/Source/World/LevelView.cs" region="LookAt"
```

The comment describes a problem that's hard to find if you don't know it. The hero runs 1.83 pixels per frame, and the camera follows a few pixels behind at the same speed. If each is rounded to whole pixels on its own, one of them may already have jumped to the next pixel when the other hasn't, and in the next frame it's the other way round. I counted it in a run through all three levels: the hero turned around on the screen 895 times when both were rounded separately, and 353 times with this code. The ones that remain are real, from speeding up, stopping and turning.

```csharp file="projects/LittleBlueHood/Source/World/LevelView.cs" region="ViewUpdate"
```

`Drift` is a property that I made up, and in the meadow, the `Clouds` layer has it. That's the nice thing about custom properties: with two lines of code, every layer in every map can move by itself.

```csharp file="projects/LittleBlueHood/Source/World/LevelView.cs" region="ViewDraw"
```

The renderer calls `Begin` and `End` itself, so the picture is made of separate batches: the layers behind, the characters, the layers in front. `VirtualScreen` then scales the finished picture up to the window.

Two things in this class wait for part 2: the light and the particles. Give them placeholders for now. This goes at the end of `LevelView`:

```csharp file="snippets/platformer-1-checkpoint/Stubs.cs" region="Light" title="Source/World/LevelView.cs"
```

```csharp file="snippets/platformer-1-checkpoint/Effects.cs" region="Effects" title="Source/World/Effects.cs"
```

## Step 9: putting it together

All the assets are loaded once, when the game starts:

```csharp file="projects/LittleBlueHood/Source/Assets.cs" region="Assets" title="Source/Assets.cs"
```

The line about parallax makes up for a small difference between two programs. Tiled moves the backdrops depending on where the *middle* of the view is, and MonoGame.Extended {{lib:MonoGame.Extended}} uses its upper left corner. Without the correction, the mountains would be in a different place in the game than in the editor.

The game class creates what the screens share, and shows the first screen:

```csharp file="snippets/platformer-1-checkpoint/LittleBlueHoodGame.cs" region="Game" title="Source/LittleBlueHoodGame.cs"
```

This is a first version, and so is the play screen. It connects the controls, the level and the view, and starts the next level when the hero reaches the door:

```csharp file="snippets/platformer-1-checkpoint/PlayScreen.cs" region="PlayScreen" title="Source/Screens/PlayScreen.cs"
```

```csharp file="projects/LittleBlueHood/Source/Screens/PlayScreen.cs" region="MoveCamera" title="Source/Screens/PlayScreen.cs"
```

A camera that copies every movement of the hero makes people seasick. This one is calm for three reasons. It looks ahead, so there's more to see in the direction of the run. It goes its way in small shares, so sudden movements become soft ones. And it ignores jumps, because the ground doesn't move when you jump: it only follows up or down once the hero has landed somewhere else, or gets too close to the edge of the view.

Run it:

```bash
dotnet run --project Platforms/DesktopGL
```

You can now play all three levels, one after the other. <kbd>Escape</kbd> closes the game.

## If something doesn't work

| Problem | Fix |
|---|---|
| `ContentLoadException` for `Hood/Maps/meadow` | The rule for the maps is missing or doesn't name its importer. Look for `Importer: Not found` in the output of the build. |
| `The map has no PlayerStart object.` | The object's **Class** must be exactly `PlayerStart`. Its *name* doesn't matter. |
| The hero falls through the ground | The tile's property must be called `Solid` and be ticked, and the tile must be on the `Ground` layer. |
| `Tilemap`, `SpriteSheet` or `AnimatedSprite` is ambiguous | MonoGame.Extended and MonoGame.Aseprite both have classes with these names. Choose one with a line such as `using AnimatedSprite = MonoGame.Aseprite.AnimatedSprite;`. |
| Everything is tiny, in the upper left corner | `EndDraw` is missing, or the camera uses an adapter that scales. |
| The hero slides off a moving platform | The platforms must be updated before the hero. |

## Exercises

1. **A different hero.** Change `RunSpeed`, `JumpSpeed` and `Gravity`, and see which parts of the levels become easy, hard or impossible.
2. **A faster slime.** Open a map in Tiled and change a slime's `Speed` to 60. Which other values can you change without touching the code?
3. **A spring.** Add a point with the class `Spring` to a map, collect the springs in `Level` like the flags, and call `Hero.Bounce(true)` when the hero lands on one. Then give `Bounce` a parameter for the strength.
4. **Falling platforms.** Add a `Falls` property to platforms. When the hero has stood on such a platform for half a second, it falls, and it comes back two seconds later.

Next: [Part 2](platformer-2.html) adds everything that surrounds a level: sounds and effects, light for the mine, menus, saved results, and a program that checks whether the levels can be finished.
