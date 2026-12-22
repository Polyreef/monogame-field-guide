---
title: Menus and UI
nav: UI
description: Menus, HUDs and dialogs in MonoGame with Gum, the UI library that the official MonoGame tutorial uses. Buttons, sliders and text boxes for the mouse, keyboard and gamepads, layout that follows the window's size, your own font and nine-slice pictures, and UI that comes and goes with your screens.
level: intermediate
---

MonoGame has no UI system of its own: no buttons, no text boxes, no layout. For a title screen that says "Press Enter", you don't need one. But as soon as you want an options menu, you need sliders, a focus for gamepads, text input and a layout that survives a resized window. That's a lot to build and even more to test.

So most people use a library, and the most common choice for MonoGame is [Gum](https://github.com/vchelaru/Gum). MonoGame's official tutorial [uses it too](https://docs.monogame.net/articles/tutorials/building_2d_games/20_implementing_ui_with_gum/). It brings ready-made controls, a flexible layout system and an optional visual editor. This chapter builds a title menu, an options menu, a HUD and a pause screen with it, all in code.

## What game UI needs

Game UI has a few requirements that ordinary app UI often skips:

- **Every input device.** Many players never touch the mouse: on a Steam Deck, a TV or a console there's only a gamepad, and keyboard players expect the arrow keys and Enter to work. Every menu needs a **focus**, a currently selected item that keys and buttons can move and activate.
- **Any screen size.** Windows get resized, monitors range from small laptops to 4K screens, and phones are tall and thin.
- **Readability.** Text over a moving game needs contrast: a shadow, an outline or a panel behind it.

## Setting up Gum

Gum needs one package. The second one, KernSmith, lets it use any TrueType font at any size, and you'll want that sooner or later. [Adding a library](first-project.html#adding-a-library) shows how to add them for all your platforms at once:

```sh
dotnet add package Gum.MonoGame
dotnet add package KernSmith.MonoGameGum
```

The last line of these `using`s is needed because MonoGame and Gum both have something called `Button`:

```csharp file="snippets/ui/Game1.cs" region="Usings" title="Game1.cs"
```

Gum runs through one object, `GumService.Default`. A short property saves some typing. A menu also needs a visible mouse cursor:

```csharp file="snippets/ui/Game1.cs" region="Constructor" title=""
```

Start Gum in `Initialize`, after `base.Initialize()`:

```csharp file="snippets/ui/Game1.cs" region="Setup" title=""
```

Then update it in `Update` and draw it at the end of `Draw`. It draws everything you've added, so there's no code per button:

```csharp file="snippets/ui/Game1.cs" region="Loop" title=""
```

## Your first menu {#a-button}

A `StackPanel` puts its children below each other. Three buttons in one of them make a menu:

```csharp file="snippets/ui/Game1.cs" region="Title" title=""
```

Add the field `private StackPanel _menu;` for it, and call `ShowTitle()` at the end of `Initialize`. The next sections write `ShowOptions` and `StartGame`.

`AddToRoot` puts a control on the screen, and `RemoveFromRoot` takes it away, along with everything inside it. That's all it takes to go from one menu to another.

The button's `Width` is its width, but its `Height` isn't its height. It's what Gum *adds* to the height of the text, so that a button with two lines of text grows by itself. With 14, and the font from [further down](#your-own-look), these buttons are 54 pixels high. A `Panel` counts both numbers from what's inside it. For an exact size, set `WidthUnits` or `HeightUnits` to `DimensionUnitType.Absolute`, as the [dialog](#dialogs) below does.

A button's `Click` happens when the mouse button is **released** over it, and only if it was also pressed over it. That's how buttons work in almost every program: you can change your mind by moving away before you let go. I checked it with a simulated mouse:

| What the mouse does | Clicks |
|---|---|
| Press over the button | 0 (not yet) |
| … then release over it | 1 |
| Press over it, move away, release | none |
| Press elsewhere, move onto it, release | none |

If your game also uses the mouse, a click on a button shouldn't fire a shot as well. Ask Gum whether the mouse is over one of its controls:

```csharp file="snippets/ui/Game1.cs" region="MouseOver" title=""
```

## A menu for every input device

Keyboard and gamepad support takes two lines, plus four for the arrow keys. Gum doesn't use those by default, but players expect them:

```csharp file="snippets/ui/Game1.cs" region="Focus" title=""
```

Now the focus moves with Tab, the up and down arrows, the D-pad and the left stick, and Enter, Space or A clicks the focused control. At the end of the list, it starts again at the top.

> [!IMPORTANT]
> Set `IsFocused = true` on one control whenever you open a menu. Until something has the focus, keys and gamepad buttons do nothing, and a player without a mouse is stuck.

The mouse can't get in the way: a cursor that rests on one button doesn't steal the focus back when you press an arrow key.

## Layout with anchors

Positions like `X = 1100` break as soon as the window has a different size. Instead, describe where things belong: the score in the top-right corner, a little way in from the edges. In Gum, that's an **anchor**.

<figure class="fig diagram">
<svg viewBox="0 0 640 250" role="img" aria-label="Left: a screen with nine small boxes, one for each anchor: TopLeft, Top and TopRight along the top, Left, Center and Right in the middle, and BottomLeft, Bottom and BottomRight along the bottom. Right: a second screen that shows docking: Dock.Top is a bar over the whole width, Dock.Left is a bar at the left edge, and Dock.Fill would cover everything.">
<rect class="box" x="20" y="20" width="350" height="197" rx="6"/>
<rect class="box hot" x="28" y="28" width="98" height="28" rx="4"/><text x="77" y="47" text-anchor="middle" class="small">TopLeft</text>
<rect class="box hot" x="146" y="28" width="98" height="28" rx="4"/><text x="195" y="47" text-anchor="middle" class="small">Top</text>
<rect class="box hot" x="264" y="28" width="98" height="28" rx="4"/><text x="313" y="47" text-anchor="middle" class="small">TopRight</text>
<rect class="box hot" x="28" y="104" width="98" height="28" rx="4"/><text x="77" y="123" text-anchor="middle" class="small">Left</text>
<rect class="box hot" x="146" y="104" width="98" height="28" rx="4"/><text x="195" y="123" text-anchor="middle" class="small">Center</text>
<rect class="box hot" x="264" y="104" width="98" height="28" rx="4"/><text x="313" y="123" text-anchor="middle" class="small">Right</text>
<rect class="box hot" x="28" y="181" width="98" height="28" rx="4"/><text x="77" y="200" text-anchor="middle" class="small">BottomLeft</text>
<rect class="box hot" x="146" y="181" width="98" height="28" rx="4"/><text x="195" y="200" text-anchor="middle" class="small">Bottom</text>
<rect class="box hot" x="264" y="181" width="98" height="28" rx="4"/><text x="313" y="200" text-anchor="middle" class="small">BottomRight</text>
<text x="195" y="240" text-anchor="middle" class="small">Anchor: moves a control, keeps its size</text>
<rect class="box" x="410" y="20" width="210" height="197" rx="6"/>
<rect class="box warm" x="410" y="20" width="210" height="34" rx="6"/><text x="515" y="42" text-anchor="middle" class="small">Dock.Top</text>
<rect class="box warm" x="410" y="60" width="86" height="157" rx="6"/><text x="453" y="142" text-anchor="middle" class="small">Dock.Left</text>
<text x="515" y="240" text-anchor="middle" class="small">Dock: also stretches it</text>
</svg>
<figcaption>Anchors place a control inside its parent. Docking also makes it as wide or as high as its parent.</figcaption>
</figure>

| Code | Where it goes |
|---|---|
| `score.Anchor(Anchor.TopRight)` | In the top-right corner of its parent |
| `score.X = -16; score.Y = 16;` after that | 16 pixels away from both edges |
| `panel.Dock(Dock.Fill)` | Over the whole parent |
| `new StackPanel { Spacing = 10 }` | Its children go below each other, 10 pixels apart |
| `Orientation = Orientation.Horizontal` | Its children go next to each other |
| `WidthUnits = DimensionUnitType.PercentageOfParent` | `Width` is now a percentage |

The parent is the panel you've added a control to, or the screen for a control that you've added with `AddToRoot`. So you can nest panels, and everything stays in place when the window changes.

Call `Anchor` or `Dock` first and set `X` and `Y` afterwards, because both calls overwrite them.

Some screens hide their edges. TVs can crop the picture, and phones have notches and rounded corners. Keep important UI a little way in from the edges.

## Sliders and check boxes

The options menu uses two more controls. A `Slider` has a value between a minimum and a maximum. Dragging it, or pressing Left and Right while it has the focus, changes the value and raises `ValueChanged`. `SmallChange` is the size of one key press:

```csharp file="snippets/ui/Game1.cs" region="Options" title=""
```

Gum has many more controls, such as radio buttons, list boxes, combo boxes, tabs and scrolling panels. They all work the same way, and [its documentation](https://docs.flatredball.com/gum/code/controls) has an example for each one.

## A text box

Typing text is harder than it looks: a caret, selecting, copy and paste, held keys, different keyboard layouts. `TextBox` does all of it. Call this method at the end of `ShowTitle`, and the title menu asks for a name:

```csharp file="snippets/ui/Game1.cs" region="TextBox" title=""
```

A click gives it the focus, and so do Tab and the arrow keys. While you type, Enter doesn't click any of the menu's buttons. When I typed "Ada é 日 toolongname", the box stopped at 12 characters. The *é* was fine. The Chinese character isn't in Space Grotesk, so it appeared as a question mark, and Gum wrote a message about it to the console. With MonoGame's own `SpriteFont`, the same character would have [crashed the game](text.html#characters-the-font-doesnt-have).

## The HUD

The **HUD** (heads-up display) shows the player's state during play. Gum's layout is useful here too. This class shows lives, a score and a health bar:

```csharp file="snippets/ui/Hud.cs" region="Hud" title="Hud.cs"
```

Create it when the game starts, and call its `Update` once per frame with the current values. When the game is over, call `Remove` and show the title menu again:

```csharp file="snippets/ui/Game1.cs" region="HudUse"
```

A label is a control, but the pictures and rectangles are Gum's simpler building blocks, whose names end in `Runtime`. They're made for showing things, not for clicking.

Three common techniques appear here:

- **Right-aligned numbers.** The score is anchored by its right edge, so it grows to the left and never runs off the screen.
- **Text that's rebuilt only when it changes.** Formatting `$"Score {score}"` in every frame would create a new string each time. See [Garbage-free text](text.html#garbage-free-text).
- **A trailing health bar.** When the player is hurt, the red part drops at once, and a lighter part behind it shrinks slowly to catch up, showing how much was lost.

<figure class="fig"><img src="img/ui-example.png" alt="Left: a title screen with three blue pixel-art buttons, Play, Options and Quit, and a text box below them that says Ada. Options has the focus, marked by a yellow line under it. Right: a platformer level with a HUD: two full hearts and one dark heart in the top-left corner, Score 2450 in the top-right corner, and a red health bar with a lighter section at the bottom centre." width="1310" height="380" loading="lazy"><figcaption>This chapter's menu and HUD, rendered in MonoGame. The level is from the <a href="tilemaps.html">Tilemaps</a> chapter.</figcaption></figure>

Drawing this UI took about 0.1 ms per frame in my tests, and it needed almost no new memory.

## Your own look

By default, Gum's controls are blue rectangles with a plain font. To change all of them at once, set the colours and the font **before** you create any controls: in `Initialize`, between `GumUI.Initialize(this)` and `ShowTitle()`. First the fonts, which come from files in your `Content` folder. (They need a [copy rule](text.html#beyond-spritefont) in the Content Builder.)

```csharp file="snippets/ui/Game1.cs" region="FontUsing" title=""
```

```csharp file="snippets/ui/Game1.cs" region="Font" title=""
```

Then the style:

```csharp file="snippets/ui/Game1.cs" region="StyleUsing" title=""
```

```csharp file="snippets/ui/Game1.cs" region="Style" title=""
```

A single text can have a look of its own. The `TextRuntime` from the HUD has properties for an outline and a drop shadow. [Neon Swarm](neon-swarm-1.html#step-8-the-menus) makes its headings glow with one: the shadow has the colour of the text, no offset and a lot of blur.

> [!TIP]
> Gum makes a font when a text first needs it: once for every size, style and blur. In my tests, that took 20 to 45 milliseconds, longer than a frame. So create the big headings while your game loads, not in the middle of the action. And if you set several of these properties on one text, call `SuspendLayout()` before and `ResumeLayout()` after. Otherwise, every change makes another font: one glowing heading took 140 milliseconds instead of 45.

There are also ready-made **themes** on NuGet, such as `Gum.Themes.DarkPro.MonoGame` and `Gum.Themes.Retro95.MonoGame`. Install one and call its `Apply` method instead of setting a style.

### Nine-slice panels {#nine-slice-panels}

Flat rectangles don't suit every game. With a picture, though, there's a problem: buttons, dialogs and text boxes come in many sizes, and stretching a small picture distorts its corners and border. **Nine-slice** scaling avoids that by cutting the picture into nine pieces:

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

Gum draws all its controls this way, so you only have to give them another picture. The [starter asset pack](downloads/StarterAssets.zip) includes `panel.png`, a light grey 16 × 16 panel with a 3-pixel border. Load it as a texture, `_panel`, and use it for a button:

```csharp file="snippets/ui/Game1.cs" region="ButtonTexture" title=""
```

Gum multiplies the picture with the button's colour, so one light picture works for every colour. It also gets lighter and darker by itself when the mouse is over the button or presses it.

## Dialogs

A question like "Quit to the title?" must be answered before anything else happens. A control that you add to `GumUI.ModalRoot` appears on top, and as long as it's there, the mouse, the keyboard and gamepads can't reach anything below it. Its background is a nine-slice of its own:

```csharp file="snippets/ui/Game1.cs" region="Dialog" title=""
```

"No" has the focus here. If a player presses Enter without reading, nothing bad happens.

When a dialog closes, nothing has the focus any more. If there's a menu under it, set `IsFocused = true` on one of its buttons.

## UI and screens

In a game with several [screens](architecture.html#scenes), each screen should bring its own UI and take it away again. This base class does that with MonoGame.Extended's `GameScreen`. It also stops the UI of a covered screen from reacting, and brings the focus back when that screen is on top again:

```csharp file="snippets/ui/UiScreen.cs" region="UiScreen" title="UiScreen.cs"
```

A pause screen then only has to describe its controls:

```csharp file="snippets/ui/UiScreen.cs" region="PauseScreen" title="PauseScreen.cs"
```

With these screens, call `GumUI.Update` in your `Game1.Update` *before* `base.Update`, and leave `GumUI.Draw()` out of `Game1.Draw`. The top screen draws the UI itself, so that a [fade](architecture.html#fading-from-one-screen-to-another) between two screens covers it too.

## UI at different screen sizes

There are two ways to deal with a window that changes its size, and Gum has one line for each:

- **`EnableZoomToWindow()`** makes the UI bigger and smaller with the window. This chapter's UI was designed for 1280 × 720. In an 1800 × 540 window, it's drawn at 75%, and because that window is wider, there's more room at the sides: the score stays in its corner and the health bar in the middle. The window's height decides how big things are. For a tall, narrow window, as on a phone, pass `WindowZoomMode.WidthDominant`. Whatever size the window has when you call this method counts as 100%. If your game can start in fullscreen, tell Gum what you designed for instead: `EnableZoomToWindow(defaultZoom: Window.ClientBounds.Height / 720f)`.
- **`EnableExpandToWindow()`** keeps every control at the same size in pixels, so a bigger window has more room. It suits tools and editors.

Gum always works with the whole window. If the world is drawn through a camera with a [`BoxingViewportAdapter`](camera.html#one-view-for-every-window-size), the graphics card draws only between the bars, and you have to give it the whole window back before you draw the UI. `UiScreen` does that. When I left it out, in a window with a bar at the top, the whole UI moved down by the height of that bar, its lower end was cut off, and the buttons didn't react where they were drawn, but above.

Scaled text would be blurry, because its letters are pictures of one fixed size. The line `TextRuntime.UseFontOversampling = true` above solves that: Gum creates the letters again at the size they have on screen. For a pixel font in a pixel-art game, leave it off.

## Accessibility

Small choices make a game playable by many more people:

- Let players [rebind the controls](input.html#actions-not-keys).
- Don't rely on colour alone to show the focus. A yellow button is invisible to some colour-blind players; adding a marker such as an arrow, or making the focused button larger, helps everyone.
- Offer a text-size option, and keep text large enough to read on a TV from a sofa.
- Make every menu work with only a gamepad, and with only a keyboard.
- Let the game be paused at any time, including during cutscenes.

The [Game feel](game-feel.html) chapter lists more options, such as reducing screen shake and flashing.

## The visual editor, and other libraries {#libraries-for-larger-interfaces}

You can also design your UI with the mouse, in [Gum's editor](https://docs.flatredball.com/gum/gum-tool/setup). It saves a project that your game loads with `GumUI.Initialize(this, "GumProject/GumProject.gumj")`, and you connect the buttons' `Click` events in code. That's the better way for big interfaces, or when the person who designs them doesn't program.

Gum isn't the only option:

- **[Myra](https://github.com/MyraUI/Myra)** has many controls, including trees, windows and dialogs. Its layouts are written in code or in XML files, and it has an editor called MyraPad.
- **[MLEM.Ui](https://mlem.ellpeck.de/)** is part of MLEM, a family of small MonoGame libraries. It's made for the mouse, the keyboard, gamepads and touch.
- **[Apos.Gui](https://github.com/Apostolique/Apos.Gui)** is an **immediate-mode** library: you describe the whole UI again in every frame, as in `if (Button.Put("Play").Clicked) …`, and you don't keep any control objects.
- **Dear ImGui** is the best-known immediate-mode library. It's meant for tools rather than for players, and the [Debugging](debugging.html) chapter uses it to change values while the game runs.

## Common mistakes

| Problem | Fix |
|---|---|
| Keyboard and gamepad do nothing | No control has the focus. Set `IsFocused = true` on one when a menu opens. |
| Tab works, but the arrow keys don't | Add `UpKeyCombos` and `DownKeyCombos`, as above. |
| The new colours or font don't show | The controls were created before the style was set. Set the style first. |
| A control ignores its `X` and `Y` | `Anchor` or `Dock` was called after them, and overwrote them. |
| A button is much higher than its `Height` | That number is added to the height of its text. Use a smaller one, or `HeightUnits = DimensionUnitType.Absolute`. |
| The UI is tiny in fullscreen | The game started in fullscreen, so that counts as 100%. Pass `defaultZoom`, as above. |
| The game stops for a moment when a menu opens | It makes a new font. Create one text of that size while the game loads. |
| Text is always the same small font | The font's name isn't registered, its file isn't in the output folder, or `UseKernSmith` is missing. |
| The UI is shifted, cut off, or reacts next to the buttons | A camera's smaller viewport is still active. Set the whole window's before `GumUI.Draw()`, as `UiScreen` does. |
| A click on a button also fires a shot | Check whether the mouse is over a control before you use a click in the game. |
| The buttons of a covered menu still react | Set `IsInputBlocked = true` on its `Visual`, or add the menu on top to `ModalRoot`. |
| Two menus appear on top of each other | The old one is still there. Call `RemoveFromRoot()` on it. |
| CS0104 or CS0118 for `Button` or `Styling` | Two namespaces have the same name. Add a `using Button = …;` line. |

## Exercises

1. Add a second slider for the sound effects. Connect it to `SoundEffect.MasterVolume`.
2. Give the options menu a "Back" that also works with Escape and with the gamepad's B button.
3. Add an `OptionsScreen` based on `UiScreen`, and open it from both the title and the pause screen.
4. Make the hearts beat when only one is left: change the last heart's `Width` and `Height` with a sine wave.
5. Show the player's coins as a picture and a number, in a horizontal `StackPanel` under the hearts.
6. Install one of the themes and compare it with your own style.
7. Add a button to rebind the jump key. When it's clicked, it says "Press a key…" and uses the next key that's pressed. The [Input](input.html#actions-not-keys) chapter shows how.
