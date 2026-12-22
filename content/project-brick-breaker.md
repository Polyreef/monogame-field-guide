---
title: "Project: Brick Breaker"
nav: Brick Breaker
description: Build a complete brick-breaking game from an empty template, using everything from the first two parts and three of the community's libraries. Paddle and ball physics, bricks and levels, game states, score and lives, sound and music, sparks, tweens, screen shake, a window of any size and a saved high score.
level: beginner
---

Time to put the pieces together. In this chapter you'll build a complete game: bounce a ball off a paddle to break walls of bricks, across three levels, with a title screen, lives, score, sound, music, sparks and a high score that's saved between sessions.

<figure class="fig"><img src="img/brick-breaker.png" alt="Brick Breaker in action, on level 2: a pyramid of bricks in six rows, red at the top, then orange, yellow, green, blue and purple at the bottom. A few of the blue and purple ones are gone, and blue sparks fly from one that just broke. The ball is in mid-air below it, and the white paddle waits at the bottom. The score bar shows score 2460, best score 0, level 2 and three hearts." width="960" height="540" loading="lazy"><figcaption>The finished game, on its second level.</figcaption></figure>

The game is about 770 lines of C# in seven files, not counting comments and blank lines. Nearly everything in it comes from the earlier chapters, so this is a chance to see how the techniques fit together in a real project, and why each one matters.

> [!TIP]
> **[Download the finished project](downloads/BrickBreaker.zip)** (about {{size:BrickBreaker.zip}}). Run it first to see what you're building: unzip it, open a terminal in the folder and run `dotnet build`, then `dotnet run --project Platforms/DesktopGL`. Then either follow along from an empty project, or read the code with this chapter beside it.

## The plan

| File | Responsibility |
|---|---|
| `BrickBreakerGame.cs` | The `Game` class: loads assets, runs the game states, moves the ball, handles collisions, draws everything |
| `Controls.cs` | Which keys and buttons do what |
| `Paddle.cs` | The paddle: movement |
| `Ball.cs` | The ball: position, velocity, launching, bouncing, speeding up |
| `Bricks.cs` | A brick, and the level layouts that create them |
| `Sparks.cs` | Sparks when a brick breaks |
| `HighScore.cs` | Loading and saving the best score |

Small classes for the things in the game, and one class that runs the rules, is a good structure for small games. The [Architecture](architecture.html) chapter discusses what to do when games grow.

Three libraries do the groundwork, and you've met all of them:

- [Apos.Input](input.html#a-reusable-input-helper) reads the keyboard, the mouse and the gamepads.
- [FontStashSharp](text.html#beyond-spritefont) draws the text.
- [MonoGame.Extended](https://www.monogameextended.net/) checks the [collisions](collision.html#circles), runs the [tweens](animation.html#tweening-from-a-to-b-over-time), throws the sparks and fits the picture to the window.

You won't have to wait until the end to see something. The game runs after steps 2, 3 and 5, and by then it's already playable. The steps after that turn it into the finished game.

## Step 1: the project

Create the project from the template, with the two cross-platform desktop targets:

```bash
dotnet new monogame -n BrickBreaker --Platforms gl vk -G "Brick Breaker"
cd BrickBreaker
```

Both platforms need the same libraries, so [list them once](first-project.html#adding-a-library), in a new file in the `Platforms` folder:

```xml file="projects/BrickBreaker/Platforms/Directory.Build.props" title="Platforms/Directory.Build.props"
```

Copy the assets from the [starter asset pack](downloads/StarterAssets.zip) into `Content/Assets`, keeping these folders:

```text
Content/Assets/
├── Fonts/     SpaceGrotesk-Bold.ttf, OFL.txt
├── Music/     theme.ogg
├── Sounds/    bounce.wav, brick.wav, click.wav, lose.wav, paddle.wav, win.wav
└── Sprites/   ball.png, brick.png, heart.png, paddle.png, pixel.png
```

Then replace `Content/Builder/Builder.cs` with rules for those folders (see [The content pipeline](content-pipeline.html)):

```csharp file="projects/BrickBreaker/Content/Builder/Builder.cs" title="Content/Builder/Builder.cs"
```

Finally, delete `Source/Game1.cs`; you'll write `BrickBreakerGame` instead. Point both `Program.cs` files (in `Platforms/DesktopGL` and `Platforms/DesktopVK`) at it:

```csharp file="projects/BrickBreaker/Platforms/DesktopGL/Program.cs" title="Platforms/DesktopGL/Program.cs"
```

## Step 2: an empty playfield {#step-2-constants-and-assets}

Every file of the game goes into `Source/`. It starts with the `using` lines that you see above its code, and then `namespace BrickBreaker;`, as described in [Adding files and using lines](first-project.html#adding-files).

`Source/BrickBreakerGame.cs` is the biggest file, and you'll write it piece by piece. This is how it starts. Your editor may show some of the lines in grey, because the code that needs them comes later:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Usings"
```

Below that comes the class, with the numbers that define the game's layout. Keeping them in named constants at the top makes the game easy to tune, and the code easier to read than scattered numbers:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Class" braces="open"
```

Everything that follows goes into this class too. C# doesn't care about the order of the methods, so you can add each new piece below the last one.

The sprites are tiny pixel art (the paddle is 32×8 pixels), so everything is drawn at **3 times** its size with point sampling. A whole-number scale keeps every art pixel exactly 3×3 screen pixels (see [Crisp pixel art](drawing-sprites.html#crisp-pixel-art)).

### A window of any size

The window starts at 960×540, a 16:9 size that fits on any screen. But players can drag it bigger or go fullscreen, so the game has to [scale](window-and-graphics.html#resolution-independence). MonoGame.Extended's **`BoxingViewportAdapter`** takes care of that. It finds the biggest 16:9 rectangle that fits into the window, and has a matrix that scales the game up to it. If the window has another shape, black bars fill the rest:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Setup"
```

The rest of the game doesn't notice any of this: its positions always go from (0, 0) to (960, 540). Only three places need the adapter: `Update` and `Draw` call its `Reset` method first, `Draw` passes its matrix to `Begin`, and the mouse position has to be converted. The [Camera](camera.html#one-view-for-every-window-size) chapter explains the details.

The last lines set up Apos.Input, as in the [Input](input.html#a-reusable-input-helper) chapter.

### The first run

A bar at the top and a wall on three sides make the playfield. `FillRectangle` comes from MonoGame.Extended and draws a rectangle without a texture:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="DrawWalls"
```

To see them, the game needs a `LoadContent` and a `Draw`. For now, short ones will do. Put them at the end of the file, under a comment that marks them as temporary. The last `}` closes the class:

```csharp file="snippets/brick-breaker-2-checkpoint/Step2.cs" region="Temporary" title="BrickBreakerGame.cs" braces="open"
```

Now run it. The first line builds the whole solution, which you only need to do once:

```bash
dotnet build
dotnet run --project Platforms/DesktopGL
```

You should see a dark playfield with a lighter wall on the left, the right and the top. Pull at the corner of the window: the picture grows and shrinks with it, and keeps its shape.

## Step 3: the paddle

The paddle has to know what the player wants. As the Input chapter recommends, one class [turns keys into actions](input.html#actions-not-keys), and nothing else in the game mentions a key for moving, starting or pausing:

```csharp file="projects/BrickBreaker/Source/Controls.cs" title="Source/Controls.cs" region="Controls"
```

Each action is an `AnyCondition`, which is true if any of its inputs is. So whatever the player is holding works. The gamepad's Start button has two jobs, but the game always checks `Pause` first while playing, so the two never get in each other's way.

```csharp file="projects/BrickBreaker/Source/Paddle.cs" title="Source/Paddle.cs" region="Paddle"
```

The keyboard and gamepad move the paddle at a certain speed. The mouse sets its position directly, but only in frames when the mouse moved: otherwise a mouse lying still would hold the paddle in place and fight the keyboard. Clamping at the end keeps it between the walls whatever the input did.

`Width`, `Height` and `Bounds` are computed from the texture, so swapping in a bigger paddle sprite just works. `Dip` doesn't change where the paddle *is*, only where it's drawn. You'll use it to make the paddle give way a little when the ball lands on it.

### Try the paddle

Replace the temporary part of `BrickBreakerGame.cs`, from its comment to the end of the file. The new lines are highlighted:

```csharp file="snippets/brick-breaker-3-checkpoint/Step3.cs" region="Temporary" title="BrickBreakerGame.cs" braces="open" hl="2,7-8,11-21,31"
```

Apos.Input reads all devices once per frame, in `UpdateSetup`. `UpdateCleanup` remembers what it read, so that the next frame can tell a new key press from a key that's still down.

Run the game again. The paddle follows the mouse, the arrow keys, <kbd>A</kbd> and <kbd>D</kbd>, and a gamepad, and it stops at the walls. <kbd>Escape</kbd> closes the game.

## Step 4: the ball

```csharp file="projects/BrickBreaker/Source/Ball.cs" title="Source/Ball.cs" region="Ball"
```

The ball's `Position` is its **centre**, and its `Shape` is a circle around it. `Launch` sends it upwards at a random angle between -25° and 25° from vertical, using the angle-to-vector conversion from [Game math](math.html#angles-in-screen-coordinates): `Sin` for x and `-Cos` for y, because 0° means straight up here and screen Y points down.

`SpeedUp` makes the game gradually harder: each brick hit adds 6 pixels per second, up to a maximum. Normalizing the velocity and multiplying by the new speed changes the speed without changing the direction.

`BounceOff` is the heart of the game. MonoGame.Extended describes a [collision](collision.html#pushing-objects-apart) with two vectors, and the ball needs both of them:

- `MinimumTranslationVector` is the shortest way out of the other shape. Adding it to the position puts the ball right next to the thing it hit.
- `Normal` points away from the surface. [Reflecting](math.html#reflection-bouncing) the velocity around it is the bounce. Off a flat side, that just turns one direction around. Off a corner, the ball leaves at a new angle.

The [dot product](math.html#the-dot-product) is negative when two vectors point against each other, which here means "the ball is moving into the surface". Without that check, a ball that still touches a wall one step later would be reflected a second time, back *into* the wall, and would shake inside it.

Corner hits can also send the ball off almost sideways, and then it would bounce between the side walls for a long time. The last lines prevent that: at least 30% of the ball's speed always goes up or down.

The ball needs something to bounce off. For the collisions, each wall is a box. Add them to `BrickBreakerGame`, above the temporary part:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="WallBoxes"
```

## Step 5: bricks and levels

```csharp file="projects/BrickBreaker/Source/Bricks.cs" title="Source/Bricks.cs" region="Brick"
```

There's a single brick texture, a light grey brick, drawn in a different **tint** for each row. Bricks with more hit points are drawn darker, using `Color.Lerp` towards black, and a hit brick flashes white for 0.12 seconds: small touches, but they tell the player what's happening.

Levels are plain text, which makes them easy to design and change:

```csharp file="projects/BrickBreaker/Source/Bricks.cs" region="Levels"
```

`c - '0'` turns the character `'2'` into the number 2: characters are numbers underneath, and the digits are stored in order. Rows nearer the top are worth more points, because they're harder to reach. Adding a level is a matter of adding another array of strings.

### A first small game

A paddle, a ball and bricks: that's enough for a first small game. Replace the temporary part once more:

```csharp file="snippets/brick-breaker-5-checkpoint/Step5.cs" region="Temporary" title="BrickBreakerGame.cs" braces="open" hl="3-5,12-15,24,31-62,71-72,75"
```

The loop over the bricks counts down, because it [removes bricks while it's running](csharp-primer.html#removing-items-while-looping).

Run it, and press <kbd>Space</kbd> or click to launch the ball. Can you clear the screen?

<figure class="fig"><img src="img/brick-breaker-prototype.png" alt="The small version of the game: five rows of bricks in red, orange, yellow, green and blue between dark blue walls. Four of the blue bricks are gone. The ball is on its way down to the white paddle." width="960" height="540" loading="lazy"><figcaption>The game after step 5. The real one looks almost the same, but it plays very differently.</figcaption></figure>

It's playable, but it isn't much fun yet. You can't aim, because the ball leaves the paddle at the angle it came in. The dark bricks should take two hits. There's no score, no sound, and no way to win or lose. The rest of this chapter is about that difference.

## Step 6: game states

Now for the finished game. Delete the temporary part, but keep the `}` at the end of the file.

> [!NOTE]
> The pieces of the finished game depend on each other. `Update`, for example, calls methods that come in later steps. So the next run is at the end of step 13, and until then your editor underlines the names that are still missing. That's normal.

A game is more than its gameplay: there's a title screen, a pause screen, a game over screen. A clean way to organise that is a **state machine**: an enum with one value per situation, and an `Update` that does something different in each. The enum goes above the class:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="States"
```

<figure class="fig diagram">
<svg viewBox="0 0 800 330" role="img" aria-label="Brick Breaker's game states. Title leads to Serving when Space is pressed. Serving leads to Playing when the ball is launched. Playing returns to Serving when the ball is lost with lives left, goes to Game over when the last life is lost, to Level clear when all bricks are broken, and to Victory when the last level is cleared. Level clear leads back to Serving for the next level. Game over and Victory lead to Serving for a new game. Playing and Paused switch back and forth.">
<defs><marker id="bb-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<rect class="box" x="10" y="135" width="120" height="44" rx="8"/><text x="70" y="162" text-anchor="middle" class="mono">Title</text>
<rect class="box" x="200" y="135" width="120" height="44" rx="8"/><text x="260" y="162" text-anchor="middle" class="mono">Serving</text>
<rect class="box hot" x="400" y="135" width="120" height="44" rx="8"/><text x="460" y="162" text-anchor="middle" class="mono">Playing</text>
<rect class="box" x="420" y="250" width="100" height="40" rx="8"/><text x="470" y="275" text-anchor="middle" class="mono">Paused</text>
<rect class="box" x="620" y="40" width="130" height="44" rx="8"/><text x="685" y="67" text-anchor="middle" class="mono">LevelCleared</text>
<rect class="box" x="620" y="135" width="130" height="44" rx="8"/><text x="685" y="162" text-anchor="middle" class="mono">Victory</text>
<rect class="box warm" x="620" y="225" width="130" height="44" rx="8"/><text x="685" y="252" text-anchor="middle" class="mono">GameOver</text>
<path class="line" d="M130 157 H197" marker-end="url(#bb-arr)"/><text x="164" y="148" text-anchor="middle" class="small">start</text>
<path class="line" d="M320 157 H397" marker-end="url(#bb-arr)"/><text x="358" y="148" text-anchor="middle" class="small">launch</text>
<path class="line" d="M420 179 V215 H290 V182" marker-end="url(#bb-arr)"/><text x="355" y="232" text-anchor="middle" class="small">ball lost</text>
<path class="line" d="M460 179 V247" marker-end="url(#bb-arr)"/>
<path class="line" d="M495 250 V182" marker-end="url(#bb-arr)"/>
<path class="line" d="M520 150 L617 70" marker-end="url(#bb-arr)"/>
<path class="line" d="M520 157 H617" marker-end="url(#bb-arr)"/>
<path class="line" d="M520 166 L617 240" marker-end="url(#bb-arr)"/>
<path class="line dash" d="M685 40 V16 H250 V132" marker-end="url(#bb-arr)"/><text x="470" y="11" text-anchor="middle" class="small">next level</text>
<path class="line dash" d="M750 157 H780 V315 H215 V182" marker-end="url(#bb-arr)"/><path class="line dash" d="M750 247 H780"/><text x="500" y="309" text-anchor="middle" class="small">new game</text>
</svg>
<figcaption>Each box is a value of <code>GameState</code>. The serving state can be paused too.</figcaption>
</figure>

The fields that track a game in progress:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Fields"
```

### Loading

The assets need a few fields too, and `LoadContent` loads all of them:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Assets"
```

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Load"
```

The music starts at load time, looping at 35% volume, so it plays from the title screen onwards. The font comes from [FontStashSharp](text.html#beyond-spritefont), which makes the letters of any size from the font file while the game runs.

### The heart of the game

`Update` reads input, then runs the code for the current state:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Update"
```

A few details worth noticing:

- `_stateTimer` counts the seconds since the state changed. The menus ignore input for half a second, so a player who's still hammering Space when they lose doesn't skip straight past the game over screen. The level clear screen moves on by itself after 1.5 seconds.
- The game pauses itself when the window loses focus (`!IsActive`): nobody wants to lose a life while answering a message.
- Tweens, sparks, brick flashes and screen shake keep updating in every state, so effects finish smoothly even when the game is paused or over.

## Step 7: moving the ball

While serving, the ball rides on the paddle. Once it's launched, it moves in **four steps per update**, checking for collisions after each:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="UpdatePlay"
```

At its top speed of 760 pixels per second, the ball moves almost 13 pixels per frame. Bricks are 30 pixels tall, so a single step per frame would usually be fine. But at a low frame rate, or after a hiccup, `dt` gets larger, and the ball could tunnel through a brick or the paddle (see [Tunnelling](collision.html#tunnelling)). Four substeps cost almost nothing and remove the problem.

`PointToScreen` converts the mouse's position in the window to a position in the game.

### Walls

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Walls"
```

Every wall gets the same treatment. `TryGetCollision` says whether the ball overlaps it, and if so, also how, and `BounceOff` does the rest. There's no wall at the bottom: a ball that falls out there costs a life.

### The paddle

If the ball always bounced off the paddle like a wall, the player couldn't aim, and the ball could get stuck in a vertical loop. Instead, the bounce angle depends on **where** the ball hits: the middle sends it straight up, the ends send it off at up to 60°:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="PaddleBounce"
```

The ball only bounces while moving **down**. Without that check, a ball hitting the side of the paddle could bounce repeatedly inside it.

The last lines draw the paddle 6 pixels lower and let a [tween](animation.html#a-small-tween-class) bring it back up within a fifth of a second. You hardly notice it as a movement, but the ball seems to have weight.

### Bricks

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="BrickHits"
```

Bricks stand side by side, so the ball often touches two of them at once. Which one should it bounce off? If it flies up into a flat row, its centre is below one brick, and it only grazes the *corner* of the neighbour. Bouncing off that corner would send it off at an odd angle, as if the row weren't flat. The brick that the ball is **deepest** in is the right one. I tested both ways by aiming a ball at the joint between two bricks. Bouncing off the first brick in the list went wrong in 15% of the shots at top speed. Bouncing off the deepest never did.

Handling only one brick per step is enough. With four steps per frame, the next brick gets its turn almost immediately anyway.

`HitBrick` takes a broken brick out of the list. That's safe here, because the loop over the bricks is already finished. (Inside a `foreach`, it would crash the game with an `InvalidOperationException`.) When the list is empty, the level is cleared.

## Step 8: the flow of a game

These small methods move the game between states. Each one does one job, so the state changes read almost like a description of the rules:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Flow"
```

Every message on the screen pops up with a little swing, thanks to the tween in `SetState`. It changes `MessageScale` from 0.6 to 1, and [`BackOut`](animation.html#tweening-from-a-to-b-over-time) goes a bit too far before it settles. The tweener finds the field by its name, which only works with public ones.

New bricks don't simply appear. They fall into place, column by column:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="DropBricks"
```

Each brick gets its own tween. The further right it is, the longer its `delay`, and that makes the wave. `Drop` only affects drawing, so the ball could already hit the bricks while they're still falling, but it can't get there in time.

## Step 9: drawing

Drawing happens in two batches. The first draws the game world in crisp pixel art, with a **transform matrix** that offsets everything by the screen shake and then scales it to the window. The second draws the text without the shake, so that it stays readable:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Draw"
```

**Screen shake** is one of the cheapest and most effective ways to make an event feel powerful. When a life is lost, `_shake` is set to 10 pixels, and every frame draws the world at a random offset while `Update` shrinks it back to zero within a quarter of a second. The hearts are part of the world, so they shake when you lose one. The background is 20 pixels bigger than the screen on every side, so the shake never shows what's behind it. The [Game feel](game-feel.html) chapter has much more on this kind of polish.

The line with `GraphicsDevice.BlendState` belongs to the sparks: MonoGame.Extended looks there to find out how to fade them.

The order matters as well. `DrawWalls` comes after the bricks, so new bricks fall out from behind the score bar.

The score bar shows the score with leading zeros (`D6`), the best score, the level and one heart per life:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Hud"
```

The messages for each state are drawn on top, with a shadow for readability. Blinking text uses `_stateTimer`: `(int)(_stateTimer * 2) % 2` switches between 0 and 1 every half second.

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Overlay"
```

### Fullscreen

F11 switches to [borderless fullscreen](window-and-graphics.html#fullscreen) and back. The viewport adapter notices the new size by itself:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Fullscreen"
```

## Step 10: sound

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Sound"
```

Three small touches from the [Audio](audio.html) chapter make the sound effects feel alive:

- A **random pitch variation** of ±5% on bounces.
- **Panning** that follows the ball across the screen, softened so a sound never comes from one speaker only.
- A **rising pitch** for consecutive brick hits (in `HitBrick`): each brick broken without touching the paddle sounds a little higher, which makes a lucky streak feel exciting. The combo resets when the ball touches the paddle.

## Step 11: particles

```csharp file="projects/BrickBreaker/Source/Sparks.cs" title="Source/Sparks.cs" region="Sparks"
```

Each broken brick bursts into 16 sparks of its own colour that fly out, fall and fade. You describe *how* they behave, and MonoGame.Extended's particle system does the rest. The **emitter** creates the sparks: how many, how fast, how big and how long they live. Its **modifiers** change them while they fly: one is gravity, the other lowers their opacity as they get older.

One effect is enough for all bricks. `Trigger` throws a new burst while the old ones are still in the air. The [Particles](particles.html) chapter shows what else the system can do, from fire to smoke.

## Step 12: the high score

```csharp file="projects/BrickBreaker/Source/HighScore.cs" title="Source/HighScore.cs" region="HighScore"
```

The score is saved as plain text in the player's local application data folder (`%LOCALAPPDATA%` on Windows, `~/.local/share` on Linux, `~/Library/Application Support` on macOS). Notice the error handling: a missing, unreadable or read-only file must never crash the game; at worst, the high score is lost. The [Saving](saving.html) chapter covers saving more complex data, safely.

## Step 13: a screenshot key

<kbd>F12</kbd> saves a picture of the game in your Pictures folder, which is handy when you want to show it to somebody. This is the last piece of the class:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Screenshots"
```

The idea is from [Render targets](render-targets.html#more-uses). The game draws the frame a second time, but into a texture instead of the window, and then saves that texture as a PNG file. On DesktopVK, reading the texture straight away gave me an empty picture. That's why `SaveScreenshotWhenReady` waits two frames.

## Run and test it

```bash
dotnet build
dotnet run --project Platforms/DesktopGL
dotnet run --project Platforms/DesktopVK     # the Vulkan version
```

Play it through. While developing a game like this, test the edge cases deliberately: let the ball fall while it's touching a wall, hit the paddle with its very edge, pause during the level clear message, lose the last life on the last brick, make the window tall and narrow. Bugs live in the edges.

You can also let the computer play. I tested this game with a small program that moves the paddle under the ball, and ran it as fast as the computer could: an hour of game time took about five seconds. In three hours, the ball never got stuck and never left the playfield. The [Debugging](debugging.html#automated-tests) chapter shows how to test a game's rules automatically.

## Ideas to extend it

Changing a finished game is the best way to learn. Some ideas, roughly from easiest to hardest:

1. **More levels.** Design two new layouts. Try an unbreakable brick type (for example `#`), and make sure the level can still be cleared.
2. **Lives as a reward.** Grant an extra life every 5,000 points, with a sound.
3. **Rumble.** Make the gamepad vibrate briefly when a life is lost (see [Rumble](input.html#rumble)).
4. **A trail.** Give the ball a second particle effect that leaves a fading trail behind it.
5. **Power-ups.** Let broken bricks sometimes drop a capsule that falls; catching it with the paddle makes the paddle wider for 10 seconds, or slows the ball down.
6. **Multi-ball.** A power-up that splits the ball into three. You'll need a `List<Ball>` instead of a single ball, and a life is only lost when the last ball falls.
7. **Touch controls.** After reading [Mobile, consoles and the web](mobile-console-web.html), add an Android version where dragging a finger moves the paddle.
