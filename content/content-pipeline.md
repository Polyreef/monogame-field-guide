---
title: The content pipeline
nav: The content pipeline
description: How MonoGame turns images, sounds, fonts and shaders into game-ready files with the Content Builder, how to write build rules, load assets at runtime, use data files, and work with the legacy MGCB tools.
level: beginner
---

Games are mostly **content**: images, sounds, music, fonts, shaders, models and level data. MonoGame doesn't load a PNG straight off the disk while the game runs (although it can, as you'll see). Instead, a build step called the **content pipeline** converts every asset into an optimized, platform-specific `.xnb` file ahead of time, and your game loads those with one line of code.

## Why a pipeline?

- **Speed.** Images are decoded, converted to the format the graphics card wants and saved ready to upload. Loading becomes a fast copy instead of PNG decompression.
- **The right format for each platform.** The same `.fx` shader is compiled for OpenGL, Vulkan or DirectX; textures can be compressed differently for phones and PCs.
- **Errors at build time.** A broken shader or a font that can't be found fails the build, not the player's game.
- **One way to load everything.** `Content.Load<T>("name")` works for every asset type on every platform.

## How it fits together

<figure class="fig diagram">
<svg viewBox="0 0 800 250" role="img" aria-label="The content pipeline. At build time, a source file such as Sprites/player.png in Content/Assets is read by an importer, converted by a processor and written as Content/Sprites/player.xnb. At run time, Content.Load of Texture2D with the name Sprites/player reads the xnb file and returns a Texture2D object.">
<defs><marker id="cp-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<text x="10" y="24" class="small muted">BUILD TIME: the Content Builder runs before your code compiles</text>
<rect class="box" x="10" y="40" width="150" height="56" rx="8"/><text x="85" y="64" text-anchor="middle" class="mono">player.png</text><text x="85" y="84" text-anchor="middle" class="small muted">Assets/Sprites</text>
<rect class="box hot" x="200" y="40" width="150" height="56" rx="8"/><text x="275" y="64" text-anchor="middle">Importer</text><text x="275" y="84" text-anchor="middle" class="small muted">reads the file</text>
<rect class="box hot" x="390" y="40" width="150" height="56" rx="8"/><text x="465" y="64" text-anchor="middle">Processor</text><text x="465" y="84" text-anchor="middle" class="small muted">converts it</text>
<rect class="box" x="580" y="40" width="200" height="56" rx="8"/><text x="680" y="64" text-anchor="middle" class="mono">player.xnb</text><text x="680" y="84" text-anchor="middle" class="small muted">bin/.../Content/Sprites</text>
<path class="line" d="M160 68 H197" marker-end="url(#cp-arr)"/><path class="line" d="M350 68 H387" marker-end="url(#cp-arr)"/><path class="line" d="M540 68 H577" marker-end="url(#cp-arr)"/>
<path class="line dash" d="M10 128 H790"/>
<text x="10" y="156" class="small muted">RUN TIME: your game loads the built file</text>
<path class="line" d="M680 96 V172 H577" marker-end="url(#cp-arr)"/>
<rect class="box warm" x="230" y="172" width="345" height="56" rx="8"/><text x="402" y="205" text-anchor="middle" class="mono">Content.Load&lt;Texture2D&gt;("Sprites/player")</text>
<rect class="box" x="10" y="172" width="170" height="56" rx="8"/><text x="95" y="205" text-anchor="middle" class="mono">Texture2D</text>
<path class="line" d="M230 200 H183" marker-end="url(#cp-arr)"/>
</svg>
<figcaption>An importer reads each asset, a processor converts it, and the result is loaded by name at run time.</figcaption>
</figure>

In a project made with `dotnet new monogame`, three things work together:

- **`Content/Assets/`** holds your source files, organized in folders however you like.
- **`Content/Builder/Builder.cs`** is a small C# program, the **Content Builder**, whose rules decide which files are built, which are copied and which are ignored.
- **`Content/BuildContent.targets`** runs the builder every time a platform project builds, and puts the results in a `Content` folder next to the game's executable.

## Your first asset

:::steps
1. Find a PNG image, for example a small character or a ball, and copy it to `Content/Assets/Sprites/player.png` (create the `Sprites` folder).
2. Open `Content/Builder/Builder.cs` and add a rule inside `GetContentCollection`, just before `return content;`: `content.Include<WildcardRule>("*");`. This builds every file in `Assets` with default settings.
3. Delete `Content/Assets/readme.txt` (the builder doesn't know how to build a `.txt` file and would warn about it).
4. Build the game: `dotnet build`. Among the output you'll see a line ending in `Content/Sprites/player.xnb` and a summary such as `1 succeeded, 0 failed`.
5. Load it in `LoadContent` with `Content.Load<Texture2D>("Sprites/player")`. The next chapter, [Drawing sprites](drawing-sprites.html), puts it on screen.
:::

That's the whole workflow: drop files into `Assets`, make sure a rule includes them, build, and load them by name. Once a folder rule covers a file type, adding more files needs no changes to the builder at all.

> [!TIP]
> If you need art to practise with, download the guide's [starter asset pack](downloads/StarterAssets.zip): sprites, sound effects, a music loop and a font, all free to use in your own projects.

## Writing build rules

The builder's rules live in `GetContentCollection`. Here's a good general-purpose `Builder.cs` for a 2D game:

```csharp file="snippets/content-pipeline-builder/Builder.cs" region="Full" title="Content/Builder/Builder.cs"
```

The top of the file is the entry point: `BuildContent.targets` runs this program with arguments such as the target platform and output folder, and `builder.Run(args)` does the work. You'll rarely touch that part. The rules are what matter.

### The three kinds of rule

| Method | What it does |
|---|---|
| `Include` | Builds the file through an importer and processor into an `.xnb` file. They're chosen from the file extension unless you pass your own. |
| `IncludeCopy` | Copies the file into the output unchanged. Use it for JSON, text and other data your own code reads. |
| `Exclude` | Leaves the file out. |

Each comes in a single-file form and a pattern form (`Include<WildcardRule>`, `Include<RegexRule>`):

```csharp file="snippets/content-pipeline-builder/Builder.cs" region="Single"
```

Paths are relative to `Content/Assets` and always use `/`, on every operating system.

> [!WARNING]
> In MonoGame 3.8.6.1 the single-file `IncludeCopy` needs **two** arguments, the source and the output path, and the output path is used exactly as given, so keep the file extension. MonoGame's own documentation shows a one-argument form that doesn't compile with this version. The pattern form, `IncludeCopy<WildcardRule>("Data/*.json")`, works with one.

### The last matching rule wins

Rules are applied **in order**, and a later rule overrides an earlier one for the same file. That's why the example includes everything first and then makes exceptions: the pixel-art rule replaces the default settings for `Sprites/*.png`, and the exclusions remove font files and the readme. Write them the other way round and the final `Include<WildcardRule>("*")` would bring everything back with default settings.

### Wildcards

`WildcardRule` patterns match the path relative to `Assets`:

| Pattern | Matches |
|---|---|
| `*` | Any run of characters, **including `/`**. `Sprites/*.png` also matches `Sprites/Enemies/bat.png`. |
| `?` | Any single character. |
| `[abc]` | One of the listed characters. |
| `[!abc]` | One character that is not listed. |

There are no braces: `*.{png,jpg}` silently matches nothing. Use one rule per extension, or a regular expression:

```csharp file="snippets/content-pipeline-builder/Builder.cs" region="Regex"
```

A pattern that matches nothing produces no warning. When an asset is missing from the output, check your patterns first.

### Choosing the output name

By default the output keeps the source path, with `.xnb` instead of the original extension, so `Assets/Sprites/player.png` becomes `Content/Sprites/player.xnb` and is loaded as `"Sprites/player"`. You can choose a different output path (without an extension) for a single file, as in the `Characters/Player` example above, or pass a function for a pattern:

```csharp file="snippets/content-pipeline-builder/Builder.cs" region="Rename"
```

Avoid giving one file two different output paths through overlapping `Include` rules: in testing, a file matched by both a general rule and a renaming rule was built twice, once under each name.

## What each file type becomes

With default settings, the builder picks the importer and processor from the extension:

| Files | Importer → processor | Load as | Notes |
|---|---|---|---|
| `.png`, `.jpg`, `.bmp`, `.tga`, `.psd`, `.webp`, `.dds` and many more | `TextureImporter` → `TextureProcessor` | `Texture2D` | See the settings below. |
| `.wav` | `WavImporter` → `SoundEffectProcessor` | `SoundEffect` | Short sounds, fully loaded into memory. |
| `.ogg`, `.mp3`, `.wma` | `OggImporter`/`Mp3Importer`/`WmaImporter` → `SongProcessor` | `Song` | Streamed music. Produces an `.xnb` plus an audio file next to it. |
| `.spritefont` | `FontDescriptionImporter` → `FontDescriptionProcessor` | `SpriteFont` | A font description; see [Text and fonts](text.html). |
| `.ttf`, `.otf` | `FontImporter` → `FontDescriptionProcessor` | `SpriteFont` | A font with default settings. Usually excluded, because a `.spritefont` file refers to it. |
| `.fx` | `EffectImporter` → `EffectProcessor` | `Effect` | A shader, compiled for the target platform; see [Shaders](shaders.html). |
| `.fbx` | `FbxImporter` → `ModelProcessor` | `Model` | 3D models; see [3D models](3d-models.html). |
| `.obj`, `.gltf`, `.dae`, `.blend` and about 40 more | `OpenAssetImporter` → `ModelProcessor` | `Model` | Both model importers use the Assimp library. |
| `.xml` | `XmlImporter` → `PassThroughProcessor` | Your own type | XNA's XML content format. Most new games use JSON with `IncludeCopy` instead. |
| `.mp4`, `.wmv` | `H264Importer`/`WmvImporter` → `VideoProcessor` | `Video` | Video playback isn't supported on every platform; DesktopGL has none. |

Anything else, such as `.txt` or `.json`, has no importer. An `Include` rule that reaches such a file logs `Importer: Not found` as a warning and skips it: exclude the file, or copy it with `IncludeCopy`.

## Processor settings

Processors have settings, set as properties when you pass your own processor instance to `Include`. The ones you'll meet most:

| Processor | Property | Default | Meaning |
|---|---|---|---|
| `TextureProcessor` | `ColorKeyEnabled` | `true` | Turns every pixel of exactly `ColorKeyColor` fully transparent. |
| | `ColorKeyColor` | Magenta (255, 0, 255) | The colour that becomes transparent. |
| | `PremultiplyAlpha` | `true` | Stores colours premultiplied by alpha, which is what `SpriteBatch` expects by default. |
| | `GenerateMipmaps` | `false` | Builds smaller versions of the image for drawing it far away or scaled down. Useful in 3D, not for pixel art. |
| | `TextureFormat` | `Color` | Uncompressed 32-bit. `DxtCompressed` and others save memory at a cost in quality. |
| | `ResizeToPowerOfTwo`, `MakeSquare` | `false` | Resize the image, for old hardware or special uses. |
| `SoundEffectProcessor`, `SongProcessor` | `Quality` | `Best` | `Medium` or `Low` make smaller files. |
| `EffectProcessor` | `Defines` | none | Preprocessor symbols for the shader, such as `"QUALITY=2"`. |
| `ModelProcessor` | `Scale`, `RotationX/Y/Z` | 1, 0 | Fix a model's size or orientation at build time. |

> [!IMPORTANT]
> The colour key catches people out: **any pixel that is exactly magenta (255, 0, 255) becomes invisible** unless you turn the colour key off. It's a leftover from the days before images had alpha channels. If you never use magenta as a transparency colour, disable it for your sprites as the example `Builder.cs` does.

Two more examples. Treating long `.wav` files as music rather than sound effects:

```csharp file="snippets/content-pipeline-builder/Builder.cs" region="Music"
```

Passing a symbol to a shader:

```csharp file="snippets/content-pipeline-builder/Builder.cs" region="EffectDefines"
```

## Loading content at runtime

Every `Game` has a `ContentManager` called `Content`, rooted at the folder set in the constructor (`Content.RootDirectory = "Content"`). Keep loaded assets in fields and load them once, in `LoadContent`:

```csharp file="snippets/content-pipeline/ContentGame.cs" region="Fields"
```

```csharp file="snippets/content-pipeline/ContentGame.cs" region="Load"
```

The rules of `Content.Load<T>(name)`:

- **No extension.** `"Sprites/player"`, not `"Sprites/player.png"` or `"Sprites/player.xnb"`. Either of those throws `ContentLoadException: The content file was not found.`
- **Forward slashes**, relative to the `Content` folder.
- **The type must match** what the processor produced: a `.png` loads as `Texture2D`, a `.wav` as `SoundEffect`.
- **Loading is cached.** Asking for the same name again returns the same object instantly, so it's harmless to load a texture in several places.
- **Names are case-sensitive on Linux, Android and iOS.** `"sprites/Player"` won't find `Sprites/player.xnb` there, even if it works on Windows and macOS.

> [!CAUTION]
> The cache hides case mistakes. In testing on Linux, loading `"sprites/PX"` worked when `"Sprites/px"` had already been loaded, because the cache ignores case, but failed with `ContentLoadException` from a fresh `ContentManager`. Copy asset names exactly, including capitals, and test on more than one platform.

### Unloading and per-level content

A `ContentManager` owns everything it loads, and disposes it all when you call `Unload()`. You can also unload a single asset:

```csharp file="snippets/content-pipeline/ContentGame.cs" region="Unload"
```

Don't use an asset after unloading it: it has been disposed. For games with levels, a common pattern is a second `ContentManager` for level-specific assets, unloaded when the level ends, while shared assets (fonts, UI, player sprites) stay in the main `Content`:

```csharp file="snippets/content-pipeline/ContentGame.cs" region="LevelContent"
```

## Data files: JSON, text and friends

Level layouts, dialogue, item stats and settings are usually plain data files. Copy them with `IncludeCopy` and read them with .NET's normal tools. Open them with **`TitleContainer.OpenStream`**, which finds files relative to the game's install folder on every platform, including Android and iOS, where game files aren't ordinary files on disk:

```csharp file="snippets/content-pipeline/ContentGame.cs" region="Json"
```

The matching rule in `Builder.cs` is `content.IncludeCopy<WildcardRule>("Data/*.json");`. `System.Text.Json` is built into .NET, so no extra packages are needed. The [saving chapter](saving.html) covers JSON in more depth.

For data you want validated at build time, or converted into a faster format, you can write your own importer and processor. See [Extending the content pipeline](content-extensions.html).

## Loading files without the pipeline

Sometimes you need to load an image that wasn't built in advance: a user-made level, a mod, a downloaded avatar. `Texture2D.FromStream` and `Texture2D.FromFile` load PNG, JPEG, BMP, GIF, TIFF and simple DDS images directly (but not TGA):

```csharp file="snippets/content-pipeline/ContentGame.cs" region="FromStream"
```

Two differences from pipeline textures, both confirmed in testing:

- **They are not premultiplied** and get no colour key. Without the `DefaultColorProcessors.PremultiplyAlpha` argument, semi-transparent edges look wrong with `SpriteBatch`'s default blending.
- **Relative paths are relative to the current working directory**, which isn't necessarily the game's folder (it depends on how the game was launched). `Texture2D.FromFile(GraphicsDevice, "Content/Raw/px.png")` threw `DirectoryNotFoundException` when the game was started from another folder. Build absolute paths with `Path.Combine(AppContext.BaseDirectory, ...)`, or use `TitleContainer.OpenStream` for files shipped with the game.

`SoundEffect.FromStream` and `SoundEffect.FromFile` do the same for WAV files.

## How the build runs

You rarely need to think about the builder's internals, but they explain its messages:

- It runs **before your code compiles**, every time a platform project builds. Its messages appear in the normal build output. Lines starting with `[E]` are errors and fail the build; lines starting with `[W]` become build warnings.
- It keeps a **cache** in the `obj` folder and only rebuilds an asset when the file, something it depends on, or its settings change. So builds stay fast as your game grows.
- It **cleans up** after itself: built files for assets you've removed are deleted from the output.
- It builds for the **HiDef** graphics profile unless told otherwise (`-g Reach`).

You can also run the builder yourself. From the solution folder, after one normal build:

```bash
dotnet run --project Content -- build -p DesktopGL -s Content/Assets -o bin/TestContent -i obj/TestContent --rebuild -l Debug
```

`--rebuild` ignores the cache, and `-l Debug` prints which importer and processor each file used, the quickest way to find out why an asset isn't building the way you expected.

> [!NOTE]
> The builder also has a `server` mode, in which it waits for a running game to request assets and builds them on demand. It's new in 3.8.6 and lightly documented, so this guide sticks to normal builds.

## The legacy MGCB tools

Before 3.8.6, MonoGame projects listed their content in a **`.mgcb` file**, built it with the `MonoGame.Content.Builder.Task` package and edited it with the **MGCB Editor**, a separate visual tool. The classic templates (`mgdesktopgl` and friends) still work that way, and so do most tutorials written before late 2026. You need to recognize it even if you never use it:

```text title="Content/Content.mgcb (excerpt)"
/outputDir:bin/$(Platform)
/intermediateDir:obj/$(Platform)
/platform:DesktopGL
/profile:Reach

#begin Sprites/player.png
/importer:TextureImporter
/processor:TextureProcessor
/processorParam:ColorKeyEnabled=False
/processorParam:PremultiplyAlpha=True
/build:Sprites/player.png

#begin Data/level1.json
/copy:Data/level1.json
```

Each asset has its own `#begin` block naming its importer, processor and settings. In a classic project:

- Run `dotnet tool restore` once in the project folder to install the `mgcb` command-line tools listed in `.config/dotnet-tools.json`.
- Open the editor with `dotnet mgcb-editor Content/Content.mgcb`, or by double-clicking the `.mgcb` file in Visual Studio. Use **Edit › Add › Existing Item** to add files, and the property grid to change settings. Remember to **save** before building.
- Assets build automatically when you build the game, through the `MonoGame.Content.Builder.Task` package.

Your game code is identical either way: the output is the same `.xnb` files, loaded with the same `Content.Load` calls.

### Moving a project to the Content Builder

MonoGame's documentation has a detailed [migration guide](https://docs.monogame.net/articles/getting_started/content_pipeline/content_builder/migrating_from_mgcb.html). In outline:

:::steps
1. Create a builder project next to your game with `dotnet new mgcb -o MyGame.Content` and add it to the solution with `dotnet sln add MyGame.Content/MyGame.Content.csproj`.
2. Move everything from the old `Content` folder (except the `.mgcb` file and `bin`/`obj`) into `MyGame.Content/Assets`, keeping the folder structure so asset names don't change.
3. Turn the `.mgcb` file into rules: usually one `Include<WildcardRule>("*")`, plus `IncludeCopy` for `/copy` entries and `Include` rules with processor settings for any non-default `/processorParam` lines.
4. In the game's `.csproj`, remove the `MonoGameContentReference` item and the `MonoGame.Content.Builder.Task` package, add `<MonoGamePlatform>DesktopGL</MonoGamePlatform>` (or your platform) and add `<Import Project="..\MyGame.Content\BuildContent.targets" />` before `</Project>`.
5. Delete the `.mgcb` file and the MGCB entries in `.config/dotnet-tools.json`.
6. Build, and compare the new `Content` output folder with the old one.
:::

One difference to watch: the `.mgcb` files from the classic templates build for the **Reach** profile, but the Content Builder defaults to **HiDef**. If your game relies on Reach, add `-g Reach` to the `ContentArgs` line in `BuildContent.targets`.

## Troubleshooting

| Problem | Fix |
|---|---|
| `ContentLoadException: The content file was not found.` | Check the name: no extension, forward slashes, exact capitals. Check that a rule includes the file and that the `.xnb` exists under `bin/.../Content`. |
| `[W] ... Importer: Not found` | A rule includes a file the pipeline can't build (`.txt`, `.json`, `.psd`...). Exclude it, or use `IncludeCopy`. |
| A file is missing from the output, with no error | The pattern doesn't match it (braces don't work), or a later `Exclude` removes it. Run the builder with `-l Debug`. |
| A font fails to build | The `.spritefont` names a font that isn't installed. Put the `.ttf` file next to the `.spritefont` and use its file name. |
| Magenta areas of a sprite are invisible | The colour key. Set `ColorKeyEnabled = false` for that rule. |
| Semi-transparent edges look dark or bright | Mixing premultiplied and non-premultiplied textures. Pipeline textures are premultiplied; premultiply textures loaded with `FromStream`. |
| Content doesn't rebuild in Rider | Enable **Invoke BeforeBuild and AfterBuild targets for skipped projects**, as described in [Installing your tools](setup.html). |
| Shader fails with `MGFXC0001` on macOS or Linux | DesktopGL and WindowsDX shaders need Wine there; see [Installing your tools](setup.html#step-4-optional-wine-for-shaders-on-macos-and-linux). |

## Exercises

1. Add three images in two different folders and load all three. Check the names of the `.xnb` files in the `bin` folder.
2. Create an image with a pure magenta area. Draw it with and without `ColorKeyEnabled = false` (once you've read the next chapter).
3. Write a `Data/settings.json` file with a player name and a speed, copy it with `IncludeCopy`, and print its values from `LoadContent`.
4. Try loading an asset with a wrong-case name on Linux, or ask a friend on Linux to try it. Then fix it.
5. Run the builder yourself with `-l Debug` and find which importer and processor each of your files used.
