---
title: "Project: Brick Breaker"
nav: Brick Breaker
description: Build a complete brick-breaking game from an empty template, using everything from the first two parts. Paddle and ball physics, bricks and levels, game states, score and lives, sound and music, particles, screen shake and a saved high score.
level: beginner
---

Time to put the pieces together. In this chapter you'll build a complete game: bounce a ball off a paddle to break walls of bricks, across three levels, with a title screen, lives, score, sound, music, particle effects and a high score that's saved between sessions.

<figure class="fig"><img src="img/brick-breaker.png" alt="Brick Breaker in action: rows of red, orange, yellow, green and blue bricks at the top, many of them broken, with red sparks flying from a brick that just broke in the top-left corner. The ball is in mid-air and the white paddle is at the bottom. The score bar shows score 790, best score 0, level 1 and three hearts." width="960" height="540" loading="lazy"><figcaption>The finished game, captured with its built-in F12 screenshot key.</figcaption></figure>

The game is about 700 lines of C# in seven files, not counting comments and blank lines. Everything in it comes from the earlier chapters, so this is a chance to see how the techniques fit together in a real project, and why each one matters.

> [!TIP]
> **[Download the finished project](downloads/BrickBreaker.zip)** (about 800 KB). Run it first to see what you're building: unzip it, open a terminal in the folder, and run `dotnet run --project Platforms/DesktopGL`. Then either follow along from an empty project, or read the code with this chapter beside it.

## The plan

| File | Responsibility |
|---|---|
| `BrickBreakerGame.cs` | The `Game` class: loads assets, runs the game states, moves the ball, handles collisions, draws everything |
| `Paddle.cs` | The paddle: input and movement |
| `Ball.cs` | The ball: position, velocity, launching, speeding up |
| `Bricks.cs` | A brick, and the level layouts that create them |
| `Particles.cs` | Sparks when a brick breaks |
| `HighScore.cs` | Loading and saving the best score |
| `Input.cs` | The [Input helper](input.html#a-reusable-input-helper) |

Small classes for the things in the game, and one class that runs the rules, is a good structure for small games. The [Architecture](architecture.html) chapter discusses what to do when games grow.

## Step 1: the project

Create the project from the template, with the two cross-platform desktop targets:

```bash
dotnet new monogame -n BrickBreaker --Platforms gl vk -G "Brick Breaker"
cd BrickBreaker
```

Copy the assets from the [starter asset pack](downloads/StarterAssets.zip) into `Content/Assets`, keeping these folders:

```text
Content/Assets/
├── Fonts/     Hud.spritefont, Title.spritefont, SpaceGrotesk-Medium.ttf, SpaceGrotesk-Bold.ttf, OFL.txt
├── Music/     theme.ogg
├── Sounds/    bounce.wav, brick.wav, click.wav, lose.wav, paddle.wav, win.wav
└── Sprites/   ball.png, brick.png, heart.png, paddle.png, pixel.png
```

Then replace `Content/Builder/Builder.cs` with rules for those folders (see [The content pipeline](content-pipeline.html)):

```csharp file="projects/BrickBreaker/Content/Builder/Builder.cs" title="Content/Builder/Builder.cs"
```

Delete `Source/Game1.cs`; you'll write `BrickBreakerGame` instead. Point both `Program.cs` files (in `Platforms/DesktopGL` and `Platforms/DesktopVK`) at it:

```csharp file="projects/BrickBreaker/Platforms/DesktopGL/Program.cs" title="Platforms/DesktopGL/Program.cs"
```

Finally, copy `Input.cs` from the [Input chapter](input.html#a-reusable-input-helper) into `Source/`, changing its namespace to `BrickBreaker`.

## Step 2: constants and assets

Start `Source/BrickBreakerGame.cs` with the numbers that define the game's layout. Keeping them in named constants at the top makes the game easy to tune, and the code easier to read than scattered numbers:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Constants"
```

The sprites are tiny pixel art (the paddle is 32×8 pixels), so everything is drawn at **3 times** its size with point sampling. A whole-number scale keeps every art pixel exactly 3×3 screen pixels (see [Crisp pixel art](drawing-sprites.html#crisp-pixel-art)). The window is 960×540, a 16:9 size that fits on any screen. The [Render targets](render-targets.html) chapter shows how to make games like this resize to fill any window.

The asset fields and `LoadContent` hold no surprises:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Assets"
```

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Load"
```

The music starts at load time, looping at 35% volume, so it plays from the title screen onwards.

## Step 3: the paddle

```csharp file="projects/BrickBreaker/Source/Paddle.cs" title="Source/Paddle.cs" region="Paddle"
```

The paddle supports three input devices at once. The keyboard and gamepad move it at a fixed speed through `Input.Movement()`. The mouse sets its position directly, but only on frames when the mouse moved: otherwise a mouse lying still would hold the paddle in place and fight the keyboard. Clamping at the end keeps it inside the walls whatever the input did.

`Width`, `Height` and `Bounds` are computed from the texture, so swapping in a bigger paddle sprite just works.

## Step 4: the ball

```csharp file="projects/BrickBreaker/Source/Ball.cs" title="Source/Ball.cs" region="Ball"
```

The ball's `Position` is its **centre**, which makes the bounce math simpler. `Launch` sends it upwards at a random angle between -25° and 25° from vertical, using the angle-to-vector conversion from [Game math](math.html#angles-in-screen-coordinates): `Sin` for x and `-Cos` for y, because 0° means straight up here and screen Y points down.

`SpeedUp` makes the game gradually harder: each brick hit adds 6 pixels per second, up to a maximum. Normalizing the velocity and multiplying by the new speed changes the speed without changing the direction.

## Step 5: bricks and levels

```csharp file="projects/BrickBreaker/Source/Bricks.cs" title="Source/Bricks.cs" region="Brick"
```

There's a single brick texture, a light grey brick, drawn in a different **tint** for each row. Bricks with more hit points are drawn darker, using `Color.Lerp` towards black, and a hit brick flashes white for 0.12 seconds: small touches, but they tell the player what's happening.

Levels are plain text, which makes them easy to design and change:

```csharp file="projects/BrickBreaker/Source/Bricks.cs" region="Levels"
```

`c - '0'` turns the character `'2'` into the number 2: characters are numbers underneath, and the digits are stored in order. Rows nearer the top are worth more points, because they're harder to reach. Adding a level is a matter of adding another array of strings.

## Step 6: game states

A game is more than its gameplay: there's a title screen, a pause screen, a game over screen. A clean way to organise that is a **state machine**: an enum with one value per situation, and an `Update` that does something different in each.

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

`Update` reads input, then runs the code for the current state:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Update"
```

A few details worth noticing:

- `_stateTimer` counts the seconds since the state changed. The menus ignore input for half a second, so a player who's still hammering Space when they lose doesn't skip straight past the game over screen. The level clear screen moves on by itself after 1.5 seconds.
- The game pauses itself when the window loses focus (`!IsActive`): nobody wants to lose a life while answering a message.
- Particles, brick flashes and screen shake keep updating in every state, so effects finish smoothly even when the game is paused or over.
- `StartPressed` accepts the keyboard, the gamepad and the mouse: whatever the player is holding works.

## Step 7: moving the ball

While serving, the ball rides on the paddle. Once it's launched, it moves in **four steps per update**, checking for collisions after each:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="UpdatePlay"
```

At its top speed of 760 pixels per second, the ball moves almost 13 pixels per frame. Bricks are 30 pixels tall, so a single step per frame would usually be fine. But at a low frame rate, or after a hiccup, `dt` gets larger, and the ball could tunnel through a brick or the paddle (see [Tunnelling](collision.html#tunnelling)). Four substeps cost almost nothing and remove the problem.

### Walls

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Walls"
```

Each bounce does two things: move the ball back inside, and set the velocity to point **away** from the wall with `MathF.Abs`. Just flipping the sign (`Velocity.X = -Velocity.X`) has a classic bug: if the ball is still overlapping the wall on the next step, it flips back and gets stuck vibrating inside the wall. Setting the direction explicitly can't get stuck.

### The paddle

If the ball always bounced off the paddle like a wall, the player couldn't aim, and the ball could get stuck in a vertical loop. Instead, the bounce angle depends on **where** the ball hits: the middle sends it straight up, the ends send it off at up to 60°:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="PaddleBounce"
```

The ball only bounces while moving **down**. Without that check, a ball hitting the side of the paddle could bounce repeatedly inside it.

### Bricks

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="BrickHits"
```

To decide whether the ball hit a brick's side or its top or bottom, look at the overlap rectangle: a tall, thin overlap means it came in from the side, and a wide, flat one means from above or below. That's the [minimum translation](collision.html#pushing-objects-apart) idea from the collision chapter. The ball is pushed out by the overlap and sent away from the brick, the same way as with the walls.

Handling only **one** brick per step keeps bounces predictable when the ball hits the corner between two bricks. With four steps per frame, the next brick gets its turn almost immediately anyway.

`_bricks.TrueForAll(b => !b.IsAlive)` checks whether the level is cleared. Like `Any` and `All` in LINQ, it hides a loop over the list, which is fine for a level of at most 72 bricks.

## Step 8: the flow of a game

These small methods move the game between states. Each one does one job, so the state changes read almost like a description of the rules:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Flow"
```

## Step 9: drawing

Drawing happens in two batches. The first draws the game world with a **transform matrix** that offsets everything by the screen shake; the second draws the HUD and messages without it, so the text stays still and readable:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="DrawScene"
```

**Screen shake** is one of the cheapest and most effective ways to make an event feel powerful. When a life is lost, `_shake` is set to 10 pixels, and every frame draws the world at a random offset of up to that size while `Update` shrinks it back to zero within a quarter of a second. The offset is rounded to whole pixels to keep the pixel art crisp. The [Game feel](game-feel.html) chapter has much more on this kind of polish.

The HUD shows the score with leading zeros (`D6`), the best score, the level and one heart per life:

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Hud"
```

The messages for each state are drawn on top, with a shadow for readability. Blinking text uses `_stateTimer`: `(int)(_stateTimer * 2) % 2` switches between 0 and 1 every half second.

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Overlay"
```

## Step 10: sound

```csharp file="projects/BrickBreaker/Source/BrickBreakerGame.cs" region="Sound"
```

Three small touches from the [Audio](audio.html) chapter make the sound effects feel alive:

- A **random pitch variation** of ±5% on bounces.
- **Panning** that follows the ball across the screen, softened so a sound never comes from one speaker only.
- A **rising pitch** for consecutive brick hits (in `HitBrick`): each brick broken without touching the paddle sounds a little higher, which makes a lucky streak feel exciting. The combo resets when the ball touches the paddle.

## Step 11: particles

```csharp file="projects/BrickBreaker/Source/Particles.cs" title="Source/Particles.cs" region="Particles"
```

Each broken brick bursts into 14 sparks of its own colour that fly out, fall and fade. The particles live in a fixed-size **array of structs**, so creating them allocates no memory. Removing a dead particle moves the last one into its place, the fastest way to remove from an unordered list. The [Particles](particles.html) chapter builds a full-featured system on the same idea.

## Step 12: the high score

```csharp file="projects/BrickBreaker/Source/HighScore.cs" title="Source/HighScore.cs" region="HighScore"
```

The score is saved as plain text in the player's local application data folder (`%LOCALAPPDATA%` on Windows, `~/.local/share` on Linux, `~/Library/Application Support` on macOS). Notice the error handling: a missing, unreadable or read-only file must never crash the game; at worst, the high score is lost. The [Saving](saving.html) chapter covers saving more complex data, safely.

## Run and test it

```bash
dotnet run --project Platforms/DesktopGL
dotnet run --project Platforms/DesktopVK     # the Vulkan version
```

Play it through. While developing a game like this, test the edge cases deliberately: let the ball fall while it's touching a wall, hit the paddle with its very edge, pause during the level clear message, lose the last life on the last brick. Bugs live in the edges.

The game also has a screenshot key: **F12** saves the current frame to your Pictures folder. How it works is explained in [Render targets](render-targets.html#more-uses).

## Ideas to extend it

Changing a finished game is the best way to learn. Some ideas, roughly from easiest to hardest:

1. **More levels.** Design two new layouts. Try an unbreakable brick type (for example `#`), and make sure the level can still be cleared.
2. **Lives as a reward.** Grant an extra life every 5,000 points, with a sound.
3. **Rumble.** Make the gamepad vibrate briefly when a life is lost (see [Rumble](input.html#rumble)).
4. **Power-ups.** Let broken bricks sometimes drop a capsule that falls; catching it with the paddle makes the paddle wider for 10 seconds, or slows the ball down.
5. **Multi-ball.** A power-up that splits the ball into three. You'll need a `List<Ball>` instead of a single ball, and a life is only lost when the last ball falls.
6. **Resolution independence.** After reading [Render targets](render-targets.html), draw the game at 320×180 and scale it up to fill any window size, with letterboxing.
7. **Touch controls.** After reading [Mobile, consoles and the web](mobile-console-web.html), add an Android version where dragging a finger moves the paddle.
