#!/usr/bin/env python3
"""Fail-closed structural checks for every StoryBuilder static HTML page."""

from __future__ import annotations

import re
import sys
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import unquote, urlsplit


class SiteAudit(HTMLParser):
    def __init__(self) -> None:
        super().__init__(convert_charrefs=True)
        self.ids: list[str] = []
        self.fragments: list[str] = []
        self.local_paths: list[str] = []
        self.errors: list[str] = []
        self.h1_count = 0
        self.jazz_hands_badge_count = 0
        self.jazz_hands_style_count = 0
        self.main_count = 0
        self.html_lang = False
        self.anchor_stack: list[dict[str, object]] = []

    def handle_starttag(self, tag: str, attrs: list[tuple[str, str | None]]) -> None:
        values = dict(attrs)
        element_id = values.get("id")
        if element_id == "singularity-jazz-hands":
            self.jazz_hands_badge_count += 1
            if tag != "a":
                self.errors.append("Jazz Hands marker must be an anchor")
            if "storybuilder" not in (values.get("aria-label") or "").lower():
                self.errors.append("Jazz Hands anchor must have an accessible StoryBuilder label")
            if values.get("href") != "https://trentbest.github.io/StoryBuilder/":
                self.errors.append("Jazz Hands anchor must link to the canonical StoryBuilder experience")
        elif element_id == "singularity-jazz-hands-style":
            self.jazz_hands_style_count += 1
            if tag != "style":
                self.errors.append("Jazz Hands style marker must identify a style element")

        if element_id:
            if element_id in self.ids:
                self.errors.append(f"duplicate id: {element_id}")
            self.ids.append(element_id)

        if tag == "html":
            self.html_lang = bool(values.get("lang"))
        elif tag == "h1":
            self.h1_count += 1
        elif tag == "main":
            self.main_count += 1
        elif tag == "img" and values.get("alt") is None:
            self.errors.append("image is missing alt text")
        elif tag == "a":
            self.anchor_stack.append({
                "href": values.get("href", ""),
                "label": values.get("aria-label") or values.get("title") or "",
                "text": "",
            })
            href = values.get("href") or ""
            parsed = urlsplit(href)
            if parsed.scheme and parsed.scheme not in ("https", "mailto"):
                self.errors.append(f"unsupported link scheme: {href}")
            elif href.startswith("#"):
                self.fragments.append(unquote(href[1:]))
            elif not parsed.scheme and not parsed.netloc:
                path = unquote(parsed.path)
                if path:
                    self.local_paths.append(path)
            if values.get("target") == "_blank":
                rel = (values.get("rel") or "").lower().split()
                if "noopener" not in rel or "noreferrer" not in rel:
                    self.errors.append(
                        f"target=_blank link must set rel=noopener noreferrer: {href}"
                    )

    def handle_data(self, data: str) -> None:
        for anchor in self.anchor_stack:
            anchor["text"] = str(anchor["text"]) + data

    def handle_endtag(self, tag: str) -> None:
        if tag == "a" and self.anchor_stack:
            anchor = self.anchor_stack.pop()
            if not str(anchor["label"]).strip() and not str(anchor["text"]).strip():
                self.errors.append(f"link has no accessible name: {anchor['href']}")


def audit_page(root: Path, page: Path) -> tuple[list[str], tuple[int, int, int]]:
    audit = SiteAudit()
    relative_page = page.relative_to(root).as_posix()
    audit.feed(page.read_text(encoding="utf-8"))
    audit.close()

    if audit.jazz_hands_badge_count != 1:
        audit.errors.append(
            f"expected exactly one Jazz Hands signature, found {audit.jazz_hands_badge_count}"
        )
    if audit.jazz_hands_style_count != 1:
        audit.errors.append(
            f"expected exactly one Jazz Hands style block, found {audit.jazz_hands_style_count}"
        )
    content = page.read_text(encoding="utf-8")
    if relative_page == "journey.html":
        scene_count = len(re.findall(r'<section\b[^>]*\bclass="[^"]*\bscene\b', content))
        dot_count = len(re.findall(r'<button\b[^>]*\bclass="[^"]*\bdot\b', content))
        count_match = re.search(r'<span class="count" id="count">\s*\d+\s*/\s*(\d+)\s*</span>', content)
        fill_match = re.search(r'\.fill\{[^}]*\bwidth:([0-9.]+)%', content)
        if scene_count == 0:
            audit.errors.append("journey must contain at least one authored scene")
        if dot_count != scene_count:
            audit.errors.append(
                f"journey must have one scene-navigation control per scene ({dot_count} controls for {scene_count} scenes)"
            )
        if count_match is None or int(count_match.group(1)) != scene_count:
            audit.errors.append("journey's initial progress label must match its authored scene count")
        if fill_match is None or abs(float(fill_match.group(1)) - (100.0 / scene_count if scene_count else 0.0)) > 0.01:
            audit.errors.append("journey's initial progress fill must represent exactly its first scene")
    if relative_page == "index.html":
        chapter_numbers = [
            int(value)
            for value in re.findall(r'<div class="number">\s*(\d+)\s*/', content)
        ]
        if chapter_numbers != list(range(1, len(chapter_numbers) + 1)):
            audit.errors.append(
                "Archive chapter numbers must be unique and sequential from 01"
            )

    if "JAZZ HANDS" not in content or "👐" not in content:
        audit.errors.append("Jazz Hands signature must visibly include its mark and label")
    if "@media(prefers-reduced-motion:reduce)" not in content:
        audit.errors.append("Jazz Hands signature must respect prefers-reduced-motion")

    if not audit.html_lang:
        audit.errors.append("html element must declare a language")
    if audit.h1_count != 1:
        audit.errors.append(f"expected exactly one h1, found {audit.h1_count}")
    if audit.main_count != 1:
        audit.errors.append(f"expected exactly one main landmark, found {audit.main_count}")

    known_ids = set(audit.ids)
    for fragment in audit.fragments:
        if fragment not in known_ids:
            audit.errors.append(f"fragment target does not exist: #{fragment}")

    for relative in audit.local_paths:
        candidate = (page.parent / relative).resolve()
        if root not in candidate.parents and candidate != root:
            audit.errors.append(f"local link escapes the site root: {relative}")
        elif not candidate.is_file():
            audit.errors.append(f"local link target does not exist: {relative}")

    return [f"{relative_page}: {error}" for error in audit.errors], (
        len(audit.ids), len(audit.fragments), len(audit.local_paths)
    )


def main() -> int:
    root = Path(sys.argv[1] if len(sys.argv) > 1 else "_site").resolve()
    entry = root / "index.html"
    if not entry.is_file():
        print(f"FAIL: missing entry point: {entry}", file=sys.stderr)
        return 1

    pages = sorted(root.rglob("*.html"))
    totals = [0, 0, 0]
    errors: list[str] = []
    for page in pages:
        page_errors, counts = audit_page(root, page)
        errors.extend(page_errors)
        totals = [total + count for total, count in zip(totals, counts)]

    if errors:
        for error in errors:
            print(f"FAIL: {error}", file=sys.stderr)
        return 1

    print(
        f"PASS: {len(pages)} StoryBuilder HTML pages validated "
        f"({totals[0]} unique IDs, {totals[1]} fragments, "
        f"{totals[2]} local file links)."
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
