#!/usr/bin/env python3
"""Generates the files in the starter asset pack that come from an editor.

    Maps/tiles.tsx          a Tiled tileset for Sprites/tiles.png, with tile properties
    Maps/level1.tmx         a Tiled map: two tile layers and an object layer
    Aseprite/hero.aseprite  the hero's frames, with tags, for Aseprite and LibreSprite

The levels are drawn as text below, so they're easy to read and change here. The files
follow the editors' published formats:
https://doc.mapeditor.org/en/stable/reference/tmx-map-format/
https://github.com/aseprite/aseprite/blob/main/docs/ase-file-specs.md

    python3 tools/make_maps.py
"""
import struct
import zlib
from pathlib import Path
from xml.sax.saxutils import quoteattr

import make_assets

ROOT = Path(__file__).resolve().parent.parent
PACK = ROOT / "projects" / "StarterAssets"
TILED = 'version="1.10"'
TILE = 16

# ---------------------------------------------------------------------------
# Tiled
# ---------------------------------------------------------------------------

# One letter per tile of tiles.png, in order. Global IDs start at 1; 0 is "no tile".
LEGEND = {c: i + 1 for i, c in enumerate("GDBSPC^")}
SOLID = "GDBSC"

GROUND = """
............................................................
............................................................
............................................................
............................................................
............................................................
..........................................BBBBB.............
............................................................
............................................................
...................BBBBB......BBB................BBB....SSSS
........................................................SSSS
...........PPPP......................C..................SSSS
....................................CC......BB......CC..SSSS
..........C....................C...CCC......BB.....CCC..SSSS
GGGGGGGGGGGGGGG...GGGGGGGGGGGGGGGGGGGGGGG...GGGGGGGGGGGGSSSS
DDDDDDDDDDDDDDD...DDDDDDDDDDDDDDDDDDDDDDD...DDDDDDDDDDDDDDDD
DDDDDDDDDDDDDDD^^^DDDDDDDDDDDDDDDDDDDDDDD^^^DDDDDDDDDDDDDDDD
DDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD
"""

# Drawn behind the ground, darkened by the layer's tint colour.
BACKGROUND = """
............................................................
............................................................
............................................................
............................................................
............................................................
............................................................
..........................................B...B.............
..........................................B...B.........SSS.
....................B..B.......B..........B...B...B.....SSS.
....................B..B.......B..........B...B...B.....SSS.
....................B..B.......B..........B...B...B.....SSS.
............S..S....B..B.......B..........B...B...B.....SSS.
............S..S....B..B.......B..........B...B...B.....SSS.
............................................................
............................................................
............................................................
............................................................
"""

# Where things start: P the player, o a coin, s a slime, E the exit.
OBJECTS = """
............................................................
............................................................
............................................................
...........................................ooo..............
............................................................
............................................................
.........................................................E..
....................ooo........o..................o.........
............oo..............................................
............................................................
...................................o........................
............................................oo..............
..P....................s.................s......s...........
............................................................
............................................................
............................................................
............................................................
"""


def rows(art: str) -> list[str]:
    lines = art.strip("\n").split("\n")
    assert len({len(l) for l in lines}) == 1, "every row must have the same length"
    return lines


def tileset() -> str:
    names = ["Grass", "Dirt", "Brick", "Stone", "Plank", "Crate", "Spikes"]
    tiles = []
    for i, (letter, name) in enumerate(zip(LEGEND, names)):
        flag = "Solid" if letter in SOLID else "Deadly" if name == "Spikes" else "OneWay"
        tiles.append(f' <tile id="{i}" type="{name}">\n  <properties>\n'
                     f'   <property name="{flag}" type="bool" value="true"/>\n  </properties>\n </tile>\n')
    return (f'<?xml version="1.0" encoding="UTF-8"?>\n<tileset {TILED} name="tiles" tilewidth="{TILE}" '
            f'tileheight="{TILE}" tilecount="8" columns="4">\n'
            f' <image source="../Sprites/tiles.png" width="64" height="32"/>\n{"".join(tiles)}</tileset>\n')


def tile_layer(layer_id: int, name: str, art: str, extra: str = "") -> str:
    data = ",\n".join(",".join(str(LEGEND.get(c, 0)) for c in row) for row in rows(art))
    return (f' <layer id="{layer_id}" name="{name}" width="{len(rows(art)[0])}" height="{len(rows(art))}"{extra}>\n'
            f'  <data encoding="csv">\n{data}\n</data>\n </layer>\n')


def object_layer(layer_id: int, art: str) -> tuple[str, int]:
    out, next_id = [], 1

    def add(kind: str, x: float, y: float, inside: str, size: str = "", name: str = "") -> None:
        nonlocal next_id
        label = f" name={quoteattr(name)}" if name else ""
        out.append(f'  <object id="{next_id}"{label} type="{kind}" x="{x:g}" y="{y:g}"{size}>\n{inside}  </object>\n')
        next_id += 1

    point = "   <point/>\n"
    for y, row in enumerate(rows(art)):
        for x, c in enumerate(row):
            middle, floor = x * TILE + TILE / 2, (y + 1) * TILE
            if c == "P":
                add("PlayerStart", middle, floor, point, name="Start")
            elif c == "o":
                add("Coin", middle, floor - TILE / 2, point)
            elif c == "s":
                speed = '   <properties>\n    <property name="Speed" type="float" value="30"/>\n   </properties>\n'
                add("Slime", middle, floor, speed + point)
            elif c == "E":
                next_level = '   <properties>\n    <property name="NextLevel" value="level2"/>\n   </properties>\n'
                add("Exit", x * TILE, y * TILE, next_level, f' width="{TILE}" height="{2 * TILE}"')
    return f' <objectgroup id="{layer_id}" name="Objects">\n{"".join(out)} </objectgroup>\n', next_id


def tiled_map() -> str:
    width, height = len(rows(GROUND)[0]), len(rows(GROUND))
    assert (width, height) == (len(rows(BACKGROUND)[0]), len(rows(BACKGROUND))) == (len(rows(OBJECTS)[0]), len(rows(OBJECTS)))
    objects, next_object = object_layer(3, OBJECTS)
    return (f'<?xml version="1.0" encoding="UTF-8"?>\n<map {TILED} orientation="orthogonal" renderorder="right-down" '
            f'width="{width}" height="{height}" tilewidth="{TILE}" tileheight="{TILE}" infinite="0" '
            f'backgroundcolor="#6495ed" nextlayerid="4" nextobjectid="{next_object}">\n'
            f' <tileset firstgid="1" source="tiles.tsx"/>\n'
            + tile_layer(1, "Background", BACKGROUND, ' tintcolor="#5a6e9c"')
            + tile_layer(2, "Ground", GROUND) + objects + "</map>\n")


# ---------------------------------------------------------------------------
# Aseprite
# ---------------------------------------------------------------------------

def aseprite(frames: list[tuple[list, int]], tags: list[tuple[str, int, int]], layer: str) -> bytes:
    """An .aseprite file with one layer. frames: (pixels, milliseconds); tags: (name, first, last)."""
    height, width = len(frames[0][0]), len(frames[0][0][0])

    def chunk(kind: int, data: bytes) -> bytes:
        return struct.pack("<IH", len(data) + 6, kind) + data

    def text(s: str) -> bytes:
        return struct.pack("<H", len(s.encode())) + s.encode()

    body = b""
    for i, (pixels, duration) in enumerate(frames):
        chunks = []
        if i == 0:
            chunks.append(chunk(0x2007, struct.pack("<HHI8x", 1, 0, 0)))                       # colours are sRGB
            chunks.append(chunk(0x2004, struct.pack("<HHHHHHB3x", 3, 0, 0, 0, 0, 0, 255) + text(layer)))
            chunks.append(chunk(0x2018, struct.pack("<H8x", len(tags)) + b"".join(
                struct.pack("<HHBH6x3BB", first, last, 0, 0, 100, 149, 237, 0) + text(name)
                for name, first, last in tags)))
        raw = b"".join(bytes(pixel) for row in pixels for pixel in row)
        chunks.append(chunk(0x2005, struct.pack("<HhhBHh5xHH", 0, 0, 0, 255, 2, 0, width, height)
                            + zlib.compress(raw, 9)))
        data = b"".join(chunks)
        body += struct.pack("<IHHH2xI", len(data) + 16, 0xF1FA, len(chunks), duration, len(chunks)) + data
    head = struct.pack("<IHHHHHIHIIB3xHBBhhHH84x", 128 + len(body), 0xA5E0, len(frames), width, height, 32, 1, 100,
                       0, 0, 0, 0, 1, 1, 0, 0, TILE, TILE)
    return head + body


def hero() -> bytes:
    durations = [500, 500, 90, 90, 90, 90, 100]
    frames = list(zip(make_assets.hero_frames(), durations, strict=True))
    return aseprite(frames, [("Idle", 0, 1), ("Run", 2, 5), ("Jump", 6, 6)], "Hero")


def main() -> None:
    (PACK / "Maps").mkdir(exist_ok=True)
    (PACK / "Maps" / "tiles.tsx").write_text(tileset(), encoding="utf-8")
    (PACK / "Maps" / "level1.tmx").write_text(tiled_map(), encoding="utf-8")
    # Not in Sprites/: hero.png is there, and both would become the asset "Sprites/hero".
    (PACK / "Aseprite").mkdir(exist_ok=True)
    (PACK / "Aseprite" / "hero.aseprite").write_bytes(hero())
    print("Wrote Maps/tiles.tsx, Maps/level1.tmx and Aseprite/hero.aseprite")


if __name__ == "__main__":
    main()
