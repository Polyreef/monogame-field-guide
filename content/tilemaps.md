---
title: Tilemaps
nav: Tilemaps
description: Building levels from a grid of tiles with the tools most MonoGame developers use. Painting a map in the Tiled editor, loading it through the content pipeline with MonoGame.Extended, drawing its layers, placing the player, coins and exits with objects, colliding with solid tiles, LDtk worlds, loading maps while the game runs, and small levels in text files.
level: intermediate
---

Most 2D games build their levels from **tiles**: small square images arranged in a grid, like a mosaic. A level 200 tiles wide and 50 tall is 10,000 tiles, but it needs only one small texture and 10,000 numbers. Tiles also make level design fast, and they make collision simple, because "is there a wall here?" becomes "is the tile at this grid position solid?".

You could type those numbers into an array, but nobody wants to design a level that way. The usual setup in MonoGame projects has two parts:

- **[Tiled](https://www.mapeditor.org/)**, a free, open source level editor, where you paint the level.
- **[MonoGame.Extended](https://www.monogameextended.net/)**, which you already used for the [camera](camera.html). It loads Tiled's maps and draws them.

Everything in this chapter works with a finished example, so you can start without drawing anything: the [starter asset pack](downloads/StarterAssets.zip) has a small Tiled level in `Maps/level1.tmx`.

## Tilesets

A **tileset** is a texture containing every tile, all the same size. The starter asset pack's `tiles.png` has eight 16×16 slots in a 4×2 grid. Each tile is known by its number, counted left to right, top to bottom:

<figure class="fig"><img src="img/tilemaps-tileset.png" alt="The tileset scaled up, with each 16 by 16 tile numbered: 0 grass, 1 dirt, 2 brick, 3 stone, 4 plank, 5 crate, 6 spikes, and 7 empty." width="700" height="260" loading="lazy"><figcaption>The starter pack's <code>tiles.png</code>, numbered.</figcaption></figure>

Finding a tile's rectangle from its number is the same arithmetic as for animation frames: the column is the number modulo the number of columns, and the row is the number divided by it. In a tileset 4 tiles wide, tile 6 is in column 6 % 4 = 2 and row 6 / 4 = 1, so its source rectangle starts at (32, 16). The library does this for you.

## Making a map in Tiled {#maps-made-in-tiled}

Open `level1.tmx` from the asset pack in Tiled to look around, or make your own map:

1. Choose **File → New → New Map…**. Set the tile size to 16×16, and choose a fixed size: the library can't load maps with the **Infinite** option. Save the map in your project as `Content/Assets/Maps/level1.tmx`.
2. Choose **File → New → New Tileset…**, pick `tiles.png` from `Content/Assets/Sprites`, set the tile size to 16×16 and leave **Embed in map** unticked. Save it as `tiles.tsx`, next to the map.
3. In the tileset, tell the game which tiles are walls. Select grass, dirt, brick, stone and the crate, and use the **+** button at the bottom of the **Properties** view to add a property called `Solid` of type **bool**. Then tick it.
4. Go back to the map and paint. Use at least two tile layers: `Background` for decoration, and `Ground` for everything the player can bump into.
5. Add an **object layer** called `Objects`. With **Insert Point**, place a point where the player should start, and set its **Class** to `PlayerStart`. Add a few more points with the class `Coin`.

Tiled doesn't know what `Solid` or `PlayerStart` mean. They're names you choose, and your code gives them their meaning. That's what makes the editor useful for any kind of game.

## Adding the map to your content

The game needs MonoGame.Extended, and the content project needs the part that reads `.tmx` files:

```bash
dotnet add Platforms/DesktopGL package MonoGame.Extended --version {{lib:MonoGame.Extended}}
dotnet add Platforms/DesktopVK package MonoGame.Extended --version {{lib:MonoGame.Extended}}
dotnet add Content package MonoGame.Extended.Content.Pipeline --version {{lib:MonoGame.Extended.Content.Pipeline}}
```

Then add the namespaces and a rule to `Content/Builder/Builder.cs`:

```csharp file="snippets/tilemaps-builder/Builder.cs" region="Usings"
```

```csharp file="snippets/tilemaps-builder/Builder.cs" region="TiledRule"
```

You don't need rules for the tileset or for its picture: the importer finds them through the map and builds them too.

> [!WARNING]
> Always name the importer, as above. The Content Builder only knows importers from libraries that `Builder.cs` really uses. When I left it out, the build printed the warning `Importer: Not found`, then reported "0 failed" and carried on **without** building the map. The first sign of trouble is a `ContentLoadException` in the game.

## Loading and drawing the map {#a-tilemap-class}

A `Tilemap` holds the level, and a `TilemapSpriteBatchRenderer` draws it:

```csharp file="snippets/tilemaps/TileGame.cs" region="LoadMap" title="Game1.cs"
```

The renderer's `BlendState` is worth a closer look. The pipeline premultiplies textures, as [explained in the sprites chapter](drawing-sprites.html#transparency-and-blend-states), so the map needs `AlphaBlend`. The renderer's own default is `NonPremultiplied`, which is right only for maps loaded [without the pipeline](#maps-from-outside-the-game).

```csharp file="snippets/tilemaps/TileGame.cs" region="Draw"
```

Two things differ from ordinary sprites. The renderer takes the [camera](camera.html) itself, and it calls `Begin` and `End` on its own, so don't call it between your own `Begin` and `End`. And `DrawLayers` draws the layers you name, in that order. To put something in front of the player, like grass blades or a cave entrance, make another tile layer in Tiled and draw it with a second `DrawLayers` call after the player.

### Drawing only the visible tiles

A big level has tens of thousands of tiles, but only a few hundred are on screen. The renderer works out which columns and rows the camera sees and draws only those, so you don't have to. If you write your own map drawing one day, do the same: divide the edges of the camera's `BoundingRectangle` by the tile size, and loop over just that range.

> [!TIP]
> If thin lines flicker between tiles while the camera moves, the GPU is sampling just outside a tile's rectangle and picking up its neighbour in the tileset. Use whole-number zoom levels and snap the camera to whole pixels, as in [Pixel snapping](camera.html#pixel-snapping). The renderer's sampler is already `PointClamp`. If you need smooth filtering, add a one-pixel border around each tile that repeats its edge pixels (called *extruding*), and tell Tiled about it with the tileset's **margin** and **spacing**.

## Objects: where things start

Tiles are for scenery. Things that move, get collected or trigger something belong on the object layer, where they can sit anywhere, not only on the grid. After loading the map, go through the objects and create what each one stands for:

```csharp file="snippets/tilemaps/TileGame.cs" region="Objects"
```

In Tiled, the exit is a rectangle with a **custom property**, `NextLevel`, holding the name of the map it leads to. `Properties.GetString("NextLevel")` reads it, and there are methods like it for the other types: `GetInt`, `GetFloat`, `GetBool` and `GetColor`. Each takes a default value for objects that don't have the property. This way, a level designer can change where a door leads, or how fast an enemy walks, without touching the code.

The class of the C# object tells you the shape: `TilemapPointObject`, `TilemapRectangleObject`, `TilemapEllipseObject`, `TilemapPolygonObject` and a few more.

## World and tile coordinates

Objects move in world pixels; a tile layer is indexed by column and row. The map converts between the two, and layers let you read and change tiles while the game runs:

```csharp file="snippets/tilemaps/TileGame.cs" region="SetTile"
```

The same goes the other way with `_map.TileToWorldPosition(2, 1)`, which is (32, 16), the tile's top-left corner.

> [!WARNING]
> `WorldToTilePosition` rounds towards zero, like C#'s integer division. In my test, x = −0.5 gave column 0, not column −1, so a point just *outside* the left or top edge counts as inside. If things can leave the map in your game, check the position against `_map.WorldBounds` first, or use `MathF.Floor` as the class in the next section does.

## Colliding with tiles

The library draws maps but doesn't decide what happens when someone walks into them. That part is yours, and it's short. The [Collision](collision.html#movement-that-slides-along-walls) chapter's `MoveAndCollide` moves a player against a list of solid rectangles. This class finds those rectangles:

```csharp file="snippets/tilemaps/SolidTiles.cs" region="SolidTiles" title="SolidTiles.cs"
```

The constructor reads the `Solid` property once and remembers the answer for every cell, because looking up a property by name for every tile in every frame would be wasteful. `IsSolid` treats everything beyond the left and right edges as a wall, so the player can't walk out of the level. Above and below the map is open space, so the player can jump above the top row and fall out of the bottom. Change those rules to suit your game.

Only the tiles near the player can be touched this frame, so ask for that small area: where the hitbox is now, where it will be after this frame's movement, and one tile of margin:

```csharp file="snippets/tilemaps/TileGame.cs" region="Update"
```

:::details The rest of this example
The player's class and the start of the game class. With the code above, that's a complete game that you can run. The camera and the viewport adapter are the ones from the [Camera](camera.html#a-camera-class) chapter.

```csharp file="snippets/tilemaps/TileGame.cs" region="Player"
```

```csharp file="snippets/tilemaps/TileGame.cs" region="Rest" title="Game1.cs" usings="all"
```
:::

<figure class="fig"><img src="img/tilemaps-tile-collision.png" alt="The starter level: grass and dirt ground with a pit full of spikes, a wooden plank platform and a brick platform on dark stone pillars, coins, and crates. The hero is in the air next to the crates. A white rectangle around the hero marks the area being checked, and red outlines mark the few solid tiles inside it." width="960" height="528" loading="lazy"><figcaption>The starter pack's level, drawn by MonoGame.Extended. The white box is the area, and the red outlines are the solid tiles returned by <code>GetSolidsAround</code>.</figcaption></figure>

I tested this with the starter level. Falling from above, the player came to rest with its feet exactly on the grass, at y = 208, with `OnGround` true. Walking left, it stopped against the edge of the map with its hitbox at x = 0. Walking right into the crate in column 10, it stopped with its hitbox's right side at x = 160, exactly where the crate starts. It never checked more than 8 tiles in a frame, out of the level's 275 solid ones. A simple bot that holds right, and jumps at walls and pits, reached the exit in 7.4 seconds.

> [!NOTE]
> Writing tests like these is how I found a bug in my first version of `MoveAndCollide`: it set `OnGround` only at the moment of landing, so a player standing still had `OnGround` false on some frames and true on others, and jumps randomly failed. Testing movement code with numbers, in a loop, catches problems that are hard to see while playing.

## Maps from outside the game

The pipeline prepares maps when you build the game. If players should be able to make their own levels, or you want to see a changed map without rebuilding, load the `.tmx` file directly:

```csharp file="snippets/tilemaps/TileGame.cs" region="Runtime"
```

This reads the original `.tmx`, `.tsx` and `.png` files, so ship them with the game. The textures aren't premultiplied, so keep the renderer's default `BlendState` here.

## LDtk {#other-options}

[LDtk](https://ldtk.io/) is the other popular level editor. It's made by one of the creators of Dead Cells, and it's good at worlds of connected rooms, with automatic tiles and strongly typed entities. One `.ldtk` file holds the whole world, so it needs a different importer:

```csharp file="snippets/tilemaps-builder/Builder.cs" region="LDtkRule"
```

Each level becomes a `Tilemap`, and everything from this chapter works with it:

```csharp file="snippets/tilemaps/TileGame.cs" region="World"
```

One difference matters for collisions. LDtk levels usually mark walls in an **IntGrid** layer, which holds a number for each cell instead of a tile. MonoGame.Extended {{lib:MonoGame.Extended}} keeps those numbers as text, in a property:

```csharp file="snippets/tilemaps/TileGame.cs" region="IntGrid"
```

I tested this with the world that comes with the library's own tests. If you use LDtk a lot, look at [LDtkMonogame](https://github.com/IrishBruse/LDtkMonogame) too: it generates C# classes from your LDtk entities.

## Levels in text files

For a puzzle game with small levels, or a quick prototype, you don't even need an editor. Each character is one tile:

```text file="snippets/tilemaps/Levels/level1.txt" title="Content/Assets/Levels/level1.txt"
```

`G` is grass, `D` dirt, `B` brick, `C` a crate, `P` a plank, `^` spikes, `@` the player's starting point, and `.` is empty. Text files don't need processing, so tell the Content Builder to copy them as they are:

```csharp file="snippets/tilemaps-builder/Builder.cs" region="CopyRule" title=""
```

Then build a `Tilemap` from the text. It's the same class as before, so the renderer and `SolidTiles` work with it unchanged:

```csharp file="snippets/tilemaps/TextLevel.cs" region="TextLevel" title="TextLevel.cs"
```

`TitleContainer.OpenStream` finds files in the game's content folder on every platform, including Android and iOS, where there's no ordinary file system. Load the level with `TextLevel.Load("Content/Levels/level1.txt", tiles, out Vector2 start)`, where `tiles` is the texture `Sprites/tiles`.

Tile numbers in a map are **global IDs**: 0 means "no tile", and each tileset's tiles start at its `FirstGlobalId`, which is 1 for the first tileset. That's why the code adds it.

## Auto-tiling

Notice how the level uses grass on top and dirt underneath. Placing every edge and corner piece by hand gets tedious in big levels, and **auto-tiling** chooses them for you: for each tile, the editor looks at the neighbours and picks the variant that fits. In Tiled, set up a **terrain set** in the tileset and paint with the **Terrain Brush**. In LDtk, use auto-layer rules. Both do the work while you edit, so the game itself never needs to know.

If your levels are generated by code, you can do it yourself: combine "is the neighbour above also ground?" and the same question for the other three sides into a number from 0 to 15, and use it to pick one of 16 tiles.

## Common mistakes

| Problem | Fix |
|---|---|
| `ContentLoadException` for a map, although the build succeeded | The rule doesn't name the importer. Use `new TiledTilemapImporter()`, and look for `Importer: Not found` in the build's output. |
| The build fails with "uses infinite map mode" | In Tiled, open **Map → Map Properties** and untick **Infinite**. |
| `Tilemap` is ambiguous between two libraries | MonoGame.Aseprite has a class with the same name. Add `using Tilemap = MonoGame.Extended.Tilemaps.Tilemap;`. |
| `InvalidOperationException` from `Begin` | The renderer was called between your own `Begin` and `End`. Call it before or after. |
| Dark or bright edges around the tiles | The wrong `BlendState`: `AlphaBlend` for maps from the pipeline, the default for maps loaded while the game runs. |
| The player walks through walls | The property's name in Tiled must match the code exactly, capitals included: `Solid`. |
| Animated tiles don't move | Call the renderer's `Update` every frame. |
| Thin lines appear between tiles while scrolling | Texture bleeding. Use whole-pixel camera positions, or extrude the tileset. |
| Every tile is shifted by one when you set tiles in code | Global IDs start at the tileset's `FirstGlobalId`, usually 1, and 0 means empty. |
| The player falls through the floor at low frame rates | It moved more than a tile in one frame. Limit the fall speed, or use substeps (see [Tunnelling](collision.html#tunnelling)). |

## Exercises

1. Make planks one-way platforms: solid only when the player is falling (`Velocity.Y > 0`) and their feet were above the plank's top at the start of the frame. The planks in `tiles.tsx` already have a `OneWay` property.
2. Make spikes deadly: they have a `Deadly` property. After moving, check whether a deadly tile overlaps the player's hitbox, and restart the level if so.
3. Collect the coins: remove each one from `_coins` when the player's hitbox touches it, and show the count.
4. Draw a third tile layer *in front of* the player, such as grass blades that the hero walks behind.
5. Give the map's crates a bit of drama: when the player jumps up into one from below, remove it with `SetTile`, and rebuild `SolidTiles`.
6. Make a second level in Tiled and load it when the player reaches the exit, using the door's `NextLevel` property.

The [platformer project](platformer-1.html) does the first three, if you'd like to compare.
