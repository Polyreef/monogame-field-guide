---
title: Tilemaps
nav: Tilemaps
description: Building levels from a grid of tiles. Tilesets and tile numbers, a TileMap class that draws only what's visible, converting between world and tile coordinates, platformer collisions against solid tiles, levels in text files, loading maps made in the Tiled editor, and alternatives such as LDtk.
level: intermediate
---

Most 2D games build their levels from **tiles**: small square images arranged in a grid, like a mosaic. A level 200 tiles wide and 50 tall is 10,000 tiles, but it needs only one small texture and an array of 10,000 numbers. Tiles also make level design fast, and they make collision simple, because "is there a wall here?" becomes "is the tile at this grid position solid?".

## Tilesets

A **tileset** is a texture containing every tile, all the same size. The starter asset pack's `tiles.png` has eight 16×16 slots in a 4×2 grid. Each tile is known by its number, counted left to right, top to bottom:

<figure class="fig"><img src="img/tilemaps-tileset.png" alt="The tileset scaled up, with each 16 by 16 tile numbered: 0 grass, 1 dirt, 2 brick, 3 stone, 4 plank, 5 crate, 6 spikes, and 7 empty." width="700" height="260" loading="lazy"><figcaption>The starter pack's <code>tiles.png</code>, numbered.</figcaption></figure>

Finding a tile's rectangle from its number is the same arithmetic as for animation frames: the column is the number modulo the number of columns, and the row is the number divided by it. In a tileset 4 tiles wide, tile 6 is in column 6 % 4 = 2 and row 6 / 4 = 1, so its source rectangle starts at (32, 16).

## A tilemap class

The map itself is a two-dimensional array of tile numbers, with a special value for empty cells. A second array records which tile numbers are **solid**:

```csharp file="snippets/tilemaps/TileMap.cs" region="TileMap" title="TileMap.cs"
```

`IsSolid` treats everything beyond the left and right edges as a wall, so the player can't walk out of the level, and everything above and below as open space, so the player can jump above the top row and fall out of the bottom. Change those rules to suit your game.

## World and tile coordinates

Objects move in world pixels; the map is indexed by column and row. Converting between them is a division by the tile size, with one trap:

```csharp file="snippets/tilemaps/TileMap.cs" region="Coordinates"
```

C#'s integer division rounds towards zero, so `-1 / 16` is 0, the same as `1 / 16`. A world position just left of the map would land in column 0 instead of column -1. `MathF.Floor` always rounds down: in my test, `WorldToTile(new Vector2(-0.5f, 20))` gave (-1, 1). That matters as soon as anything can move left of or above the map's origin.

## Drawing only the visible tiles

Looping over every tile and drawing it works for small levels, but a big level has tens of thousands of tiles and only a few hundred are on screen. Work out the range of columns and rows the camera can see, and draw only those:

```csharp file="snippets/tilemaps/TileMap.cs" region="Draw"
```

Pass `camera.VisibleArea` from the [camera chapter](camera.html#drawing-only-whats-visible), or `map.Bounds` to draw the whole map. Note the `- 1` in `visibleArea.Right - 1`: a `Rectangle`'s `Right` is the first pixel *outside* it, so the last pixel inside is `Right - 1`.

> [!TIP]
> If thin lines flicker between tiles while the camera moves, the GPU is sampling just outside a tile's rectangle and picking up its neighbour in the tileset. Use `SamplerState.PointClamp`, snap the camera to whole pixels (`PixelSnap` in the camera class), and avoid fractional zoom. If you must use smooth filtering, add a one-pixel border around each tile in the tileset that repeats its edge pixels (called *extruding*), and adjust the source rectangles to skip it.

## Colliding with tiles

The [Collision](collision.html#movement-that-slides-along-walls) chapter's `MoveAndCollide` method moves a player against a list of solid rectangles, resolving one axis at a time. A tilemap provides that list. Only the tiles near the player can possibly be touched this frame, so ask the map for the solid tiles in that small area:

```csharp file="snippets/tilemaps/TileMap.cs" region="Solids"
```

The area to check covers where the player's hitbox is now, where it will be after this frame's movement, and one tile of margin:

```csharp file="snippets/tilemaps/TileGame.cs" region="Update"
```

<figure class="fig"><img src="img/tilemaps-tile-collision.png" alt="The test level: grass and dirt ground with a pit full of spikes, a wooden plank platform, a brick platform with a crate on it, and two crates on the ground. The hero is jumping towards the crates. A white rectangle around the hero marks the area being checked, and red outlines mark five solid tiles inside it: four ground tiles and one crate. A label says five solid tiles were checked and the other 39 skipped." width="960" height="528" loading="lazy"><figcaption>Rendered with the <code>TileMap</code> class: the white box is the area, the red outlines are the solid tiles returned by <code>GetSolidsAround</code>.</figcaption></figure>

I tested this with the level below and a gravity of 900 pixels per second squared. The player fell from its start position and came to rest with its hitbox exactly on the grass, at y = 144, with `OnGround` true. Walking left for a second, it stopped against the left edge of the map with its hitbox at x = 0. Walking right into the crates, it stopped with its hitbox's right side at x = 208, exactly where the first crate starts. Each frame checked at most a handful of tiles.

> [!NOTE]
> Writing this test is how I found a bug in the first version of `MoveAndCollide`: it set `OnGround` only at the moment of landing, so a player standing still had `OnGround` false on some frames and true on others, and jumps randomly failed. The [Collision](collision.html#movement-that-slides-along-walls) chapter now uses a one-pixel strip under the player's feet, and draws the sprite at whole pixels so it doesn't bob. Testing movement code with numbers, in a loop, catches problems that are hard to see while playing.

## Levels in text files

You can design small levels in any text editor. Each character is one tile:

```text file="snippets/tilemaps/Levels/level1.txt" title="Content/Assets/Levels/level1.txt"
```

`G` is grass, `D` dirt, `B` brick, `C` a crate, `P` a plank, `^` spikes, `@` the player's starting point, and `.` is empty. Level files don't need processing, so tell the Content Builder to copy them as they are:

```csharp file="snippets/tilemaps-builder/Builder.cs" region="CopyRule" title=""
```

Then read them with `TitleContainer.OpenStream`, which finds files in the game's content folder on every platform, including Android and iOS where there's no ordinary file system:

```csharp file="snippets/tilemaps/Loading.cs" region="TextLevel"
```

```csharp file="snippets/tilemaps/TileGame.cs" region="LoadLevel"
```

Planks aren't in the solid list: in this level they're decoration. Turning them into one-way platforms that you can jump up through is one of the exercises.

## Maps made in Tiled

For anything beyond small levels, use a level editor. [Tiled](https://www.mapeditor.org/) is free, open source and widely used. You paint tiles onto layers, place objects (spawn points, triggers, enemies) on object layers, and give anything custom properties.

To use a Tiled map with the loader below:

1. Create a new map with a tile size of 16×16, and a new tileset from `tiles.png` with the same tile size.
2. Paint the level on a tile layer. Add an object layer and place a point named `PlayerStart`.
3. In the map's properties, set **Tile Layer Format** to **CSV**.
4. Save the map in JSON format (Tiled uses the `.tmj` extension for JSON maps) in `Content/Assets/Maps`, and copy it with `content.IncludeCopy<WildcardRule>("Maps/*.tmj");`.

Tiled's [JSON map format](https://doc.mapeditor.org/en/stable/reference/json-map-format/) is documented in detail. The essentials: the map has a `width` and `height` in tiles and a list of `layers`; a layer whose `type` is `tilelayer` has a `data` array of tile numbers, row by row from the top-left; a layer whose `type` is `objectgroup` has `objects` with a `name`, a `type` and a position in pixels.

```csharp file="snippets/tilemaps/Loading.cs" region="Tiled"
```

Tile numbers in Tiled files are **global IDs**: 0 means no tile, and each tileset's tiles start at its `firstgid` (1 for the first tileset). The loader subtracts `firstgid` to get the tile number in the tileset. Tiled also stores flipping and rotation in the top bits of each number, as [described in its documentation](https://doc.mapeditor.org/en/latest/reference/global-tile-ids/), so the loader clears those bits first. In my test, a horizontally flipped brick stored as 2147483651 (that's 3 plus the 0x80000000 flip flag) loaded as tile 2, the brick, and the `PlayerStart` point object came through with its type and position.

This loader is deliberately small: it handles one tileset, merges all tile layers into one map, and ignores flips. Real projects usually keep several layers (background, collision, decoration in front of the player), which means storing a list of tile arrays and drawing some before the player and some after.

### Other options

- [LDtk](https://ldtk.io/) is a modern level editor made by one of the creators of Dead Cells, with auto-tiling rules and strongly typed entities. The [LDtkMonogame](https://www.nuget.org/packages/LDtkMonogame) package loads and renders its levels.
- [MonoGame.Extended](https://www.nuget.org/packages/MonoGame.Extended) has a complete tilemap system in its `MonoGame.Extended.Tilemaps` namespace: parsers for Tiled (`.tmx`), LDtk and Ogmo maps, multiple layers, tile animations, objects and properties, and a SpriteBatch renderer (`TilemapSpriteBatchRenderer`). I checked that these types are in version 6.1.1 of the package; see its documentation for usage.

## Auto-tiling

Notice how the level uses grass on top and dirt underneath. Placing the right edge and corner pieces by hand gets tedious in big levels, and **auto-tiling** chooses them for you: for each tile, look at its four neighbours, combine "is the neighbour above also ground?" and the other three answers into a 4-bit number from 0 to 15, and use it to pick one of 16 variants from the tileset. Both Tiled (with *terrain sets*) and LDtk (with *auto-layer rules*) can do this while you edit, so the game itself never needs to know.

## Common mistakes

| Problem | Fix |
|---|---|
| Thin lines appear between tiles while scrolling | Texture bleeding. Use point sampling and whole-pixel camera positions, or extrude the tileset. |
| Objects left of or above the map map to the wrong tile | Integer division rounds towards zero. Use `MathF.Floor` when converting coordinates. |
| One extra row or column is drawn or checked | `Rectangle.Right` and `Bottom` are just outside the rectangle. Use `Right - 1`. |
| Every tile is shifted by one in a Tiled map | Global IDs start at `firstgid`, usually 1, and 0 means empty. Subtract `firstgid`. |
| Some tiles from Tiled appear as garbage or crash the loader | Flip flags in the top bits. Clear them before using the number. |
| Large maps make the game slow | Drawing or checking every tile each frame. Draw the visible range only; check only tiles near each object. |
| The player falls through the floor at low frame rates | It moved more than a tile in one frame. Limit the fall speed, or use substeps (see [Tunnelling](collision.html#tunnelling)). |

## Exercises

1. Make planks one-way platforms: solid only when the player is falling (`Velocity.Y > 0`) and their feet were above the plank's top at the start of the frame.
2. Make spikes deadly: after moving, check whether any spike tile overlaps the player's hitbox, and restart the level if so.
3. Add coins to the text format (`o`), drawn from `coin.png`, and remove them when collected. Should coins be tiles or separate objects? Try both.
4. Draw a second, decorative tile layer *in front of* the player, such as grass blades that the hero walks behind.
5. Build a level in Tiled with a `PlayerStart` point and a few `Coin` points, and load it with `TiledLoader`.
6. Implement 4-bit auto-tiling: given a grid of "ground or not", choose between grass (nothing above) and dirt (ground above) automatically.
