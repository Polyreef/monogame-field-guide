# MonoGame Field Guide

An unofficial guide to making games with MonoGame 3.8.6 and C#, for people who have never used MonoGame. **It was made entirely with AI:** Claude did the research and made the text, the code, the games, the pictures and the sounds, and a person gave the directions. Its 39 chapters go from installing the tools to three complete games, Brick Breaker, the platformer Little Blue Hood and Neon Swarm, followed by a cheat sheet and a glossary. For jobs that most games share, it uses the community's libraries: MonoGame.Extended, Gum, MonoGame.Aseprite, Apos.Input, FontStashSharp and others. It isn't affiliated with or endorsed by the MonoGame Foundation.

Read it at **https://polyreef.github.io/monogame-field-guide/**.

The website is generated from the Markdown files in `content/` by `build.py`. The C# it shows is quoted from `snippets/` and `projects/`, and all of it compiles against MonoGame 3.8.6.1, except one C# primer example that shows a compiler error on purpose. The publishing workflow doesn't compile anything, so run `tools/verify.py` before you push a code change. Every push to `main` rebuilds the site and publishes it to GitHub Pages, through `.github/workflows/pages.yml`; a broken link stops the build, and the live site stays as it was.

Found a mistake, or something that no longer works with a newer MonoGame? [Open an issue](https://github.com/Polyreef/monogame-field-guide/issues).

## What's here

| Path | Contents |
|---|---|
| `content/` | The pages, in Markdown, and their images in `content/img/` |
| `snippets/` | The C# and shader code quoted by the pages, in folders named after the chapters. Every folder compiles. |
| `projects/` | The complete example projects, `BrickBreaker`, `LittleBlueHood` and `NeonSwarm`, and the `StarterAssets` pack. The build zips each into `site/downloads/`. |
| `libraries.json` | The version of every library that the guide uses |
| `namespaces.json` | The types in every namespace that the code uses, so that the pages can say which `using` lines a code block needs. Written by `tools/Namespaces/`. |
| `theme/` | The site's stylesheet, scripts, fonts and icons |
| `tools/` | Scripts that check the code and make the assets, `Screens/`, the MonoGame program that renders the guide's illustrations, `LevelCheck/`, which checks that the platformer's levels can be finished, and `Namespaces/`, which writes `namespaces.json` |
| `build.py` | The site generator: Python 3.10 or later, standard library only |
| `site/` | The generated website. Not edited by hand. |

## Building the site

```bash
python3 build.py            # builds site/
python3 build.py --serve    # builds, then serves it on http://localhost:8000
```

The build exits with an error if something doesn't fit together. It checks:

- every link between pages, every `#anchor` and every image,
- that the snippet regions quoted by the pages exist,
- that no raw Markdown is left on a page,
- that every C# block closes the braces that it opens, so that readers can paste it,
- that the games use the library versions in `libraries.json`,
- that a class copied from a chapter into a game (its first line says `// Copied from`) is still the same in both,
- that `namespaces.json` knows every namespace that the code uses,
- that a game's chapters show every line of its code. A region whose name starts with `Hidden` is exempt: its chapter says where to get that code.

The result is plain static files with relative links. Upload the contents of `site/` to any static host, such as GitHub Pages, Netlify, Cloudflare Pages or your own server, at the root of a domain or in a folder.

## Checking the code

Needs the .NET 10 SDK.

```bash
python3 tools/verify.py             # compile every snippet folder
python3 tools/verify.py input       # compile one folder
python3 tools/tidy_snippets.py      # find snippet lines too long for the page
```

`verify.py` writes a small project for each folder of `snippets/` into `verify/` and builds it against MonoGame 3.8.6.1, four at a time: DesktopGL by default, `MonoGame.Framework.Native` for folders whose names end in `-native`, and the content pipeline for folders ending in `-builder`. A folder with a `Program.cs` builds as a program instead of a library.

Two kinds of files tell it more:

- `packages.txt` lists the libraries that a folder needs, one per line. Their versions come from `libraries.json`. A line such as `input/Controls.cs` adds a file from another folder of `snippets/`.
- `checkpoint.txt` is in the `-checkpoint` folders, which check a game as a chapter leaves it. It lists what to leave out of the finished game and what to put in its place, and `verify.py` compiles the result.

The example projects are ordinary MonoGame solutions. In `projects/BrickBreaker`, `projects/LittleBlueHood` or `projects/NeonSwarm`:

```bash
dotnet build                                 # once: this also restores the content project
dotnet run --project Platforms/DesktopGL
dotnet run --project Platforms/DesktopVK
```

After changing a level of the platformer, check that its door and all its coins can still be reached:

```bash
dotnet build projects/LittleBlueHood         # once
dotnet run --project tools/LevelCheck        # all levels, or add -- mine for one
```

## Making the assets

The sprites, sounds, levels, models and pictures are drawn by scripts, so they can be changed and made again. Except where the table says otherwise, the scripts need only Python.

| Command | Makes |
|---|---|
| `python3 tools/make_assets.py` | Sprites, sounds, music and the Neon shapes, for the starter pack and the games. Add `--ogg ffmpeg` for the music, which needs FFmpeg. |
| `python3 tools/make_maps.py` | The starter pack's Tiled level and Aseprite file |
| `python3 tools/make_platformer.py` | The platformer's graphics and levels |
| `python3 tools/make_models.py` | The 3D models |
| `python3 tools/make_hero.py` | `theme/hero.svg`, the scene on the home page |
| `python3 tools/social_card.py` | `theme/social-card.png`, the link-preview picture (needs Firefox) |
| `tools/Screens/` | The illustrations in `content/img/` that MonoGame renders; see its README |

## Writing pages

- A page is `content/<name>.md`, with front matter (`title`, `nav`, `description`, `level`) between `---` lines. Add its name to `NAV` in `build.py` to place it in the menu.
- The Markdown dialect, with callouts, tabs, steps and figures, is described at the top of `build.py`.
- Write `{{lib:MonoGame.Extended}}` for a library's version, and `{{size:NeonSwarm.zip}}` for the size of a download. The build fills them in.
- To quote code, mark a region in a source file with `// [snippet:Name]` and `// [/snippet:Name]` (`#` in shell scripts), and write a code block with `file="snippets/folder/File.cs" region="Name"`. The marker lines never appear on the site, and the download zips leave them out. The examples' game classes have names of their own, such as `CameraGame`; blocks for `Game1.cs` and `Program.cs` show them as `Game1`, so readers can paste them.
- Above the code, the build shows the `using` lines that a C# block needs and that the reader's file doesn't have yet. It takes them from the quoted file. Code in a namespace that the guide hasn't used before needs an entry in `namespaces.json`: run `python3 tools/verify.py` and then `dotnet run --project tools/Namespaces`.

## Moving to a newer MonoGame

1. Change `MONOGAME_VERSION` in `build.py` and `MONOGAME` in `tools/verify.py`.
2. Change the MonoGame `PackageReference` versions in each project under `projects/` and `tools/`: the platform projects and `Content/Content.csproj`.
3. Run `tools/verify.py`, build and run the three games, and read the release notes for changes the chapters should mention.
4. Run `tools/social_card.py`, because the link-preview picture shows the version number.

For a newer version of a library, change `libraries.json` and the `Directory.Build.props` files in `projects/` and `tools/Screens/`; the build tells you if you forget one. Then run `tools/verify.py`, `tools/Namespaces` and the games that use the library.

## Licences

- **Space Grotesk**, the font of the site's headings (`theme/fonts/`) and of the games and the starter assets (`projects/`), is copyright 2020 The Space Grotesk Project Authors and licensed under the SIL Open Font License 1.1 (`OFL.txt` next to each copy).
- **The starter assets** were generated by the scripts in `tools/` and are dedicated to the public domain under CC0 1.0; see `projects/StarterAssets/README.md`.
- **The guide's text and images**, in `content/`, are licensed under [Creative Commons Attribution 4.0 International](https://creativecommons.org/licenses/by/4.0/) (CC BY 4.0): you may share and adapt them, if you credit the guide. The full text is in `LICENSE-TEXT`.
- **The code** is licensed under the MIT License, in `LICENSE`: everything in `snippets/`, `projects/`, `tools/` and `theme/`, `build.py`, and every code example on the site, except the font and assets listed above. Use it in your own games, commercial ones included.
- **Two files in `snippets/debugging/ImGui/`** come from the XNA example of [ImGui.NET](https://github.com/ImGuiNET/ImGui.NET), which is also under the MIT License; its text is next to them.
