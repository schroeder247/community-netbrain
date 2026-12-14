# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
"""Which documented NetBrain endpoints the SDK calls with a typed method, per service family.

Reads schema/netbrain-api.json (the catalog) and the SDK's C# source, statically: every NetBrainRequest built from
string constants and literals, and every "<c>METHOD /path</c>" a doc comment names. A path piece that is a variable
becomes a wildcard. Each area client's endpoints are assigned to the services that expose it (through the service
properties, with covariant overrides and client inheritance), so the result says, per family, whether a typed method
reaches the endpoint. Endpoints the tests answer (FakeNetBrain.On) are marked as tested.

Writes docs/sdk-coverage.csv; with --check, fails when the file is out of date or a family documents an endpoint with
no typed method that ALLOW_UNTYPED does not list; with --summary, prints the totals and
every endpoint a family documents without a typed method. Usage: python3 -I tools/sdk-coverage.py [--check|--summary]
"""
import csv
import io
import json
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
SDK = ROOT / "src" / "NetBrain.Sdk"
TESTS = ROOT / "tests"
OUT = ROOT / "docs" / "sdk-coverage.csv"
FAMILIES = ["V8", "R11", "R12", "R13"]
SERVICES = {  # service class -> (base service, families it serves)
    "NetBrainService": (None, []),
    "NetBrainV8Service": ("NetBrainService", ["V8"]),
    "NetBrainR11Service": ("NetBrainService", ["R11"]),
    "NetBrainR12Service": ("NetBrainR11Service", ["R12"]),
    "NetBrainR13Service": ("NetBrainR12Service", ["R13"]),
}
# Pages that spell an endpoint another way than the path the SDK calls, which NetBrain's examples use
# (docs/upstream-defects.md, NB-API-071): the typed method reaches the operation they document.
ALIASES = {("GET", "/v1/cm/tasks/scheduledtask"): ("GET", "/v1/cm/tasks/scheduletask")}
# Endpoints a family documents that deliberately have no typed method, each with its reason. --check fails on any
# other untyped endpoint, so moving a pin to a new release shows what it added in the same review.
ALLOW_UNTYPED = {
    # ("GET", "/V1/Example/Path"): "why it stays untyped",
}
VERBS = {"Get": "GET", "Post": "POST", "Put": "PUT", "Delete": "DELETE", "Patch": "PATCH"}


def norm(path):
    path = re.sub(r"/\\?<[^>]*>", "", path)  # a heading's "/<runbook_id/ticket_id>": query parameters, not a route
    path = path.split("?")[0].rstrip("/")
    path = re.sub(r"\{[^}]*\}", "*", path)
    path = re.sub(r"\*+", "*", path)
    return path.lower()


def match(pattern, path):
    """Does an SDK path (* for a variable piece, never crossing a /) match a catalog path (* for a parameter)?"""
    if pattern == path:
        return True
    rx = "^" + "[^/]*".join(re.escape(p) for p in pattern.split("*")) + "$"
    if re.match(rx, path.replace("*", "x")):
        return True
    rx = "^" + "[^/]+".join(re.escape(p) for p in path.split("*")) + "$"
    return bool(re.match(rx, pattern.replace("*", "x")))


def class_of(text):
    m = re.search(r"\b(?:public|internal)\s+(?:sealed\s+|abstract\s+|static\s+|partial\s+)*(?:class|record|struct)\s+(\w+)(?:\s*:\s*(\w+))?", text)
    return (m.group(1), m.group(2)) if m else (None, None)


def consts(text):
    found = {}
    for name, expr in re.findall(r"const\s+string\s+(\w+)\s*=\s*([^;]+);", text):
        found[name] = expr
    return found


def evaluate(expr, table):
    parts = []
    for piece in re.split(r"\s*\+\s*", expr.strip()):
        piece = piece.strip()
        lit = re.fullmatch(r'"([^"]*)"', piece)
        if lit:
            parts.append(lit.group(1))
        elif piece in table:
            parts.append(evaluate(table[piece], table))
        else:
            parts.append("*")
    return "".join(parts)


def first_arg(text, start):
    depth, i = 0, start
    while i < len(text):
        c = text[i]
        if c in "([":
            depth += 1
        elif c in ")]":
            if depth == 0:
                return text[start:i]
            depth -= 1
        elif c == "," and depth == 0:
            return text[start:i]
        i += 1
    return text[start:]


def main():
    catalog = json.loads((ROOT / "schema" / "netbrain-api.json").read_text(encoding="utf-8"))
    files = {}
    shared = {}
    for f in SDK.rglob("*.cs"):
        if "/obj/" in f.as_posix() or "/bin/" in f.as_posix():
            continue
        text = f.read_text(encoding="utf-8")
        files[f] = text
        shared.update(consts(text))

    classes = {}  # class -> {"base":..., "calls": set((method, normpath))}
    for f, text in files.items():
        name, base = class_of(text)
        if not name:
            continue
        table = dict(shared)
        table.update(consts(text))
        calls = set()
        literals = [norm(evaluate(v, table)) for v in table.values() if v.strip().startswith('"/V')]
        literals += [norm(v) for v in re.findall(r'"(/V\d[^"]*)"', text)]
        literals += [norm(evaluate(v, table)) for v in re.findall(r'(\w+\s*\+\s*"/[^"]*")', text)]
        for m in re.finditer(r"NetBrainRequest\.(Get|Post|Put|Delete|Patch)\(", text):
            path = norm(evaluate(first_arg(text, m.end()), table))
            # A path held in a variable: any path this file spells out may be it.
            for p in (literals if path == "*" else [path]):
                calls.add((VERBS[m.group(1)], p))
        for m in re.finditer(r"new NetBrainRequest\(\s*(?:HttpMethod\.(\w+)|(\w+))\s*,", text):
            verb = (m.group(1) or "").upper() or "*"
            calls.add((verb, norm(evaluate(first_arg(text, m.end()), table))))
        for verb, path in re.findall(r"<c>(GET|POST|PUT|DELETE|PATCH) (/V\d[^<\s]*)</c>", text):
            calls.add((verb, norm(path)))
        classes[name] = {"base": base, "calls": calls, "file": f.relative_to(ROOT).as_posix()}

    def client_calls(name, seen=()):
        if name not in classes or name in seen:
            return set()
        c = classes[name]
        return c["calls"] | client_calls(c["base"], seen + (name,))

    # Which client each service exposes per property, after overrides.
    props = {}
    for svc in SERVICES:
        f = SDK / "Services" / (svc + ".cs")
        props[svc] = dict((p, t) for t, p in re.findall(r"public\s+(?:virtual|override)\s+(\w+Client)\s+(\w+)\s*=>", f.read_text(encoding="utf-8")))

    def exposed(svc):
        base = SERVICES[svc][0]
        merged = exposed(base) if base else {}
        merged.update(props[svc])
        return merged

    helpers = set()  # calls made by types that are not area clients or services (records, transactions, the client)
    clients = set()
    family_calls = {fam: set() for fam in FAMILIES}
    for svc, (_, fams) in SERVICES.items():
        reach = set(classes.get(svc, {}).get("calls", set()))
        b = SERVICES[svc][0]
        while b:
            reach |= classes.get(b, {}).get("calls", set())
            b = SERVICES[b][0]
        for client in exposed(svc).values():
            clients.add(client)
            reach |= client_calls(client)
        for fam in fams:
            family_calls[fam] |= reach
    bases = set()
    for client in clients:
        b = classes.get(client, {}).get("base")
        while b in classes and b not in bases:
            bases.add(b)
            b = classes[b]["base"]
    for name, c in classes.items():
        if name not in clients and name not in bases and name not in SERVICES:
            helpers |= c["calls"]

    tested = set()
    for f in TESTS.rglob("*.cs"):
        text = f.read_text(encoding="utf-8")
        table = consts(text)
        for m in re.finditer(r'\b(?:On|OnFile|Answer|Reply)\("(GET|POST|PUT|DELETE|PATCH)",\s*', text):
            path = norm(evaluate(first_arg(text, m.end()), table))
            if path != "*":
                tested.add((m.group(1), path))

    def hit(calls, verb, path):
        return any((v == verb or v == "*") and match(p, path) for v, p in calls)

    rows = []
    for e in sorted(catalog["endpoints"], key=lambda e: (e["area"], e["path"].lower(), e["method"])):
        verb, path = ALIASES.get((e["method"], norm(e["path"])), (e["method"], norm(e["path"])))
        row = {"Area": e["area"], "Endpoint": e["name"], "Method": e["method"], "Path": e["path"], "Since": e["versions"][0]}
        for fam in FAMILIES:
            if fam not in e["families"]:
                row[fam] = ""
            elif hit(family_calls[fam], verb, path):
                row[fam] = "typed"
            elif hit(helpers, verb, path):
                row[fam] = "typed"
            else:
                row[fam] = "untyped"
        row["Tested"] = "yes" if hit(tested, verb, path) else ""
        rows.append(row)

    buf = io.StringIO()
    w = csv.DictWriter(buf, fieldnames=["Area", "Endpoint", "Method", "Path", "Since", *FAMILIES, "Tested"], lineterminator="\n")
    w.writeheader()
    w.writerows(rows)
    text = buf.getvalue()

    if "--summary" in sys.argv:
        for fam in FAMILIES:
            docd = [r for r in rows if r[fam]]
            typed = [r for r in docd if r[fam] == "typed"]
            print(f"{fam}: {len(typed)}/{len(docd)} typed")
        print("tested:", sum(1 for r in rows if r["Tested"]), "/", len(rows))
        for r in rows:
            if any(r[f] == "untyped" for f in FAMILIES):
                print("UNTYPED", r["Method"], r["Path"], "|", r["Area"], "|", r["Endpoint"], "|", ",".join(f for f in FAMILIES if r[f] == "untyped"))
        return 0
    if "--check" in sys.argv:
        failed = 0
        if not OUT.exists() or OUT.read_text(encoding="utf-8") != text:
            print("docs/sdk-coverage.csv is out of date: run python3 -I tools/sdk-coverage.py", file=sys.stderr)
            failed = 1
        for r in rows:
            missing = [f for f in FAMILIES if r[f] == "untyped"]
            if missing and (r["Method"], r["Path"]) not in ALLOW_UNTYPED:
                print(f"untyped: {r['Method']} {r['Path']} ({r['Endpoint']}) in {', '.join(missing)}: type it, or list it in"
                      " ALLOW_UNTYPED in tools/sdk-coverage.py with the reason", file=sys.stderr)
                failed = 1
        return failed
    OUT.write_text(text, encoding="utf-8")
    return 0


if __name__ == "__main__":
    sys.exit(main())
