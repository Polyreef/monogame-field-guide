#!/usr/bin/env python3
"""
MonoGame Field Guide - static site generator.

Turns the Markdown pages in content/ into a static website in site/.
Uses only the Python standard library (Python 3.10+).

    python3 build.py            build the site into ./site
    python3 build.py --serve    build, then serve ./site on http://localhost:8000

Markdown dialect (a practical subset plus a few extensions):
  * Front matter between '---' lines: title, nav, description, level, template.
  * Headings (#..####) get ids automatically; '## Title {#custom-id}' overrides.
  * Fenced code: ```lang title="Game1.cs" hl="3-5" file="snippets/X.cs" region="Name"
      - file= includes source from disk; region= picks the lines between
        '// [snippet:Name]' and '// [/snippet:Name]' markers ('#' in shell scripts). Marker lines are
        always removed from the output.
  * Callouts: '> [!NOTE]', '> [!TIP]', '> [!IMPORTANT]', '> [!WARNING]' (optional title after).
  * Containers: ':::tabs group' with '@tab Label' separators, ':::details Summary',
    ':::steps', ':::figure Caption', closed by ':::'.
  * Tables (GitHub pipe syntax), lists (nested), links, **bold**, *italic*, `code`.
  * Raw HTML blocks: a block that starts with '<' is copied through until a blank line.
"""
from __future__ import annotations

import html
import json
import os
import re
import shutil
import sys
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent
CONTENT = ROOT / "content"
THEME = ROOT / "theme"
OUT = ROOT / "site"

SITE_NAME = "MonoGame Field Guide"
REPO_URL = "https://github.com/Polyreef/monogame-field-guide"
SITE_URL = "https://polyreef.github.io/monogame-field-guide/"   # where the site is published, for link previews
SOCIAL_CARD = "social-card.png"   # in theme/; made by tools/social_card.py
MONOGAME_VERSION = "3.8.6"

# The reading order of the guide. Each entry is (part title, [page slugs]).
NAV: list[tuple[str, list[str]]] = [
    ("Start here", ["introduction", "setup", "first-project", "csharp-primer"]),
    ("Core concepts", ["game-loop", "window-and-graphics", "content-pipeline"]),
    ("2D essentials", ["drawing-sprites", "animation", "text", "input", "audio", "math", "collision"]),
    ("Project: Brick Breaker", ["project-brick-breaker"]),
    ("Building real games", ["architecture", "camera", "render-targets", "tilemaps", "particles", "ui", "game-feel", "saving"]),
    ("Advanced graphics", ["shaders", "3d-basics", "3d-models"]),
    ("Going further", ["content-extensions", "performance", "debugging", "publishing", "mobile-console-web", "ecosystem"]),
    ("Capstone: Neon Swarm", ["neon-swarm-1", "neon-swarm-2", "neon-swarm-3"]),
    ("Reference", ["cheat-sheet", "glossary"]),
]

LEVEL_LABELS = {"beginner": "Beginner", "intermediate": "Intermediate", "advanced": "Advanced"}

# ---------------------------------------------------------------------------
# Small helpers
# ---------------------------------------------------------------------------

def esc(s: str) -> str:
    return html.escape(s, quote=True)


def slugify(text: str) -> str:
    text = re.sub(r"<[^>]+>", "", text)
    text = html.unescape(text).lower()
    text = re.sub(r"[`*_'\u2019]", "", text)   # drop apostrophes: "can't" -> "cant"
    text = re.sub(r"[^a-z0-9]+", "-", text).strip("-")
    return text or "section"


def strip_tags(s: str) -> str:
    return html.unescape(re.sub(r"<[^>]+>", " ", s))


def parse_attrs(s: str) -> dict[str, str]:
    """Parse 'key="value" key2=value2 flag' into a dict."""
    attrs: dict[str, str] = {}
    for m in re.finditer(r'(\w[\w-]*)(?:=(?:"([^"]*)"|(\S+)))?', s):
        attrs[m.group(1)] = m.group(2) if m.group(2) is not None else (m.group(3) if m.group(3) is not None else "")
    return attrs


def parse_line_set(spec: str) -> set[int]:
    lines: set[int] = set()
    for part in spec.split(","):
        part = part.strip()
        if not part:
            continue
        if "-" in part:
            a, b = part.split("-", 1)
            lines.update(range(int(a), int(b) + 1))
        else:
            lines.add(int(part))
    return lines


# ---------------------------------------------------------------------------
# Syntax highlighting
# ---------------------------------------------------------------------------

CS_KEYWORDS = set("""
abstract as base bool break byte case catch char checked class const continue decimal default delegate do
double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface
internal is lock long namespace new null object operator out override params private protected public readonly
ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint
ulong unchecked unsafe ushort using virtual void volatile while var async await nameof when where yield get
set init record partial required
""".split())

HLSL_KEYWORDS = set("""
float float2 float3 float4 float2x2 float3x3 float4x4 half half2 half3 half4 int int2 int3 int4 uint uint2
uint3 uint4 bool void struct cbuffer technique technique10 technique11 pass compile return if else for while do
break continue discard in out inout uniform static const register sampler sampler2D samplerCUBE sampler_state
SamplerState Texture2D TextureCube texture true false matrix vector
""".split())

TOKEN_CLASSES = {
    "com": "c", "str": "s", "num": "n", "kw": "k", "type": "t", "fn": "f", "pre": "p", "prop": "m",
    "tag": "k", "attr": "a", "sem": "t", "var": "v", "op": "o",
}

CS_RE = re.compile(r"""
 (?P<com>//[^\n]*|/\*[\s\S]*?\*/)
|(?P<pre>^[ \t]*\#[a-z]+[^\n]*)
|(?P<str>\$?\"\"\"[\s\S]*?\"\"\"|\$?@\"(?:[^\"]|\"\")*\"|@\$\"(?:[^\"]|\"\")*\"|\$?\"(?:[^\"\\\n]|\\.)*\"|'(?:[^'\\\n]|\\.)')
|(?P<num>\b(?:0[xX][0-9a-fA-F_]+|0[bB][01_]+|\d[\d_]*(?:\.\d[\d_]*)?(?:[eE][+-]?\d+)?)[fFdDmMuUlL]*\b)
|(?P<id>@?[A-Za-z_][A-Za-z0-9_]*)
|(?P<ws>\s+)
|(?P<other>.)
""", re.X | re.M)

HLSL_RE = re.compile(r"""
 (?P<com>//[^\n]*|/\*[\s\S]*?\*/)
|(?P<pre>^[ \t]*\#[a-z]+[^\n]*)
|(?P<str>\"(?:[^\"\\\n]|\\.)*\")
|(?P<num>\b\d[\d_]*(?:\.\d*)?(?:[eE][+-]?\d+)?[fFhH]?\b|\.\d+[fF]?\b)
|(?P<id>[A-Za-z_][A-Za-z0-9_]*)
|(?P<ws>\s+)
|(?P<other>.)
""", re.X | re.M)

XML_RE = re.compile(r"""
 (?P<com><!--[\s\S]*?-->)
|(?P<pre><\?[\s\S]*?\?>)
|(?P<tag></?[A-Za-z_][\w:.-]*|/?>)
|(?P<attr>\b[A-Za-z_][\w:.-]*(?=\s*=))
|(?P<str>\"[^\"]*\"|'[^']*')
|(?P<ent>&\#?\w+;)
|(?P<ws>\s+)
|(?P<other>.)
""", re.X)

SH_RE = re.compile(r"""
 (?P<com>(?:^|(?<=\s))\#[^\n]*)
|(?P<str>\"(?:[^\"\\]|\\.)*\"|'[^'\n]*')
|(?P<var>\$\{?[A-Za-z_][A-Za-z0-9_]*\}?|%[A-Za-z_]+%)
|(?P<flag>(?<![\w/.-])--?[A-Za-z][\w-]*)
|(?P<word>[^\s\"'\#$]+)
|(?P<ws>\s+)
|(?P<other>.)
""", re.X | re.M)

JSON_RE = re.compile(r"""
 (?P<key>\"(?:[^\"\\]|\\.)*\"(?=\s*:))
|(?P<str>\"(?:[^\"\\]|\\.)*\")
|(?P<num>-?\b\d+(?:\.\d+)?(?:[eE][+-]?\d+)?\b)
|(?P<kw>\b(?:true|false|null)\b)
|(?P<ws>\s+)
|(?P<other>.)
""", re.X)

LANG_LABELS = {
    "csharp": "C#", "cs": "C#", "hlsl": "HLSL", "xml": "XML", "bash": "Terminal", "sh": "Terminal",
    "shell": "Terminal", "powershell": "PowerShell", "json": "JSON", "text": "Text", "ini": "Text", "": "",
}


def _next_nonspace(src: str, pos: int) -> str:
    m = re.compile(r"\s*").match(src, pos)
    end = m.end() if m else pos
    return src[end:end + 1]


def tokenize(code: str, lang: str) -> list[tuple[str, str]]:
    """Return a list of (css-class-or-empty, text) tokens."""
    lang = {"cs": "csharp", "sh": "bash", "shell": "bash", "ps": "powershell", "fx": "hlsl"}.get(lang, lang)
    out: list[tuple[str, str]] = []
    if lang == "csharp":
        prev_sig = ""
        for m in CS_RE.finditer(code):
            kind, text = m.lastgroup, m.group()
            cls = ""
            if kind == "id":
                word = text.lstrip("@")
                nxt = _next_nonspace(code, m.end())
                if word in CS_KEYWORDS:
                    cls = "kw"
                elif nxt == "(" and prev_sig != "new":
                    cls = "fn"
                elif word[0].isupper():
                    cls = "prop" if prev_sig == "." else "type"
            elif kind in ("com", "pre", "str", "num"):
                cls = kind
            out.append((cls, text))
            if kind not in ("ws", "com"):
                prev_sig = text
    elif lang == "hlsl":
        prev_sig = ""
        for m in HLSL_RE.finditer(code):
            kind, text = m.lastgroup, m.group()
            cls = ""
            if kind == "id":
                nxt = _next_nonspace(code, m.end())
                if text in HLSL_KEYWORDS:
                    cls = "kw"
                elif prev_sig == ":" and re.fullmatch(r"[A-Z_][A-Z0-9_]*", text):
                    cls = "sem"
                elif nxt == "(":
                    cls = "fn"
                elif re.fullmatch(r"[A-Z][A-Z0-9_]+", text):
                    cls = "pre"
            elif kind in ("com", "pre", "str", "num"):
                cls = kind
            out.append((cls, text))
            if kind not in ("ws", "com"):
                prev_sig = text
    elif lang == "xml":
        for m in XML_RE.finditer(code):
            kind = m.lastgroup
            cls = {"com": "com", "pre": "pre", "tag": "tag", "attr": "attr", "str": "str", "ent": "num"}.get(kind, "")
            out.append((cls, m.group()))
    elif lang in ("bash", "powershell"):
        line_start = True
        for m in SH_RE.finditer(code):
            kind, text = m.lastgroup, m.group()
            cls = ""
            if kind == "com":
                cls = "com"
            elif kind == "str":
                cls = "str"
            elif kind == "var":
                cls = "var"
            elif kind == "flag":
                cls = "attr"
            elif kind == "word" and line_start:
                cls = "fn"
            out.append((cls, text))
            if kind == "ws":
                if "\n" in text:
                    line_start = True
            elif kind == "other" and text in ("|", ";", "&"):
                line_start = True
            elif kind not in ("com",):
                line_start = False
    elif lang == "json":
        for m in JSON_RE.finditer(code):
            kind = m.lastgroup
            cls = {"key": "prop", "str": "str", "num": "num", "kw": "kw"}.get(kind, "")
            out.append((cls, m.group()))
    else:
        out.append(("", code))
    return out


def highlight_lines(code: str, lang: str) -> list[str]:
    """Highlight code and return balanced HTML per source line."""
    lines: list[str] = [""]
    for cls, text in tokenize(code, lang):
        css = TOKEN_CLASSES.get(cls, "")
        parts = text.split("\n")
        for i, part in enumerate(parts):
            if i > 0:
                lines.append("")
            if part:
                lines[-1] += f'<span class="{css}">{esc(part)}</span>' if css else esc(part)
    return lines


# ---------------------------------------------------------------------------
# Snippet includes
# ---------------------------------------------------------------------------

MARKER_RE = re.compile(r"^\s*(?://|#)\s*\[/?snippet:[\w.-]+\]\s*$")


def dedent(lines: list[str]) -> list[str]:
    widths = [len(l) - len(l.lstrip(" ")) for l in lines if l.strip()]
    n = min(widths) if widths else 0
    return [l[n:] if len(l) >= n else l.lstrip(" ") for l in lines]


def load_snippet(path: str, region: str | None, page: str) -> str:
    file = (ROOT / path).resolve()
    if not file.is_file():
        raise SystemExit(f"[{page}] included file not found: {path}")
    lines = file.read_text(encoding="utf-8-sig").replace("\r\n", "\n").rstrip("\n").split("\n")
    if region:
        start = end = None
        for i, l in enumerate(lines):
            if re.match(rf"^\s*(?://|#)\s*\[snippet:{re.escape(region)}\]\s*$", l):
                start = i + 1
            elif re.match(rf"^\s*(?://|#)\s*\[/snippet:{re.escape(region)}\]\s*$", l):
                end = i
                break
        if start is None or end is None:
            raise SystemExit(f"[{page}] region '{region}' not found in {path}")
        lines = lines[start:end]
    lines = [l for l in lines if not MARKER_RE.match(l)]
    return "\n".join(dedent(lines)).strip("\n")


# ---------------------------------------------------------------------------
# Markdown rendering
# ---------------------------------------------------------------------------

INLINE_TAGS = r"(?:kbd|br|sup|sub|span|abbr|mark|small|em|strong|a|img|code|wbr|s|del|ins|time)"
CALLOUTS = {"NOTE": "Note", "TIP": "Tip", "IMPORTANT": "Important", "WARNING": "Warning", "CAUTION": "Caution"}
BLOCK_HTML_RE = re.compile(r"^<(/?)(div|figure|svg|table|details|section|aside|p|ul|ol|nav|img|picture|video|iframe|canvas|form|hr|h[1-6]|blockquote|pre|!--)", re.I)
LIST_RE = re.compile(r"^( *)([-*]|\d+\.)\s+(.*)$")


class Page:
    def __init__(self, slug: str, meta: dict[str, str], body: str):
        self.slug = slug
        self.meta = meta
        self.body = body
        self.title = meta.get("title", slug)
        self.nav_title = meta.get("nav", self.title)
        self.description = meta.get("description", "")
        self.level = meta.get("level", "")
        self.template = meta.get("template", "doc")
        self.part = ""
        self.html = ""
        self.toc: list[tuple[int, str, str]] = []
        self.ids: set[str] = set()
        self.words = 0
        self.has_demo = False
        self.sections: list[dict] = []

    @property
    def url(self) -> str:
        return "index.html" if self.slug == "index" else f"{self.slug}.html"


class Renderer:
    def __init__(self, page: Page, pages: dict[str, Page]):
        self.page = page
        self.pages = pages
        self.codes: list[tuple[str, str, str]] = []  # (lang, attrs, code)
        self.tab_counter = 0

    # ---------------- inline -----------------
    def inline(self, text: str) -> str:
        holds: list[str] = []

        def hold(s: str) -> str:
            holds.append(s)
            return f"\x01{len(holds) - 1}\x02"

        # code spans
        def code_span(m: re.Match) -> str:
            inner = m.group(2)
            if inner.startswith(" ") and inner.endswith(" ") and inner.strip():
                inner = inner[1:-1]
            return hold(f"<code>{esc(inner)}</code>")

        text = re.sub(r"(`+)(.+?)\1", code_span, text)
        # images ![alt](src)
        text = re.sub(r"!\[([^\]]*)\]\(([^)\s]+)\)",
                      lambda m: hold(f'<img src="{esc(m.group(2))}" alt="{esc(m.group(1))}" loading="lazy">'), text)
        # links [text](url)
        def link(m: re.Match) -> str:
            label, url = m.group(1), m.group(2)
            inner = self.inline(label)
            ext = re.match(r"https?://", url) is not None
            rel = ' rel="noopener"' if ext else ""
            cls = ' class="ext"' if ext else ""
            return hold(f'<a href="{esc(url)}"{cls}{rel}>{inner}</a>')

        text = re.sub(r"\[((?:[^\[\]]|\[[^\]]*\])+)\]\(([^)\s]+)\)", link, text)
        # raw inline tags pass through
        text = re.sub(rf"</?{INLINE_TAGS}\b[^>]*>", lambda m: hold(m.group()), text)
        # escape the rest (do not double-escape entities written on purpose)
        text = re.sub(r"&(?!#?\w+;)", "&amp;", text)
        text = text.replace("<", "&lt;").replace(">", "&gt;")
        # emphasis
        text = re.sub(r"\*\*(?=\S)(.+?)(?<=\S)\*\*", r"<strong>\1</strong>", text)
        text = re.sub(r"(?<![\w*])\*(?=\S)(.+?)(?<=\S)\*(?![\w*])", r"<em>\1</em>", text)
        # restore holds (may be nested)
        for _ in range(3):
            text = re.sub("\x01(\\d+)\x02", lambda m: holds[int(m.group(1))], text)
        return text

    # ---------------- blocks -----------------
    def extract_code(self, src: str) -> str:
        lines = src.split("\n")
        out: list[str] = []
        i = 0
        while i < len(lines):
            m = re.match(r"^(\s*)```([\w#+-]*)\s*(.*)$", lines[i])
            if m:
                indent, lang, attrs = m.group(1), m.group(2), m.group(3)
                body: list[str] = []
                i += 1
                while i < len(lines) and not re.match(r"^\s*```\s*$", lines[i]):
                    l = lines[i]
                    body.append(l[len(indent):] if l.startswith(indent) else l.lstrip())
                    i += 1
                if i >= len(lines):
                    raise SystemExit(f"[{self.page.slug}] unclosed code fence")
                self.codes.append((lang.lower(), attrs, "\n".join(body)))
                out.append(f"{indent}\x00CODE{len(self.codes) - 1}\x00")
                i += 1
                continue
            out.append(lines[i])
            i += 1
        return "\n".join(out)

    def render(self, src: str) -> str:
        src = src.replace("\r\n", "\n").expandtabs(4)
        src = self.extract_code(src)
        return self.blocks(src.split("\n"))

    def render_code(self, idx: int) -> str:
        lang, attr_s, code = self.codes[idx]
        attrs = parse_attrs(attr_s)
        if "file" in attrs:
            code = load_snippet(attrs["file"], attrs.get("region"), self.page.slug)
            if "title" not in attrs:
                attrs["title"] = Path(attrs["file"]).name
        code = code.rstrip("\n")
        hl = parse_line_set(attrs.get("hl", ""))
        lines = highlight_lines(code, lang)
        rendered = []
        for n, line in enumerate(lines, 1):
            rendered.append(f'<span class="hl">{line}</span>' if n in hl else line)
        label = LANG_LABELS.get(lang, lang.upper())
        title = attrs.get("title", "")
        head = '<div class="code-head">'
        head += f'<span class="code-title">{esc(title)}</span>' if title else '<span class="code-title"></span>'
        if label:
            head += f'<span class="code-lang">{esc(label)}</span>'
        head += '<button class="copy" type="button" aria-label="Copy code">Copy</button></div>'
        body = "\n".join(rendered)
        return f'<div class="code">{head}<pre class="lang-{esc(lang or "text")}"><code>{body}</code></pre></div>'

    def heading(self, level: int, raw: str) -> str:
        custom = re.search(r"\s*\{#([\w-]+)\}\s*$", raw)
        if custom:
            raw = raw[:custom.start()]
        inner = self.inline(raw.strip())
        hid = custom.group(1) if custom else slugify(inner)
        base, n = hid, 2
        while hid in self.page.ids:
            hid = f"{base}-{n}"
            n += 1
        self.page.ids.add(hid)
        if level in (2, 3):
            self.page.toc.append((level, hid, strip_tags(inner).strip()))
        anchor = f'<a class="anchor" href="#{hid}" aria-label="Link to this section">#</a>' if level in (2, 3) else ""
        return f'<h{level} id="{hid}">{inner}{anchor}</h{level}>'

    def blocks(self, lines: list[str]) -> str:
        out: list[str] = []
        i, n = 0, len(lines)
        while i < n:
            line = lines[i]
            stripped = line.strip()
            if not stripped:
                i += 1
                continue
            # code placeholder
            m = re.match(r"^\s*\x00CODE(\d+)\x00\s*$", line)
            if m:
                out.append(self.render_code(int(m.group(1))))
                i += 1
                continue
            # containers
            m = re.match(r"^:::(\w+)\s*(.*)$", stripped)
            if m and not line.startswith(" "):
                name, arg = m.group(1), m.group(2)
                depth, j = 1, i + 1
                while j < n:
                    s = lines[j].strip()
                    if re.match(r"^:::\w+", s):
                        depth += 1
                    elif s == ":::":
                        depth -= 1
                        if depth == 0:
                            break
                    j += 1
                if j >= n:
                    raise SystemExit(f"[{self.page.slug}] unclosed container :::{name}")
                out.append(self.container(name, arg, lines[i + 1:j]))
                i = j + 1
                continue
            # headings
            m = re.match(r"^(#{1,4})\s+(.*)$", line)
            if m:
                out.append(self.heading(len(m.group(1)), m.group(2)))
                i += 1
                continue
            # horizontal rule
            if re.match(r"^-{3,}\s*$", line):
                out.append("<hr>")
                i += 1
                continue
            # blockquote / callout
            if stripped.startswith(">"):
                quote: list[str] = []
                while i < n and lines[i].strip().startswith(">"):
                    quote.append(re.sub(r"^\s*> ?", "", lines[i]))
                    i += 1
                out.append(self.blockquote(quote))
                continue
            # table
            if stripped.startswith("|") and i + 1 < n and re.match(r"^\s*\|?\s*:?-{2,}", lines[i + 1]):
                rows: list[str] = []
                while i < n and lines[i].strip().startswith("|"):
                    rows.append(lines[i].strip())
                    i += 1
                out.append(self.table(rows))
                continue
            # list
            if LIST_RE.match(line):
                end = self.list_end(lines, i)
                out.append(self.list_block(lines[i:end]))
                i = end
                continue
            # raw html block
            if BLOCK_HTML_RE.match(stripped):
                raw: list[str] = []
                while i < n and lines[i].strip():
                    raw.append(lines[i])
                    i += 1
                block = "\n".join(raw)
                if 'data-demo=' in block:
                    self.page.has_demo = True
                out.append(block)
                continue
            # paragraph
            para: list[str] = []
            while i < n and lines[i].strip():
                l = lines[i]
                if para and (re.match(r"^(#{1,4})\s", l) or LIST_RE.match(l) or l.strip().startswith(">")
                             or re.match(r"^\s*\x00CODE", l) or re.match(r"^:::", l.strip())):
                    break
                para.append(l.strip())
                i += 1
            out.append(f"<p>{self.inline(' '.join(para))}</p>")
        return "\n".join(out)

    def list_end(self, lines: list[str], i: int) -> int:
        base = len(lines[i]) - len(lines[i].lstrip(" "))
        n = len(lines)
        j = i + 1
        while j < n:
            l = lines[j]
            if not l.strip():
                k = j + 1
                while k < n and not lines[k].strip():
                    k += 1
                if k < n:
                    ind = len(lines[k]) - len(lines[k].lstrip(" "))
                    if ind > base or (ind == base and LIST_RE.match(lines[k])):
                        j = k
                        continue
                return j
            ind = len(l) - len(l.lstrip(" "))
            if ind < base:
                return j
            if ind == base and not LIST_RE.match(l):
                return j
            j += 1
        return n

    def list_block(self, lines: list[str]) -> str:
        base = len(lines[0]) - len(lines[0].lstrip(" "))
        first = LIST_RE.match(lines[0])
        ordered = first.group(2)[0].isdigit()
        items: list[list[str]] = []
        content_indent = 0
        for l in lines:
            m = LIST_RE.match(l)
            if m and len(m.group(1)) == base:
                content_indent = base + len(m.group(2)) + 1
                items.append([m.group(3)])
            else:
                ind = len(l) - len(l.lstrip(" "))
                items[-1].append(l[min(ind, content_indent):] if l.strip() else "")
        html_items = []
        for item in items:
            while item and not item[-1].strip():
                item.pop()
            tight = all(x.strip() for x in item)
            inner = self.blocks(item)
            if tight:
                inner = re.sub(r"^<p>(.*?)</p>", r"\1", inner, count=1, flags=re.S)
            html_items.append(f"<li>{inner}</li>")
        tag = "ol" if ordered else "ul"
        start = ""
        if ordered:
            num = int(first.group(2)[:-1])
            if num != 1:
                start = f' start="{num}"'
        return f"<{tag}{start}>" + "".join(html_items) + f"</{tag}>"

    def blockquote(self, lines: list[str]) -> str:
        m = re.match(r"^\[!(\w+)\]\s*(.*)$", lines[0].strip()) if lines else None
        if m and m.group(1).upper() in CALLOUTS:
            kind = m.group(1).upper()
            title = m.group(2).strip() or CALLOUTS[kind]
            body = self.blocks(lines[1:])
            cls = kind.lower()
            return (f'<aside class="callout {cls}"><div class="callout-title">{self.inline(title)}</div>'
                    f'{body}</aside>')
        return f"<blockquote>{self.blocks(lines)}</blockquote>"

    def table(self, rows: list[str]) -> str:
        def cells(row: str) -> list[str]:
            row = row.strip()
            if row.startswith("|"):
                row = row[1:]
            if row.endswith("|"):
                row = row[:-1]
            # split on pipes that are not inside backticks
            parts, buf, in_code = [], "", False
            for ch in row:
                if ch == "`":
                    in_code = not in_code
                if ch == "|" and not in_code:
                    parts.append(buf)
                    buf = ""
                else:
                    buf += ch
            parts.append(buf)
            return [p.strip() for p in parts]

        head = cells(rows[0])
        aligns = []
        for c in cells(rows[1]):
            if c.startswith(":") and c.endswith(":"):
                aligns.append("center")
            elif c.endswith(":"):
                aligns.append("right")
            else:
                aligns.append("")
        def td(tag: str, text: str, k: int) -> str:
            a = aligns[k] if k < len(aligns) else ""
            style = f' style="text-align:{a}"' if a else ""
            return f"<{tag}{style}>{self.inline(text)}</{tag}>"
        thead = "<thead><tr>" + "".join(td("th", h, k) for k, h in enumerate(head)) + "</tr></thead>"
        body_rows = []
        for r in rows[2:]:
            cs = cells(r)
            body_rows.append("<tr>" + "".join(td("td", c, k) for k, c in enumerate(cs)) + "</tr>")
        return f'<div class="table-wrap"><table>{thead}<tbody>{"".join(body_rows)}</tbody></table></div>'

    def container(self, name: str, arg: str, lines: list[str]) -> str:
        if name == "tabs":
            group = arg.strip()
            tabs: list[tuple[str, list[str]]] = []
            for l in lines:
                m = re.match(r"^@tab\s+(.+)$", l.strip())
                if m and not l.startswith(" "):
                    tabs.append((m.group(1).strip(), []))
                elif tabs:
                    tabs[-1][1].append(l)
            self.tab_counter += 1
            tid = f"t{self.tab_counter}"
            buttons, panels = [], []
            for k, (label, body) in enumerate(tabs):
                sel = "true" if k == 0 else "false"
                buttons.append(f'<button type="button" role="tab" id="{tid}-b{k}" aria-controls="{tid}-p{k}" '
                               f'aria-selected="{sel}" data-key="{esc(label)}">{esc(label)}</button>')
                hidden = "" if k == 0 else " hidden"
                panels.append(f'<div class="tab-panel" role="tabpanel" id="{tid}-p{k}" aria-labelledby="{tid}-b{k}"{hidden}>'
                              f'<div class="tab-label">{esc(label)}</div>{self.blocks(body)}</div>')
            g = f' data-group="{esc(group)}"' if group else ""
            return (f'<div class="tabs"{g}><div class="tab-list" role="tablist">{"".join(buttons)}</div>'
                    f'{"".join(panels)}</div>')
        if name == "details":
            return f'<details class="details"><summary>{self.inline(arg or "Details")}</summary>{self.blocks(lines)}</details>'
        if name == "steps":
            return f'<div class="steps">{self.blocks(lines)}</div>'
        if name == "figure":
            cap = f"<figcaption>{self.inline(arg)}</figcaption>" if arg else ""
            return f'<figure class="fig">{self.blocks(lines)}{cap}</figure>'
        if name == "cols":
            return f'<div class="cols">{self.blocks(lines)}</div>'
        raise SystemExit(f"[{self.page.slug}] unknown container :::{name}")


# ---------------------------------------------------------------------------
# Page loading
# ---------------------------------------------------------------------------

def load_page(path: Path) -> Page:
    text = path.read_text(encoding="utf-8")
    meta: dict[str, str] = {}
    body = text
    if text.startswith("---\n"):
        end = text.index("\n---\n", 4)
        for line in text[4:end].split("\n"):
            if ":" in line:
                k, v = line.split(":", 1)
                v = v.strip()
                if len(v) >= 2 and v[0] == v[-1] and v[0] in "\"'":
                    v = v[1:-1]         # a quoted value, as in YAML
                meta[k.strip()] = v
        body = text[end + 5:]
    return Page(path.stem, meta, body)


# ---------------------------------------------------------------------------
# Templates
# ---------------------------------------------------------------------------

LOGO_SVG = (
    '<svg class="logo" viewBox="0 0 16 16" aria-hidden="true" shape-rendering="crispEdges">'
    '<rect x="1" y="3" width="14" height="10" fill="var(--logo-body)"/>'
    '<rect x="2" y="4" width="12" height="7" fill="#6495ED"/>'
    '<rect x="2" y="9" width="12" height="2" fill="#3f9b4b"/>'
    '<rect x="4" y="6" width="2" height="3" fill="#fff8e1"/>'
    '<rect x="10" y="5" width="2" height="2" fill="#FF6347"/>'
    '<rect x="5" y="13" width="6" height="1" fill="var(--logo-body)"/>'
    '<rect x="3" y="14" width="10" height="1" fill="var(--logo-body)"/>'
    '</svg>'
)

ICON_MENU = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M3 6h18M3 12h18M3 18h18" stroke="currentColor" stroke-width="2" stroke-linecap="round"/></svg>'
ICON_SEARCH = '<svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="11" cy="11" r="7" fill="none" stroke="currentColor" stroke-width="2"/><path d="M20 20l-3.5-3.5" stroke="currentColor" stroke-width="2" stroke-linecap="round"/></svg>'


def sidebar_html(current: str, pages: dict[str, Page]) -> str:
    parts = []
    for part, slugs in NAV:
        items = []
        for s in slugs:
            p = pages[s]
            cur = ' aria-current="page"' if s == current else ""
            items.append(f'<li><a href="{p.url}"{cur}>{esc(p.nav_title)}</a></li>')
        parts.append(f'<div class="nav-part"><div class="nav-head">{esc(part)}</div><ul>{"".join(items)}</ul></div>')
    home_cur = ' aria-current="page"' if current == "index" else ""
    return (f'<nav id="sidebar" class="sidebar" aria-label="Guide chapters"><div class="sidebar-inner">'
            f'<a class="nav-home" href="index.html"{home_cur}>Home</a>{"".join(parts)}</div></nav>')


def head_html(page: Page) -> str:
    title = SITE_NAME if page.slug == "index" else f"{page.title} · {SITE_NAME}"
    desc = page.description or "A complete, practical guide to making games with MonoGame and C#."
    search = page.meta.get("search") or (
        f"{page.title}: a chapter of the {SITE_NAME}, an unofficial step-by-step guide to the MonoGame "
        f"framework for C# game development. {desc}")
    url_tags = ""
    if page.slug != "404":
        url = SITE_URL if page.slug == "index" else f"{SITE_URL}{page.slug}.html"
        url_tags = f'\n<meta property="og:url" content="{url}">\n<link rel="canonical" href="{url}">'
    return f"""<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{esc(title)}</title>
<meta name="claude:search" content="{esc(search[:590])}">
<meta name="description" content="{esc(desc)}">
<meta name="color-scheme" content="light dark">
<meta name="theme-color" content="#6495ED">
<meta property="og:title" content="{esc(title)}">
<meta property="og:description" content="{esc(desc)}">
<meta property="og:type" content="{"website" if page.slug == "index" else "article"}">
<meta property="og:site_name" content="{esc(SITE_NAME)}">{url_tags}
<meta property="og:image" content="{SITE_URL}assets/{SOCIAL_CARD}">
<meta property="og:image:width" content="1200">
<meta property="og:image:height" content="630">
<meta property="og:image:alt" content="{esc(SITE_NAME)}: make games with MonoGame and C#. A pixel-art platform game scene with a hero jumping toward brick platforms and coins.">
<meta name="twitter:card" content="summary_large_image">
<link rel="icon" href="assets/favicon.svg" type="image/svg+xml">
<link rel="preload" href="assets/fonts/space-grotesk-latin.woff2" as="font" type="font/woff2" crossorigin>
<link rel="stylesheet" href="assets/style.css">
</head>"""


def header_html() -> str:
    return f"""<a class="skip" href="#main">Skip to content</a>
<header class="top">
  <button class="menu-btn" type="button" aria-controls="sidebar" aria-expanded="false" aria-label="Open the chapter list">{ICON_MENU}</button>
  <a class="brand" href="index.html">{LOGO_SVG}<span>{SITE_NAME}</span></a>
  <span class="ver" title="Written for MonoGame {MONOGAME_VERSION}">MonoGame {MONOGAME_VERSION}</span>
  <div class="search" role="search">
    {ICON_SEARCH}
    <input id="search-input" type="search" placeholder="Search the guide" aria-label="Search the guide" autocomplete="off" spellcheck="false">
    <kbd class="search-key" aria-hidden="true">/</kbd>
    <div class="search-results" id="search-results" role="listbox" aria-label="Search results" hidden></div>
  </div>
</header>"""


def footer_html() -> str:
    return f"""<footer class="foot">
  <div class="foot-inner">
    <div class="foot-brand">{LOGO_SVG}<span>{SITE_NAME}</span></div>
    <p>An unofficial, community-written guide to MonoGame {MONOGAME_VERSION} and C#. It is not affiliated with or endorsed by the MonoGame Foundation. MonoGame is a trademark of its respective owners.</p>
    <p>The text is licensed under <a href="https://creativecommons.org/licenses/by/4.0/" class="ext" rel="noopener">CC BY 4.0</a> and the code under the <a href="{REPO_URL}/blob/main/LICENSE" class="ext" rel="noopener">MIT License</a>. Found a mistake? <a href="{REPO_URL}/issues" class="ext" rel="noopener">Report it on GitHub</a>.</p>
    <p><a href="index.html">Home</a> · <a href="introduction.html">Start learning</a> · <a href="cheat-sheet.html">Cheat sheet</a> · <a href="{REPO_URL}" class="ext" rel="noopener">Source on GitHub</a> · <a href="https://docs.monogame.net/" class="ext" rel="noopener">Official documentation</a></p>
  </div>
</footer>"""


def pager_html(page: Page, order: list[Page]) -> str:
    idx = order.index(page)
    prev = order[idx - 1] if idx > 0 else None
    nxt = order[idx + 1] if idx + 1 < len(order) else None
    parts = []
    if prev:
        parts.append(f'<a class="prev" href="{prev.url}"><span>Previous</span><strong>{esc(prev.nav_title)}</strong></a>')
    else:
        parts.append("<span></span>")
    if nxt:
        parts.append(f'<a class="next" href="{nxt.url}"><span>Next</span><strong>{esc(nxt.nav_title)}</strong></a>')
    return f'<nav class="pager" aria-label="Previous and next chapter">{"".join(parts)}</nav>'


def toc_html(page: Page) -> tuple[str, str]:
    items = [(lvl, hid, text) for lvl, hid, text in page.toc]
    if not items:
        return "", ""
    side = "".join(f'<li class="l{lvl}"><a href="#{hid}">{esc(text)}</a></li>' for lvl, hid, text in items)
    inline = "".join(f'<a href="#{hid}">{esc(text)}</a>' for lvl, hid, text in items if lvl == 2)
    return (f'<aside class="toc" aria-label="On this page"><div class="toc-inner"><div class="toc-title">On this page</div><ul>{side}</ul></div></aside>',
            f'<nav class="toc-row scroll" aria-label="On this page">{inline}</nav>')


def doc_page(page: Page, pages: dict[str, Page], order: list[Page]) -> str:
    toc_side, toc_row = toc_html(page)
    minutes = max(1, round(page.words / 220))
    level = ""
    if page.level in LEVEL_LABELS:
        level = f'<span class="level {page.level}">{LEVEL_LABELS[page.level]}</span>'
    demo = '\n<script src="assets/demos.js" defer></script>' if page.has_demo else ""
    return f"""{head_html(page)}
<body class="doc-page">
{header_html()}
<div class="layout">
{sidebar_html(page.slug, pages)}
<main id="main" class="main">
<article class="doc">
<div class="crumbs">{esc(page.part)}</div>
<h1>{esc(page.title)}</h1>
<p class="lead">{Renderer(page, pages).inline(page.description)}</p>
<div class="meta">{level}<span>{minutes} min read</span></div>
{toc_row}
<div class="prose">
{page.html}
</div>
{pager_html(page, order)}
</article>
</main>
{toc_side}
</div>
{footer_html()}
<div class="scrim" hidden></div>
<script src="assets/app.js" defer></script>{demo}
</body>
</html>
"""


def home_page(page: Page, pages: dict[str, Page]) -> str:
    body = page.html
    if "{{parts}}" in body:
        cards = []
        for part, slugs in NAV:
            links = "".join(f'<li><a href="{pages[s].url}">{esc(pages[s].nav_title)}</a></li>' for s in slugs)
            cards.append(f'<section class="part-card"><h3>{esc(part)}</h3><ul>{links}</ul></section>')
        grid = f'<div class="parts-grid">{"".join(cards)}</div>'
        body = body.replace("<p>{{parts}}</p>", grid).replace("{{parts}}", grid)
    hero_path = THEME / "hero.svg"
    hero = hero_path.read_text(encoding="utf-8") if hero_path.exists() else ""
    body = body.replace("<p>{{hero-art}}</p>", hero).replace("{{hero-art}}", hero)
    demo = '\n<script src="assets/demos.js" defer></script>' if page.has_demo else ""
    return f"""{head_html(page)}
<body class="home-page">
{header_html()}
{sidebar_html("index", pages)}
<main id="main" class="home">
{body}
</main>
{footer_html()}
<div class="scrim" hidden></div>
<script src="assets/app.js" defer></script>{demo}
</body>
</html>
"""


# ---------------------------------------------------------------------------
# Search index
# ---------------------------------------------------------------------------

def build_sections(page: Page) -> list[dict]:
    """Split the page HTML at h2/h3 headings into searchable sections."""
    src = page.html
    keywords_re = re.compile(r"\b[A-Z][a-z]+[A-Z][A-Za-z0-9]*\b|\b[A-Z][A-Za-z0-9]+\.[A-Z][A-Za-z0-9]+\b")
    pieces = re.split(r'(<h[23] id="[^"]+">.*?</h[23]>)', src, flags=re.S)
    sections: list[dict] = []
    current = {"h": "", "a": "", "t": "", "k": set()}

    def flush():
        text = current["t"]
        if current["h"] or text.strip():
            sections.append({
                "h": current["h"], "a": current["a"],
                "t": re.sub(r"\s+", " ", text).strip()[:1600],
                "k": " ".join(sorted(current["k"]))[:600],
            })

    for piece in pieces:
        m = re.match(r'<h[23] id="([^"]+)">(.*?)</h[23]>', piece, flags=re.S)
        if m:
            flush()
            heading = re.sub(r'<a class="anchor".*?</a>', "", m.group(2))
            current = {"h": strip_tags(heading).strip(), "a": m.group(1), "t": "", "k": set()}
            continue
        codes = re.findall(r"<pre[^>]*>(.*?)</pre>", piece, flags=re.S)
        for c in codes:
            current["k"].update(keywords_re.findall(strip_tags(c)))
        prose = re.sub(r'<div class="code">.*?</pre></div>', " ", piece, flags=re.S)
        prose = re.sub(r"<svg.*?</svg>", " ", prose, flags=re.S)
        current["t"] += " " + strip_tags(prose)
    flush()
    return sections


# ---------------------------------------------------------------------------
# Link checking
# ---------------------------------------------------------------------------

def check_links(outputs: dict[str, str], ids: dict[str, set[str]]) -> list[str]:
    errors = []
    for fname, text in outputs.items():
        for href in re.findall(r'href="([^"]+)"', text):
            if re.match(r"^(https?:|mailto:|data:)", href):
                continue
            target, _, anchor = href.partition("#")
            target = target or fname
            if target.startswith("assets/") or target.startswith("downloads/") or target.startswith("img/"):
                if not (OUT / target).exists():
                    errors.append(f"{fname}: missing file {href}")
                continue
            if target not in ids:
                errors.append(f"{fname}: broken link {href}")
                continue
            if anchor and anchor not in ids[target]:
                errors.append(f"{fname}: missing anchor {href}")
        for src in re.findall(r'src="([^"]+)"', text):
            if re.match(r"^(https?:|data:)", src):
                continue
            if not (OUT / src).exists():
                errors.append(f"{fname}: missing image/script {src}")
    return errors


# ---------------------------------------------------------------------------
# Downloads
# ---------------------------------------------------------------------------

def make_zip(src_dir: Path, zip_path: Path, prefix: str) -> None:
    skip_dirs = {"bin", "obj", ".vs", ".idea", "TestResults"}
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for path in sorted(src_dir.rglob("*")):
            rel = path.relative_to(src_dir)
            if any(part in skip_dirs for part in rel.parts):
                continue
            if not path.is_file():
                continue
            if path.suffix == ".cs":
                # The guide quotes parts of these files using "// [snippet:Name]" markers.
                # Players downloading the project don't need them.
                lines = path.read_text(encoding="utf-8").split("\n")
                kept = [l for l in lines if not SNIPPET_MARK.search(l)]
                z.writestr(f"{prefix}/{rel.as_posix()}", "\n".join(kept))
            else:
                z.write(path, f"{prefix}/{rel.as_posix()}")


SNIPPET_MARK = re.compile(r"^\s*//\s*\[/?snippet:[^\]]+\]\s*$")


# ---------------------------------------------------------------------------
# Main
# ---------------------------------------------------------------------------

def build() -> int:
    pages: dict[str, Page] = {}
    for path in sorted(CONTENT.glob("*.md")):
        p = load_page(path)
        pages[p.slug] = p

    order: list[Page] = []
    for part, slugs in NAV:
        for s in slugs:
            if s not in pages:
                raise SystemExit(f"NAV lists '{s}' but content/{s}.md does not exist")
            pages[s].part = part
            order.append(pages[s])
    if "index" not in pages:
        raise SystemExit("content/index.md is missing")

    # Render markdown
    for p in pages.values():
        r = Renderer(p, pages)
        p.html = r.render(p.body)
        p.words = len(strip_tags(p.html).split())

    # Output
    if OUT.exists():
        shutil.rmtree(OUT)
    if not (THEME / SOCIAL_CARD).is_file():
        raise SystemExit(f"theme/{SOCIAL_CARD} is missing: run python3 tools/social_card.py")
    (OUT / "assets").mkdir(parents=True)
    for item in THEME.iterdir():
        if item.name == "hero.svg":
            continue
        dest = OUT / "assets" / item.name
        if item.is_dir():
            shutil.copytree(item, dest)
        else:
            shutil.copy2(item, dest)
    img_src = CONTENT / "img"
    if img_src.exists():
        shutil.copytree(img_src, OUT / "img")
    (OUT / ".nojekyll").write_text("", encoding="utf-8")

    downloads = OUT / "downloads"
    downloads.mkdir()
    projects = ROOT / "projects"
    if projects.exists():
        for proj in sorted(projects.iterdir()):
            if proj.is_dir() and not proj.name.startswith("."):
                make_zip(proj, downloads / f"{proj.name}.zip", proj.name)

    outputs: dict[str, str] = {}
    ids: dict[str, set[str]] = {}
    for p in pages.values():
        html_text = home_page(p, pages) if p.template == "home" else doc_page(p, pages, order)
        outputs[p.url] = html_text
        ids[p.url] = set(re.findall(r'\sid="([^"]+)"', html_text))

    # 404 page
    nf = Page("404", {"title": "Page not found", "description": "That page does not exist."}, "")
    nf.part = ""
    nf.html = ('<p>Sorry, that page does not exist. It may have moved.</p>'
               '<p><a href="index.html">Go to the home page</a> or use the search box above.</p>')
    nf_html = doc_page(nf, pages, [nf])
    outputs["404.html"] = nf_html
    ids["404.html"] = set(re.findall(r'\sid="([^"]+)"', nf_html))

    for fname, text in outputs.items():
        (OUT / fname).write_text(text, encoding="utf-8")

    # Search index (loaded lazily by app.js)
    index = []
    for p in order + [pages["index"]]:
        index.append({"u": p.url, "p": p.title, "s": build_sections(p)})
    (OUT / "assets" / "search-index.js").write_text(
        "window.SEARCH_INDEX=" + json.dumps(index, ensure_ascii=False, separators=(",", ":")) + ";\n",
        encoding="utf-8")

    errors = check_links(outputs, ids)
    total_words = sum(p.words for p in pages.values())
    print(f"Built {len(outputs)} pages ({total_words:,} words) into {OUT.relative_to(ROOT)}/")
    if errors:
        print(f"\n{len(errors)} link problem(s):")
        for e in errors:
            print("  " + e)
        return 1
    return 0


def serve() -> None:
    import functools
    import http.server
    handler = functools.partial(http.server.SimpleHTTPRequestHandler, directory=str(OUT))
    with http.server.ThreadingHTTPServer(("127.0.0.1", 8000), handler) as httpd:
        print("Serving on http://localhost:8000 (Ctrl+C to stop)")
        httpd.serve_forever()


if __name__ == "__main__":
    code = build()
    if "--serve" in sys.argv and code == 0:
        serve()
    sys.exit(code)
