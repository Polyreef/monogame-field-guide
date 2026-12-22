---
title: Input
nav: Input
description: Keyboard, mouse, gamepads and touch. Polling, detecting presses and releases, a reusable Input helper, action mapping and rebinding, text entry, cursors, rumble and gestures.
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

The same pattern works for mouse buttons and gamepad buttons.

## A reusable Input helper

Writing that comparison for every key gets old fast. This small static class keeps both frames for all devices, and every later chapter and both game projects use it:

```csharp file="snippets/input/Input.cs" region="Input" title="Input.cs"
```

Call `Input.Update()` **once**, at the very start of `Update`, and then ask questions anywhere in your game:

```csharp file="snippets/input/InputGame.cs" region="UseInput"
```

`Input.Movement()` gives the classic "8-way movement" vector from WASD, the arrow keys or the left stick. Two details in it matter for every game:

- **Normalize keyboard diagonals.** Right + Down is the vector (1, 1), whose length is about 1.41. Without normalizing, players move 41% faster diagonally.
- **Flip the stick's Y axis.** Thumbsticks report **up as positive Y**, but screen coordinates have **down** as positive Y.

> [!NOTE]
> A static class is the simplest thing that works, and it's what many shipped MonoGame games use. Its limitation is that there's only one: if you need to record and replay input, or test game logic without a real keyboard, turn it into a normal class that you pass around. The [Architecture](architecture.html) chapter discusses the trade-off.

## Keyboard details

- `Keys` has a member for every key: `Keys.A` to `Keys.Z`, `Keys.D0` to `Keys.D9` (the digit row), `Keys.NumPad0` to `Keys.NumPad9`, `Keys.F1` to `Keys.F24`, `Keys.LeftShift`, `Keys.RightControl`, `Keys.LeftAlt`, `Keys.Enter`, `Keys.Escape`, `Keys.Back` (Backspace), `Keys.OemTilde` and so on.
- There's no single "Shift" key: check `Keys.LeftShift` **or** `Keys.RightShift`.
- `keyboard.GetPressedKeys()` returns every key that's down, which is handy for "press any key" screens and rebinding. `GetPressedKeyCount()` counts them without creating an array.
- `keyboard.CapsLock` and `keyboard.NumLock` report the lock states.
- **Keyboard layouts.** On DesktopGL, MonoGame converts the key's *layout-dependent* code ([source](https://github.com/MonoGame/MonoGame/blob/develop/MonoGame.Framework/Platform/SDL/SDLGamePlatform.cs)), so `Keys.W` is the key **labelled** W. On a French AZERTY keyboard, that key is where Z is on a US keyboard, and WASD movement lands in an awkward shape. Always support the arrow keys too, and let players rebind (see below).
- Keyboards can only report a limited number of simultaneous keys, depending on the hardware ("ghosting"). Two players sharing a keyboard may find some combinations don't register; that's the keyboard, not your code.

## Actions, not keys

Hard-coding `Keys.Space` all over your game makes it hard to support gamepads, let players rebind controls, or change your mind. Instead, define **actions** and map them to inputs in one place:

```csharp file="snippets/input/InputGame.cs" region="Actions" title="InputMap.cs"
```

Game code then asks about actions only:

```csharp file="snippets/input/InputGame.cs" region="ActionUse"
```

Rebinding is now a matter of changing the map. A "press a key for Jump" screen waits until any key is pressed and binds it:

```csharp file="snippets/input/InputGame.cs" region="Rebind"
```

Save the bindings with the rest of the player's settings (see [Saving](saving.html)).

## Mouse

```csharp file="snippets/input/InputGame.cs" region="Mouse"
```

- `Position` is in **window pixels**, from the top-left of the game's client area. It's still reported when the pointer is outside the window, so it can be negative or larger than the window: testing returned `{X:427 Y:-40}` with the pointer above the window. Check that a position is inside before using it.
- If you render at a different resolution than the window and scale the result (for example, pixel art at 320×180 shown at 1280×720), convert the mouse position into your game's coordinates first. The [render targets](render-targets.html) and [camera](camera.html) chapters show how.
- `ScrollWheelValue` is a **running total** since the game started, not a per-frame value: subtract last frame's value. Each notch adds or subtracts 120, a Windows convention MonoGame also uses on DesktopGL. `HorizontalScrollWheelValue` works the same for sideways scrolling.
- There are also `MiddleButton`, `XButton1` and `XButton2` (the side buttons).

Clicking a button on screen is a rectangle test:

```csharp file="snippets/input/InputGame.cs" region="HitTest"
```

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

- **Always check `IsConnected`.** A disconnected gamepad returns a state where everything is released and centred, which is harmless, but you'll want to show a "controller disconnected" message or pause.
- **Button names follow the Xbox layout, by position.** `Buttons.A` is the bottom face button on every controller: Cross on PlayStation controllers, and B on Nintendo's layout. To show the right button prompts, check `GamePad.GetCapabilities(PlayerIndex.One).DisplayName`.
- **Analog values.** `ThumbSticks.Left` and `.Right` are `Vector2`s from -1 to 1 per axis. `Triggers.Left` and `.Right` are floats from 0 to 1. The triggers and stick directions are also available as buttons (`Buttons.RightTrigger`, `Buttons.LeftThumbstickLeft`...), which is convenient for menus and action maps.
- **Several players.** `PlayerIndex.One` to `Four` cover four players. `GamePad.MaximumGamePadCount` was 16 on DesktopGL and DesktopVK in testing; use the overloads that take an `int` index for more than four.

### Dead zones

No thumbstick rests at exactly (0, 0); worn sticks drift a little. MonoGame removes small values with a **dead zone**, and you can choose how:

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

For common gestures, enable them once and read them every frame. The touch panel recognises taps, double taps, holds, drags, flicks and pinches for you:

```csharp file="snippets/input/InputGame.cs" region="Gestures"
```

You don't need a phone to try touch code. These two switches make the left mouse button act as a finger on desktop:

```csharp file="snippets/input/InputGame.cs" region="MouseTouch"
```

The [Mobile, consoles and the web](mobile-console-web.html) chapter covers on-screen controls and the on-screen keyboard.

## Typing text

Building names and chat messages from `IsKeyDown` doesn't work: it knows nothing about Shift, keyboard layouts, accents or key repeat. Use the window's `TextInput` event instead, which delivers finished characters exactly as the player's keyboard produces them:

```csharp file="snippets/input/InputGame.cs" region="TextInput"
```

On DesktopGL, Backspace, Enter and Tab also arrive through `TextInput`, with `e.Key` telling you which key it was. Characters outside the font must be filtered (see [Text](text.html#characters-the-font-doesnt-have)), and emoji never arrive: MonoGame's SDL code skips characters that don't fit in a single C# `char`.

## Other window events

`GameWindow` also offers `KeyDown` and `KeyUp` events, if you prefer events to polling for some tasks, and `FileDrop`, raised when the player drags files onto the window:

```csharp file="snippets/input/InputGame.cs" region="FileDrop"
```

## Focus

When the player switches to another window, `IsActive` becomes `false`. Keyboard events stop reaching your game, but the mouse position is still reported, and depending on the platform, the click that brings your window back to the front may also reach your game as a click. Most games simply pause when inactive (see [The game loop](game-loop.html#focus-pausing-and-exiting)).

## Common mistakes

| Symptom | Cause |
|---|---|
| One key press triggers an action many times | Using `IsKeyDown` for a one-time action. Compare with the previous state. |
| "Pressed" never triggers, or always triggers | The previous state is saved at the wrong time, or `Input.Update()` is called more than once per frame. |
| Faster diagonal movement | The movement vector isn't normalized. |
| Up on the stick moves the player down | Thumbstick Y is up-positive. Negate it. |
| The mouse hits the wrong spot when the window is resized or scaled | The mouse position is in window pixels; convert it to game coordinates. |
| Rumble never stops | `SetVibration(..., 0, 0)` was never called. |
| Typed names come out without capitals, accents or repeats | Use `Window.TextInput`, not key states. |
| WASD feels wrong for some players | Keyboard layouts. Support arrow keys and rebinding. |

## Exercises

1. Move a sprite with the arrow keys, WASD and the left stick using `Input.Movement()`. Check that diagonal movement isn't faster.
2. Make Space (or the A button) fire a single bullet per press, then add auto-fire every 0.15 seconds while held.
3. Draw a button with the pixel texture that lights up when hovered and changes the background colour when clicked.
4. Make a "name entry" screen with `Window.TextInput`, showing a blinking cursor after the text.
5. Add an `InputMap` to a game and a screen that rebinds Jump to the next key pressed.
6. Use the scroll wheel to zoom: change a sprite's scale by 10% per notch.
