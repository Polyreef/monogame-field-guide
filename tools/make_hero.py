#!/usr/bin/env python3
"""Generates theme/hero.svg: the pixel-art scene on the home page.

Sprites are drawn as ASCII grids and converted to SVG rectangles, so the art stays
crisp at any size. Colours that change between the day (light) and night (dark)
themes are CSS variables defined in theme/style.css.

    python3 tools/make_hero.py
"""
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent

HERO = """
.....KKKK.....
....KHHHHK....
...KHHHHHHK...
..KHhHHHHHHK..
..KHhSSSSSHK..
..KHSSESSESK..
..KHSSSSSSSK..
RRRKRRRRRRK...
.RRKRRRRRRRK..
..KSKBBBBBBKSK
..KSKBBBBBBKSK
...KKBBBBBBKK.
....KBBKKBBK..
....KbbK.KbbK.
...KbbbK.KbbbK
...KKKKK.KKKKK
"""

COIN = """
..KKKK..
.KYYYYK.
KYYWYYyK
KYWYYYyK
KYWYYYyK
KYYYYyyK
.KYyyyK.
..KKKK..
"""

SLIME = """
....KKKKKK....
..KKGGGGGGKK..
.KGGGGGGGGGGK.
KGGGWWGGGWWGGK
KGGGWKGGGWKGGK
KGGGGGGGGGGGGK
KgGGGGKKGGGGgK
KggGGGGGGGGggK
KgggggggggggggK
.KKKKKKKKKKKKK.
"""

HEART = """
.KK.KK.
KRRKRRK
KRRRRRK
.KRRRK.
..KRK..
...K...
"""

CLOUD = """
.......WWWW.........
.....WWWWWWWW.......
..WWWWWWWWWWWW.WWW..
.WWWWWWWWWWWWWWWWWW.
WWWWWWWWWWWWWWWWWWWW
WWWWWWWWWWWWWWWWWWWW
.ccccccccccccccccc..
"""

SUN = """
....YYYYYY....
..YYYYYYYYYY..
.YYYYYYYYYYYY.
YYYYYYYYYYYYYY
YYYYYYYYYYYYYY
YYYYYYYYYYYYYY
YYYYYYYYYYYYYY
.YYYYYYYYYYYY.
..YYYYYYYYYY..
....YYYYYY....
"""

MOON = """
....MMMMM.....
..MMMMMMM.....
.MMMMMMM......
MMMMMMM.......
MMMMMMM.......
MMMMMMM.......
.MMMMMMMM.....
..MMMMMMMMM...
....MMMMM.....
"""

PALETTE = {
    "K": "#1b1f3a", "H": "#6495ED", "h": "#4a78d0", "S": "#ffd7b0", "E": "#1b1f3a",
    "R": "#FF6347", "B": "#2f3a6b", "b": "#7a4a32",
    "Y": "#ffd34d", "y": "#e0a92e", "W": "#fff6c9",
    "G": "#9b6bd6", "g": "#7448b8",
    "M": "#f1f0d8", "c": "var(--cloud-shade)",
}
CLOUD_PAL = dict(PALETTE, W="var(--cloud)")
SLIME_PAL = dict(PALETTE, W="#ffffff")


def sprite(art: str, palette: dict[str, str]) -> str:
    rows = [r for r in art.strip("\n").split("\n")]
    rects = []
    for y, row in enumerate(rows):
        x = 0
        while x < len(row):
            ch = row[x]
            if ch == ".":
                x += 1
                continue
            start = x
            while x < len(row) and row[x] == ch:
                x += 1
            rects.append(f'<rect x="{start}" y="{y}" width="{x - start}" height="1" fill="{palette[ch]}"/>')
    return "".join(rects)


def place(art: str, palette: dict[str, str], x: float, y: float, s: float, cls: str = "", extra: str = "") -> str:
    c = f' class="{cls}"' if cls else ""
    return f'<g{c}{extra}><g transform="translate({x} {y}) scale({s})">{sprite(art, palette)}</g></g>'


def bricks(x: int, y: int, cols: int, size: int = 48) -> str:
    """A floating brick platform."""
    parts = [f'<rect x="{x}" y="{y}" width="{cols * size}" height="{size}" fill="var(--brick)"/>',
             f'<rect x="{x}" y="{y}" width="{cols * size}" height="6" fill="var(--brick-light)"/>',
             f'<rect x="{x}" y="{y + size - 6}" width="{cols * size}" height="6" fill="var(--brick-dark)"/>']
    for c in range(cols + 1):
        parts.append(f'<rect x="{x + c * size - 2}" y="{y}" width="4" height="{size}" fill="var(--brick-dark)"/>')
    parts.append(f'<rect x="{x}" y="{y + size // 2 - 2}" width="{cols * size}" height="4" fill="var(--brick-dark)"/>')
    for c in range(cols):
        parts.append(f'<rect x="{x + c * size + size // 2 - 2}" y="{y + size // 2}" width="4" height="{size // 2}" fill="var(--brick-dark)"/>')
    return "".join(parts)


def ground(width: int, top: int, height: int) -> str:
    parts = [f'<rect x="0" y="{top}" width="{width}" height="{height}" fill="var(--dirt)"/>',
             f'<rect x="0" y="{top}" width="{width}" height="22" fill="var(--grass)"/>',
             f'<rect x="0" y="{top + 22}" width="{width}" height="8" fill="var(--grass-dark)"/>']
    # grass tufts and dirt speckles on a fixed pattern
    for i in range(0, width, 36):
        parts.append(f'<rect x="{i + 6}" y="{top - 6}" width="6" height="6" fill="var(--grass)"/>')
        parts.append(f'<rect x="{i + 18}" y="{top - 12}" width="6" height="12" fill="var(--grass)"/>')
    for i in range(0, width, 64):
        parts.append(f'<rect x="{i + 20}" y="{top + 50}" width="12" height="6" fill="var(--dirt-dark)"/>')
        parts.append(f'<rect x="{i + 48}" y="{top + 78}" width="6" height="6" fill="var(--dirt-dark)"/>')
    return "".join(parts)


def stars() -> str:
    pts = [(80, 40), (220, 90), (360, 30), (520, 70), (660, 24), (820, 96), (980, 44), (1120, 84), (1260, 30),
           (1380, 70), (150, 150), (430, 140), (760, 150), (1050, 140), (1330, 150), (600, 120), (300, 60)]
    out = []
    for x, y in pts:
        out.append(f'<rect x="{x}" y="{y}" width="4" height="4" fill="#fff7d6"/>')
        out.append(f'<rect x="{x - 4}" y="{y}" width="12" height="4" fill="#fff7d6" opacity=".35"/>')
    return "".join(out)


def build() -> str:
    W, H = 1440, 420
    g = []
    # Stars by night
    g.append(f'<g class="night-only">{stars()}</g>')
    # Far and near hills
    g.append(f'<path d="M0 300 C 140 210 260 210 400 260 C 520 300 600 220 760 200 C 900 182 980 260 1100 250 '
             f'C 1220 240 1300 190 1440 230 L 1440 {H} L 0 {H} Z" fill="var(--hill-far)"/>')
    g.append(f'<path d="M0 330 C 120 290 220 280 340 310 C 470 340 560 270 700 280 C 840 290 900 330 1040 316 '
             f'C 1180 302 1260 270 1440 300 L 1440 {H} L 0 {H} Z" fill="var(--hill-near)"/>')
    # Clouds drift slowly (day only)
    clouds = place(CLOUD, CLOUD_PAL, 140, 40, 7) + place(CLOUD, CLOUD_PAL, 760, 90, 5) + place(CLOUD, CLOUD_PAL, 1500, 60, 6)
    g.append(f'<g class="day-only"><g class="drift">{clouds}</g></g>')
    # Ground
    g.append(ground(W, 342, 80))
    # Floating platforms
    g.append(bricks(560, 196, 4))
    g.append(bricks(980, 236, 3))
    # Coins
    g.append(place(COIN, PALETTE, 590, 140, 5, "bob"))
    g.append(place(COIN, PALETTE, 650, 140, 5, "bob d2"))
    g.append(place(COIN, PALETTE, 710, 140, 5, "bob d3"))
    g.append(place(COIN, PALETTE, 1030, 180, 5, "bob d2"))
    g.append(place(COIN, PALETTE, 1090, 180, 5, "bob"))
    # Jump arc
    arc = []
    for i, (x, y) in enumerate([(300, 300), (330, 262), (362, 232), (396, 210), (432, 198)]):
        arc.append(f'<rect x="{x}" y="{y}" width="8" height="8" fill="#ffffff" opacity="{0.25 + i * 0.12:.2f}"/>')
    g.append("".join(arc))
    # Hero (mid-jump) and a slime
    g.append(place(HERO, PALETTE, 440, 112, 6))
    g.append(place(SLIME, SLIME_PAL, 840, 282, 5))
    return (f'<div class="hero-art"><svg viewBox="0 0 {W} {H}" preserveAspectRatio="xMidYMax slice" '
            f'shape-rendering="crispEdges" role="img" aria-label="A pixel-art platform game scene: a hero jumping '
            f'toward floating brick platforms and coins, with a slime on the grass.">' + "".join(g) + "</svg></div>")


SUN_RAYS = [(6, -4), (6, 14), (-4, 4), (16, 4), (-2, -2), (14, -2), (-2, 12), (14, 12)]


def sky() -> str:
    rays = "".join(f'<rect x="{x}" y="{y}" width="2" height="2" fill="#ffd34d"/>' for x, y in SUN_RAYS)
    sun = (f'<g class="day-only"><g transform="translate(6 6)">{rays}{sprite(SUN, PALETTE)}'
           f'<rect x="3" y="2" width="3" height="2" fill="#fff3b0"/></g></g>')
    moon = f'<g class="night-only"><g transform="translate(7 7)">{sprite(MOON, PALETTE)}</g>' \
           f'<rect x="0" y="2" width="1" height="1" fill="#fff7d6"/><rect x="24" y="20" width="1" height="1" fill="#fff7d6"/></g>'
    return (f'<div class="hero-sky" aria-hidden="true"><svg viewBox="0 0 28 28" shape-rendering="crispEdges">'
            f'{sun}{moon}</svg></div>')


if __name__ == "__main__":
    out = ROOT / "theme" / "hero.svg"
    out.write_text(sky() + build(), encoding="utf-8")
    print(f"wrote {out.relative_to(ROOT)} ({out.stat().st_size:,} bytes)")
