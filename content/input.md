---
title: Input
nav: Input
description: Keyboard, mouse, gamepads and touch in MonoGame. Polling, presses and releases, the Apos.Input library, actions that players can rebind, long presses and key repeat, text entry, cursors, dead zones, rumble and gestures.
level: beginner
---

MonoGame reads input by **polling**: once per frame, you ask each device for its current **state**, a snapshot of every key, button and axis at that moment. There are four devices:

| Device | Read with | Platforms |
|---|---|---|
| Keyboard | `Keyboard.GetState()` | Desktop (and phones with hardware keyboards) |
| Mouse | `Mouse.GetState()` | Desktop |
| Gamepad | `GamePad.GetState(PlayerIndex.One)` | Desktop, consoles, and phones with a paired controller |
| Touch | `TouchPanel.GetState()` | Phones and tablets, and touch screens on Windows |

All of them live in the `Microsoft.Xna.Framework.Input` namespace (touch in `Microsoft.Xna.Framework.Input.Touch`). Read input in `Update`, never in `Draw`: `Draw` can be skipped when the game runs slowly, and input is game logic.

In the examples of this chapter, names such as `_position` are fields of your game, `dt` is the [elapsed time in seconds](game-loop.html#delta-time-moving-at-the-same-speed-everywhere), and methods such as `Jump()` and `Pause()` stand for whatever your game does.

## Keyboard: is a key down?

The simplest question is "is this key held right now?":

```csharp file="snippets/input/InputGame.cs" region="Poll"
```

`IsKeyDown` is true **for every frame** the key is held. That's right for movement, but wrong for actions that should happen once per press, like jumping, firing a single shot or opening a menu. Holding Space for half a second would jump 30 times.

## Pressed and released: comparing two frames

To detect the moment a key goes down, keep **last frame's** state and compare:

```csharp file="snippets/input/InputGame.cs" region="PreviousFields"
```

```csharp file="snippets/input/InputGame.cs" region="Edges"
```

| Now | Last frame | Meaning |
|---|---|---|
| down | up | **Pressed** this frame (happens once per press) |
| down | down | Held |
| up | down | **Released** this frame |
| up | up | Not touched |

The same pattern works for mouse buttons and gamepad buttons. You could write it out for each of them, but you don't have to.

## Apos.Input: every device, both frames {#a-reusable-input-helper}

[Apos.Input](https://apostolique.github.io/Apos.Input/) is a small library that does this comparison for you. It reads every device once per frame and remembers the frame before. The later chapters and the games of this guide use it.

Add the package `Apos.Input` ([how to add a library](first-project.html#adding-a-library)) and `using Apos.Input;`. Then set it up once:

```csharp file="snippets/input/InputGame.cs" region="Setup" title="Game1.cs"
```

In `Update`, call `UpdateSetup` before anything else and `UpdateCleanup` at the end. Between them, you can check any input, from anywhere in your game:

```csharp file="snippets/input/InputGame.cs" region="UseInput" title=""
```

There are four checks, and they work the same way for `KeyboardCondition`, `MouseCondition`, `GamePadCondition` and `AnyGamePadCondition`:

| Check | True |
|---|---|
| `Pressed` | In the one frame when it goes down |
| `Held` | In every frame while it's down |
| `HeldOnly` | Like `Held`, but not in the first frame |
| `Released` | In the one frame when it goes up |

`GamePadCondition` also takes the number of the gamepad, starting at 0. `AnyGamePadCondition` accepts every connected gamepad, which is what a game for one player usually wants.

## Keyboard details

- `Keys` has a member for every key: `Keys.A` to `Keys.Z`, `Keys.D0` to `Keys.D9` (the digit row), `Keys.NumPad0` to `Keys.NumPad9`, `Keys.F1` to `Keys.F24`, `Keys.LeftShift`, `Keys.RightControl`, `Keys.LeftAlt`, `Keys.Enter`, `Keys.Escape`, `Keys.Back` (Backspace), `Keys.OemTilde` and so on.
- There's no single "Shift" key: check `Keys.LeftShift` **or** `Keys.RightShift`.
- `InputHelper.NewKeyboard` is this frame's `KeyboardState`. Its `GetPressedKeys()` returns every key that's down, which is handy for rebinding, and `GetPressedKeyCount()` counts them without creating an array, for "press any key" screens.
- `CapsLock` and `NumLock` report the lock states.
- **Keyboard layouts.** On DesktopGL, MonoGame converts the key's *layout-dependent* code ([source](https://github.com/MonoGame/MonoGame/blob/develop/MonoGame.Framework/Platform/SDL/SDLGamePlatform.cs)), so `Keys.W` is the key **labelled** W. On a French AZERTY keyboard, that key is where Z is on a US keyboard, and WASD movement lands in an awkward shape. Always support the arrow keys too, and let players rebind (see below).
- Keyboards can only report a limited number of simultaneous keys, depending on the hardware ("ghosting"). Two players sharing a keyboard may find some combinations don't register; that's the keyboard, not your code.

## Actions, not keys

Writing `Keys.Space` all over your game makes it hard to support gamepads, to let players choose their own keys, or to change your mind. It's better to decide in one place that Space means "jump", and to ask only about jumping everywhere else.

Apos.Input has a building block for this, the **condition**. `new KeyboardCondition(Keys.Space)` is an object that stands for one key and has the same four checks. `new AnyCondition(…)` combines several conditions, and is true if any of them is. This class creates one condition for each action:

```csharp file="snippets/input/Controls.cs" region="Controls" title="Controls.cs"
```

You can copy this file into your own game and change the actions. The rest of the game then looks like this:

```csharp file="snippets/input/InputGame.cs" region="UseControls" title=""
```

Two details in `Movement` matter for every game:

- **Normalize keyboard diagonals.** Right and Down together are the vector (1, 1), whose length is about 1.41. Without normalizing, players move 41% faster diagonally.
- **Flip the stick's Y axis.** Sticks report **up as positive Y**, but on the screen, positive Y is **down**.

> [!NOTE]
> An `AnyCondition` looks at each of its inputs separately. If the player holds the A button and then presses Space as well, that counts as another `Pressed`, and letting go of either one counts as `Released`.

### Letting players choose their keys {#rebinding}

`Rebind` puts the new key into the map and creates the conditions again. If another action used that key, it loses it, and your options screen can show that this action needs a new one.

A "press a key for Jump" screen waits until a key **goes** down. Without that check, it would take the Enter key that the player is still holding from choosing the menu entry:

```csharp file="snippets/input/InputGame.cs" region="RebindScreen" title=""
```

`KeyMap` is plain data. Save it with the rest of the player's [settings](saving.html), and pass it to the constructor when the game starts.

### Long presses and repeats

Two more conditions wrap around another one, whatever device it's for:

```csharp file="snippets/input/InputGame.cs" region="Repeat" title=""
```

Both only count while you ask them, so check them in every frame.

### One key, two jobs

Say Escape closes the map, and also pauses the game. If both pieces of code look at the key in the same frame, one press does both things. The conditions in the namespace `Apos.Input.Track` prevent that. When one of them triggers, it **uses up** the input for this frame, and the others don't see it any more:

```csharp file="snippets/input/InputGame.cs" region="Tracked" title=""
```

The order decides, so ask first for whatever is on top.

## Mouse

```csharp file="snippets/input/InputGame.cs" region="Mouse"
```

- `Position` is in **window pixels**, from the top-left of the game's client area. It's still reported when the pointer is outside the window, so it can be negative or larger than the window: testing returned `{X:427 Y:-40}` with the pointer above the window. Check that a position is inside before using it.
- If you render at a different resolution than the window and scale the result, or use a camera, convert the mouse position into your game's coordinates first. The [camera](camera.html#the-mouse-in-the-world) and [render targets](render-targets.html) chapters show how.
- `ScrollDelta` is 120 for each notch of the wheel, a Windows convention that MonoGame also uses on DesktopGL. (MonoGame's own `ScrollWheelValue` is a running total since the game started.) For sideways scrolling, compare `HorizontalScrollWheelValue` in `InputHelper.NewMouse` and `OldMouse`.
- There are also `MouseButton.RightButton`, `MiddleButton`, `XButton1` and `XButton2` (the side buttons).

Clicking something is a rectangle test:

```csharp file="snippets/input/InputGame.cs" region="HitTest" title=""
```

For the buttons of a menu, use [Gum](ui.html). Its buttons also work with the keyboard and a gamepad.

### The cursor

The mouse cursor is **hidden** by default (`IsMouseVisible` is `false`). Show it in menus and in any game played with the mouse:

```csharp file="snippets/input/InputGame.cs" region="Cursor"
```

### Mouse look

First-person cameras want how far the mouse **moved**, not where it is. A simple approach is to measure the distance from the window centre each frame, then move the pointer back to the centre with `Mouse.SetPosition`:

```csharp file="snippets/input/InputGame.cs" region="MouseLook"
```

Hide the cursor while doing this, and only do it while the window is active (`IsActive`), or players can't use their mouse anywhere else while your game is in the background.

## Gamepads

```csharp file="snippets/input/InputGame.cs" region="GamePad"
```

- **Check `IsConnected`** if you want to pause the game when a gamepad is unplugged. Everything on a disconnected gamepad is released and centred, so it does no harm otherwise.
- **Button names follow the Xbox layout, by position.** `Buttons.A` is the bottom face button on every controller: Cross on PlayStation controllers, and B on Nintendo's layout. To show the right button prompts, check `GamePad.GetCapabilities(PlayerIndex.One).DisplayName`.
- **Analog values.** `ThumbSticks.Left` and `.Right` are `Vector2`s from -1 to 1 per axis. `Triggers.Left` and `.Right` are floats from 0 to 1. The stick directions are also available as buttons, such as `GamePadButton.LeftThumbstickLeft`, which is convenient for menus. They count as held when the stick is at least halfway out, which you can change with `InputHelper.ThumbstickThreshold`.
- **Several players.** Give each player the number of their gamepad: `GamePadCondition.Pressed(GamePadButton.A, 1)` is the second one. MonoGame supports up to 16 on DesktopGL and DesktopVK.

### Dead zones

No thumbstick rests at exactly (0, 0), and worn sticks drift a little. A **dead zone** turns those small values into zero. MonoGame's own `GamePad.GetState` applies one, but Apos.Input starts without it, which is why the setup code above switches it on. You can choose between three kinds:

```csharp file="snippets/input/InputGame.cs" region="DeadZone"
```

### Rumble

`SetVibration` starts the motors; they keep running until you set them to zero, so track a timer:

```csharp file="snippets/input/InputGame.cs" region="Rumble"
```

Short, light rumbles (0.1 to 0.2 seconds) on hits and explosions add a lot of feel. Stop the motors when the game pauses or exits, and offer an option to turn vibration off.

## Touch

On phones and tablets, `TouchPanel.GetState()` returns every finger currently on the screen. Each `TouchLocation` has an `Id` that stays the same while that finger is down, a `Position` in pixels, and a `State`:

```csharp file="snippets/input/InputGame.cs" region="Touch"
```

Apos.Input has a `TouchCondition` with the usual four checks, and a `Pointer`. `Pointer.Position` is the finger's position while one touches the screen and the mouse position otherwise, so the same code works for both.

For common gestures, enable them once and read them every frame. The touch panel recognises taps, double taps, holds, drags, flicks and pinches for you:

```csharp file="snippets/input/InputGame.cs" region="Gestures"
```

You don't need a phone to try touch code. These two switches make the left mouse button act as a finger on desktop:

```csharp file="snippets/input/InputGame.cs" region="MouseTouch"
```

The [Mobile, consoles and the web](mobile-console-web.html) chapter covers on-screen controls and the on-screen keyboard.

## Typing text

Building names and chat messages from `Keys` doesn't work: that knows nothing about Shift, keyboard layouts or accents. MonoGame has a separate event for typing, `Window.TextInput`, which delivers finished characters exactly as the player's keyboard produces them.

The easiest way to use it is a finished [text box](ui.html#a-text-box) from Gum. If you want to draw your own, Apos.Input collects the characters of each frame in `TextEvents`:

```csharp file="snippets/input/InputGame.cs" region="TextInput" title=""
```

Backspace isn't a character, so it's a normal condition here, and the `RepeatCondition` deletes more letters while it's held. Characters outside the font must be filtered (see [Text](text.html#characters-the-font-doesnt-have)). Emoji never arrive on DesktopGL, because MonoGame skips characters that don't fit in a single C# `char`.

## Other window events

`GameWindow` also offers `KeyDown` and `KeyUp` events, if you prefer events to polling for some tasks, and `FileDrop`, raised when the player drags files onto the window:

```csharp file="snippets/input/InputGame.cs" region="FileDrop"
```

## Focus

When the player switches to another window, `IsActive` becomes `false`. Keyboard events stop reaching your game, but the mouse position is still reported, and depending on the platform, the click that brings your window back to the front may also reach your game as a click.

Apos.Input's conditions take care of this. When the window loses the focus, they report `Released`, even if the player is still holding the key, so nothing stays switched on. The short static form, `KeyboardCondition.Held(Keys.Space)`, always tells you what the device says, whether your window is active or not.

Most games simply pause when they're inactive (see [The game loop](game-loop.html#focus-pausing-and-exiting)).

## Common mistakes

| Symptom | Cause |
|---|---|
| One key press triggers an action many times | `Held` or `IsKeyDown` for something that should happen once. Use `Pressed`. |
| Nothing is ever `Pressed` | `InputHelper.UpdateSetup` isn't called, or it's called twice per frame. |
| The game stops with a `NullReferenceException` in `InputHelper.UpdateSetup` | `InputHelper.Setup(this);` is missing in `LoadContent`. |
| The character walks although nobody touches the gamepad | No dead zone. Set `InputHelper.GamePadDeadZone`, as above. |
| Faster diagonal movement | The movement vector isn't normalized. |
| Up on the stick moves the player down | A stick's Y is positive upwards. Negate it. |
| The mouse hits the wrong spot when the window is resized or scaled | The mouse position is in window pixels. Convert it to game coordinates. |
| Rumble never stops | `SetVibration(..., 0, 0)` was never called. |
| Typed names come out without capitals or accents | Use a text box or `TextEvents`, not keys. |
| WASD feels wrong for some players | Keyboard layouts. Support the arrow keys, and let players change the keys. |

## Exercises

1. Move a sprite with `Controls.Movement()`, and check with the arrow keys that diagonal movement isn't faster.
2. Add a `Fire` action to `Controls`. It fires one bullet per press at first. Then make it fire every 0.15 seconds while it's held.
3. Draw a chest that lights up when the mouse is over it, and opens when you hold the left button on it for a second. Show the progress with a bar.
4. Make a screen for entering a name, with a blinking cursor after the text.
5. Write a screen that lists all actions with their keys, and changes the key of the selected action. Show a warning next to an action that has no key left.
6. Let players change the gamepad buttons too: turn `PadButtons` into a map like `KeyMap`.
7. Use the scroll wheel to zoom: change a sprite's scale by 10% per notch.
