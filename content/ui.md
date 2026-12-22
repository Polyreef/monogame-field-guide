---
title: Menus and UI
nav: UI
description: Building game UI in MonoGame. Buttons and menus that work with the mouse, keyboard and gamepads, nine-slice panels that stretch to any size, a HUD anchored to the screen's corners, health bars, a text box, UI at different screen sizes, and libraries such as Gum and Myra for larger interfaces.
level: intermediate
---

MonoGame has no UI system of its own: no buttons, no text boxes, no layout. For many games that's fine. A menu is a few rectangles and some text, and you already know how to draw both and how to read the mouse. This chapter builds the pieces most games need, all tested with simulated input. The end of the chapter shows libraries for when you need more.

## What game UI needs

Game UI has a few requirements that ordinary app UI often skips:

- **Every input device.** Many players never touch the mouse: on a Steam Deck, a TV or a console there's only a gamepad, and keyboard players expect the arrow keys and Enter to work. Every menu needs a **focus**, a currently selected item that keys and buttons can move and activate.
- **Any screen size.** Windows get resized, monitors range from small laptops to 4K screens, and phones are tall and thin.
- **Readability.** Text over a moving game needs contrast: a shadow, an outline or a panel behind it.

This chapter uses small classes, created once and updated every frame. Another style, **immediate-mode UI**, describes the whole interface inside `Draw` every frame, as in `if (Button("Play")) Start();`. Dear ImGui, mentioned at the end, is the best-known example and is mostly used for debug tools.

## Nine-slice panels

Buttons, dialog boxes and text fields come in many sizes, but you don't want a texture for each. Stretching one small texture distorts its corners and border. **Nine-slice** scaling avoids that by cutting the texture into nine pieces:

<figure class="fig diagram">
<svg viewBox="0 0 640 210" role="img" aria-label="On the left, a small square texture cut into nine pieces by two horizontal and two vertical lines: four small corners, four edges and a middle. An arrow points to a much wider rectangle cut the same way: its corners are the same size as before, the top and bottom edges are longer, the side edges are taller, and the middle is larger in both directions.">
<defs><marker id="ns-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<rect class="box hot" x="30" y="40" width="22.5" height="22.5"/><rect class="box warm" x="52.5" y="40" width="75" height="22.5"/><rect class="box hot" x="127.5" y="40" width="22.5" height="22.5"/>
<rect class="box warm" x="30" y="62.5" width="22.5" height="75"/><rect class="box" x="52.5" y="62.5" width="75" height="75"/><rect class="box warm" x="127.5" y="62.5" width="22.5" height="75"/>
<rect class="box hot" x="30" y="137.5" width="22.5" height="22.5"/><rect class="box warm" x="52.5" y="137.5" width="75" height="22.5"/><rect class="box hot" x="127.5" y="137.5" width="22.5" height="22.5"/>
<text x="90" y="186" text-anchor="middle" class="small">16 × 16 texture</text>
<path class="line" d="M168 100 L212 100" marker-end="url(#ns-arr)"/>
<rect class="box hot" x="230" y="60" width="22.5" height="22.5"/><rect class="box warm" x="252.5" y="60" width="335" height="22.5"/><rect class="box hot" x="587.5" y="60" width="22.5" height="22.5"/>
<rect class="box warm" x="230" y="82.5" width="22.5" height="35"/><rect class="box" x="252.5" y="82.5" width="335" height="35"/><rect class="box warm" x="587.5" y="82.5" width="22.5" height="35"/>
<rect class="box hot" x="230" y="117.5" width="22.5" height="22.5"/><rect class="box warm" x="252.5" y="117.5" width="335" height="22.5"/><rect class="box hot" x="587.5" y="117.5" width="22.5" height="22.5"/>
<text x="420" y="40" text-anchor="middle" class="small">Drawn at any size</text>
<rect class="box hot" x="230" y="166" width="14" height="14"/><text x="252" y="178" class="small">Corners: unchanged</text>
<rect class="box warm" x="384" y="166" width="14" height="14"/><text x="406" y="178" class="small">Edges: one way</text>
<rect class="box" x="516" y="166" width="14" height="14"/><text x="538" y="178" class="small">Middle: both</text>
</svg>
<figcaption>Nine-slice scaling keeps the corners sharp and the border the same thickness at any size.</figcaption>
</figure>

```csharp file="snippets/ui/NineSlice.cs" region="NineSlice" title="NineSlice.cs"
```

The [starter asset pack](downloads/StarterAssets.zip) includes `panel.png`, a light 16×16 panel with 3-pixel corners, made for this. Because it's nearly white, the `color` parameter tints it to anything: white for a button, yellow for the focused one, dark blue for a background panel. The `scale` parameter enlarges the corners and edges, so the panel's pixels match the size of the rest of your pixel art. Draw nine-slices with `SamplerState.PointClamp`, which keeps the pixels sharp and stops the stretched middle from blurring into the border.

## A button

A button needs to know three things each frame: whether the mouse is over it, whether it's being held down, and whether it was just clicked.

```csharp file="snippets/ui/Controls.cs" region="Button" title="Controls.cs"
```

The click happens when the mouse button is **released** over the button, and only if it was also pressed over it. That's how buttons work in almost every program. Players can change their mind by moving away before letting go, and a press on one screen can't click a button on the next. A simulated-input test confirmed it:

| What the mouse does | Clicks |
|---|---|
| Press over the button | 0 (not yet) |
| ...then release over it | 1 |
| Press over it, move away, release | none |
| Press elsewhere, move onto it, release | none |

The `mouse` parameter must be in the same coordinates the UI is drawn in. If you draw everything into a [virtual screen](render-targets.html#resolution-independence), the window is scaled but the UI isn't, so convert the mouse first with `WindowToGame`.

## A menu for every input device

A menu groups buttons and adds a focus that the keyboard and gamepad can move:

```csharp file="snippets/ui/Controls.cs" region="Menu"
```

The detail that matters most: the mouse takes the focus only when it **moves**. Otherwise a mouse cursor resting over one button would grab the focus back every frame, and the arrow keys would seem broken. In the test, the mouse moved onto the first item and took the focus; pressing Down then moved the focus to the second item, and it stayed there while the mouse rested on the first.

`Buttons.LeftThumbstickUp` and its siblings are virtual buttons that MonoGame reports as pressed when the left stick is pushed far enough in that direction, so the stick works like the D-pad.

Creating a menu means placing the buttons and connecting their `Clicked` events:

```csharp file="snippets/ui/UiGame.cs" region="BuildMenu"
```

```csharp file="snippets/ui/UiGame.cs" region="Update"
```

Only one control should receive the keyboard at a time. While the text box has the focus, the menu isn't updated at all, so typing and pressing Enter don't also move through or click the menu.

<figure class="fig"><img src="img/ui-example.png" alt="Left: a title screen with the game's name, a text box labelled Your name containing Ada with a caret, and three buttons, Play, Options and Quit, with Options highlighted in yellow because it has the focus. A dark tinted panel sits in the bottom-left corner. Right: a platformer level with a HUD: two full hearts and one empty heart in the top-left corner, Score 2450 in the top-right corner, and a red health bar with a lighter section at the bottom centre." width="1310" height="380" loading="lazy"><figcaption>Rendered with this chapter's classes at 640 × 360: a menu with a focused button and a text box, and a HUD over a game.</figcaption></figure>

## Layout with anchors

Hard-coding positions like `new Vector2(560, 8)` breaks as soon as the screen size changes. Instead, describe where things go: the score in the top-right corner, eight pixels in from the edges. An **anchor** does that:

```csharp file="snippets/ui/Layout.cs" region="Anchor" title="Layout.cs"
```

In a 640 × 360 screen, a 100 × 20 score placed at `TopRight` with a margin of 8 lands at (532, 8), and a 160 × 32 button at `Center` lands at (240, 164). If the screen size changes, the anchored positions follow.

Results are rounded to whole pixels, because text and pixel art drawn at fractional positions look blurry or uneven.

Some screens hide their edges. TVs can crop the picture, and phones have notches and rounded corners. Keep important UI a little way in from the edges: the margin parameter is there for that.

## The HUD

The **HUD** (heads-up display) shows the player's state during play. It's drawn after the game, in its own `Begin`/`End` without the camera transform, so it stays still while the world scrolls:

```csharp file="snippets/ui/UiGame.cs" region="Hud"
```

Three common techniques appear here:

- **Right-aligned numbers.** The score is measured and anchored by its right edge, so it grows to the left and never runs off the screen.
- **Text that's rebuilt only when it changes.** Formatting `$"Score {_score}"` every frame creates a new string each time; the HUD builds it only when the score changes. See [Garbage-free text](text.html#garbage-free-text).
- **A trailing health bar.** When the player is hurt, the red part drops at once, and a lighter part behind it shrinks slowly to catch up, showing how much was lost. The `Update` method above moves the trail.

## A text box

The [Input](input.html#typing-text) chapter showed how `Window.TextInput` delivers typed characters. A text box adds focus, a length limit, a blinking caret and filtering:

```csharp file="snippets/ui/TextBox.cs" region="TextBox" title="TextBox.cs"
```

In a test that raised text input events directly, typing "Ada", an *é* and a Chinese character gave "Adaé": the font has *é* but not the Chinese character, so that was skipped instead of crashing `DrawString` later (see [Characters the font doesn't have](text.html#characters-the-font-doesnt-have)). Backspace then deleted the *é*, and Enter raised `Submitted` with "Ada". Typing while the box wasn't focused changed nothing, and after `Dispose` the box stopped receiving keys.

Phones and consoles have no physical keyboard. There, call `KeyboardInput.Show` to open the system's on-screen keyboard; the [Mobile, consoles and the web](mobile-console-web.html) chapter has the details.

## UI at different screen sizes

There are two common approaches:

1. **Draw the UI into the same virtual screen as the game**, as in this chapter's example. Everything is laid out once, at 640 × 360 for example, and scaled up with the rest of the game. It's the simplest option and perfect for pixel-art games. The text is scaled too, so at large window sizes it looks as blocky as the art. That suits a pixel font; a smooth font such as the asset pack's Space Grotesk looks better with the second approach.
2. **Draw the UI at the window's real resolution**, with a whole-number scale factor:

   ```csharp
   int uiScale = Math.Max(1, GraphicsDevice.Viewport.Height / 360);
   _spriteBatch.Begin(transformMatrix: Matrix.CreateScale(uiScale));
   // Lay out the UI in a (width / uiScale) x (height / uiScale) area,
   // and divide the mouse position by uiScale before testing buttons.
   ```

   This keeps the UI crisp on large screens while the game itself may be pixel art. For smooth, non-pixel fonts, scaled text gets blurry, so load the font at a larger size, or use a library such as FontStashSharp that renders fonts at any size (see [Beyond SpriteFont](text.html#beyond-spritefont)).

## Accessibility

Small choices make a game playable by many more people:

- Let players rebind controls; the [Input](input.html#actions-not-keys) chapter's `InputMap` supports it.
- Don't rely on colour alone to show the focus. A yellow button is invisible to some colour-blind players; adding a marker such as an arrow, or making the focused button larger, helps everyone.
- Offer a text-size option, and keep text large enough to read on a TV from a sofa.
- Make every menu work with only a gamepad, and with only a keyboard.
- Let the game be paused at any time, including during cutscenes.

The [Game feel](game-feel.html) chapter lists more options, such as reducing screen shake and flashing.

## Libraries for larger interfaces

Inventories, settings screens with tabs and sliders, dialogue trees and editors are a lot of work to build from scratch. These libraries do the heavy lifting:

- **[Gum](https://github.com/vchelaru/Gum)** is a layout system and visual UI editor. Its MonoGame package, [Gum.MonoGame](https://www.nuget.org/packages/Gum.MonoGame), provides ready-made controls such as buttons, text boxes, sliders and list boxes, with keyboard and gamepad navigation, and you can build screens either in the editor or entirely in code. The official MonoGame tutorial uses it in its chapter on [implementing UI with Gum](https://docs.monogame.net/articles/tutorials/building_2d_games/20_implementing_ui_with_gum/), and Gum has its own [MonoGame documentation](https://docs.flatredball.com/gum/code/monogame).
- **[Myra](https://github.com/rds1983/Myra)** is a widget library with buttons, text boxes, grids, trees, windows and dialogs. Layouts can be written in code or in XML files and edited with its MyraPad editor. It's on NuGet as [Myra](https://www.nuget.org/packages/Myra).
- **Dear ImGui** is an immediate-mode library for tools rather than player-facing UI: debug panels, level editors, live tweaking of values. [ImGui.NET](https://www.nuget.org/packages/ImGui.NET) wraps it for C#, and packages such as [MonoGame.ImGuiNet](https://www.nuget.org/packages/MonoGame.ImGuiNet) connect it to MonoGame. Check that a package supports your MonoGame version before you rely on it.

## Common mistakes

| Problem | Fix |
|---|---|
| Buttons react in the wrong place after resizing the window | The mouse is in window pixels, the UI in its own coordinates. Convert with `WindowToGame` or divide by the UI scale. |
| A button fires every frame while held | It checks `LeftDown`. Act on a click: pressed this frame, or released over the button. |
| Clicking a button also clicks one on the next screen | Click on release, and only if the press started on the same button. |
| The menu works only with the mouse | Add a focus that the arrow keys, D-pad and stick can move, and Enter or A to activate it. |
| Arrow keys seem broken when the mouse is over the menu | The mouse steals the focus every frame. Let it take the focus only when it moves. |
| Pressing Enter in a text box also starts the game | Two controls are reading the keyboard. Update the menu only while the text box doesn't have the focus. |
| Stretched panels have fat, blurry borders | Use nine-slice scaling and `SamplerState.PointClamp`. |
| The game crashes when the player types an accented letter or emoji | Filter typed characters against `font.Characters`. |
| The HUD scrolls away with the world | Draw it in a separate `Begin`/`End` without the camera's transform. |

## Exercises

1. Add a `Slider` control for the music volume: a bar with a handle that the mouse can drag and that Left and Right change while it has the focus. Connect it to `MediaPlayer.Volume`.
2. Add key repeat to the menu: holding Down moves the focus once, then again after 0.4 seconds, then every 0.1 seconds.
3. Build an options screen with a fullscreen toggle (`_graphics.ToggleFullScreen()`) and a "Back" button. Use the [scene manager](architecture.html) to switch between the title and options screens.
4. Make a pause menu that appears over the game as an overlay scene, with Resume and Quit buttons.
5. Make a "Quit? Yes / No" dialog in which No has the focus when it opens. Why is that the safer default?
6. Add a button to rebind the jump key: when clicked, it shows "Press a key..." and binds the next key pressed, using the `InputMap` from the Input chapter.
