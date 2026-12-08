#!/usr/bin/env python3
"""Stamp the shared Jazz Hands signature onto every static HTML page."""

from __future__ import annotations

import re
import sys
from pathlib import Path

STYLE_ID = "singularity-jazz-hands-style"
BADGE_ID = "singularity-jazz-hands"
STYLE = """<style id="singularity-jazz-hands-style">
#singularity-jazz-hands{position:fixed;left:12px;bottom:12px;z-index:1000;display:flex;align-items:center;gap:8px;padding:7px 11px;border:1px solid #f4cf78;border-radius:999px;background:rgba(10,14,25,.94);color:#ffe6a3;text-decoration:none;box-shadow:0 0 22px #f4cf7833;font:800 10px/1.2 ui-monospace,Consolas,monospace;letter-spacing:.14em}
#singularity-jazz-hands .hands{display:inline-block;font:normal 22px/1 system-ui,sans-serif;transform-origin:50% 70%;animation:singularity-jazz 1.8s ease-in-out infinite}
@keyframes singularity-jazz{0%,100%{transform:rotate(-9deg) scale(1)}50%{transform:rotate(9deg) scale(1.12)}}
@media(prefers-reduced-motion:reduce){#singularity-jazz-hands .hands{animation:none}}
@media(max-width:520px){#singularity-jazz-hands{left:7px;bottom:7px}}
</style>"""
BADGE = """<a id="singularity-jazz-hands" href="https://trentbest.github.io/StoryBuilder/" aria-label="Return to the StoryBuilder experience and explore connected Workshop destinations"><span class="hands" aria-hidden="true">👐</span><span>JAZZ HANDS</span></a>"""


def stamp(page: Path) -> bool:
    document = page.read_text(encoding="utf-8")
    style_count = document.count(f'id="{STYLE_ID}"')
    badge_count = document.count(f'id="{BADGE_ID}"')

    if bool(style_count) != bool(badge_count):
        raise ValueError(f"{page}: partial Jazz Hands signature; refusing to overwrite")
    if style_count:
        if style_count != 1 or badge_count != 1:
            raise ValueError(f"{page}: duplicate Jazz Hands signature markers")
        return False

    if not re.search(r"</head\\s*>", document, flags=re.IGNORECASE):
        raise ValueError(f"{page}: missing closing head element")
    if not re.search(r"</body\\s*>", document, flags=re.IGNORECASE):
        raise ValueError(f"{page}: missing closing body element")

    document = re.sub(
        r"</head\\s*>",
        STYLE + chr(10) + "</head>",
        document,
        count=1,
        flags=re.IGNORECASE,
    )
    document = re.sub(
        r"</body\\s*>",
        BADGE + chr(10) + "</body>",
        document,
        count=1,
        flags=re.IGNORECASE,
    )
    page.write_text(document, encoding="utf-8")
    return True


def main() -> int:
    root = Path(sys.argv[1] if len(sys.argv) > 1 else "_site").resolve()
    if not root.is_dir():
        print(f"FAIL: site directory does not exist: {root}", file=sys.stderr)
        return 1

    pages = sorted(root.rglob("*.html"))
    if not pages:
        print(f"FAIL: no HTML pages found under {root}", file=sys.stderr)
        return 1

    try:
        stamped = sum(stamp(page) for page in pages)
    except (OSError, UnicodeError, ValueError) as error:
        print(f"FAIL: {error}", file=sys.stderr)
        return 1

    print(f"PASS: Jazz Hands signature present on all {len(pages)} HTML pages ({stamped} stamped).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
