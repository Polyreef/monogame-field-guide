---
title: Drawing text
nav: Text
description: Drawing text in MonoGame. SpriteFonts from .spritefont files or straight from a .ttf, measuring and aligning, and FontStashSharp for any size, outlines, glows, word wrap and coloured words. Plus typewriter text, number formatting pitfalls and characters outside English.
level: beginner
---

MonoGame draws text with a **SpriteFont**: a texture holding a picture of every character (a **glyph**), plus the data to place them side by side. The content pipeline makes it from a normal font file at build time, so drawing text is just drawing many small sprites, and it's fast.

The catch is that a SpriteFont is built at **one size**, for a **fixed set of characters**, chosen in advance. That's fine for a small game with a score and a title. When you want more, such as many sizes, outlines, wrapped or coloured text, use [FontStashSharp](#beyond-spritefont), the library that most MonoGame games use for it. This chapter covers both.

## Getting a font

You need a `.ttf` or `.otf` font file you're allowed to ship with your game. Good free sources:

- **[Google Fonts](https://fonts.google.com/)**: hundreds of families, nearly all under the SIL Open Font License (OFL), which allows bundling in games. Ship the font's licence text with your game.
- **Pixel fonts** look great in pixel-art games: search for "pixel font" on Google Fonts or itch.io, and check each licence.

The guide's asset pack uses **Space Grotesk** (OFL), in its Medium and Bold weights, and includes three ready-made descriptions: `Hud.spritefont` (Medium, 16 point), `Title.spritefont` (Bold, 36 point) and `Logo.spritefont` (Bold, 72 point, for big titles).

> [!CAUTION]
> Fonts are software with licences. The fonts installed on your computer (Arial, Segoe UI, Helvetica...) usually **don't** allow you to redistribute them inside a game. Use fonts whose licence says you can.

## Option 1: a .spritefont description

The classic way is a small XML file next to the font file, describing what to build:

```xml title="Content/Assets/Fonts/Hud.spritefont" file="projects/StarterAssets/Fonts/Hud.spritefont"
```

| Element | Meaning |
|---|---|
| `FontName` | A font file in the same folder (name without extension, or with it), or the name of a font installed on the build machine. Prefer the file: it builds the same on every computer. |
| `Size` | Size in points, rendered at 96 DPI, so one point is 1⅓ pixels. The 16-point `Hud` font measures 27 pixels from one line to the next. |
| `Spacing` | Extra pixels added between characters. |
| `UseKerning` | Use the font's kerning pairs (for example, pulling "A" and "V" closer). Usually `true`. |
| `Style` | `Regular`, `Bold`, `Italic` or `Bold, Italic`. It selects the style of an *installed* font. With a font file it does nothing (tested: a `Bold` build of the same file came out identical), so point `FontName` at the bold file instead. |
| `DefaultCharacter` | Drawn in place of any character the font doesn't have. Without it, such characters **crash** the game (see [below](#characters-the-font-doesnt-have)). |
| `CharacterRegions` | The ranges of Unicode characters to include. Every character costs texture space. |

Add Content Builder rules for the fonts. With the common `Include<WildcardRule>("*")` rule, exclude the `.ttf` file, or it will **also** be built as a font of its own (12 points, English characters only), because the Content Builder knows how to import `.ttf` files directly:

```csharp file="snippets/text-builder/Builder.cs" region="SpriteFontRules"
```

The `.spritefont` still finds the `.ttf` next to it; excluding it only stops it from becoming a separate asset.

## Option 2: straight from a .ttf

With the Content Builder you can skip the XML and set the same options in code. The `.ttf` importer takes `Size`, `Spacing`, `UseKerning`, `Style`, `DefaultCharacter` and `CharacterRegions` (which starts with Basic Latin, 32 to 126):

```csharp file="snippets/text-builder/Builder.cs" region="TtfRule"
```

That builds `Fonts/Dialog` from the same `.ttf`. To build one font file at several sizes, give each rule its own output name. One quirk found while testing: two rules for the **same input path** don't both build; the later one replaces the earlier. Use a wildcard rule or a copy of the file if you need several fonts from one `.ttf`.

## Drawing text

Load a SpriteFont like any other asset:

```csharp file="snippets/text/TextGame.cs" region="Fields"
```

```csharp file="snippets/text/TextGame.cs" region="Load"
```

Draw it with `DrawString`, inside a `SpriteBatch.Begin`/`End` pair, like sprites:

```csharp file="snippets/text/TextGame.cs" region="Basic"
```

The position is the **top-left** of the text. `DrawString` also has the same extra parameters as `Draw`: rotation, origin, scale, effects and layer depth.

```csharp file="snippets/text/TextGame.cs" region="Full"
```

Text can contain `\n` for line breaks. `\r` is ignored, so Windows line endings in text files are fine.

## Measuring and aligning

`MeasureString` returns the size of a piece of text in pixels, as a `Vector2`. Measured from the 16-point `Hud` font: `"Hello"` is 49 × 27, and `"Hello\nWorld"` is 58 × 54 (two lines, as wide as the widest line). The height of one line is the font's `LineSpacing` (27 here), including the gap to the next line.

With the size you can align text any way you like. Right-aligned, for a score in the corner:

```csharp file="snippets/text/TextGame.cs" region="Right"
```

Centred, for titles and buttons, with the origin at half the measured size. This is an [extension method](csharp-primer.html#extension-methods), so it goes into a static class:

```csharp file="snippets/text/TextGame.cs" region="Centered" title="TextHelpers.cs"
```

The rounding matters: text drawn at fractional pixel positions is resampled and looks soft, especially pixel fonts. Snap text positions to whole pixels.

A SpriteFont has no effects built in. For a **shadow**, draw the text twice, first a darker copy that's a little lower and further to the right:

```csharp file="snippets/text/TextGame.cs" region="Shadow" title="TextHelpers.cs"
```

## FontStashSharp: any size from one file {#beyond-spritefont}

[FontStashSharp](https://github.com/FontStashSharp/FontStashSharp) works the other way round. It loads the `.ttf` file while the game runs, and creates each character at the size you ask for, the first time you draw it. One font file is enough for every size, and there's nothing to choose in advance.

Add the package `FontStashSharp.MonoGame` ([how to add a library](first-project.html#adding-a-library)). The game needs the font file itself, so tell the Content Builder to copy it. Put this rule after your other font rules, because the last rule for a file wins:

```csharp file="snippets/text-builder/Builder.cs" region="CopyRule" title="Builder.cs"
```

```csharp file="snippets/text/FontStashGame.cs" region="Usings" title="Game1.cs"
```

```csharp file="snippets/text/FontStashGame.cs" region="Load" title=""
```

Then ask for a size wherever you draw. `GetFont` returns the same object every time, so you can call it in every frame:

```csharp file="snippets/text/FontStashGame.cs" region="Sizes" title=""
```

`MeasureString` works as before, and the optional parameters of `DrawString` keep the code short. This text is centred on a point:

```csharp file="snippets/text/FontStashGame.cs" region="Centered" title=""
```

> [!NOTE]
> The size is the height of a line in pixels, while a SpriteFont's size is in points. So the same number gives you smaller text. The 36-point `Title` SpriteFont has 61 pixels from line to line, and `GetFont(61)` matches it.

Creating characters takes a moment, once for each size. In my test, 38 characters at size 40 took 6 to 11 milliseconds the first time, and 0.2 the next. If you notice a hitch when a big title appears, draw it once, invisibly, while the level loads.

### Outlines and glows {#shadows-and-outlines}

An outline keeps text readable on any background. FontStashSharp can draw one with every character:

```csharp file="snippets/text/FontStashGame.cs" region="Outline" title=""
```

The outline is always black, and it makes the text a little bigger: everything moves right and down by the `effectAmount`. The blur effect does the same, so this glow moves the blurred copy back:

```csharp file="snippets/text/FontStashGame.cs" region="Glow" title=""
```

<figure class="fig"><img src="img/text-effects.png" alt="Text effects on a blue panel: white text with a drop shadow, a golden plus 100 with a black outline, and the word MAGIC with a violet glow. In the middle, the word PAUSED inside the rectangle returned by MeasureString, with a red dot at its centre. On the right, a sentence wrapped onto two lines inside a white box, with golden and green words and a small picture of a crate." width="1100" height="330" loading="lazy"><figcaption>This chapter's effects, rendered by MonoGame.</figcaption></figure>

### Word wrap and coloured words {#word-wrap}

`DrawString` never wraps lines by itself. `RichTextLayout` does, and it also understands commands inside the text, which start with a slash. This one uses `/c[…]` for a colour, `/cd` to go back to the default colour, and `/i[…]` for a picture. A picture starts at the top of its line, so `/v[5]` moves it down by 5 pixels, and `/v[0]` moves the rest of the text back up. Your code decides which picture belongs to a name:

```csharp file="snippets/text/FontStashGame.cs" region="RichText" title=""
```

```csharp file="snippets/text/FontStashGame.cs" region="DrawRichText" title=""
```

The picture is drawn at its own size, here 16 × 16 pixels. (`TextureFragment` also has a `Scale`. With a `SpriteBatch` it makes room for a bigger picture, but the picture itself stays small, at least in version 1.6.2.)

Create the layout once, when the text changes, and draw it as often as you like. Its `Size` tells you how big the box behind it must be. There are [more commands](https://fontstashsharp.github.io/FontStashSharp/docs/rich-text.html), for example for another font or an underline.

> [!WARNING]
> A slash in normal text can turn into a command by accident. `yes/no` becomes "yes", a new line and "o", because `/n` starts a new line. Write `//` for a real slash, and set `SupportsCommands = false` for text that players have typed.

### Typewriter text

Dialogue that appears one letter at a time is just a growing part of the string. A `StringSegment` is such a part. Unlike `Substring`, it doesn't create a new string in every frame:

```csharp file="snippets/text/FontStashGame.cs" region="Typewriter" title=""
```

This text has its line breaks in it already. If a program breaks the lines, it must do so for the **whole** text before revealing it. Otherwise, a long word starts at the end of one line and jumps to the next as soon as it no longer fits.

## Numbers and the player's language

Converting numbers to text uses the computer's **culture** (language and region settings) by default. That affects your game in two ways: decimal points become commas in many countries, and some cultures group thousands with special space characters that your font probably doesn't include. Tested with .NET 10:

| Culture | `1234567` formatted with `"N0"` | `83.5f` formatted with `"0.0"` |
|---|---|---|
| English (en-US) and invariant | `1,234,567` | `83.5` |
| German (de-DE) | `1.234.567` | `83,5` |
| Hungarian (hu-HU), Russian (ru-RU) | `1 234 567` with U+00A0 no-break spaces | `83,5` |
| French (fr-FR) | `1 234 567` with **U+202F** narrow no-break spaces | `83,5` |

U+202F isn't in the usual character regions, so a French player would see `1?234?567`, or the game would crash if the font has no `DefaultCharacter`. For a HUD, pass `CultureInfo.InvariantCulture` when formatting:

```csharp file="snippets/text/TextGame.cs" region="Formats"
```

Or make the whole game culture-neutral at startup, which also protects you when **parsing** numbers. Tested: `float.Parse("2.5")` on a computer set to German returns **25**, because `.` is the German thousands separator. (`System.Text.Json` always parses JSON numbers the same way, whatever the culture.)

```csharp file="snippets/text/TextGame.cs" region="Invariant"
```

## Characters the font doesn't have

A SpriteFont knows only the characters in its regions. When asked to draw or measure anything else, it draws the `DefaultCharacter` instead. If it has none, it throws:

```text
System.ArgumentException: Text contains characters that cannot be resolved by this SpriteFont. (Parameter 'text')
```

This happens with characters you might not think of: a **tab** (`\t`) isn't in any font either, and is drawn as the default character. Player names, chat and text from files can contain anything, including emoji. Filter text you didn't write yourself:

```csharp file="snippets/text/TextGame.cs" region="Sanitize" title="TextHelpers.cs"
```

`font.Characters` lists every character the font contains, if you need to check.

FontStashSharp never throws. It uses every character that's in the font file, and draws a space for the others. You can also give it a second font to look in, for example one for Japanese:

```csharp file="snippets/text/FontStashGame.cs" region="Fallback" title=""
```

### Other languages

For a SpriteFont, add the Unicode ranges your languages need to `CharacterRegions`:

| Languages | Ranges (decimal) |
|---|---|
| English | 32–126 |
| Western and Central European (French, German, Spanish, Hungarian, Polish, Czech...) | add 160–383 |
| Greek | add 880–1023 |
| Cyrillic (Russian, Ukrainian...) | add 1024–1279 |
| Japanese, Chinese, Korean | thousands of characters: see below |

The font file must actually contain those characters; check on its Google Fonts page or in a font viewer. Space Grotesk covers the Latin alphabets of most European languages, but not Greek or Cyrillic.

Every character is stored in the font texture, so the number of characters and the size multiply. Measured: the 16-point `Hud` font with 319 characters builds a 256 × 288 texture, and the 36-point `Title` font a 1024 × 316 one. The 72-point `Logo` font holds only the 95 Basic Latin characters, and still needs 1024 × 324. A Chinese font needs several thousand characters, which at a large size outgrows any texture. For those languages, use FontStashSharp, which only creates the characters it draws.

## Crisp text

- **Draw at the size you've got.** Scaling a SpriteFont up makes it blurry (or blocky, with point sampling), and scaling down loses detail. Build a separate SpriteFont for each size, or ask FontStashSharp for the size you need. If a [camera](camera.html) or a [virtual screen](render-targets.html#resolution-independence) enlarges the picture, the text in it is enlarged too, so draw the text of your UI afterwards.
- **Snap positions to whole pixels**, as `DrawCentered` does.
- **Pixel fonts**: draw with `SamplerState.PointClamp`, and use the size the font was designed for, or a whole multiple of it.
- **Texture format**: the font processor compresses glyph textures by default. Testing showed DXT3 on desktop, which keeps glyph edges fine for most fonts. If you see artifacts, set `TextureFormat = TextureProcessorOutputFormat.Color` on the processor, as in the [.ttf example](#option-2-straight-from-a-ttf).

<figure class="fig"><img src="img/text-fonts.png" alt="The Space Grotesk font in several sizes: a 16 point pangram, accented European text and HUD-style numbers in Medium, a 36 point title and a red GAME OVER in Bold, and the 16 point font scaled up twice, which looks blocky." width="900" height="420" loading="lazy"><figcaption>The asset pack's Hud and Title fonts. The last line is the 16-point font scaled by 2 with point sampling: usable for a retro look, but not the same as a 32-point font.</figcaption></figure>

## Fine-tuning

The line spacing and character spacing can be changed at runtime:

```csharp file="snippets/text/TextGame.cs" region="Spacing"
```

These change the font object, which is shared by everything that loaded it, so set them once after loading.

## Garbage-free text

`$"Score: {_score}"` creates a new string each time it runs. Doing that every frame creates work for the garbage collector, which can cause small stutters in long sessions (see [Performance](performance.html)). `DrawString` also accepts a `StringBuilder`, so you can reuse one buffer and only rebuild the text when the value changes:

```csharp file="snippets/text/TextGame.cs" region="CachedFields"
```

```csharp file="snippets/text/TextGame.cs" region="Cached"
```

Don't contort simple code to avoid every string; a handful per frame is harmless. This matters for text that changes every frame, such as a timer or a debug readout.

## Which one should you use?

| | SpriteFont | FontStashSharp |
|---|---|---|
| Sizes | One per file | Any |
| Characters | Chosen in advance; others crash or become `?` | Everything in the font file; others are blank |
| Outline, blur, word wrap, colours | Do it yourself | Built in |
| 100 texts of 45 characters | 0.07 ms | 0.30 ms |
| The `.ttf` file is in your game | No | Yes, so check that its licence allows it |

Both are fast enough for any game. Menus and HUDs don't need either of them directly: [Gum](ui.html) brings its own text, and creates fonts at any size in the same way.

Two more formats exist for special cases. Fonts that you've drawn yourself can be built with the pipeline's *Font Texture* processor (`FontTextureProcessor`), from an image where magenta pixels separate the characters, as in XNA. And MonoGame.Extended can load **BMFont** files (`.fnt`), which tools like Hiero and AngelCode's BMFont create with effects already in the picture.

## Exercises

1. Draw your name centred on the screen with `DrawCentered`, in the `Title` font, with a shadow.
2. Show a timer in the top-right corner in the format `m:ss.ff`, right-aligned so it doesn't jiggle as the digits change. (Hint: digits have different widths in most fonts. Measure `"0:00.00"` once and align to that.)
3. Make a dialogue box: a dark rectangle at the bottom of the screen, with typewriter text. Pressing Space should first reveal the whole text, then move to the next one.
4. Change your computer's region to French or German and run a game that shows `score.ToString("N0")`. Then fix it with `CultureInfo.InvariantCulture`.
5. Build a 24-point font straight from the `.ttf` with a Content Builder rule, and compare it with the 16-point `Hud` font scaled by 1.5.
6. Let "+100" appear where a coin was collected: with an outline, rising slowly and fading out. Then make it pop up with a [tween](animation.html#tweening-from-a-to-b-over-time).
