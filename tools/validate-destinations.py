#!/usr/bin/env python3
"""Fail-closed validation for StoryBuilder's cross-repository destination register."""

from __future__ import annotations

import json
import re
import sys
from pathlib import Path
from urllib.parse import urlsplit

REGISTER_SCHEMA = "storybuilder.destination-register.v1"
STATUSES = {"implemented", "partial", "planned", "unverified"}
REQUIRED_DESTINATION_FIELDS = {
    "id", "name", "owner", "narrativeRole", "canonicalRoute",
    "readiness", "evidence", "handoff",
}
SHA40 = re.compile(r"^[0-9a-f]{40}$")
SLUG = re.compile(r"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$")


def fail(message: str) -> None:
    raise SystemExit(f"FAIL: {message}")


def require_https(value: object, label: str) -> None:
    if not isinstance(value, str) or not value.strip():
        fail(f"{label} must be a non-empty HTTPS URL")
    parsed = urlsplit(value)
    if parsed.scheme != "https" or not parsed.netloc:
        fail(f"{label} must be an absolute HTTPS URL: {value}")


def main() -> int:
    path = Path(sys.argv[1] if len(sys.argv) > 1 else "site/destinations.json")
    try:
        data = json.loads(path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as error:
        fail(f"cannot read valid JSON from {path}: {error}")

    if not isinstance(data, dict):
        fail("register root must be an object")
    if data.get("schema") != REGISTER_SCHEMA:
        fail(f"schema must be {REGISTER_SCHEMA}")
    if data.get("repository") != "TrentBest/StoryBuilder":
        fail("repository must identify TrentBest/StoryBuilder")
    if not isinstance(data.get("checkedRevision"), str) or not SHA40.fullmatch(data["checkedRevision"]):
        fail("checkedRevision must be a full 40-character lowercase Git commit SHA")

    authority = data.get("authority")
    if not isinstance(authority, dict):
        fail("authority must be an object")
    if authority.get("charter") != "docs/ECOSYSTEM_NARRATIVE_CHARTER.md":
        fail("authority.charter must point to the canonical narrative charter")
    vocabulary = authority.get("statusVocabulary")
    if (
        not isinstance(vocabulary, list)
        or any(not isinstance(item, str) for item in vocabulary)
        or set(vocabulary) != STATUSES
    ):
        fail("authority.statusVocabulary must contain exactly the four supported readiness states")

    destinations = data.get("destinations")
    if not isinstance(destinations, list) or not destinations:
        fail("destinations must be a non-empty array")

    ids: set[str] = set()
    for index, destination in enumerate(destinations):
        label = f"destinations[{index}]"
        if not isinstance(destination, dict):
            fail(f"{label} must be an object")
        missing = REQUIRED_DESTINATION_FIELDS - destination.keys()
        if missing:
            fail(f"{label} is missing required fields: {', '.join(sorted(missing))}")

        identifier = destination["id"]
        if not isinstance(identifier, str) or not identifier.strip():
            fail(f"{label}.id must be a non-empty string")
        if identifier in ids:
            fail(f"duplicate destination id: {identifier}")
        ids.add(identifier)

        for field in ("name", "narrativeRole", "handoff"):
            if not isinstance(destination[field], str) or not destination[field].strip():
                fail(f"{label}.{field} must be a non-empty string")
        if not isinstance(destination["owner"], str) or not SLUG.fullmatch(destination["owner"]):
            fail(f"{label}.owner must be an owner/repository slug")
        if not isinstance(destination["readiness"], str) or destination["readiness"] not in STATUSES:
            fail(f"{label}.readiness is not a supported status")

        route = destination["canonicalRoute"]
        if route is not None:
            require_https(route, f"{label}.canonicalRoute")

        for field in ("relatedRoutes", "evidence"):
            values = destination.get(field, [])
            if not isinstance(values, list):
                fail(f"{label}.{field} must be an array")
            for item_index, value in enumerate(values):
                require_https(value, f"{label}.{field}[{item_index}]")
            if len(values) != len(set(values)):
                fail(f"{label}.{field} contains duplicate URLs")

        limitations = destination.get("limitations", [])
        if not isinstance(limitations, list) or any(
            not isinstance(item, str) or not item.strip() for item in limitations
        ):
            fail(f"{label}.limitations must be an array of non-empty strings")

    print(f"PASS: {len(destinations)} destination records; unique IDs, supported readiness states, and HTTPS references validated.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
