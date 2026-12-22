---
title: Saving and loading
nav: Saving
description: Saving progress and settings in MonoGame games. Where save files belong on each platform, JSON with System.Text.Json and source generation, the Vector2 trap, writing files so that a crash can't destroy a save, backups, loading saves from older versions, settings and key bindings, and when to save.
level: intermediate
---

MonoGame has no save system, and it doesn't need one: .NET can read and write files, and `System.Text.Json` turns objects into text and back. The care is all in the details: where the files go, what goes in them, and making sure that a crash at the wrong moment can't destroy someone's 40 hours of progress. Every behaviour described in this chapter was tested.

## What to save

Save **data**, not game objects. A save file says "level 3, 12,450 points, at the second checkpoint, with the gold skin unlocked". It doesn't contain textures, enemies' internal state or references between objects. Loading a game means rebuilding the world from that data: load level 3, put the player at the checkpoint.

Keep progress and **settings** in separate files. Settings, such as the volume and the controls, belong to the player rather than to one playthrough: they should survive starting a new game and apply to every save slot.

```csharp file="snippets/saving/SaveData.cs" region="SaveData"
```

```csharp file="snippets/saving/SaveData.cs" region="Settings"
```

`KeyMap` holds the player's own keys. Its `GameAction` and `Controls` come from the [Input chapter](input.html#rebinding). If players can't change the keys in your game, leave the property out.

`System.Text.Json` saves public **properties**, the members with `{ get; set; }`, and ignores fields unless told otherwise. That's why these classes use properties throughout.

## Where save files go

Never save next to the game's executable. On Windows, games are often installed in Program Files, where normal users can't write. On macOS, the game is a signed `.app` bundle that must not be modified. And stores such as Steam replace the game's files when it's updated.

Each operating system has a folder for this. .NET finds it with `Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)`:

| Platform | `LocalApplicationData` |
|---|---|
| Windows | `C:\Users\<name>\AppData\Local` |
| Linux | `~/.local/share`, or `$XDG_DATA_HOME` if it's set |
| macOS | `~/Library/Application Support` (since .NET 8; see [the breaking change](https://learn.microsoft.com/dotnet/core/compatibility/core-libraries/8.0/getfolderpath-unix)) |
| Android, iOS | A folder inside the app's own private storage |

Add a folder named after your game, and build paths with `Path.Combine` so the separators are right on every system. On my Linux test machine, the save folder came out as `~/.local/share/PixelQuest`.

## JSON with source generation

The simplest call, `JsonSerializer.Serialize(data)`, inspects your classes at run time with reflection. That works on desktop, but when an app is trimmed or compiled ahead of time, .NET switches reflection-based serialization off by default. The **source generator** avoids the question: at build time it writes the code that reads and writes your types. You describe the types once:

```csharp file="snippets/saving/SaveData.cs" region="Context"
```

Then pass the generated type information, such as `GameJsonContext.Default.SaveData`, to `Serialize` and `Deserialize`. `WriteIndented` makes the file readable, and `UseStringEnumConverter` saves enums by name: `"Hard"` rather than `2`, which stays correct even if you later reorder the enum. Here is a real save file written by this chapter's code:

```json
{
  "Version": 2,
  "Level": 3,
  "Score": 12450,
  "Lives": 3,
  "Checkpoint": [
    320.5,
    96
  ],
  "Difficulty": "Hard",
  "UnlockedSkins": [
    "Blue",
    "Gold"
  ],
  "BestTimes": {
    "1-1": 41250,
    "1-2": 63800
  }
}
```

## The Vector2 trap

MonoGame's `Vector2`, `Point` and `Rectangle` store their values in public **fields**, which `System.Text.Json` skips. In a test, `JsonSerializer.Serialize(new Vector2(1, 2))` produced `{}`, so the position was silently lost, and nothing warns you until a player loads a game and finds themselves at (0, 0).

Turning on `IncludeFields` fixes `Vector2`, which then saves as `{"X":1,"Y":2}`, but `Rectangle` then also saves its calculated properties, such as `Center` and `IsEmpty`. `Color` uses properties, so it is saved, but with a redundant `PackedValue` next to `R`, `G`, `B` and `A`. A small **converter** gives you full control. This one saves a `Vector2` as `[x, y]`, as in the file above:

```csharp file="snippets/saving/SaveData.cs" region="Vector2Converter"
```

It's registered in the `Converters` list of the context. Write similar converters for `Point` and `Rectangle` if you save them, or store their numbers in your own small types.

## Saving without losing data

Writing a file isn't instantaneous. If the game crashes, the computer loses power or the player kills the game while a save is being written, the file can end up half-written, and the save is lost. The fix is to write the new data under a temporary name and then **move** it over the old file. Replacing one file with another by moving it is a quick, all-or-nothing operation, so at every moment there's one complete save. Keeping the previous save as a backup handles the rarer case of a file that's damaged in some other way:

```csharp file="snippets/saving/SaveSystem.cs" region="JsonFile" title="JsonFile.cs"
```

I tested each situation:

| Situation | Result |
|---|---|
| No save file yet | `Load` returned `null`: start a new game |
| `save.json` cut off halfway through | The error was logged, and the backup, the save before it, was loaded |
| A crash while the temporary file was being written | `save.json` was untouched |
| Saving this small file 100 times | 0.04 ms per save |

The logged error is worth keeping in a log file. When a player reports a lost save, it tells you what happened:

```text
Couldn't read .../save.json: '0' is an invalid end of a number. Expected a delimiter. Path: $.Score | LineNumber: 0 | BytePositionInLine: 26.
```

## Loading saves from older versions

Your game will change after release, and so will its save data. Players will still have saves from earlier versions, and losing them is one of the fastest ways to earn bad reviews. Store a **version number** in every save from the very first release, and upgrade old saves when loading:

```csharp file="snippets/saving/SaveSystem.cs" region="SaveSystem"
```

A version 1 save with a best time of `45` (seconds) loaded as version 2 with 45,000 milliseconds. Properties missing from the file kept their default values, such as `Lives = 3`, and a property in the file that no longer exists in the class was ignored. Adding properties is therefore always safe. Renaming or removing them, or changing what a value means, needs a step in `Upgrade`.

## Settings and key bindings

Settings use the same system. Load them first, before anything that depends on them, and fall back to defaults on the first run:

```csharp file="snippets/saving/SavingGame.cs" region="Startup"
```

The `KeyMap` belongs to the `Controls` class from the [Input](input.html#rebinding) chapter. It's saved with the names of the actions and keys, so players can even edit the file by hand. This is the file of a game with three actions:

```json title="settings.json"
{
  "MusicVolume": 0.6,
  "SoundVolume": 0.8,
  "Fullscreen": true,
  "ShakeStrength": 1,
  "KeyMap": {
    "Left": [
      "A",
      "Left"
    ],
    "Right": [
      "D",
      "Right"
    ],
    "Jump": [
      "Z"
    ]
  }
}
```

New actions are no problem for old files, because `Controls` adds the default keys of any that are missing. Removing or renaming one is: a file with an unknown action can't be read any more, so the game goes back to the default settings.

Save settings as soon as the player changes them, not when the game exits: if the game crashes later, the player's choices are still kept.

## When to save

Save at natural moments: reaching a checkpoint, finishing a level, buying something, changing a setting. Players notice when progress they made is lost, and nothing else matters as much.

```csharp file="snippets/saving/SavingGame.cs" region="WhenToSave"
```

On phones especially, the operating system can close a game that's in the background without warning, so `OnDeactivated` is often the last chance to save. `OnExiting` covers a normal exit on desktop.

Saving is fast for small files, but don't save every frame. For large saves, a short "saving" icon tells players not to quit at that moment.

### Save slots

For several save slots, use one file per slot, such as `save1.json` and `save2.json`, with the same `JsonFile` methods. Show each slot's level, play time and date in the menu: store a small summary in the save data, so the menu doesn't have to load everything.

## Techniques to avoid

- **`BinaryFormatter`.** Many old tutorials use it. It has been removed from .NET: on .NET 10, calling it threw `PlatformNotSupportedException` with the message "BinaryFormatter serialization and deserialization have been removed." It was also a security risk, since loading a manipulated file could run code.
- **`XmlSerializer`** still works and saves public fields, so `Vector2` works with it. It's common in XNA-era tutorials. JSON is shorter and easier to read and edit, which is why this chapter uses it.
- **Saving whole objects with references between them**, such as an enemy that points to its target. Save IDs and rebuild the references when loading.

MonoGame 3.8.6 added a preview of a `StorageContainer` API for its native, console-oriented platforms. On desktop and mobile, plain files as shown here are the normal approach.

## Cloud saves and consoles

Steam's Auto-Cloud can synchronise save files between a player's computers without any code: you tell it, in the Steamworks settings, which folder and files to sync. That's one more reason to keep everything in one well-known folder.

Consoles have their own save systems, with rules about user accounts, sizes and when saving is allowed. MonoGame's console versions provide access to them; see [Mobile, consoles and the web](mobile-console-web.html) for how to get access.

## Cheating

A JSON save can be edited with any text editor. For a single-player game, that's usually fine: players who edit their own saves are mostly having fun. If you want to discourage casual editing, store a checksum of the data and reset suspicious saves. Never trust save files for anything competitive or online; check that on a server.

## Common mistakes

| Problem | Fix |
|---|---|
| Positions load as (0, 0) | `Vector2` was saved as `{}`. Use a converter. |
| Saving fails with an access-denied error | The game is writing next to its executable. Save in `LocalApplicationData`. |
| A crash during saving destroyed the save | Write to a temporary file, then move it over the old one. Keep a backup. |
| An update made old saves unreadable | Store a version number from the first release, and upgrade old saves when loading. |
| The game crashes on start after a bad save | Catch `JsonException`, fall back to the backup, then to a new game. |
| Settings are lost after a crash | Save settings immediately when they change. |
| Progress is lost when a phone switches apps | Save in `OnDeactivated`. |
| Saving works on desktop but fails after trimming or on another platform | Use source generation instead of reflection. |

## Exercises

1. Add three save slots, and show each slot's level and date on a "Load game" screen.
2. Track the total play time in the save data as a `TimeSpan`, and display it in the save slot summary.
3. Write a `JsonConverter<Rectangle>` that saves a rectangle as `[x, y, width, height]`, and test it with a round trip.
4. Make version 3 of the save format, which renames `Lives` to `Hearts`, and write the upgrade step. How can version 3 read the old name?
5. Write random text into `save.json` and check that the game still starts, using the backup or a new game.
6. Build a settings screen with the [UI](ui.html) chapter's controls that saves every change immediately.
