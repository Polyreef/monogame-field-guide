#!/usr/bin/env python3
"""Keep snippet lines short enough to read without scrolling on the site.

    python3 tools/tidy_snippets.py            # list lines that are too long
    python3 tools/tidy_snippets.py --fix      # move long trailing comments up, wrap long calls

Only lines inside [snippet:...] regions are checked, measured after the region's
indentation is removed (as the site shows them). Review --fix results by eye and
re-run tools/verify.py afterwards.
"""
import pathlib
import re
import sys
import textwrap

ROOT = pathlib.Path(__file__).resolve().parent.parent
LIMIT = 88


def regions(lines):
    """Yields (start, end, indent) for each snippet region body."""
    i = 0
    while i < len(lines):
        if "[snippet:" in lines[i] and "[/snippet" not in lines[i]:
            j = i + 1
            while j < len(lines) and "[/snippet:" not in lines[j]:
                j += 1
            body = lines[i + 1:j]
            indent = min((len(l) - len(l.lstrip()) for l in body if l.strip()), default=0)
            yield i + 1, j, indent
            i = j
        i += 1


def trailing_comment(line):
    for m in re.finditer(r"(?<!/)//(?!/)", line):
        before = line[:m.start()]
        if before.count('"') % 2 == 0 and before.strip():
            return m.start()
    return -1


def split_point(ded):
    if " => " in ded and ded.index(" => ") < 80:
        return ded.index(" => "), "=>"
    best, depth, in_string = -1, 0, False
    for i, ch in enumerate(ded[:84]):
        if ch == '"':
            in_string = not in_string
        if in_string:
            continue
        if ch in "([{":
            depth += 1
        elif ch in ")]}":
            depth -= 1
        elif ch == "," and depth >= 1 and ded[i + 1:i + 2] == " ":
            best = i
    return (best + 1, ",") if best > 20 else (None, None)


def tidy(path, fix):
    lines = path.read_text().split("\n")
    out, problems, last = [], [], 0
    for start, end, indent in regions(lines):
        out.extend(lines[last:start])
        for n in range(start, end):
            line = lines[n]
            ded = line[indent:] if line.strip() else line
            if len(ded) <= LIMIT:
                out.append(line)
                continue
            problems.append((n + 1, len(ded), line.strip()))
            if not fix:
                out.append(line)
                continue
            lead = line[:len(line) - len(line.lstrip())]
            s = line.strip()
            if s.startswith("/// <summary>") and s.endswith("</summary>"):
                # A one-line XML doc comment: spread it over several lines.
                text = s[len("/// <summary>"):-len("</summary>")].strip()
                out.append(lead + "/// <summary>")
                width = LIMIT - (len(lead) - indent) - 4
                out.extend(lead + "/// " + chunk for chunk in textwrap.wrap(text, width))
                out.append(lead + "/// </summary>")
                continue
            pos = trailing_comment(line)
            if pos > 0:
                out.append(lead + line[pos:].strip())
                out.append(line[:pos].rstrip())
                continue
            s = line.strip()
            if not s.startswith(("//", ".")):
                cut, kind = split_point(ded)
                if cut:
                    if kind == "=>":
                        out.append(line[:indent] + ded[:cut].rstrip() + " =>")
                        out.append(lead + "    " + ded[cut + 3:].strip())
                    else:
                        out.append(line[:indent] + ded[:cut].rstrip())
                        out.append(lead + "    " + ded[cut:].strip())
                    continue
            out.append(line)
        last = end
    out.extend(lines[last:])
    if fix:
        path.write_text("\n".join(out))
    return problems


def main():
    fix = "--fix" in sys.argv
    names = [a for a in sys.argv[1:] if not a.startswith("--")]
    # Each name is a folder under snippets/, or a path relative to the repository root.
    folders = [(ROOT / n) if (ROOT / n).exists() and "/" in n else ROOT / "snippets" / n
               for n in names] or [ROOT / "snippets"]
    total = 0
    for folder in folders:
        for path in sorted(folder.rglob("*.cs")):
            for n, length, text in tidy(path, fix):
                total += 1
                print(f"{path.relative_to(ROOT)}:{n}: {length} chars: {text[:90]}")
    print(f"{total} long line(s){' (fixed where possible)' if fix else ''}")


if __name__ == "__main__":
    main()
