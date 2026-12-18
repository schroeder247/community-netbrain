# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
"""Writes the repository wiki from the documentation site's sources.

The documentation lives in docs/ and is published as one site (docs/adr/0008-documentation-site.md). The wiki holds
no documentation of its own that could drift from it:

- Home, _Sidebar and _Footer are generated from toc.yml: a map whose every link opens the page on the site.
- Install, Quickstart-PowerShell, Quickstart-dotnet and Troubleshooting are the pages of docs/start, copied with their
  compiled C# regions written inline and their links pointed at the site, so a reader can start from the wiki alone.

.github/workflows/wiki.yml runs this on every push to main that changes toc.yml, docs/ or the samples.

Usage: python3 -I tools/build-wiki.py <wiki-clone> [--site-url URL]
"""

from __future__ import annotations

import argparse
import posixpath
import re
import sys
import textwrap
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
REPOSITORY = "https://github.com/schroeder247/community-netbrain"
DEFAULT_SITE = "https://schroeder247.github.io/community-netbrain/"

# docs/start pages copied into the wiki, by source file and wiki page name.
COPIED = {
    "docs/start/install.md": "Install",
    "docs/start/quickstart-powershell.md": "Quickstart-PowerShell",
    "docs/start/quickstart-dotnet.md": "Quickstart-dotnet",
    "docs/start/troubleshooting.md": "Troubleshooting",
}

TITLES = {
    "Install": "Install",
    "Quickstart-PowerShell": "Quickstart: PowerShell",
    "Quickstart-dotnet": "Quickstart: .NET",
    "Troubleshooting": "Troubleshooting",
}

LICENSE_COMMENT = re.compile(r"\A(?:---\n.*?\n---\n)?<!--.*?-->\n", re.S)
CODE_INCLUDE = re.compile(r"^\[!code-csharp\[\]\((?P<path>[^)#]+)#(?P<region>[^)]+)\)\]$", re.M)
LINK = re.compile(r"(?<!!)\[(?P<text>[^\]]+)\]\((?P<href>[^)\s]+)\)")


def read_toc(path: str) -> list[dict]:
    """Reads a docfx toc.yml of the shapes this repository uses: "- name:", "href:" and "items:", by indentation."""
    entries: list[tuple[int, dict]] = []
    for line in (ROOT / path).read_text(encoding="utf-8").splitlines():
        if not line.strip() or line.lstrip().startswith("#"):
            continue
        name = re.match(r"^(?P<indent> *)- name: (?P<value>.+)$", line)
        if name:
            entries.append((len(name["indent"]), {"name": name["value"].strip().strip('"'), "href": None, "items": []}))
            continue
        href = re.match(r"^ *href: (?P<value>.+)$", line)
        if href:
            entries[-1][1]["href"] = href["value"].strip()
    root: list[dict] = []
    stack: list[tuple[int, list[dict]]] = [(-1, root)]
    for indent, entry in entries:
        while stack[-1][0] >= indent:
            stack.pop()
        stack[-1][1].append(entry)
        stack.append((indent, entry["items"]))
    base = posixpath.dirname(path)
    for entry in _walk(root):
        href = entry["href"]
        if href and "://" not in href:
            href = posixpath.normpath(posixpath.join(base, href)) + ("/" if href.endswith("/") else "")
            entry["href"] = href
            if href.endswith("toc.yml"):
                entry["items"] = read_toc(href)
                entry["href"] = None
    return root


def _walk(entries: list[dict]):
    for entry in entries:
        yield entry
        yield from _walk(entry["items"])


def site_link(site: str, href: str) -> str:
    """The site address of a repository path: a .md page becomes .html, a folder its index.html."""
    if "://" in href:
        return href
    path, _, anchor = href.partition("#")
    if path.endswith("/"):
        path += "index.html"
    elif path.endswith(".md"):
        path = path[:-3] + ".html"
    return site + path + ("#" + anchor if anchor else "")


def first_page(entry: dict) -> str | None:
    if entry["href"]:
        return entry["href"]
    for item in entry["items"]:
        found = first_page(item)
        if found:
            return found
    return None


def region(path: Path, name: str) -> str:
    text = path.read_text(encoding="utf-8")
    match = re.search(r"^[ \t]*#region " + re.escape(name) + r"[ \t]*\n(?P<code>.*?)^[ \t]*#endregion", text, re.M | re.S)
    if not match:
        raise SystemExit(f"{path}: no region {name}")
    return textwrap.dedent(match["code"]).rstrip()


def copy_page(source: str, site: str) -> str:
    folder = posixpath.dirname(source)
    text = LICENSE_COMMENT.sub("", (ROOT / source).read_text(encoding="utf-8"), count=1)

    def include(match: re.Match) -> str:
        path = ROOT / posixpath.normpath(posixpath.join(folder, match["path"]))
        return "```csharp\n" + region(path, match["region"]) + "\n```"

    text = CODE_INCLUDE.sub(include, text)

    def link(match: re.Match) -> str:
        href = match["href"]
        if "://" in href or href.startswith("#") or href.startswith("mailto:"):
            return match[0]
        path, _, anchor = href.partition("#")
        target = posixpath.normpath(posixpath.join(folder, path))
        if target in COPIED:
            return f"[{match['text']}]({COPIED[target]}{'#' + anchor if anchor else ''})"
        if target in ("SECURITY.md", "LICENSE", "CONTRIBUTING.md", "CODE_OF_CONDUCT.md"):
            return f"[{match['text']}]({REPOSITORY}/blob/main/{target}{'#' + anchor if anchor else ''})"
        return f"[{match['text']}]({site_link(site, target + ('#' + anchor if anchor else ''))})"

    text = LINK.sub(link, text)
    edit = f"{REPOSITORY}/blob/main/{source}"
    return text.rstrip() + f"\n\n---\n\n*This page is [{source}]({edit}) from the repository, also on the [documentation site]({site_link(site, source)}).*\n"


def build(output: Path, site: str) -> None:
    toc = read_toc("toc.yml")
    output.mkdir(parents=True, exist_ok=True)

    home = [
        "# Community NetBrain",
        "",
        "A .NET SDK and a PowerShell module for the NetBrain REST API, from NetBrain 7.1 to R13. One client works with every",
        "release: it asks the server which release it runs and sends each call in that release's form.",
        "",
        f"The full documentation is the **[documentation site]({site})**. This wiki is its map, plus the pages you need",
        "to get going. Every page here is generated from the repository, so it always matches the site. To change one,",
        f"edit it under [docs/]({REPOSITORY}/tree/main/docs) and open a pull request.",
        "",
        "## Start here",
        "",
        "| If you want to | Read |",
        "|---|---|",
        "| Build and install the module or the SDK | [Install](Install) |",
        "| Script NetBrain in PowerShell, in five minutes | [Quickstart: PowerShell](Quickstart-PowerShell) |",
        "| Write C# against NetBrain, in five minutes | [Quickstart: .NET](Quickstart-dotnet) |",
        "| Fix something that does not work | [Troubleshooting](Troubleshooting) |",
        f"| Learn step by step, from a first connection to production | [PowerShell path]({site_link(site, 'docs/learn/powershell/index.md')}) · [.NET path]({site_link(site, 'docs/learn/dotnet/index.md')}) |",
        f"| Ask a question or report a bug | [Issues]({REPOSITORY}/issues) |",
        "",
    ]
    for section in toc:
        if not section["items"] or section["name"] == "Get started":
            continue
        home += [f"## {section['name']}", ""]
        for item in section["items"]:
            page = first_page(item)
            if page:
                home.append(f"- [{item['name']}]({site_link(site, page)})")
            # A long list, such as every cmdlet, stays on the site: the wiki links its overview.
            for child in item["items"] if len(item["items"]) <= 12 else []:
                if child["href"]:
                    home.append(f"  - [{child['name']}]({site_link(site, child['href'])})")
        home.append("")
    home += [
        "---",
        "",
        "This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain is a",
        "trademark of NetBrain Technologies, Inc. Provided as is, without warranty of any kind: see the",
        f"[licence, trademarks and warranty]({site_link(site, 'docs/LEGAL.md')}).",
    ]

    sidebar = [f"**[Documentation site]({site})**", "", "**Get started**", ""]
    sidebar += [f"- [{TITLES[name]}]({name})" for name in COPIED.values()]
    sidebar.append("")
    for section in toc:
        if section["name"] in ("Home", "Get started"):
            continue
        if not section["items"]:
            sidebar.append(f"- [{section['name']}]({site_link(site, section['href'])})")
            continue
        sidebar += [f"**{section['name']}**", ""]
        for item in section["items"]:
            page = first_page(item)
            if page:
                sidebar.append(f"- [{item['name']}]({site_link(site, page)})")
        sidebar.append("")

    footer = (
        f"Generated from [toc.yml]({REPOSITORY}/blob/main/toc.yml) and [docs/start]({REPOSITORY}/tree/main/docs/start) "
        "by tools/build-wiki.py. Edits made here are replaced on the next push to main."
    )

    pages = {"Home": "\n".join(home), "_Sidebar": "\n".join(sidebar).rstrip(), "_Footer": footer}
    pages.update({name: copy_page(source, site) for source, name in COPIED.items()})
    for name, text in pages.items():
        (output / f"{name}.md").write_text(text.rstrip() + "\n", encoding="utf-8")


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("output", type=Path, help="the folder to write into: a clone of the wiki repository")
    parser.add_argument("--site-url", default=DEFAULT_SITE, help="the documentation site, ending with a slash")
    arguments = parser.parse_args()
    site = arguments.site_url if arguments.site_url.endswith("/") else arguments.site_url + "/"
    build(arguments.output, site)
    return 0


if __name__ == "__main__":
    sys.exit(main())
