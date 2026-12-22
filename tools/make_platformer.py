#!/usr/bin/env python3
"""Generates the graphics and the levels of Little Blue Hood, the guide's platformer.

    Hood/hero.aseprite, slime.aseprite, coin.aseprite, flag.aseprite
    Hood/platform.png                  a moving platform
    Hood/glow.png, panel.png           for lights and buttons, as in the other folders
    Hood/Maps/meadow.tmx, mine.tmx, tower.tmx
    Hood/Maps/tiles.png, tiles.tsx     the tiles, and the Tiled tileset with terrain sets
    Hood/Maps/mountains.png, trees.png, clouds.png, cave-far.png, cave-near.png
                                       backdrops in light greys: the maps colour them
    Hood/Maps/sky-day.png, sky-cave.png, sky-dusk.png

The levels are drawn as text below. Terrain is only "#" there: the right one of the 16
pieces for each cell follows from its neighbours.

    python3 tools/make_platformer.py
"""
import math
from pathlib import Path

import make_assets as art
from make_assets import CLEAR, PAL, blank, grid, hexc, paste, write_png
from make_maps import TILE, TILED, aseprite, rows

ROOT = Path(__file__).resolve().parent.parent
FOLDERS = [ROOT / "projects" / "StarterAssets" / "Hood",
           ROOT / "projects" / "LittleBlueHood" / "Content" / "Assets" / "Hood"]
OUTLINE = PAL["K"]
VIEW_WIDTH, VIEW_HEIGHT = 320, 180

# ---------------------------------------------------------------------------
# Terrain: 16 pieces of each kind, numbered by which neighbours are the same kind
# ---------------------------------------------------------------------------

NORTH, EAST, SOUTH, WEST = 1, 2, 4, 8
KINDS = ["Meadow", "Mine", "Tower"]


def speckle(img, colour, points) -> None:
    for x, y in points:
        img[y][x] = colour


def stones(kind: str) -> tuple:
    """A full piece without edges, and the colours for its edges: dark, light, shadow."""
    if kind == "Meadow":
        base, dark, light, deep = map(hexc, ("8a5a3c", "6e452d", "a3714d", "553420"))
        img = [[base] * 16 for _ in range(16)]
        speckle(img, dark, [(3, 8), (4, 8), (11, 7), (12, 7), (7, 11), (8, 11), (2, 13), (13, 12), (14, 12),
                            (10, 14), (11, 14), (5, 3), (6, 3), (14, 3), (1, 5), (9, 1)])
        speckle(img, light, [(3, 7), (12, 6), (8, 10), (13, 11), (6, 2), (10, 13)])
    elif kind == "Mine":
        base, dark, light, deep = map(hexc, ("4b4f7a", "3b3e63", "6469a0", "2a2c4a"))
        img = [[base] * 16 for _ in range(16)]
        speckle(img, dark, [(x, y) for x in range(16) for y in (5, 11) if (x * 7 + y) % 11])
        speckle(img, dark, [(x, y) for x, ys in ((6, range(5)), (13, range(2, 5)), (2, range(6, 11)), (10, range(6, 11)),
                                                 (5, range(12, 16)), (14, range(12, 16))) for y in ys])
        speckle(img, light, [(7, 0), (8, 0), (0, 0), (1, 0), (3, 6), (4, 6), (11, 6), (12, 6), (6, 12), (7, 12), (15, 12)])
    else:
        base, dark, light, deep = map(hexc, ("b35a3a", "7d3725", "cf7a52", "57241a"))
        img = [[base] * 16 for _ in range(16)]
        speckle(img, dark, [(x, y) for x in range(16) for y in (3, 7, 11, 15)])
        for row in range(4):
            joint = 7 if row % 2 == 0 else 3
            speckle(img, dark, [(x, row * 4 + y) for x in (joint, joint + 8) for y in range(3)])
            speckle(img, light, [((joint + 1 + i + half) % 16, row * 4) for half in (0, 8) for i in range(6)])
        speckle(img, hexc("a04c30"), [(2, 1), (10, 9), (5, 13), (13, 5)])
    return img, dark, light, deep


def surface(img, kind: str, deep) -> None:
    """What's on top where nothing is above: grass, light stone or a ledge."""
    if kind == "Tower":
        for x in range(16):
            for y, colour in enumerate((hexc("eceff8"), hexc("c7cde6"), hexc("c7cde6"), hexc("8f97bd"), deep)):
                img[y][x] = colour
        img[1][7] = img[2][7] = hexc("8f97bd")
        return
    if kind == "Meadow":
        body, edge, shine = PAL["L"], PAL["l"], hexc("8fd96a")
        depth = [4, 5, 5, 4, 3, 4, 5, 6, 5, 4, 4, 5, 4, 3, 4, 5]
    else:
        body, edge, shine = hexc("8f96c9"), hexc("6b72a8"), hexc("b9bfe6")
        depth = [3, 3, 4, 4, 3, 2, 3, 3, 4, 3, 3, 2, 3, 4, 4, 3]
    for x in range(16):
        for y in range(depth[x]):
            img[y][x] = body
        img[depth[x]][x] = edge
        img[depth[x] + 1][x] = deep
        img[0][x] = shine if kind == "Mine" or (x * 5) % 7 < 4 else body


def terrain(kind: str, neighbours: int) -> list:
    img, dark, light, deep = stones(kind)
    if not neighbours & SOUTH:
        img[14], img[15] = [dark] * 16, [OUTLINE] * 16
    for y in range(16):
        if not neighbours & WEST:
            img[y][0], img[y][1] = OUTLINE, light
        if not neighbours & EAST:
            img[y][15], img[y][14] = OUTLINE, dark
    if not neighbours & NORTH:
        surface(img, kind, deep)
        for y in range(7):
            if not neighbours & WEST:
                img[y][0] = OUTLINE
            if not neighbours & EAST:
                img[y][15] = OUTLINE
    for vertical, y in ((NORTH, 0), (SOUTH, 15)):              # rounded corners
        for sideways, x in ((WEST, 0), (EAST, 15)):
            if not neighbours & (vertical | sideways):
                img[y][x] = CLEAR
    return img


def wall(kind: str, neighbours: int = NORTH | EAST | SOUTH | WEST) -> list:
    """The same stones, darker, for behind the level."""
    mix, share = hexc({"Mine": "23253f", "Tower": "3a2430"}[kind]), 0.62
    return [[tuple(int(c * (1 - share) + m * share) for c, m in zip(pixel[:3], mix)) + (255,) for pixel in row]
            for row in terrain(kind, neighbours)]


# ---------------------------------------------------------------------------
# Single tiles
# ---------------------------------------------------------------------------

PLANK_LEFT = """
KKKKKKKKKKKKKKKK
KTTTTTTTKTTTTTTT
KTttttttKttttttt
KKKKKKKKKKKKKKKK
.KtK............
.KtK............
.KKK............
"""
PLANK_MIDDLE = """
KKKKKKKKKKKKKKKK
TTTTTTTTKTTTTTTT
ttttttttKttttttt
KKKKKKKKKKKKKKKK
"""
TUFT = """
....l......l....
.l..L.l...lL..l.
.L.lL.L.l.LL.lL.
.LlLLlLlLlLLlLL.
lLLLLLLLLLLLLLLl
"""
FLOWERS = """
...RR...........
..RYYR....YY....
..RYYR...YwwY...
...RR....YwwY...
....l.....YY....
..l.l.l....l....
...ll.l..l.l....
....l.L.lL.l.l..
.l.lLlLlLLlLlL..
"""
MUSHROOM = """
.....KKKKK......
....KRRwRRK.....
...KRwRRRRwK....
...KRRRRwRRK....
...KKWWWWWKK....
.....KWWK.......
....lKWWKl.l....
"""
SIGN = """
.KKKKKKKKKKK....
.KTTTTTTTTTTK...
.KTTTTTTwTTTTK..
.KTwwwwwwwTTTTK.
.KTwwwwwwwTTTTK.
.KTTTTTTwTTTTK..
.KttttttttttK...
.KKKKKKKKKKK....
......KtK.......
......KtK.......
......KtK.......
......KtK.......
...l..KtK..l....
..lL.lKtKl.Ll...
"""
FENCE = """
...KK......KK...
..KTTK....KTTK..
..KTtK....KTtK..
KKKTtKKKKKKTtKKK
TTTTtTTTTTTTtTTT
KKKTtKKKKKKTtKKK
..KTtK....KTtK..
KKKTtKKKKKKTtKKK
tttTtttttttTtttt
KKKTtKKKKKKTtKKK
..KTtK....KTtK..
..KTtK....KTtK..
"""
TORCH_HANDLE = """
.....KKKK.......
.....KTtK.......
......KtK.......
......KtK.......
.....KnnK.......
.....KNnK.......
......KK........
................
................
................
"""
FLAMES = ["""
......y.........
......YY........
.....yYY........
.....YWYy.......
.....YWWY.......
......WWy.......
""", """
........y.......
.......YY.......
......YYy.......
.....yYWY.......
.....YWWY.......
.....yWW........
""", """
................
.......y........
......YYy.......
.....YYYY.......
.....YWWy.......
......WWY.......
"""]
WINDOW = """
....KKKKKKKK....
...KTTTTTTTTK...
...KTKKKKKKTK...
...KTKYYYyKTK...
...KTKYWYyKTK...
...KTKYYYyKTK...
...KTKKKKKKTK...
...KTKYYYyKTK...
...KTKYYyyKTK...
...KTKYyyyKTK...
...KTKKKKKKTK...
...KTTTTTTTTK...
..KNNNNNNNNNNK..
..KKKKKKKKKKKK..
................
"""
ROOF = """
KRRRKRRRRRKRRRRR
KRRRKRRRRRKRRRRR
rrrKrrrrrKrrrrrr
KKKKKKKKKKKKKKKK
RRRRRRKRRRRRKRRR
RRRRRRKRRRRRKRRR
rrrrrKrrrrrKrrrr
KKKKKKKKKKKKKKKK
KRRRKRRRRRKRRRRR
KRRRKRRRRRKRRRRR
rrrKrrrrrKrrrrrr
KKKKKKKKKKKKKKKK
RRRRRRKRRRRRKRRR
RRRRRRKRRRRRKRRR
rrrrrKrrrrrKrrrr
KKKKKKKKKKKKKKKK
"""
DOOR = """
....KKKKKKKK....
..KKTTTTTTTTKK..
.KTTTtTTtTTTtTK.
.KTTTtTTtTTTtTK.
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTKKKKKKTTtTTK
KTTTKYYyyKTTtTTK
KTTTKYYyyKTTtTTK
KTTTKKKKKKTTtTTK
KTTTTtTTtTTTtTTK
KnnnnnnnnnnnnnnK
KNNNNNNNNNNNNNNK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTYYTK
KTTTTtTTtTTTYyTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KnnnnnnnnnnnnnnK
KNNNNNNNNNNNNNNK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KTTTTtTTtTTTtTTK
KKKKKKKKKKKKKKKK
"""


def tile(picture: str, at_bottom: bool = False) -> list:
    """A 16x16 tile from a picture that may be less high."""
    lines = rows(picture)
    empty = ["." * TILE] * (TILE - len(lines))
    return grid("\n".join(empty + lines if at_bottom else lines + empty))


def flipped(img: list, sideways: bool = False) -> list:
    return [row[::-1] for row in img] if sideways else img[::-1]


def slope() -> list:
    """The left side of a roof."""
    return [[OUTLINE if x in (15 - y, 16 - y) else pixel if x > 16 - y else CLEAR for x, pixel in enumerate(row)]
            for y, row in enumerate(grid(ROOF))]


def plank_single() -> list:
    left, right = tile(PLANK_LEFT), flipped(tile(PLANK_LEFT), sideways=True)
    return [a[:8] + b[8:] for a, b in zip(left, right)]


# The single tiles, in the order in which they follow the terrain in tiles.png:
# name, picture, and the property that tells the game what it does.
SPIKES = grid(art.TILE_ART["spikes"])
SINGLE = [
    ("PlankLeft", tile(PLANK_LEFT), "OneWay"), ("Plank", tile(PLANK_MIDDLE), "OneWay"),
    ("PlankRight", flipped(tile(PLANK_LEFT), sideways=True), "OneWay"), ("PlankSingle", plank_single(), "OneWay"),
    ("Spikes", SPIKES, "Deadly"), ("SpikesDown", flipped(SPIKES), "Deadly"),
    ("Crate", grid(art.TILE_ART["crate"]), "Solid"), ("Window", tile(WINDOW), None),
    ("Torch", tile(FLAMES[0] + TORCH_HANDLE.lstrip("\n")), None), ("Torch2", tile(FLAMES[1] + TORCH_HANDLE.lstrip("\n")), None),
    ("Torch3", tile(FLAMES[2] + TORCH_HANDLE.lstrip("\n")), None), ("MineWall", wall("Mine"), None),
    ("TowerWall", wall("Tower"), None), ("DoorTop", grid(DOOR)[:16], None), ("DoorBottom", grid(DOOR)[16:], None),
    ("Fence", tile(FENCE, True), None),
    ("Grass", tile(TUFT, True), None), ("Flowers", tile(FLOWERS, True), None),
    ("Mushroom", tile(MUSHROOM, True), None), ("Sign", tile(SIGN, True), None),
    ("TowerWallLeft", wall("Tower", NORTH | EAST | SOUTH), None),
    ("TowerWallRight", wall("Tower", NORTH | SOUTH | WEST), None),
    ("RoofLeft", slope(), None), ("Roof", grid(ROOF), None), ("RoofRight", flipped(slope(), sideways=True), None),
]
COLUMNS = 8
FIRST_SINGLE = 16 * len(KINDS)
NUMBER = {name: FIRST_SINGLE + i for i, (name, _, _) in enumerate(SINGLE)}
TILE_COUNT = math.ceil((FIRST_SINGLE + len(SINGLE)) / COLUMNS) * COLUMNS


def tiles_png() -> list:
    pictures = [terrain(kind, i) for kind in KINDS for i in range(16)] + [picture for _, picture, _ in SINGLE]
    out = blank(COLUMNS * TILE, TILE_COUNT // COLUMNS * TILE)
    for i, picture in enumerate(pictures):
        paste(out, picture, i % COLUMNS * TILE, i // COLUMNS * TILE)
    return out


def tileset() -> str:
    """The tileset file: what tiles do, the torch's animation, and a terrain set per kind."""
    def properties(name: str) -> str:
        return f'  <properties>\n   <property name="{name}" type="bool" value="true"/>\n  </properties>\n'

    out = [f'<?xml version="1.0" encoding="UTF-8"?>\n<tileset {TILED} name="hood" tilewidth="{TILE}" tileheight="{TILE}" '
           f'tilecount="{TILE_COUNT}" columns="{COLUMNS}">\n'
           f' <image source="tiles.png" width="{COLUMNS * TILE}" height="{TILE_COUNT // COLUMNS * TILE}"/>\n']
    for i in range(FIRST_SINGLE):
        out.append(f' <tile id="{i}" type="{KINDS[i // 16]}">\n{properties("Solid")} </tile>\n')
    for name, _, does in SINGLE:
        inside = properties(does) if does else ""
        if name == "Torch":
            frames = "".join(f'   <frame tileid="{NUMBER[n]}" duration="{ms}"/>\n'
                             for n, ms in (("Torch", 140), ("Torch2", 120), ("Torch3", 150)))
            inside += f"  <animation>\n{frames}  </animation>\n"
        out.append(f' <tile id="{NUMBER[name]}" type="{name}">\n{inside} </tile>\n' if inside
                   else f' <tile id="{NUMBER[name]}" type="{name}"/>\n')
    out.append(" <wangsets>\n")
    for k, (kind, colour) in enumerate(zip(KINDS, ("#4caf50", "#6469a0", "#cf7a52"))):
        middle = k * 16 + 15
        out.append(f'  <wangset name="{kind}" type="edge" tile="{middle}">\n'
                   f'   <wangcolor name="{kind}" color="{colour}" tile="{middle}" probability="1"/>\n')
        # A piece's edge has the terrain's colour where it touches more of the same. Piece 0
        # has none, so the brush can't choose it: stamp a single block with the Stamp Brush.
        for i in range(1, 16):
            edges = ",".join(f"{int(bool(i & side))},0" for side in (NORTH, EAST, SOUTH, WEST))
            out.append(f'   <wangtile tileid="{k * 16 + i}" wangid="{edges}"/>\n')
        out.append("  </wangset>\n")
    return "".join(out) + " </wangsets>\n</tileset>\n"


# ---------------------------------------------------------------------------
# Characters and things
# ---------------------------------------------------------------------------

FALL_TOP = """
......KKKK......
.....KHHHHK.....
....KHHHHHHK....
...KHhHHHHHHK...
...KHhSSSSSHK...
...KHSSESSESK...
.RRKHSSSSSSSK...
..RRKRRRRRRK.KK.
KKKKRRRRRRRRKSK.
KSKKBBBBBBBBKK..
.KKKBBBBBBBBK...
....KKBBBBBBKK..
"""
HURT = """
................
................
......KKKK......
.....KHHHHK.....
....KHHHHHHK....
...KHhHHHHHHK...
...KHhSSSSSHK...
...KHSKSSKSSK...
...KHSSSSSSSK.R.
.KKKKRRRRRRRKRR.
KSSKRRRRRRRRRKK.
.KKBBBBBBBBKSSK.
..KBBBBBBBBBKK..
..KKBBKKKKBBK...
.KbbbK...KbbbK..
.KKKKK...KKKKK..
"""


def hero() -> bytes:
    fall = blank(16, 16)
    paste(fall, grid(FALL_TOP), 0, 0)
    paste(fall, grid(art.LEGS["jump"]), 0, 12)
    frames = [*art.hero_frames(), fall, grid(HURT)]
    durations = [500, 500, 90, 90, 90, 90, 100, 100, 100]
    return aseprite(list(zip(frames, durations, strict=True)),
                    [("Idle", 0, 1), ("Run", 2, 5), ("Jump", 6, 6), ("Fall", 7, 7), ("Hurt", 8, 8)], "Hero")


def slime() -> bytes:
    sizes = [(14, 10), (15, 9), (16, 8), (13, 11), (16, 5), (16, 3)]
    durations = [130, 130, 130, 130, 120, 400]
    return aseprite([(art.slime_frame(*size), ms) for size, ms in zip(sizes, durations, strict=True)],
                    [("Walk", 0, 3), ("Squash", 4, 5)], "Slime")


def coin() -> bytes:
    return aseprite([(art.coin_frame(width), 110) for width in (8, 6, 4, 2, 4, 6)], [("Spin", 0, 5)], "Coin")


POLE = """
......KK........
.....KNMK.......
.....KNnK.......
......KTK.......
......KTK.......
......KTK.......
......KTK.......
......KTK.......
......KTK.......
......KTK.......
......KTK.......
......KTK.......
......KTK.......
......KTK.......
......KTK.......
.....KKTKK......
....KnNNNnK.....
....KKKKKKK.....
"""
LOWERED = """
.KKK...
.nnnK..
.nNnnK.
.nnnnK.
.KnnnK.
..KKK..
"""


def flag_up(frame: int) -> list:
    """The raised flag. Its cloth is a wave that moves on with every frame."""
    img = grid(POLE)
    for x in range(7):
        top = 2 + round(math.sin((x / 7 * 2 - frame / 2) * math.pi) * x / 6)
        for y in range(6):
            img[top + y][9 + x] = OUTLINE if x == 6 else PAL["R"] if y < 4 else PAL["r"]
        img[top - 1][9 + x] = img[top + 6][9 + x] = OUTLINE
        for y in {2: (2, 3), 3: (1, 2, 3)}.get(x, ()):
            img[top + y][9 + x] = PAL["W"]
    return img


def flag() -> bytes:
    down = grid(POLE)
    paste(down, grid(LOWERED), 8, 7)
    return aseprite([(down, 100)] + [(flag_up(i), 120) for i in range(4)], [("Down", 0, 0), ("Up", 1, 4)], "Flag")


PLATFORM = """
.KKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKK.
KMMMMKTTTTTTTTTTKTTTTTTTTTTKTTTTTTTTTTKTTKMMMMNK
KMKNNKTTTTTTTTTTKTTTTTTTTTTKTTTTTTTTTTKTTKNNKNnK
KMNNnKttttttttttKttttttttttKttttttttttKttKNNNNnK
KNnnnKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKnnnnnK
.KKKKKKnNnK........................KnNnKKKKKKK..
......KnNnK........................KnNnK........
.......KKK..........................KKK.........
"""

# ---------------------------------------------------------------------------
# Backdrops: light greys that repeat sideways. The maps use them as image layers, with a
# tint colour and a parallax factor.
# ---------------------------------------------------------------------------


def grey(value: float) -> tuple:
    value = max(0, min(255, int(value)))
    return (value, value, value, 255)


def waves(x: float, width: int, *parts: tuple) -> float:
    """Sine waves that fit into the width a whole number of times."""
    return sum(height * math.sin(x / width * 2 * math.pi * times + shift) for times, height, shift in parts)


def on_solid(img: list, rows_below: int) -> list:
    """Adds rows like the last one, for the part that the ground hides."""
    return img + [list(img[-1]) for _ in range(rows_below)]


def sky(top: str, bottom: str, h: int = VIEW_HEIGHT) -> list:
    """Bands from one colour to another. As high as the view, 16 pixels wide."""
    a, b, bands = hexc(top), hexc(bottom), h // 12 - 1
    return [[tuple(int(c + (d - c) * min(1, y // 12 / bands)) for c, d in zip(a, b))] * 16 for y in range(h)]


def mountains(w: int = 320, h: int = 100) -> list:
    img = blank(w, h)
    peaks = [(16, 40, 70), (142, 36, 74), (262, 46, 60), (78, 8, 96), (204, 20, 88), (300, 30, 72)]
    for depth, (peak, top, half) in enumerate(peaks):
        darker = 0 if depth >= 3 else 10
        for dx in range(-half * 2, half * 2):
            x = (peak + dx) % w
            rough = (1.6 * math.sin(dx * 0.9 + peak) + 1.1 * math.sin(dx * 0.37)) * min(1, abs(dx) / 10)
            start = int(top + abs(dx) * (h - top) / half + rough)
            for y in range(max(0, start), h):
                ridge = 3 * math.sin(y * 0.21 + peak) + 1.5 * math.sin(y * 0.63)
                lit = dx < ridge
                snow = y - top < 13 + 2.5 * math.sin(dx * 0.8) + 1.5 * math.sin(dx * 0.31)
                img[y][x] = grey((255 if lit else 232) if snow else (222 if lit else 204) - darker)
    return on_solid(img, 34)


def trees(w: int = 320, h: int = 80) -> list:
    img = blank(w, h)

    def fir(middle: int, base: int, height: int, value: int) -> None:
        steps = max(3, height // 11)
        for i in range(height):
            part = (i / height * steps) % 1.0
            half = 1 + (i / height * 0.62 + part * 0.34) * height * 0.30
            y = base - height + i
            if 0 <= y < h:
                for dx in range(int(-half), int(half) + 1):
                    shade = (14 if dx > half * 0.2 else 0) + (8 if part > 0.82 else 0)
                    img[y][(middle + dx) % w] = grey(value - shade)

    for y in range(h - 26, h):
        img[y] = [grey(236)] * w
    for i in range(14):
        fir(i * 23 + i * i * 7 % 11, h - 22, 44 + i * 17 % 19, 240)
    for x in range(w):
        for y in range(h - 17 + int(waves(x, w, (3, 2, 0.4), (7, 1.2, 2.0))), h):
            img[y][x] = grey(206)
    for i in range(10):
        fir(i * 32 + i * i * 5 % 13 + 9, h - 12, 40 + i * 13 % 17, 212)
    return on_solid(img, 20)


def clouds(w: int = 320, h: int = 70) -> list:
    img = blank(w, h)
    for cx, cy, puffs in ((46, 24, [(0, 0, 8), (12, -3, 11), (26, 0, 8), (37, 1, 5), (-11, 1, 5)]),
                          (150, 46, [(0, 0, 6), (9, -2, 8), (20, 0, 6), (-8, 1, 4)]),
                          (214, 16, [(0, 0, 5), (8, -1, 6), (17, 1, 4)]),
                          (282, 40, [(0, 0, 7), (11, -3, 9), (23, -1, 7), (33, 1, 4), (-9, 1, 4)])):
        cells = {(cx + dx + x, cy + dy + y) for dx, dy, r in puffs for y in range(-r, r + 1) for x in range(-r - 2, r + 3)
                 if (x / (r + 1.6)) ** 2 + (y / r) ** 2 <= 1 and dy + y <= 3}
        for x, y in cells:
            img[y][x % w] = grey(255 if (x, y + 2) in cells else 224)
    return img + blank(w, VIEW_HEIGHT - h)      # high up in the view


def cave_far(w: int = 320, h: int = 180) -> list:
    img = blank(w, h)
    for x in range(w):
        ceiling = 34 + waves(x, w, (2, 9, 0), (5, 7, 1.0), (11, 4, 0.5), (23, 2.5, 2))
        floor = 142 + waves(x, w, (3, 9, 2), (4, 6, 0.3), (13, 4, 1.5), (19, 2.5, 0))
        for y in range(h):
            if y < ceiling or y > floor:
                img[y][x] = grey(255 if min(abs(y - ceiling), abs(y - floor)) < 2 else 226)
    return img


def cave_near(w: int = 320, h: int = 180) -> list:
    img = blank(w, h)
    for x in range(w):
        for y in range(h):
            if y < 12 + waves(x, w, (4, 4, 0), (9, 2.5, 1)) or y > h - 14 + waves(x, w, (3, 4, 0), (8, 2.5, 1)):
                img[y][x] = grey(222)

    def spike(middle: int, half: int, length: int, from_floor: bool) -> None:
        for i in range(length):
            share = 1 - i / length
            r = half * share ** 1.6 + 0.8 + 1.2 * math.sin(i * 0.5 + middle) * share
            for dx in range(int(-r), int(r) + 1):
                shade = 250 if dx < -r * 0.35 else 222 if dx < r * 0.45 else 196
                img[h - 1 - i if from_floor else i][(middle + dx) % w] = grey(shade)

    for spec in ((22, 9, 52), (58, 6, 30), (96, 12, 74), (131, 5, 26), (176, 8, 44), (214, 13, 62), (247, 6, 34), (290, 10, 56)):
        spike(*spec, False)
    for spec in ((8, 10, 40), (74, 13, 58), (112, 7, 28), (152, 11, 50), (196, 7, 30), (236, 9, 38), (270, 14, 66), (308, 6, 26)):
        spike(*spec, True)
    return img


# ---------------------------------------------------------------------------
# Levels
# ---------------------------------------------------------------------------

# #  terrain   %  the terrain of the next level   C  crate   -  plank to jump through
# ^  spikes    v  spikes that hang down
# P  start     E  exit     o  coin     s  slime     F  checkpoint
# 1-9  the middle of a moving platform: see "platforms" for where it goes
# "  grass   f  flowers   m  mushroom   >  sign   =  fence   T  torch   W  window
# /  R  \  roof
# Levels are cut into parts side by side, so that they fit on the screen. Every part is
# filled up with empty rows at the top.

MEADOW = ["""
..................ooo...
........................
.................-----..
...........oooo.........
..P..>..."."####."..f"..
########################
########################
########################
""", """
....ooo........oo.......
...o...o.......CC.......
..............CCC.......
.f...........CCCC...."..
####...#################
####...#################
####^^^#################
""", """
..........ooooo.........
........................
.........-------........
........................
.##."f....s......s.."##.
########################
########################
########################
""", """
.............oo....oo...
........................
...f.F."................
..#######...............
..#######...1...........
#########...............
#########...............
#########^^^^^^^^^^^^^^^
""", """
.........ooo............
........................
.........---............
.....oo.......oo........
.....---......---.......
........................
..##"..s....m....s..."##
..######################
..######################
^^######################
""", """
............%%%%%%%%%%%%
.........%%%%%%%%%%%%%%%
........%%%%%%%%%%%%%%%%
..ooo...%%%%%%%%%%%%%%%%
........%........%%%%%%%
.................%%%%%%%
"f...m."....T.E..%%%%%%%
########%%%%%%%%%%%%%%%%
########%%%%%%%%%%%%%%%%
########%%%%%%%%%%%%%%%%
"""]

MINE = ["""
########################
########################
########################
########################
########################
########.......#########
######............######
#####...............####
####.................###
####....................
###............ooo......
###..T........o...o...T.
###.....................
###.P..>..m..........m..
##############...#######
##############...#######
##############^^^#######
########################
########################
########################
########################
########################
########################
########################
########################
########################
""", """
########################
########################
########################
########################
########################
########################
########################
########################
####################....
...#################....
....vvvvvvvv#######.....
.....................T..
.T.....oo..oo...........
................s...m...
#######..##..###########
#######..##..###########
#######^^##^^###########
########################
########################
########################
########################
########################
########################
########################
########################
########################
""", """
########################
########################
########################
########################
########################
########################
#########......#########
#####.............######
.....................###
........................
........................
....T...................
......o.................
........o...............
####......o.............
######..................
########................
##########.......o.o.o..
##########m.F..T........
##############..........
##############..1.......
##############..........
##############..........
##############..........
##############^^^^^^^^^^
########################
""", """
########################
########################
########################
##############..........
############............
###########.............
##########..............
#########......ooo......
........................
....................####
....................####
................oo..####
....................####
....................####
....................####
......o.o.o.....oo..####
....................####
.............T......####
............m....2..####
..##......##############
..##.3....##############
..##......##############
..##......##############
..##......##############
^^##^^^^^^##############
########################
""", """
########################
########################
########################
........################
.........####%%%%%%%%%%%
...ooo....###%%%%%%%%%%%
.............%......%%%%
..-----.............%%%%
.T.....s...m..T..E..%%%%
##########%%%%%%%%%%%%%%
##########%%%%%%%%%%%%%%
########################
########################
########################
########################
########################
########################
########################
########################
########################
########################
########################
########################
########################
########################
########################
"""]

TOWER = [r"""
..................................
....................../R\.........
...................../RRR\........
..................../RRRRR\.......
.................../RRRRRRR\......
..................................
.....................W...W........
......f.."........==.".E.".==.....
.....######---###############.....
..................................
...............W........W.........
............---...................
......^o..........................
......####................T.......
..................................
...............ooo................
............---...................
.......W..................W.......
.................."...^^..F.......
.................############.....
..................................
............oo....................
............----..................
.......W...............W..........
........oo........................
........---.......................
....................T.............
...oo.............................
...####...........................
..................................
..............W.........W.........
.................2................
.........................s........
.....................########.....
..................................
.oo...............................
...................W..............
----..............................
.........T........................
..................................
...---.............W.......T......
..................................
...F..............................
---------------..1................
..........................ooo.....
.......W..................---.....
........----......................
..................................
.............oo................oo.
.............---..W.....W......---
..................................
.....................s............
..................###########.....
.......W..........................
..............oo..................
..............----......T.........
..................................
.........oo.......................
........----.........W............
..................................
...P..>..".......f..m...."........
##################################
##################################
##################################
"""]


class Backdrop:
    """An image layer that repeats sideways and moves more slowly than the level."""

    def __init__(self, name: str, picture: str, parallax: float, tint: str | None = None, drift: float = 0.0,
                 fills_view: bool = False):
        self.name, self.picture, self.parallax, self.tint = name, picture, parallax, tint
        self.drift, self.fills_view = drift, fills_view

    def tmx(self, number: int, level_height: int) -> str:
        pixels = PICTURES[self.picture]
        width, height = len(pixels[0]), len(pixels)
        # Its lower edge is at the level's. With the map's parallax origin below, that's
        # also where it is on the screen while the camera is at the level's bottom.
        repeat = ' repeatx="1"' + (' repeaty="1"' if self.fills_view else "")
        tint = f' tintcolor="#{self.tint}"' if self.tint else ""
        drift = (f'  <properties>\n   <property name="Drift" type="float" value="{self.drift:g}"/>\n  </properties>\n'
                 if self.drift else "")
        return (f' <imagelayer id="{number}" name="{self.name}" offsety="{level_height * TILE - height}"{tint} '
                f'parallaxx="{self.parallax:g}" parallaxy="{self.parallax:g}"{repeat}>\n'
                f'  <image source="{self.picture}.png" width="{width}" height="{height}"/>\n{drift} </imagelayer>\n')


class Level:
    def __init__(self, name: str, title: str, kind: str, parts: list[str], height: int, backdrop: list["Backdrop"],
                 platforms: dict[str, tuple[float, float, float]] | None = None,
                 walls: list[tuple[int, int, int, int, str, bool]] = (), darkness: str | None = None, next_kind: str = ""):
        self.name, self.title, self.kind, self.height = name, title, kind, height
        self.backdrop, self.walls, self.darkness, self.next_kind = backdrop, walls, darkness, next_kind
        self.platforms = platforms or {}
        columns = []
        for i, part in enumerate(parts):
            lines = part.strip("\n").split("\n")
            assert len({len(line) for line in lines}) == 1, f"{name}, part {i + 1}: the rows have different lengths"
            assert len(lines) <= height, f"{name}, part {i + 1}: more than {height} rows"
            columns.append(["." * len(lines[0])] * (height - len(lines)) + lines)
        self.rows = ["".join(row) for row in zip(*columns)]
        self.width = len(self.rows[0])

    def at(self, x: int, y: int) -> str:
        """Beyond its edges, the level goes on as it is at the edge."""
        return self.rows[min(max(y, 0), self.height - 1)][min(max(x, 0), self.width - 1)]

    def ground(self) -> list[list[int]]:
        """Global IDs: 0 is nothing, and tile 0 of the tileset is 1."""
        out = [[0] * self.width for _ in range(self.height)]
        for y in range(self.height):
            for x in range(self.width):
                c = self.at(x, y)
                if c in "#%":
                    neighbours = sum(side for side, dx, dy in ((NORTH, 0, -1), (EAST, 1, 0), (SOUTH, 0, 1), (WEST, -1, 0))
                                     if self.at(x + dx, y + dy) in "#%")
                    out[y][x] = KINDS.index(self.kind if c == "#" else self.next_kind) * 16 + neighbours + 1
                elif c == "-":
                    left, right = x > 0 and self.at(x - 1, y) == "-", x < self.width - 1 and self.at(x + 1, y) == "-"
                    name = {(False, True): "PlankLeft", (True, True): "Plank", (True, False): "PlankRight",
                            (False, False): "PlankSingle"}[left, right]
                    out[y][x] = NUMBER[name] + 1
                elif c in "^vC":
                    out[y][x] = NUMBER[{"^": "Spikes", "v": "SpikesDown", "C": "Crate"}[c]] + 1
        return out

    def scenery(self, front: bool) -> list[list[int]]:
        """What's only there to look at: in front of the characters, or behind them."""
        names = {'"': "Grass", "f": "Flowers", "m": "Mushroom"} if front else {
            ">": "Sign", "=": "Fence", "T": "Torch", "W": "Window", "/": "RoofLeft", "R": "Roof", "\\": "RoofRight"}
        out = [[0] * self.width for _ in range(self.height)]
        for y in range(self.height):
            for x in range(self.width):
                c = self.at(x, y)
                if c in names:
                    out[y][x] = NUMBER[names[c]] + 1
                elif c == "E" and not front:
                    out[y - 1][x], out[y][x] = NUMBER["DoorTop"] + 1, NUMBER["DoorBottom"] + 1
        return out

    def behind(self) -> list[list[int]]:
        """The dark walls of caves and houses: (x, y, width, height, kind, with edges)."""
        out = [[0] * self.width for _ in range(self.height)]
        for x0, y0, w, h, kind, edges in self.walls:
            for y in range(y0, y0 + h):
                for x in range(x0, x0 + w):
                    side = "Left" if edges and x == x0 else "Right" if edges and x == x0 + w - 1 else ""
                    out[y][x] = NUMBER[kind + "Wall" + side] + 1
        return out

    def objects(self) -> list[tuple[str, float, float, float, float, dict]]:
        """(class, x, y, width, height, properties), with a size of 0 for points."""
        out = []
        for y in range(self.height):
            for x in range(self.width):
                c, middle, floor = self.at(x, y), x * TILE + TILE / 2, (y + 1) * TILE
                if c == "P":
                    out.append(("PlayerStart", middle, floor, 0, 0, {}))
                elif c == "o":
                    out.append(("Coin", middle, floor - TILE / 2, 0, 0, {}))
                elif c == "s":
                    out.append(("Slime", middle, floor, 0, 0, {"Speed": 25.0}))
                elif c == "F":
                    out.append(("Checkpoint", middle, floor, 0, 0, {}))
                elif c == "E":
                    out.append(("Exit", x * TILE, floor - 2 * TILE, TILE, 2 * TILE, {}))
                elif c.isdigit():
                    dx, dy, seconds = self.platforms[c]
                    out.append(("Platform", middle - 24, y * TILE, 48, 8,
                                {"MoveX": float(dx * TILE), "MoveY": float(dy * TILE), "Seconds": float(seconds)}))
        return out

    def tmx(self) -> str:
        def properties(values: dict, indent: str) -> str:
            def one(name: str, value) -> str:
                kind = ' type="float"' if isinstance(value, float) else ' type="color"' if str(value).startswith("#") else ""
                return f'{indent} <property name="{name}"{kind} value="{f"{value:g}" if isinstance(value, float) else value}"/>\n'
            return f"{indent}<properties>\n{''.join(one(*item) for item in values.items())}{indent}</properties>\n" if values else ""

        def layer(number: int, name: str, cells: list[list[int]]) -> str:
            data = ",\n".join(",".join(map(str, row)) for row in cells)
            return (f' <layer id="{number}" name="{name}" width="{self.width}" height="{self.height}">\n'
                    f'  <data encoding="csv">\n{data}\n</data>\n </layer>\n')

        things = []
        for number, (kind, x, y, w, h, values) in enumerate(self.objects(), 1):
            size = f' width="{w:g}" height="{h:g}"' if w else ""
            inside = properties(values, "   ") + ("" if w else "   <point/>\n")
            things.append(f'  <object id="{number}" type="{kind}" x="{x:g}" y="{y:g}"{size}'
                          + (f">\n{inside}  </object>\n" if inside else "/>\n"))
        about = {"Title": self.title, **({"Darkness": "#ff" + self.darkness} if self.darkness else {})}
        layers = [backdrop.tmx(number, self.height) for number, backdrop in enumerate(self.backdrop, 1)]
        number = len(layers) + 1
        # Tiled measures how far to shift the backdrops from this point to the middle of
        # the view. Here it's the middle of a view of the level's lower left corner.
        origin = f'parallaxoriginx="{VIEW_WIDTH // 2}" parallaxoriginy="{self.height * TILE - VIEW_HEIGHT // 2}"'
        return (f'<?xml version="1.0" encoding="UTF-8"?>\n<map {TILED} orientation="orthogonal" renderorder="right-down" '
                f'width="{self.width}" height="{self.height}" tilewidth="{TILE}" tileheight="{TILE}" infinite="0" '
                f'{origin} nextlayerid="{number + 5}" nextobjectid="{len(things) + 1}">\n{properties(about, " ")}'
                f' <tileset firstgid="1" source="tiles.tsx"/>\n' + "".join(layers)
                + layer(number, "Walls", self.behind()) + layer(number + 1, "Background", self.scenery(front=False))
                + layer(number + 2, "Ground", self.ground())
                + f' <objectgroup id="{number + 3}" name="Objects">\n{"".join(things)} </objectgroup>\n'
                + layer(number + 4, "Front", self.scenery(front=True)) + "</map>\n")


PICTURES = {
    "tiles": tiles_png(), "platform": grid(PLATFORM), "mountains": mountains(), "trees": trees(), "clouds": clouds(),
    "cave-far": cave_far(), "cave-near": cave_near(), "sky-day": sky("5a9be8", "cfe8ff"),
    "sky-cave": sky("14152b", "2a2c52"), "sky-dusk": sky("3b2f63", "f2a07b"),
    "glow": art.radial(64, 64, 2.2), "panel": grid(art.PANEL, art.PANEL_PAL),
}
LEVELS = [
    Level("meadow", "The Meadow", "Meadow", MEADOW, 20,
          [Backdrop("Sky", "sky-day", 0), Backdrop("Clouds", "clouds", 0.05, "cfe3fb", drift=-3),
           Backdrop("Mountains", "mountains", 0.15, "9cc3ec"), Backdrop("Trees", "trees", 0.4, "6fae9b")],
          platforms={"1": (9, 0, 3.2)}, walls=[(128, 14, 9, 3, "Mine", False)], next_kind="Mine"),
    Level("mine", "The Old Mine", "Mine", MINE, 26,
          [Backdrop("Dark", "sky-cave", 0), Backdrop("Rocks", "cave-far", 0.2, "343866", fills_view=True),
           Backdrop("Stalactites", "cave-near", 0.45, "3f437a", fills_view=True)],
          platforms={"1": (7, 0, 2.6), "2": (0, -9, 3.6), "3": (3, 0, 1.8)}, darkness="5a5f96",
          walls=[(109, 6, 11, 3, "Tower", False)], next_kind="Tower"),
    Level("tower", "The Tower", "Tower", TOWER, 64,
          [Backdrop("Sky", "sky-dusk", 0), Backdrop("Clouds", "clouds", 0.05, "f7c9b0", drift=-3),
           Backdrop("Mountains", "mountains", 0.08, "9a6a94"), Backdrop("Trees", "trees", 0.2, "6a4a78")],
          platforms={"1": (0, -10, 3.8), "2": (-9, 0, 3.4)},
          walls=[(5, 9, 24, 52, "Tower", True), (20, 5, 7, 3, "Tower", True)]),
]


def main() -> None:
    things = {"hero.aseprite": hero(), "slime.aseprite": slime(), "coin.aseprite": coin(), "flag.aseprite": flag()}
    for folder in FOLDERS:
        maps = folder / "Maps"
        maps.mkdir(parents=True, exist_ok=True)
        for name, content in things.items():
            (folder / name).write_bytes(content)
        for name, pixels in PICTURES.items():
            # Only the maps use these, so they're next to them.
            by_maps = name not in ("platform", "glow", "panel")
            write_png((maps if by_maps else folder) / f"{name}.png", pixels)
        (maps / "tiles.tsx").write_text(tileset(), encoding="utf-8")
        for level in LEVELS:
            (maps / f"{level.name}.tmx").write_text(level.tmx(), encoding="utf-8")
    print(f"Wrote {len(things) + len(PICTURES) + 1 + len(LEVELS)} files into {len(FOLDERS)} folders")


if __name__ == "__main__":
    main()
