#!/usr/bin/env python3
"""Draw the picture that link previews show (Discord, Mastodon, Slack and so on).

    python3 tools/social_card.py

Lays out the home page's hero at 1200 x 630 pixels with the theme's stylesheet, fonts
and pixel art, takes a screenshot with headless Firefox, and saves it as
theme/social-card.png. build.py copies it into site/assets/ and points the pages'
og:image tag at it. Run this again after changing the hero, the theme or
MONOGAME_VERSION in build.py. Needs Firefox; Pillow, if installed, makes the file smaller.
"""
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(ROOT))
import build  # noqa: E402  (for SITE_NAME, MONOGAME_VERSION and LOGO_SVG)

WIDTH, HEIGHT = 1200, 630
OUT = ROOT / "theme" / "social-card.png"

PAGE = """<!DOCTYPE html>
<html lang="en" data-theme="light">
<head>
<meta charset="utf-8">
<link rel="stylesheet" href="style.css">
<style>
  html, body { margin: 0; width: @W@px; height: @H@px; overflow: hidden; }
  *, *::before, *::after { animation: none !important; transition: none !important; }
  .hero.card { width: @W@px; height: @H@px; min-height: 0; }
  .card .hero-copy { margin: 0; max-width: none; padding: 44px 64px 0; }
  .card-brand { display: flex; align-items: center; gap: 14px; margin: 0 0 30px;
                font: 700 30px/1 var(--display); letter-spacing: -0.01em; }
  .card-brand .logo { width: 44px; height: 44px; }
  .card-brand .ver { font: 600 17px/1 var(--sans); padding: 7px 13px; margin-left: 4px; }
  .card h1 { font-size: 80px; max-width: none; margin: 0 0 16px; }
  .card .hero-sub { font-size: 27px; max-width: none; margin: 0; }
  .card .hero-sky { top: 92px; right: 84px; width: 168px; }
  .card .hero-art { position: absolute; left: 0; right: 0; bottom: 0; margin: 0; }
  .card .hero-art svg { height: 292px; }
  .card .drift > g:first-child { transform: translateY(40px); }  /* the first cloud, clear of the top edge */
</style>
</head>
<body>
<section class="hero card">
  <div class="hero-copy">
    <div class="card-brand">@LOGO@<span>@NAME@</span><span class="ver">MonoGame @VERSION@</span></div>
    <h1>Make games with<br>MonoGame and C#</h1>
    <p class="hero-sub">A free guide from an empty folder to a finished, published game.</p>
  </div>
  @HERO@
</section>
</body>
</html>
"""


def main() -> int:
    firefox = shutil.which("firefox")
    if not firefox:
        raise SystemExit("social_card.py needs Firefox, for its headless screenshots.")
    page = (PAGE.replace("@W@", str(WIDTH)).replace("@H@", str(HEIGHT))
            .replace("@LOGO@", build.LOGO_SVG).replace("@NAME@", build.SITE_NAME)
            .replace("@VERSION@", build.MONOGAME_VERSION)
            .replace("@HERO@", (ROOT / "theme" / "hero.svg").read_text(encoding="utf-8")))
    with tempfile.TemporaryDirectory() as tmp:
        tmp = Path(tmp)
        shutil.copy(ROOT / "theme" / "style.css", tmp / "style.css")
        shutil.copytree(ROOT / "theme" / "fonts", tmp / "fonts")
        (tmp / "card.html").write_text(page, encoding="utf-8")
        (tmp / "profile").mkdir()     # a new profile, so a running Firefox isn't disturbed
        shot = tmp / "card.png"
        subprocess.run([firefox, "--headless", "--no-remote", "--profile", str(tmp / "profile"),
                        f"--window-size={WIDTH},{HEIGHT}", "--screenshot", str(shot),
                        (tmp / "card.html").as_uri()],
                       check=True, capture_output=True, timeout=120)
        try:
            from PIL import Image
            with Image.open(shot) as im:
                if im.size != (WIDTH, HEIGHT):
                    raise SystemExit(f"Firefox made a {im.size[0]} x {im.size[1]} picture.")
                im.convert("RGB").save(OUT, optimize=True)
        except ImportError:
            shutil.copy(shot, OUT)
    print(f"Wrote {OUT.relative_to(ROOT)} ({OUT.stat().st_size // 1024} KB)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
