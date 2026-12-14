#!/usr/bin/env python3
# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.
# SPDX-FileCopyrightText: 2026 Community NetBrain contributors
# SPDX-License-Identifier: MPL-2.0
"""Writes docs/reference/log-events.md from the SDK's [LoggerMessage] declarations; --check fails when it is stale."""
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
PAGE = ROOT / "docs" / "reference" / "log-events.md"
EVENT = re.compile(r'\[LoggerMessage\((\d+), LogLevel\.(\w+), "((?:[^"\\]|\\.)*)"\)\]\s*public static partial void (\w+)')

def render() -> str:
    events = []
    for source in sorted((ROOT / "src" / "NetBrain.Sdk").rglob("*.cs")):
        if {"bin", "obj"} & set(source.relative_to(ROOT).parts):
            continue
        text = source.read_text(encoding="utf-8")
        found = EVENT.findall(text)
        # Every declaration must be one this reads: a form it cannot read would leave an event off the page.
        if len(found) != text.count("[LoggerMessage("):
            sys.exit(f"{source.relative_to(ROOT)} declares a [LoggerMessage] this script cannot read: use (id, LogLevel.X, \"message\")")
        events += [(int(i), level, message.replace('\\"', '"'), name) for i, level, message, name in found]
    events.sort()
    ids = [e[0] for e in events]
    if len(ids) != len(set(ids)):
        sys.exit("two events share an id")
    stream = {"Trace": "Debug", "Debug": "Debug", "Information": "Verbose"}
    # REUSE-IgnoreStart (the header the generated page carries)
    lines = [
        "<!-- This Source Code Form is subject to the terms of the Mozilla Public",
        "License, v. 2.0. If a copy of the MPL was not distributed with this",
        "file, You can obtain one at https://mozilla.org/MPL/2.0/.",
        "SPDX-FileCopyrightText: 2026 Community NetBrain contributors",
        "SPDX-License-Identifier: MPL-2.0 -->",
        # REUSE-IgnoreEnd
        "<!-- Written by tools/update-log-events.py from the SDK's [LoggerMessage] declarations. -->",
        "# Log events",
        "",
        "Every event the SDK logs, by id. An id never changes meaning, so an alert or a query can match it. No message",
        "carries a token, a password, a secret or a request or reply body.",
        "",
        "In C#, the events go to the `ILoggerFactory` given to `UseLogging` (or the container's, with `AddNetBrainClient`),",
        "under the category `Community.NetBrain`. In PowerShell, Information events are written to the verbose stream",
        "(`-Verbose`), Debug events to the debug stream (`-Debug`), and Warning events and above as warnings.",
        "",
        f"{len(events)} events.",
        "",
        "| Id | Level | PowerShell stream | Message |",
        "|---|---|---|---|",
    ]
    for i, level, message, _ in events:
        cell = message.replace("|", "\\|")
        lines.append(f"| {i} | {level} | {stream.get(level, 'Warning')} | {cell} |")
    return "\n".join(lines) + "\n"

text = render()
if "--check" in sys.argv[1:]:
    if not PAGE.exists() or PAGE.read_text(encoding="utf-8") != text:
        sys.exit("docs/reference/log-events.md is out of date: run python3 -I tools/update-log-events.py")
    print(f"log events up to date")
else:
    PAGE.write_text(text, encoding="utf-8", newline="\n")
    print(f"wrote {PAGE.relative_to(ROOT)}")
