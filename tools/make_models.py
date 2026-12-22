"""Builds the 3D models and textures used by the 3D chapters.

    python3 tools/make_models.py

Writes, into projects/StarterAssets:
    Models/windmill.glb   a windmill: tower, door, roof and a separate "Blades" part
    Models/crate.gltf     a textured cube in glTF's separate format: crate.gltf,
                          crate.bin (vertex data) and crate_color.png (texture)
    Textures/crate.png    the crate texture on its own, for the 3D basics chapter

glTF files are written by hand with the standard library only: a JSON part that
describes nodes, meshes and materials, and a binary part with the vertex data.
"""
import json
import math
import struct
from pathlib import Path

from make_assets import PACK, TILE_ART, grid, write_png

FLOAT, USHORT = 5126, 5123
ARRAY_BUFFER, ELEMENT_ARRAY_BUFFER = 34962, 34963


def sub(a, b):
    return tuple(x - y for x, y in zip(a, b))


def cross(a, b):
    return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])


def dot(a, b):
    return sum(x * y for x, y in zip(a, b))


def normalize(v):
    length = math.sqrt(dot(v, v))
    return tuple(c / length for c in v)


def rotate_z(p, angle):
    c, s = math.cos(angle), math.sin(angle)
    return (p[0] * c - p[1] * s, p[0] * s + p[1] * c, p[2])


class Mesh:
    """Flat-shaded geometry: every face has its own vertices and normal."""

    def __init__(self):
        self.pos, self.nrm, self.uv, self.idx = [], [], [], []

    def face(self, pts, inside, uvs=None):
        """Adds a convex polygon, turned so that it faces away from `inside`.
        glTF front faces are counter-clockwise seen from the front."""
        n = normalize(cross(sub(pts[1], pts[0]), sub(pts[2], pts[0])))
        middle = tuple(sum(p[i] for p in pts) / len(pts) for i in range(3))
        if dot(n, sub(middle, inside)) < 0:
            pts, n = pts[::-1], tuple(-c for c in n)
            uvs = uvs[::-1] if uvs else None
        base = len(self.pos)
        for i, p in enumerate(pts):
            self.pos.append(p)
            self.nrm.append(n)
            if uvs:
                self.uv.append(uvs[i])
        for i in range(1, len(pts) - 1):
            self.idx += [base, base + i, base + i + 1]

    def prism(self, bottom, top, uvs=None):
        """Bottom and top: four corners each, in the same order."""
        inside = tuple(sum(p[i] for p in bottom + top) / 8 for i in range(3))
        self.face(bottom, inside, uvs)
        self.face(top, inside, uvs)
        for i in range(4):
            j = (i + 1) % 4
            self.face([bottom[i], bottom[j], top[j], top[i]], inside, uvs)

    def box(self, center, half, angle=0.0, uvs=None):
        cx, cy, cz = center
        hx, hy, hz = half
        ring = [(-hx, -hy), (hx, -hy), (hx, hy), (-hx, hy)]

        def corner(x, y, z):       # the box is turned around the origin
            return rotate_z((cx + x, cy + y, cz + z), angle)

        back = [corner(x, y, -hz) for x, y in ring]
        front = [corner(x, y, hz) for x, y in ring]
        self.prism(back, front, uvs)

    def frustum(self, y0, y1, h0, h1):
        """A square tower that narrows from half-width h0 at y0 to h1 at y1."""
        sq = [(-1, -1), (1, -1), (1, 1), (-1, 1)]
        self.prism([(x * h0, y0, z * h0) for x, z in sq], [(x * h1, y1, z * h1) for x, z in sq])

    def pyramid(self, y0, y1, half):
        base = [(-half, y0, -half), (half, y0, -half), (half, y0, half), (-half, y0, half)]
        inside = (0, (y0 + y1) / 2, 0)
        self.face(base, inside)
        for i in range(4):
            self.face([base[i], base[(i + 1) % 4], (0, y1, 0)], inside)


class Gltf:
    def __init__(self):
        self.bin = bytearray()
        self.json = {
            "asset": {"version": "2.0", "generator": "MonoGame Field Guide make_models.py"},
            "scene": 0, "scenes": [{"nodes": [0]}],
            "nodes": [], "meshes": [], "materials": [], "accessors": [], "bufferViews": [],
        }

    def _view(self, data, target=None):
        while len(self.bin) % 4:
            self.bin.append(0)
        view = {"buffer": 0, "byteOffset": len(self.bin), "byteLength": len(data)}
        if target:
            view["target"] = target
        self.bin += data
        self.json["bufferViews"].append(view)
        return len(self.json["bufferViews"]) - 1

    def _accessor(self, values, kind, size):
        if kind == "SCALAR":
            data = struct.pack(f"<{len(values)}H", *values)
            acc = {"componentType": USHORT, "count": len(values), "type": "SCALAR"}
            acc["bufferView"] = self._view(data, ELEMENT_ARRAY_BUFFER)
        else:
            data = b"".join(struct.pack(f"<{size}f", *v) for v in values)
            acc = {"componentType": FLOAT, "count": len(values), "type": kind}
            acc["bufferView"] = self._view(data, ARRAY_BUFFER)
            if kind == "VEC3":
                acc["min"] = [min(v[i] for v in values) for i in range(3)]
                acc["max"] = [max(v[i] for v in values) for i in range(3)]
        self.json["accessors"].append(acc)
        return len(self.json["accessors"]) - 1

    def material(self, name, color=(1, 1, 1), texture=None):
        pbr = {"baseColorFactor": [*color, 1.0], "metallicFactor": 0.0, "roughnessFactor": 1.0}
        if texture is not None:
            pbr["baseColorTexture"] = {"index": texture}
        self.json["materials"].append({"name": name, "pbrMetallicRoughness": pbr})
        return len(self.json["materials"]) - 1

    def texture(self, uri: str):
        """A texture in its own file, next to the model."""
        self.json.setdefault("images", []).append({"uri": uri})
        self.json.setdefault("samplers", []).append({"magFilter": 9728, "minFilter": 9728})
        self.json.setdefault("textures", []).append({"source": 0, "sampler": 0})
        return len(self.json["textures"]) - 1

    def mesh(self, name, parts):
        """parts: (Mesh, material index) pairs; each becomes one primitive."""
        prims = []
        for m, mat in parts:
            attrs = {"POSITION": self._accessor(m.pos, "VEC3", 3),
                     "NORMAL": self._accessor(m.nrm, "VEC3", 3)}
            if m.uv:
                attrs["TEXCOORD_0"] = self._accessor(m.uv, "VEC2", 2)
            prims.append({"attributes": attrs, "indices": self._accessor(m.idx, "SCALAR", 1),
                          "material": mat, "mode": 4})
        self.json["meshes"].append({"name": name, "primitives": prims})
        return len(self.json["meshes"]) - 1

    def node(self, name, mesh=None, translation=None, children=None):
        n = {"name": name}
        if mesh is not None:
            n["mesh"] = mesh
        if translation:
            n["translation"] = list(translation)
        if children:
            n["children"] = children
        self.json["nodes"].append(n)
        return len(self.json["nodes"]) - 1

    def save_separate(self, path: Path):
        """Writes the .gltf format: JSON, with the vertex data in a .bin file."""
        bin_path = path.with_suffix(".bin")
        self.json["buffers"] = [{"byteLength": len(self.bin), "uri": bin_path.name}]
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(json.dumps(self.json, indent=1))
        bin_path.write_bytes(bytes(self.bin))

    def save(self, path: Path):
        """Writes the binary .glb format: one file."""
        while len(self.bin) % 4:
            self.bin.append(0)
        self.json["buffers"] = [{"byteLength": len(self.bin)}]
        text = json.dumps(self.json, separators=(",", ":")).encode()
        text += b" " * (-len(text) % 4)
        total = 12 + 8 + len(text) + 8 + len(self.bin)
        out = struct.pack("<4sII", b"glTF", 2, total)
        out += struct.pack("<II", len(text), 0x4E4F534A) + text
        out += struct.pack("<II", len(self.bin), 0x004E4942) + bytes(self.bin)
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(out)


def windmill(path: Path):
    g = Gltf()
    walls = g.material("Walls", (0.93, 0.89, 0.80))
    wood = g.material("Wood", (0.45, 0.30, 0.18))
    roof_red = g.material("Roof", (0.78, 0.25, 0.18))
    sail = g.material("Sails", (0.96, 0.95, 0.90))

    tower, door = Mesh(), Mesh()
    tower.frustum(0.0, 4.0, 1.2, 0.8)
    door.box((0.0, 0.55, 1.15), (0.3, 0.55, 0.06))
    roof = Mesh()
    roof.pyramid(4.0, 5.6, 1.05)
    arms, sails = Mesh(), Mesh()
    arms.box((0.0, 0.0, 0.12), (0.18, 0.18, 0.15))           # the hub
    for k in range(4):
        a = k * math.pi / 2
        arms.box((0.0, 1.3, 0.2), (0.08, 1.2, 0.04), a)
        sails.box((0.3, 1.45, 0.2), (0.22, 0.95, 0.02), a)

    m_tower = g.mesh("Tower", [(tower, walls), (door, wood)])
    m_roof = g.mesh("Roof", [(roof, roof_red)])
    m_blades = g.mesh("Blades", [(arms, wood), (sails, sail)])
    root = g.node("Windmill", children=[1, 2, 3])
    g.node("Tower", m_tower)
    g.node("Roof", m_roof)
    g.node("Blades", m_blades, translation=(0.0, 3.7, 1.0))
    assert root == 0
    g.save(path)


def crate(path: Path, texture_name: str):
    g = Gltf()
    tex = g.texture(texture_name)
    mat = g.material("Crate", texture=tex)
    cube = Mesh()
    cube.box((0, 0.5, 0), (0.5, 0.5, 0.5), uvs=[(0, 1), (1, 1), (1, 0), (0, 0)])
    m = g.mesh("Crate", [(cube, mat)])
    g.node("Crate", m)
    g.save_separate(path)


if __name__ == "__main__":
    crate_png = PACK / "Textures" / "crate.png"
    write_png(crate_png, grid(TILE_ART["crate"]))
    write_png(PACK / "Models" / "crate_color.png", grid(TILE_ART["crate"]))
    windmill(PACK / "Models" / "windmill.glb")
    crate(PACK / "Models" / "crate.gltf", "crate_color.png")
    for p in sorted((PACK / "Models").glob("*")) + [crate_png]:
        print(p.relative_to(PACK.parent), p.stat().st_size, "bytes")
