#!/usr/bin/env python3
"""Generates the guide's free asset pack (sprites, sounds and music) with no dependencies.

Everything this script creates is original and released under CC0 (public domain):
use it in any project, commercial or not, without credit.

    python3 tools/make_assets.py            writes projects/StarterAssets/
    python3 tools/make_assets.py --ogg FFMPEG_PATH
                                            also converts the music to .ogg with ffmpeg

The game projects (projects/BrickBreaker, projects/NeonSwarm) copy what they need from
the pack when they exist; see copy_into_projects().
"""
import math
import random
import shutil
import struct
import subprocess
import sys
import wave
import zlib
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PACK = ROOT / "projects" / "StarterAssets"

# ---------------------------------------------------------------------------
# PNG writing
# ---------------------------------------------------------------------------

def write_png(path: Path, pixels: list[list[tuple[int, int, int, int]]]) -> None:
    """pixels[y][x] = (r, g, b, a), straight (not premultiplied) alpha."""
    h, w = len(pixels), len(pixels[0])
    raw = b"".join(b"\x00" + bytes(c for px in row for c in px) for row in pixels)

    def chunk(tag: bytes, data: bytes) -> bytes:
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag + data) & 0xFFFFFFFF)

    png = (b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0))
           + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b""))
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_bytes(png)


def hexc(s: str, a: int = 255) -> tuple[int, int, int, int]:
    s = s.lstrip("#")
    return (int(s[0:2], 16), int(s[2:4], 16), int(s[4:6], 16), a)


CLEAR = (0, 0, 0, 0)
PAL = {
    "K": hexc("1b1f3a"), "H": hexc("6495ED"), "h": hexc("4a78d0"), "S": hexc("ffd7b0"), "E": hexc("1b1f3a"),
    "R": hexc("FF6347"), "r": hexc("d94a33"), "B": hexc("2f3a6b"), "b": hexc("7a4a32"),
    "Y": hexc("ffd34d"), "y": hexc("e0a92e"), "W": hexc("fff6c9"), "w": hexc("ffffff"),
    "G": hexc("9b6bd6"), "g": hexc("7448b8"), "P": hexc("c9a6f2"),
    "L": hexc("4caf50"), "l": hexc("3b8f40"), "D": hexc("8a5a3c"), "d": hexc("6e452d"),
    "C": hexc("c8643c"), "c": hexc("8f3f22"), "O": hexc("e08a5c"),
    "N": hexc("9aa3c7"), "n": hexc("6b739a"), "M": hexc("c7cde6"),
    "T": hexc("b07a4a"), "t": hexc("8a5a34"),
    ".": CLEAR,
}


def grid(art: str, pal: dict = PAL) -> list[list[tuple[int, int, int, int]]]:
    rows = [r for r in art.strip("\n").split("\n")]
    w = max(len(r) for r in rows)
    return [[pal[ch] for ch in r.ljust(w, ".")] for r in rows]


def blank(w: int, h: int) -> list[list[tuple[int, int, int, int]]]:
    return [[CLEAR] * w for _ in range(h)]


def paste(dst, src, ox: int, oy: int) -> None:
    for y, row in enumerate(src):
        for x, px in enumerate(row):
            if px[3] and 0 <= oy + y < len(dst) and 0 <= ox + x < len(dst[0]):
                dst[oy + y][ox + x] = px


def sheet(frames: list, fw: int, fh: int) -> list:
    out = blank(fw * len(frames), fh)
    for i, f in enumerate(frames):
        paste(out, f, i * fw, 0)
    return out


# ---------------------------------------------------------------------------
# Pixel-art sprites (the guide's mascot and friends)
# ---------------------------------------------------------------------------

HERO_TOP = """
......KKKK......
.....KHHHHK.....
....KHHHHHHK....
...KHhHHHHHHK...
...KHhSSSSSHK...
...KHSSESSESK...
...KHSSSSSSSK...
.RRRKRRRRRRK....
..RRKRRRRRRRK...
...KSKBBBBBBKSK.
...KSKBBBBBBKSK.
....KKBBBBBBKK..
"""

LEGS = {
    "stand": """
.....KBBKKBBK...
.....KbbK.KbbK..
....KbbbK.KbbbK.
....KKKKK.KKKKK.
""",
    "stride": """
....KBBK..KBBK..
...KbbK....KbbK.
..KbbbK....KbbbK
..KKKKK....KKKKK
""",
    "pass": """
......KBBBBK....
......KbbbbK....
.....KbbbbbK....
.....KKKKKKK....
""",
    "jump": """
....KBBKKBBK....
...KbbK..KbbK...
...KbbK...KbbK..
...KKK.....KKK..
""",
}


def hero(legs: str, bob: int = 0) -> list:
    top = grid(HERO_TOP)
    bottom = grid(LEGS[legs])
    img = blank(16, 16)
    paste(img, top, 0, bob)
    paste(img, bottom, 0, 12)
    return img


def hero_frames() -> list[list]:
    """All of the hero's animations in one row: idle (0-1), run (2-5) and jump (6)."""
    run = [hero("stride"), hero("pass", 1)] * 2
    return [hero("stand"), hero("stand", 1), *run, hero("jump")]


COIN_FULL = """
..KKKK..
.KYYYYK.
KYYWYYyK
KYWYYYyK
KYWYYYyK
KYYYYyyK
.KYyyyK.
..KKKK..
"""


def coin_frame(width: int) -> list:
    """A coin seen edge-on to a varying degree: width 8 (face-on) down to 2 (edge)."""
    if width == 8:
        return grid(COIN_FULL)
    if width <= 2:   # edge-on: a thin gold bar
        img = blank(8, 8)
        for y in range(8):
            img[y][3] = PAL["K"] if y in (0, 7) else PAL["Y"]
            img[y][4] = PAL["K"] if y in (0, 7) else PAL["y"]
        return img
    img = blank(8, 8)
    half = width / 2
    for y in range(8):
        for x in range(8):
            dx = (x + 0.5 - 4) / half
            dy = (y + 0.5 - 4) / 4
            if dx * dx + dy * dy <= 1.0:
                img[y][x] = PAL["Y"]
    # outline: any filled pixel touching an empty one (or the border)
    out = [row[:] for row in img]
    for y in range(8):
        for x in range(8):
            if img[y][x][3]:
                edge = any(not (0 <= x + ax < 8 and 0 <= y + ay < 8) or not img[y + ay][x + ax][3]
                           for ax, ay in ((1, 0), (-1, 0), (0, 1), (0, -1)))
                if edge:
                    out[y][x] = PAL["K"]
                elif x >= 4:
                    out[y][x] = PAL["y"]
    return out


def slime_frame(width: int, height: int) -> list:
    """A purple slime blob on a 16x12 canvas, squashed or stretched."""
    img = blank(16, 12)
    cx = 8.0
    top = 12 - height
    for y in range(top, 12):
        for x in range(16):
            # top half is an ellipse, bottom half is a rounded block
            ry = (y + 0.5 - (top + height * 0.55)) / (height * 0.55)
            rx = (x + 0.5 - cx) / (width / 2)
            inside = (rx * rx + ry * ry <= 1.0) if ry < 0 else abs(rx) <= 1.0 - max(0.0, (y - 9.5)) * 0.18
            if inside:
                img[y][x] = PAL["G"]
    out = [row[:] for row in img]
    for y in range(12):
        for x in range(16):
            if img[y][x][3]:
                edge = any(not (0 <= x + ax < 16 and 0 <= y + ay < 12) or not img[y + ay][x + ax][3]
                           for ax, ay in ((1, 0), (-1, 0), (0, 1), (0, -1)))
                if edge:
                    out[y][x] = PAL["K"]
                elif y >= 9:
                    out[y][x] = PAL["g"]
    # eyes and a highlight
    ey = top + max(2, height // 3)
    for ex in (5, 10):
        if 0 <= ey < 12:
            out[ey][ex] = PAL["w"]
            if ey + 1 < 12:
                out[ey + 1][ex] = PAL["K"]
    if top + 2 < 12:
        out[top + 2][3] = PAL["P"]
    return out


TILE_ART = {
    "grass": """
LLLLLLLLLLLLLLLL
LLLLLLLLLLLLLLLL
lLLLlLLLLLlLLLLl
llllllllllllllll
DDDDDDDDDDDDDDDD
DDDdDDDDDDDDDdDD
DDDDDDDDDdDDDDDD
DdDDDDDDDDDDDDDD
DDDDDDDDDDDDdDDD
DDDDDdDDDDDDDDDD
DDDDDDDDDDDDDDDD
DDDDDDDDDdDDDDDD
DdDDDDDDDDDDDDDD
DDDDDDdDDDDDDDdD
DDDDDDDDDDDDDDDD
DDDDDDDDDDDDDDDD
""",
    "dirt": """
DDDDDDDDDDDDDDDD
DDDdDDDDDDDDDdDD
DDDDDDDDDdDDDDDD
DdDDDDDDDDDDDDDD
DDDDDDDDDDDDdDDD
DDDDDdDDDDDDDDDD
DDDDDDDDDDDDDDDD
DDDDDDDDDdDDDDDD
DdDDDDDDDDDDDDDD
DDDDDDdDDDDDDDdD
DDDDDDDDDDDDDDDD
DDDDDDDDDDDDdDDD
DDDdDDDDDDDDDDDD
DDDDDDDDDdDDDDDD
DDDDDDDDDDDDDDDD
DDdDDDDDDDDDDdDD
""",
    "brick": """
OOOOOOOcOOOOOOOc
CCCCCCCcCCCCCCCc
CCCCCCCcCCCCCCCc
CCCCCCCcCCCCCCCc
CCCCCCCcCCCCCCCc
CCCCCCCcCCCCCCCc
cccccccccccccccc
OOOcOOOOOOOcOOOO
CCCcCCCCCCCcCCCC
CCCcCCCCCCCcCCCC
CCCcCCCCCCCcCCCC
CCCcCCCCCCCcCCCC
CCCcCCCCCCCcCCCC
cccccccccccccccc
OOOOOOOcOOOOOOOc
CCCCCCCcCCCCCCCc
""",
    "stone": """
MMMMMMMMMMMMMMMn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
MNNNNNNNNNNNNNNn
nnnnnnnnnnnnnnnn
""",
    "plank": """
TTTTTTTTTTTTTTTT
TTTTTTTTTTTTTTTT
tttttttttttttttt
Kt............tK
.K............K.
................
................
................
................
................
................
................
................
................
................
................
""",
    "crate": """
KKKKKKKKKKKKKKKK
KTTTTTTTTTTTTTTK
KTttttttttttttTK
KTtKTTTTTTTTKtTK
KTtTKTTTTTTKTtTK
KTtTTKTTTTKTTtTK
KTtTTTKTTKTTTtTK
KTtTTTTKKTTTTtTK
KTtTTTTKKTTTTtTK
KTtTTTKTTKTTTtTK
KTtTTKTTTTKTTtTK
KTtTKTTTTTTKTtTK
KTtKTTTTTTTTKtTK
KTttttttttttttTK
KTTTTTTTTTTTTTTK
KKKKKKKKKKKKKKKK
""",
    "spikes": """
................
................
................
................
................
................
................
...K.......K....
..KMK.....KMK...
..KMK.....KMK...
.KMNnK...KMNnK..
.KMNnK...KMNnK..
KMNNnnK.KMNNnnK.
KMNNnnKKKMNNnnKK
KKKKKKKKKKKKKKKK
nnnnnnnnnnnnnnnn
""",
}

HEART = """
.KK.KK.
KRRKRRK
KRwRRrK
KRRRRrK
.KRRrK.
..KrK..
...K...
"""

# ---------------------------------------------------------------------------
# Smooth shapes for the neon game: supersampled coverage, white on transparent
# ---------------------------------------------------------------------------

def seg_dist(px: float, py: float, ax: float, ay: float, bx: float, by: float) -> float:
    vx, vy = bx - ax, by - ay
    t = max(0.0, min(1.0, ((px - ax) * vx + (py - ay) * vy) / (vx * vx + vy * vy or 1)))
    dx, dy = px - (ax + t * vx), py - (ay + t * vy)
    return math.hypot(dx, dy)


def render(w: int, h: int, inside, ss: int = 4, color=(255, 255, 255)) -> list:
    img = blank(w, h)
    for y in range(h):
        for x in range(w):
            hits = 0
            for sy in range(ss):
                for sx in range(ss):
                    if inside(x + (sx + 0.5) / ss, y + (sy + 0.5) / ss):
                        hits += 1
            a = round(255 * hits / (ss * ss))
            if a:
                img[y][x] = (*color, a)
    return img


def outline_poly(points, thickness):
    segs = list(zip(points, points[1:] + points[:1]))
    return lambda x, y: min(seg_dist(x, y, *a, *b) for a, b in segs) <= thickness / 2


def radial(w: int, h: int, power: float) -> list:
    img = blank(w, h)
    cx, cy, r = w / 2, h / 2, w / 2
    for y in range(h):
        for x in range(w):
            d = math.hypot(x + 0.5 - cx, y + 0.5 - cy) / r
            a = max(0.0, 1.0 - d) ** power
            if a > 0:
                img[y][x] = (255, 255, 255, round(255 * a))
    return img


def shaded_block(w: int, h: int, radius: float) -> list:
    """A white rounded rectangle with a light top edge and darker bottom: tint it in code."""
    img = blank(w, h)
    for y in range(h):
        for x in range(w):
            # rounded-corner test
            cx = min(max(x + 0.5, radius), w - radius)
            cy = min(max(y + 0.5, radius), h - radius)
            if math.hypot(x + 0.5 - cx, y + 0.5 - cy) > radius + 0.01:
                continue
            if y == 0 or (y == 1 and 0 < x < w - 1):
                v = 255
            elif y >= h - 2:
                v = 150
            elif x == 0 or x == w - 1:
                v = 190
            else:
                v = 222
            img[y][x] = (v, v, v, 255)
    return img


def ball(size: int) -> list:
    img = blank(size, size)
    c = size / 2
    for y in range(size):
        for x in range(size):
            d = math.hypot(x + 0.5 - c, y + 0.5 - c)
            if d <= c - 0.25:
                light = 255 if math.hypot(x + 0.5 - c * 0.7, y + 0.5 - c * 0.7) < c * 0.45 else 225
                if d > c - 1.2:
                    light = 170
                img[y][x] = (light, light, light, 255)
    return img


# ---------------------------------------------------------------------------
# Sound synthesis
# ---------------------------------------------------------------------------

RATE = 22050


def write_wav(path: Path, samples: list[float], rate: int = RATE, channels: int = 1) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    peak = max(1e-9, max(abs(s) for s in samples))
    scale = 0.9 / peak if peak > 0.9 else 1.0
    data = b"".join(struct.pack("<h", int(max(-1.0, min(1.0, s * scale)) * 32767)) * channels for s in samples)
    with wave.open(str(path), "wb") as w:
        w.setnchannels(channels)
        w.setsampwidth(2)
        w.setframerate(rate)
        w.writeframes(data)


def square(phase: float, duty: float = 0.5) -> float:
    return 1.0 if (phase % 1.0) < duty else -1.0


def triangle(phase: float) -> float:
    p = phase % 1.0
    return 4 * p - 1 if p < 0.5 else 3 - 4 * p


def sweep(f0: float, f1: float, dur: float, wave_fn=square, vol: float = 0.5, curve: float = 1.0,
          attack: float = 0.005, duty: float = 0.5) -> list[float]:
    n = int(dur * RATE)
    out, phase = [], 0.0
    for i in range(n):
        t = i / n
        f = f0 + (f1 - f0) * (t ** curve)
        phase += f / RATE
        env = min(1.0, (i / RATE) / attack) * (1 - t) ** 1.5
        s = wave_fn(phase, duty) if wave_fn is square else wave_fn(phase)
        out.append(s * env * vol)
    return out


def noise(dur: float, vol: float = 0.5, decay: float = 4.0, lowpass: float = 0.3, seed: int = 1) -> list[float]:
    rnd = random.Random(seed)
    n = int(dur * RATE)
    out, last = [], 0.0
    for i in range(n):
        t = i / n
        last += (rnd.uniform(-1, 1) - last) * lowpass
        out.append(last * vol * math.exp(-decay * t))
    return out


def mix(*parts: list[float]) -> list[float]:
    n = max(len(p) for p in parts)
    return [sum(p[i] for p in parts if i < len(p)) for i in range(n)]


def concat(*parts: list[float]) -> list[float]:
    out: list[float] = []
    for p in parts:
        out.extend(p)
    return out


def tone(freq: float, dur: float, vol: float = 0.4, duty: float = 0.5, decay: float = 3.0) -> list[float]:
    n = int(dur * RATE)
    return [square(freq * i / RATE, duty) * vol * min(1.0, i / (0.004 * RATE)) * math.exp(-decay * i / n)
            for i in range(n)]


def sounds() -> dict[str, list[float]]:
    return {
        "jump": sweep(260, 720, 0.18, vol=0.45, curve=0.6, duty=0.25),
        "coin": concat(tone(988, 0.07, 0.4, 0.5, 0.5), tone(1319, 0.28, 0.4, 0.5, 4.0)),
        "bounce": sweep(520, 660, 0.06, vol=0.5, duty=0.5),
        "paddle": sweep(330, 420, 0.08, vol=0.5, duty=0.5),
        "brick": mix(sweep(700, 200, 0.14, vol=0.35, duty=0.25), noise(0.14, 0.4, 6.0, 0.5, 3)),
        "hit": mix(noise(0.3, 0.8, 5.0, 0.25, 7), sweep(220, 60, 0.3, triangle, vol=0.5)),
        "lose": concat(tone(523, 0.14, 0.35), tone(392, 0.14, 0.35), tone(262, 0.4, 0.35, 0.5, 2.0)),
        "win": concat(tone(523, 0.1, 0.35), tone(659, 0.1, 0.35), tone(784, 0.1, 0.35), tone(1047, 0.45, 0.35, 0.5, 2.0)),
        "shoot": sweep(1400, 280, 0.12, vol=0.3, curve=0.5, duty=0.25),
        "explosion": mix(noise(0.7, 0.9, 4.0, 0.12, 11), sweep(120, 35, 0.7, triangle, vol=0.6)),
        "powerup": concat(*[tone(f, 0.06, 0.3, 0.25, 1.0) for f in (392, 523, 659, 784, 1047, 1319)]),
        "click": sweep(1800, 1200, 0.03, vol=0.35, duty=0.5),
        "select": concat(tone(784, 0.05, 0.3, 0.5, 1.0), tone(1175, 0.12, 0.3, 0.5, 3.0)),
    }


# ---------------------------------------------------------------------------
# A looping chiptune: 8 bars at 128 BPM, A minor (Am F C G)
# ---------------------------------------------------------------------------

def note_freq(name: str) -> float:
    names = {"C": -9, "C#": -8, "D": -7, "D#": -6, "E": -5, "F": -4, "F#": -3, "G": -2, "G#": -1, "A": 0, "A#": 1, "B": 2}
    pitch, octave = name[:-1], int(name[-1])
    return 440.0 * 2 ** ((names[pitch] + (octave - 4) * 12) / 12)


def music() -> list[float]:
    bpm = 128
    beat = 60.0 / bpm
    bars = 8
    total = int(round(bars * 4 * beat * RATE))
    out = [0.0] * total

    def add(start_beats: float, dur_beats: float, freq: float, kind: str, vol: float) -> None:
        start = int(round(start_beats * beat * RATE))
        n = int(round(dur_beats * beat * RATE))
        phase = 0.0
        for i in range(n):
            j = start + i
            if j >= total:
                break
            phase += freq / RATE
            t = i / n
            if kind == "lead":
                s = square(phase, 0.25) * (0.75 + 0.25 * math.exp(-6 * t)) * (1 - t) ** 0.4
            elif kind == "arp":
                s = square(phase, 0.125) * math.exp(-7 * t)
            else:  # bass
                s = triangle(phase) * (1 - t) ** 0.25
            release = min(1.0, (n - i) / (0.01 * RATE))
            out[j] += s * vol * min(1.0, i / (0.003 * RATE)) * release

    chords = [("A2", ["A4", "C5", "E5"]), ("F2", ["F4", "A4", "C5"]), ("C3", ["C4", "E4", "G4"]), ("G2", ["G4", "B4", "D5"])]
    melody = [  # (beat within the 8 bars, length in beats, note)
        (0, 1, "E5"), (1, 0.5, "D5"), (1.5, 0.5, "C5"), (2, 1, "D5"), (3, 1, "E5"),
        (4, 1.5, "C5"), (5.5, 0.5, "A4"), (6, 2, "A4"),
        (8, 1, "G4"), (9, 0.5, "C5"), (9.5, 0.5, "E5"), (10, 1, "G5"), (11, 1, "E5"),
        (12, 1.5, "D5"), (13.5, 0.5, "B4"), (14, 2, "D5"),
        (16, 1, "E5"), (17, 0.5, "F5"), (17.5, 0.5, "E5"), (18, 1, "D5"), (19, 1, "C5"),
        (20, 1.5, "A4"), (21.5, 0.5, "C5"), (22, 2, "F5"),
        (24, 1, "E5"), (25, 1, "D5"), (26, 1, "C5"), (27, 1, "B4"),
        (28, 2, "A4"), (30, 1, "B4"), (31, 1, "D5"),
    ]
    for bar in range(bars):
        root, arp = chords[bar % 4]
        for eighth in range(8):
            b = bar * 4 + eighth * 0.5
            add(b, 0.45, note_freq(root) * (2 if eighth % 2 else 1), "bass", 0.45)
            add(b, 0.25, note_freq(arp[eighth % 3]), "arp", 0.09)
    for start, length, name in melody:
        add(start, length * 0.95, note_freq(name), "lead", 0.2)

    # drums: kick on 1 and 3, hats on off-beats, snare-ish noise on 2 and 4
    rnd = random.Random(5)
    for b in range(bars * 4):
        s0 = int(round(b * beat * RATE))
        if b % 2 == 0:
            for i in range(int(0.12 * RATE)):
                t = i / RATE
                f = 140 * math.exp(-30 * t) + 45
                out[s0 + i] += math.sin(2 * math.pi * f * t) * 0.7 * math.exp(-18 * t)
        else:
            for i in range(int(0.1 * RATE)):
                out[s0 + i] += rnd.uniform(-1, 1) * 0.18 * math.exp(-35 * i / RATE)
        h0 = int(round((b + 0.5) * beat * RATE))
        for i in range(int(0.03 * RATE)):
            if h0 + i < total:
                out[h0 + i] += rnd.uniform(-1, 1) * 0.07 * math.exp(-120 * i / RATE)
    return out



# A light, tintable panel for nine-slice UI: 16x16 with 3-pixel corners.
PANEL = """
..############..
.#hhhhhhhhhhhh#.
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
#hffffffffffffs#
.#ssssssssssss#.
..############..
"""
PANEL_PAL = {"#": hexc("1b1f3a"), "h": hexc("ffffff"), "f": hexc("eceff8"), "s": hexc("c7cde6"), ".": CLEAR}


def hills(w: int = 160, h: int = 60) -> list[list[tuple[int, int, int, int]]]:
    """Two layers of rolling hills with a transparent sky. Tiles horizontally:
    every wave repeats a whole number of times across the width."""
    out = blank(w, h)
    far, near = hexc("#7fa8e8"), hexc("#5d8ad6")
    edge_far, edge_near = hexc("#9dbdf0"), hexc("#7ba3e6")
    for x in range(w):
        t = x / w * 2 * math.pi
        top_far = int(h * 0.30 + 7 * math.sin(t * 2) + 4 * math.sin(t * 5 + 1.3))
        top_near = int(h * 0.58 + 6 * math.sin(t * 3 + 0.7) + 3 * math.sin(t * 7 + 2.1))
        for y in range(max(0, top_far), h):
            out[y][x] = edge_far if y == top_far else far
        for y in range(max(0, top_near), h):
            out[y][x] = edge_near if y == top_near else near
    return out


# ---------------------------------------------------------------------------

def build_pack(ffmpeg: str | None) -> None:
    sprites = PACK / "Sprites"
    # Characters
    write_png(sprites / "hero.png", hero("stand"))
    write_png(sprites / "hero-run.png", sheet([hero("stride"), hero("pass", 1), hero("stride"), hero("pass", 1)], 16, 16))
    write_png(sprites / "hero-jump.png", hero("jump"))
    write_png(sprites / "hero-sheet.png", sheet(hero_frames(), 16, 16))
    write_png(sprites / "coin.png", sheet([coin_frame(w) for w in (8, 6, 4, 2, 4, 6)], 8, 8))
    write_png(sprites / "slime.png", sheet([slime_frame(14, 10), slime_frame(15, 9), slime_frame(16, 8), slime_frame(13, 11)], 16, 12))
    write_png(sprites / "heart.png", grid(HEART))
    # Tiles: 16x16, in a 4x2 sheet
    names = ["grass", "dirt", "brick", "stone", "plank", "crate", "spikes"]
    tiles = blank(64, 32)
    for i, n in enumerate(names):
        paste(tiles, grid(TILE_ART[n]), (i % 4) * 16, (i // 4) * 16)
    write_png(sprites / "tiles.png", tiles)
    write_png(sprites / "hills.png", hills())
    write_png(sprites / "panel.png", grid(PANEL, PANEL_PAL))
    # Brick Breaker pieces (white, tinted in code)
    write_png(sprites / "ball.png", ball(8))
    write_png(sprites / "paddle.png", shaded_block(32, 8, 3.5))
    write_png(sprites / "brick.png", shaded_block(24, 10, 1.5))
    write_png(sprites / "pixel.png", [[(255, 255, 255, 255)]])
    # Neon shapes (white with soft edges, tinted and glowed in code)
    neon = PACK / "Neon"
    write_png(neon / "ship.png", render(32, 32, outline_poly([(28, 16), (6, 5), (11, 16), (6, 27)], 2.4)))
    write_png(neon / "wanderer.png", render(32, 32, outline_poly([(16, 3), (29, 16), (16, 29), (3, 16)], 2.4)))
    write_png(neon / "chaser.png", render(32, 32, outline_poly([(5, 5), (27, 5), (27, 27), (5, 27)], 2.4)))
    ring = lambda x, y: abs(math.hypot(x - 16, y - 16) - 11.5) <= 1.3 or math.hypot(x - 16, y - 16) <= 3.0
    write_png(neon / "splitter.png", render(32, 32, ring))
    write_png(neon / "bullet.png", render(16, 6, lambda x, y: seg_dist(x, y, 3, 3, 13, 3) <= 2.2))
    write_png(neon / "glow.png", radial(64, 64, 2.2))
    write_png(neon / "particle.png", radial(8, 8, 1.2))
    # Sounds: stereo, with the same samples on both sides. The native back ends of MonoGame 3.8.6
    # (DesktopVK, WindowsDX12) invert the right channel of mono sounds, which silences them on a
    # single speaker. Stereo sounds are right, and equally loud, on every platform.
    for name, samples in sounds().items():
        write_wav(PACK / "Sounds" / f"{name}.wav", samples, channels=2)
    # Music: 44.1 kHz stereo (MonoGame's SongProcessor fails to re-encode 22 kHz mono Ogg files),
    # written as WAV and converted to OGG when ffmpeg is available
    global RATE
    RATE = 44100
    theme_wav = PACK / "Music" / "theme.wav"
    write_wav(theme_wav, music(), 44100, channels=2)
    RATE = 22050
    if ffmpeg:
        ogg = theme_wav.with_suffix(".ogg")
        subprocess.run([ffmpeg, "-y", "-loglevel", "error", "-i", str(theme_wav), "-c:a", "libvorbis", "-q:a", "4", str(ogg)], check=True)
        theme_wav.unlink()


if __name__ == "__main__":
    ff = None
    if "--ogg" in sys.argv:
        ff = sys.argv[sys.argv.index("--ogg") + 1]
    build_pack(ff)
    for p in sorted(PACK.rglob("*")):
        if p.is_file():
            print(f"{p.relative_to(ROOT)}  {p.stat().st_size:,} bytes")
