#!/usr/bin/env python3
"""Extract one version section from CHANGELOG.md for a tag."""

import re
import sys
from pathlib import Path


def main() -> int:
    if len(sys.argv) != 2:
        print("usage: extract-changelog.py v1.0.6", file=sys.stderr)
        return 2

    tag = sys.argv[1]
    version = tag[1:] if tag.startswith("v") else tag
    text = Path("CHANGELOG.md").read_text(encoding="utf-8")
    pattern = re.compile(
        rf"^###\s+v?{re.escape(version)}\b[^\n]*\n(.*?)(?=^###\s+v|\Z)",
        re.MULTILINE | re.DOTALL,
    )
    match = pattern.search(text)
    if not match:
        print(f"CHANGELOG section not found: {version}", file=sys.stderr)
        return 1

    body = match.group(1).strip()
    body = re.sub(r"\n\[[^\]]+\]:\s*\S+", "", body).strip()
    if not body:
        print(f"CHANGELOG section is empty: {version}", file=sys.stderr)
        return 1

    sys.stdout.buffer.write((body + "\n").encode("utf-8"))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
