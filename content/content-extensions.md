---
title: Content pipeline extensions
nav: Content extensions
description: Teaching the content pipeline your own file types. When an extension is worth it, the importer, processor, writer and reader, a complete level compiler that finds mistakes in levels while the game builds, build errors and settings, the build cache, and the traps I found testing with MonoGame 3.8.6.
level: advanced
---

The [content pipeline](content-pipeline.html) knows images, sounds, fonts, effects and models. You can teach it your own file types too, with a **pipeline extension**. This chapter turns the text levels from the [Tilemaps](tilemaps.html) chapter into built content: the builder checks every level when the game is built, stops with a clear message if one is broken, and saves the rest in a compact form that the game loads with `Content.Load<Level>`.

Everything here was built and run with MonoGame 3.8.6's Content Builder. Several things didn't behave as the official documentation says; they're pointed out where they come up.

## When is an extension worth it?

For most data, it isn't. A JSON file copied with `IncludeCopy` and read with `System.Text.Json`, as in [Data files](content-pipeline.html#data-files-json-text-and-friends), is less code and easier to change. An extension pays off when:

- **Mistakes should stop the build.** A level with a typo fails while you build, with the file and the position, instead of when a player reaches that level.
- **The source format is slow or big.** An editor's file can be converted once into exactly what the game needs.
- **The file refers to other content.** A processor can build the images or sounds that a file mentions, as the model processor does with a model's textures.

## How the pieces fit

<figure class="fig diagram">
<svg viewBox="0 0 762 122" role="img" aria-label="Six boxes in a row, joined by arrows. The level1.level text file goes to the Importer, which makes an array of lines. The Processor turns them into a LevelContent object. The Writer saves binary data. These three run in the content builder, when you build. An arrow labelled .xnb goes to the Reader, which turns the data into a Level object, in the game, when it runs, through Content.Load.">
<defs><marker id="ce-arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0 L10 5 L0 10 z" fill="currentColor"/></marker></defs>
<path class="line" d="M130 38 L130 32 L468 32 L468 38 M530 38 L530 32 L754 32 L754 38"/>
<text x="299" y="22" text-anchor="middle" class="small">Content builder: when you build</text>
<text x="642" y="22" text-anchor="middle" class="small">Game: when it runs</text>
<rect class="box" x="8" y="56" width="102" height="50" rx="6"/>
<text x="59" y="77" text-anchor="middle" class="small">level1.level</text>
<text x="59" y="96" text-anchor="middle" class="small">text</text>
<rect class="box hot" x="130" y="56" width="102" height="50" rx="6"/>
<text x="181" y="77" text-anchor="middle">Importer</text>
<text x="181" y="96" text-anchor="middle" class="small">string[]</text>
<rect class="box hot" x="248" y="56" width="102" height="50" rx="6"/>
<text x="299" y="77" text-anchor="middle">Processor</text>
<text x="299" y="96" text-anchor="middle" class="small">LevelContent</text>
<rect class="box hot" x="366" y="56" width="102" height="50" rx="6"/>
<text x="417" y="77" text-anchor="middle">Writer</text>
<text x="417" y="96" text-anchor="middle" class="small">bytes</text>
<rect class="box warm" x="530" y="56" width="102" height="50" rx="6"/>
<text x="581" y="77" text-anchor="middle">Reader</text>
<text x="581" y="96" text-anchor="middle" class="small">bytes to Level</text>
<rect class="box warm" x="652" y="56" width="102" height="50" rx="6"/>
<text x="703" y="77" text-anchor="middle">Level</text>
<text x="703" y="96" text-anchor="middle" class="small">Content.Load</text>
<path class="line" d="M110 81 L127 81" marker-end="url(#ce-arr)"/>
<path class="line" d="M232 81 L245 81" marker-end="url(#ce-arr)"/>
<path class="line" d="M350 81 L363 81" marker-end="url(#ce-arr)"/>
<path class="line" d="M468 81 L527 81" marker-end="url(#ce-arr)"/>
<text x="498" y="73" text-anchor="middle" class="mono">.xnb</text>
<path class="line" d="M632 81 L649 81" marker-end="url(#ce-arr)"/>
</svg>
<figcaption>The importer, processor and writer run in the content builder; the reader runs in the game. The .xnb file connects them.</figcaption>
</figure>

| Piece | Runs in | Job |
|---|---|---|
| **Importer** | Builder | Reads the source file into an object. Nothing else. |
| **Processor** | Builder | Checks and converts that object into what the game needs. Most of the work. |
| **Writer** | Builder | Saves the processor's result into the `.xnb` file, and names the reader. |
| **Reader** | Game | Reads the `.xnb` data back, in the same order, into the game's own type. |

The builder-side classes go in the **Content Builder project itself**, next to `Builder.cs`: it's an ordinary console program, so classes you add there are available to its rules. The MonoGame documentation also describes a separate class library, made with `dotnet new mgpipeline`, which is useful when several games or tools share the extension. The reader and the game's type go in the **game project**, because the builder never runs in the game.

The level files use the format from [Tilemaps](tilemaps.html#levels-in-text-files): one character per tile, `.` for empty, `@` for where the player starts.

## The importer

```csharp file="snippets/content-extensions-builder/LevelPipeline.cs" region="Using" title="Content/Builder/LevelPipeline.cs"
```

```csharp file="snippets/content-extensions-builder/LevelPipeline.cs" region="Content"
```

```csharp file="snippets/content-extensions-builder/LevelPipeline.cs" region="Importer"
```

`LevelContent` is the builder's own version of a level; the game never sees it. The `ContentImporter` attribute tells the builder which file extensions the importer reads and which processor to use by default.

> [!NOTE]
> MonoGame's own `mgpipeline` template and documentation write the attribute as `[ContentImporter(".txt", ...)]`. In 3.8.6 that constructor is marked obsolete, and using it gives a compiler warning. Pass the extensions as an array, `new[] { ".level" }`, as above.

## The processor

```csharp file="snippets/content-extensions-builder/LevelPipeline.cs" region="Processor"
```

The processor checks everything a level must get right, and throws `InvalidContentException` when something is wrong. That stops the build of that file. I built four broken levels to see the messages:

| Mistake in the file | Build error |
|---|---|
| An `X` in row 4 | `bad-tile.level: Content failed to build: ... InvalidContentException: Row 4, column 3: unknown tile 'X'.` |
| Row 6 two tiles too long | `bad-width.level: ... Row 6 is 22 tiles wide, but the first row is 20.` |
| A second `@` | `bad-two-starts.level: ... Row 8, column 3: a second start (@). There can only be one.` |
| No `@` | `bad-no-start.level: ... The level has no start (@).` |

The failed levels produced no `.xnb` files, and `dotnet build` failed with exit code 1, so a broken level can't slip into a build of the game. The other levels still built.

Two things I learned on the way:

- XNA's way of reporting a position was to pass a `ContentIdentity` with a "line,column" fragment. MonoGame 3.8.6's builder printed only the file name and the message, so put the position in the message, as `Error` above does.
- `context.Logger.LogMessage` is marked obsolete in 3.8.6. `context.Logger.Log` prints to the build output: this processor's message appeared as `level1.level: Level: 20 x 11 tiles`.

## The writer

```csharp file="snippets/content-extensions-builder/LevelPipeline.cs" region="Writer"
```

`ContentWriter` is a `BinaryWriter` with extra methods for MonoGame types such as `Vector2` and `Color`. The two `GetRuntime` methods name the game's classes, as a namespace-qualified class name, a comma, and the **assembly name**. The project templates set the assembly name once, in `Resources/Identity.props`, for every platform project, so the name is the same everywhere.

## The reader and the game's type

In the game project:

```csharp file="snippets/content-extensions/Level.cs" region="Level" title="Level.cs"
```

The reader must read exactly what the writer wrote, in the same order and with the same types: a `ReadInt32` where the writer wrote a `short` would read the wrong bytes, and everything after it would be wrong too. Then the level loads like any other content. `CreateMap` from the Tilemaps chapter's [`TextLevel`](tilemaps.html#levels-in-text-files) makes an empty map, and the loop puts in the tiles:

```csharp file="snippets/content-extensions/LevelGame.cs" region="Usage"
```

In my test, `Content.Load<Level>("Levels/level1")` returned a 20 × 11 level with the start at tile (2, 7), the crate at (14, 3), grass at (0, 9), spikes at (6, 10) and −1 for empty tiles, all as in the text file.

## Build rules and settings

Because the importer's attribute claims the `.level` extension, the usual `content.Include<WildcardRule>("*")` rule already builds level files with it, using its default processor. Give the importer and processor yourself to change a processor's settings:

```csharp file="snippets/content-extensions-builder/Builder.cs" region="Rules" title="Content/Builder/Builder.cs"
```

Any public property of a processor is a setting, like `MaxColumns` here.

## The build cache

The builder skips files that haven't changed since the last build, which keeps builds fast. When you change your extension's code, though, the files it built aren't rebuilt automatically. I tested what makes the builder rebuild a level:

| What changed | Level rebuilt? |
|---|---|
| The level file | Yes |
| A processor setting in the build rule, such as `MaxColumns` | Yes |
| The processor's code | No |
| The processor's `Version` property | No, in 3.8.6 |
| The `--rebuild` option of the builder | Yes |
| The cache file deleted | Yes |

The MonoGame documentation says that changing `Version` makes the builder rebuild. In my tests with 3.8.6 it didn't: the builder stored the new version and kept the old file. Writing `Version` as the documentation does, `{ get; set; } = "2"`, has a second problem: the base class's constructor overwrites it, and it returned `1.0.0.0`. The documentation's other form, `{ get; } = "1"`, doesn't compile (error CS8080). Written with `=>`, as above, it returns what you wrote, so it's ready for when the check works.

Until then, after changing an extension, delete the platform project's cache file, for example `Platforms/DesktopVK/obj/Debug/net10.0/cache.yaml`. The next `dotnet build` rebuilds everything.

## When the reader can't be found

If the name in `GetRuntimeReader` doesn't match a class in the game, loading fails. With one letter missing from the class name, I got:

```text
ContentLoadException: Could not find ContentTypeReader Type. Please ensure the name of the Assembly that contains the Type matches the assembly in the full type name: PixelQuest.LevelReadr, PixelQuest (PixelQuest.LevelReadr, PixelQuest).  If you are using trimming, PublishAOT, or targeting mobile platforms, you should call ContentTypeReaderManager.AddTypeCreator() on that reader type somewhere in your code.
```

Check the namespace, the class name and the assembly name. As the message says, builds that remove unused code, such as iOS builds and Native AOT, may also need the reader registered:

```csharp file="snippets/content-extensions/LevelGame.cs" region="Register"
```

I checked that registration works by building a level whose writer named a reader that doesn't exist. Without the registration, loading failed with the message above; with the registration under that exact name, the level loaded.

## Going further

- **Building other content from a processor.** `context.BuildAsset` builds another file, such as an image a level refers to, and returns a reference that the writer can save. The game then loads both with one `Content.Load`. The built-in model processor uses this for textures.
- **Dependencies.** If your processor reads another file, such as a shared tile legend, call `context.AddDependency(path)`, so that changing that file rebuilds everything that used it.
- **Separate libraries.** To share an extension, put the builder-side classes in a class library (`dotnet new mgpipeline`) and add a project reference to it from the Content Builder project. The legacy MGCB Editor loads such libraries through a `/reference:` line in the `.mgcb` file, and the MonoGame documentation says they must target .NET 8 for it.

## Common mistakes

| Symptom | Cause | Fix |
|---|---|---|
| `Could not find ContentTypeReader Type` | The name in `GetRuntimeReader` doesn't match the reader, or the assembly name is wrong | Compare it with the reader's namespace, class and the `AssemblyName` in `Identity.props`. |
| Wrong values, or an exception, when loading | The reader reads different types or a different order than the writer wrote | Write and read field by field in the same order, with the same types. |
| You changed the processor, but the game still gets old data | The build cache kept the old files | Delete the platform's `cache.yaml`, or run the builder with `--rebuild`. |
| `Importer: Not found` for your files | The extension in the importer's attribute doesn't match the files | Check the extension in the attribute, `new[] { ".level" }`, against the file names. |
| Warning CS0618 on `[ContentImporter(".level", ...)]` | The single-extension constructor is obsolete in 3.8.6 | Pass an array. |
| A broken level only fails when the game runs | The check is in the game instead of the processor | Move the check into the processor and throw `InvalidContentException`. |

## Exercises

1. Add a new tile character, such as `W` for water, to the processor's legend. Build a level that uses it, and check that the old build cache doesn't hide the change.
2. Make the processor reject levels that have no solid tile directly under the start, with a message that gives the start's position.
3. Add a `Name` to the level: let the first line of the file be `name: First steps`, store it in `LevelContent`, write it with `output.Write(string)` and read it with `ReadString`. Show it when the level starts.
4. Write a processor setting `TrimEmptyRows` that removes empty rows from the top of levels, and turn it on in the build rule for one folder only.
5. Make a `.dialogue` format, one line per message such as `Ada: Hello!`, and build it into a list of speakers and lines. Make the processor reject unknown speakers.
