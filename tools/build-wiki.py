# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
"""Writes the repository wiki from its sources in wiki/.

Each place has its own job (docs/adr/0008-documentation-site.md): the README says what the project is, how to install
it and how to start in a minute; the wiki holds learning paths, tutorials, recipes, the FAQ and troubleshooting; the
documentation site is the complete guide and reference. They link to each other rather than repeat each other.

The wiki's pages are written in wiki/ and reviewed in pull requests like the rest. This script copies them into a clone
of the wiki repository and on the way:

- strips the licence comment at the top of each page;
- writes each compiled C# region inline, from an include such as [!code-csharp[](../samples/X.cs#region)];
- points each link to a repository path (../docs/x.md) at its page on the documentation site, and fails if the path
  does not exist; a link to another wiki page (Recipes-PowerShell) must name a page in wiki/.

.github/workflows/wiki.yml runs it on every push to main that changes wiki/ or the samples; docs.yml runs it as a
check on every pull request.

Usage: python3 -I tools/build-wiki.py <output-folder> [--site-url URL]
"""

from __future__ import annotations

import argparse
import posixpath
import re
import sys
import textwrap
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SOURCE = ROOT / "wiki"
REPOSITORY = "https://github.com/schroeder247/community-netbrain"
DEFAULT_SITE = "https://schroeder247.github.io/community-netbrain/"

# Repository files that are read on GitHub rather than on the site.
ON_GITHUB = {"SECURITY.md", "LICENSE", "CODE_OF_CONDUCT.md"}

LICENSE_COMMENT = re.compile(r"\A<!--.*?-->\n", re.S)
CODE_INCLUDE = re.compile(r"^\[!code-csharp\[\]\((?P<path>[^)#]+)#(?P<region>[^)]+)\)\]$", re.M)
LINK = re.compile(r"(?<!!)\[(?P<text>[^\]]+)\]\((?P<href>[^)\s]+)\)")
FENCE = re.compile(r"^```.*?^```", re.M | re.S)


def region(path: Path, name: str) -> str:
    match = re.search(r"^[ \t]*#region " + re.escape(name) + r"[ \t]*\n(?P<code>.*?)^[ \t]*#endregion",
                      path.read_text(encoding="utf-8"), re.M | re.S)
    if not match:
        raise LookupError(f"{path.relative_to(ROOT)} has no region {name}")
    return textwrap.dedent(match["code"]).rstrip()


def target(href: str, site: str, pages: set[str]) -> str:
    """The address a link in a wiki source points to on GitHub: a wiki page, a site page or a repository file."""
    if "://" in href or href.startswith(("#", "mailto:")):
        return href
    path, _, anchor = href.partition("#")
    anchor = "#" + anchor if anchor else ""
    if not path.startswith("../"):
        if path not in pages:
            raise LookupError(f"no wiki page {path}")
        return path + anchor
    repository_path = posixpath.normpath(path[3:])
    if not (ROOT / repository_path).exists():
        raise LookupError(f"no file {repository_path}")
    if repository_path == "README.md":
        return REPOSITORY + "#readme"
    if repository_path in ON_GITHUB:
        return f"{REPOSITORY}/blob/main/{repository_path}{anchor}"
    if repository_path == "index.md":
        return site
    return site + re.sub(r"\.md$", ".html", repository_path) + anchor


def render(page: Path, site: str, pages: set[str]) -> str:
    text = LICENSE_COMMENT.sub("", page.read_text(encoding="utf-8"), count=1)
    text = CODE_INCLUDE.sub(lambda m: "```csharp\n" + region(SOURCE / m["path"], m["region"]) + "\n```", text)

    # Links are rewritten outside code fences only.
    parts: list[str] = []
    last = 0
    for fence in FENCE.finditer(text):
        parts.append(LINK.sub(lambda m: f"[{m['text']}]({target(m['href'], site, pages)})", text[last:fence.start()]))
        parts.append(fence[0])
        last = fence.end()
    parts.append(LINK.sub(lambda m: f"[{m['text']}]({target(m['href'], site, pages)})", text[last:]))
    return "".join(parts).strip() + "\n"


def build(output: Path, site: str) -> list[str]:
    sources = sorted(SOURCE.glob("*.md"))
    pages = {p.stem for p in sources}
    problems: list[str] = []
    rendered: dict[str, str] = {}
    for page in sources:
        try:
            rendered[page.name] = render(page, site, pages)
        except LookupError as error:
            problems.append(f"wiki/{page.name}: {error}")
    if not problems:
        output.mkdir(parents=True, exist_ok=True)
        for name, text in rendered.items():
            (output / name).write_text(text, encoding="utf-8")
    return problems


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("output", type=Path, help="the folder to write into: a clone of the wiki repository")
    parser.add_argument("--site-url", default=DEFAULT_SITE, help="the documentation site, ending with a slash")
    arguments = parser.parse_args()
    site = arguments.site_url if arguments.site_url.endswith("/") else arguments.site_url + "/"
    problems = build(arguments.output, site)
    for problem in problems:
        print(problem, file=sys.stderr)
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
