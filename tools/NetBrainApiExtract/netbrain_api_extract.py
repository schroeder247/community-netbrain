# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.
# SPDX-FileCopyrightText: 2026 Community NetBrain contributors
# SPDX-License-Identifier: MPL-2.0
"""Builds the NetBrain endpoint catalog and the version analysis from the pinned API docs.

NetBrain documents its REST API as one Markdown page per endpoint, with no machine-readable description. This
reads each page as data (nothing in it is executed) and keeps only facts: the method, the path, the area folder,
the page's short name and the field names its request and response tables list. Standard library only; run it
through tools/regenerate-catalog.sh, which fetches the pinned docs first.

Where a page's heading and its "API Server URL" line disagree, the URL line wins: the headings carry most of the
typos (measured on R13: 15 of 247 single-endpoint pages disagree). A heading that only adds path segments to the URL
line wins instead, since URL lines often leave path parameters out, unless the page's own examples call the URL line's
path and never the heading's (8.x Get Device Group heads its list call with a name that no example sends). A page
with a URL line but no method line takes
its method from its own examples (Python `requests.<verb>`, cURL `-X`/`--request`), and only from examples that call
the URL line's path and agree on one method; otherwise the page is left out.
"""
import argparse
import collections
import csv
import json
import os
import re

HEAD = re.compile(r'^(?:#{1,4}\s*)?\**\s*(GET|POST|PUT|DELETE|PATCH)\s*\**\s+(\S.*)$')
URL = re.compile(r'API Server URL\**\s*:?[^\n]*?(?:\n[^\n]*?)?(ServicesAPI[^\n]*)', re.I)
SECTION = re.compile(r'^#{1,4}\s*(.+?)\s*$')
PY_CALL = re.compile(r'\brequests\.(get|post|put|delete|patch)\(\s*([^,)]*)')
CURL_METHOD = re.compile(r'(?:-X|--request)\s*[\'"]?([A-Za-z]+)')


def read_lock(path):
    """Answers [(doc_version, family or None, commit)] in the lock's order."""
    pins = []
    for line in open(path, encoding='utf-8'):
        line = line.strip()
        if not line or line.startswith('#'):
            continue
        version, family, commit = line.split()
        pins.append((version, None if family == '-' else family, commit))
    return pins


def display_path(raw):
    p = re.sub(r'^.*?ServicesAPI', '', raw)
    p = '/' + p.lstrip('/')
    p = re.sub(r'^/API(?=/)', '', p)
    p = re.sub(r'/+', '/', p)
    p = re.sub(r'/?\{\?[^}]*\}.*$', '', p)                 # query templates: {?hostname}
    p = re.sub(r'\{\s*([^}\s]*)[^}]*\}', r'{\1}', p)        # "{taskId or taskName}" -> "{taskId}"
    p = re.sub(r'\s*/\s*', '/', p.strip())                    # "/V1/CMDB /ChangeAnalysis" -> one path
    p = re.split(r'[?|&\s]', p)[0].rstrip('/').rstrip('.')
    return p


def endpoint_key(method, path):
    return method + ' ' + re.sub(r'\{[^}]*\}?|<[^>]*>', '{}', path).lower()


def code_fences(text):
    """Answers the page's code blocks, each as its lines."""
    fences, body, in_code = [], [], False
    for line in text.splitlines():
        if line.strip().startswith('```'):
            if in_code:
                fences.append(body)
            body, in_code = [], not in_code
        elif in_code:
            body.append(line)
    return fences


def example_url_path(raw):
    """The path an example's URL calls, a computed part (`"a/" + str(x) + "/b"`) as {}."""
    raw = raw[raw.find('ServicesAPI'):]
    raw = re.sub(r'["\']\s*\+\s*[^"\'+]+?\s*\+\s*["\']', '{}', raw)
    raw = re.sub(r'["\']\s*\+\s*[^"\'+]+$', '{}', raw)
    return display_path(re.split(r'["\'\s]', raw)[0])


def same_path(a, b):
    """Same segments, case-insensitive; a path parameter or a computed part matches any segment."""
    a, b = a.split('/'), b.split('/')
    return len(a) == len(b) and all('{' in x or '{' in y or x.lower() == y.lower() for x, y in zip(a, b))


def example_paths(text):
    """Every path the page's uncommented example lines call."""
    return {example_url_path(line) for body in code_fences(text) for line in body
            if 'ServicesAPI' in line and not line.lstrip().startswith('#')}


def example_method(text, path):
    """For a page without a method line: the one method its Python and cURL examples use to call path, else None.

    Only calls whose URL matches path count (same segments, case-insensitive; a path parameter or a computed part of
    the example's URL matches any segment). Commented-out Python lines are skipped; the samples keep some."""
    def calls_path(raw):
        raw = raw[raw.find('ServicesAPI'):]
        raw = re.sub(r'["\']\s*\+\s*[^"\'+]+?\s*\+\s*["\']', '{}', raw)     # "a/" + str(x) + "/b"
        raw = re.sub(r'["\']\s*\+\s*[^"\'+]+$', '{}', raw)                   # "a/" + x
        a, b = display_path(re.split(r'["\'\s]', raw)[0]).split('/'), path.split('/')
        return len(a) == len(b) and all('{' in x or '{' in y or x.lower() == y.lower() for x, y in zip(a, b))

    fences, body, in_code = [], [], False
    for line in text.splitlines():
        if line.strip().startswith('```'):
            if in_code:
                fences.append(body)
            body, in_code = [], not in_code
        elif in_code:
            body.append(line)
    methods = set()
    for body in fences:
        joined = '\n'.join(body)
        if re.search(r'(^|\n)\s*curl\b', joined):
            m, u = CURL_METHOD.search(joined), re.search(r'https?://\S*ServicesAPI\S*', joined)
            if m and u and calls_path(u.group(0)):
                methods.add(m.group(1).upper())
            continue
        assigned = {}
        for line in body:
            if line.lstrip().startswith('#'):
                continue
            m = re.match(r'^\s*([A-Za-z_]\w*)\s*=\s*(.*ServicesAPI.*)$', line)
            if m:
                assigned[m.group(1)] = m.group(2)
            for c in PY_CALL.finditer(line):
                arg = c.group(2).strip()
                raw = arg if 'ServicesAPI' in arg else assigned.get(arg)
                if raw and calls_path(raw):
                    methods.add(c.group(1).upper())
    return methods.pop() if len(methods) == 1 else None


def table_fields(text):
    """Answers (request_fields, response_fields): the first-column names of the page's tables."""
    request, response, section, in_code = set(), set(), '', False
    for line in text.splitlines():
        s = line.strip()
        if s.startswith('```'):
            in_code = not in_code
            continue
        if in_code:
            continue
        m = SECTION.match(s)
        if m and not s.startswith('|'):
            section = m.group(1).lower()
            continue
        if not s.startswith('|') or re.match(r'^\|[\s:|-]+\|?$', s) or '<img' in s:
            continue
        name = re.sub(r'[*^`\\]|<[^>]+>', '', s.strip('|').split('|')[0]).strip().lower()
        if not name or ' ' in name or name in ('name', 'type', 'parameter', 'parameters', 'in', 'field'):
            continue
        if 'header' in section or 'authentication' in section:
            continue
        if 'response' in section or 'output' in section:
            response.add(name)
        elif any(w in section for w in ('request', 'parameter', 'body', 'input', 'query', 'path')):
            request.add(name)
    return request, response


def short_name(file_name):
    t = os.path.splitext(file_name)[0]
    if re.match(r'^\s*\d', t):
        t = re.sub(r'^\s*[\dA-Za-z]{1,3}\s*-\s+', '', t)
    t = re.sub(r'\s*(REST\s+)?API(\s+Design)?\s*$', '', t, flags=re.I).strip(' _-')
    return t.lstrip('_')


def read_version(root):
    base = os.path.join(root, 'REST APIs Documentation')
    endpoints = {}
    for directory, _, files in sorted(os.walk(base)):
        for f in sorted(files):
            if not f.endswith('.md'):
                continue
            rel = os.path.relpath(os.path.join(directory, f), base)
            text = open(os.path.join(directory, f), encoding='utf-8', errors='replace').read()
            heads, in_code = [], False
            for line in text.splitlines():
                if line.strip().startswith('```'):
                    in_code = not in_code
                    continue
                if not in_code:
                    m = HEAD.match(line.strip())
                    if m:
                        heads.append((m.group(1), m.group(2)))
            url = URL.search(text)
            if len(heads) == 1 and url:
                from_url, from_head = display_path(url.group(1)), display_path(heads[0][1])
                a, b = from_url.lower().split('/'), from_head.lower().split('/')
                longer = from_head if len(b) > len(a) and b[:len(a)] == a else from_url
                if longer is from_head:
                    called = example_paths(text)
                    if any(same_path(c, from_url) for c in called) and not any(same_path(c, from_head) for c in called):
                        longer = from_url
                pairs = [(heads[0][0], longer)]
            elif not heads and url:
                path = display_path(url.group(1))
                method = example_method(text, path)
                pairs = [(method, path)] if method else []
            else:
                pairs = [(method, display_path(p)) for method, p in heads]
            request, response = table_fields(text)
            area = rel.split(os.sep)[0] if os.sep in rel else '(top level)'
            for method, path in pairs:
                key = endpoint_key(method, path)
                if key in endpoints:
                    continue
                segment = re.match(r'^/(V\d)', path, re.I)
                endpoints[key] = {'method': method, 'path': path, 'area': area, 'name': short_name(f),
                                  'request': sorted(request), 'response': sorted(response),
                                  'segment': segment.group(1).upper() if segment else '?'}
    return endpoints


def build(sources, pins):
    order = [v for v, _, _ in pins]
    data = {v: read_version(os.path.join(sources, v)) for v in order}
    rows = []
    for key in sorted({k for v in order for k in data[v]}):
        present = [v for v in order if key in data[v]]
        latest = data[present[-1]][key]
        changes, previous = [], None
        for v in present:
            current = data[v][key]
            if previous and order.index(v) == order.index(previous[0]) + 1:
                d = []
                for side in ('request', 'response'):
                    a, b = set(previous[1][side]), set(current[side])
                    if a and b and a != b:
                        d.append('%s +%d/-%d' % (side, len(b - a), len(a - b)))
                if d:
                    changes.append(v + ' (' + ', '.join(d) + ')')
            previous = (v, current)
        rows.append({'key': key, 'method': latest['method'], 'path': latest['path'], 'segment': latest['segment'],
                     'area': latest['area'], 'name': latest['name'], 'versions': present,
                     'families': [f for v, f, _ in pins if f and v in present], 'changes': changes})
    return order, data, rows


def moves(rows):
    groups = collections.defaultdict(list)
    for r in rows:
        groups[(r['area'].lower(), r['name'].lower(), r['method'])].append(r)
    # A list call and a by-id call documented on one page exist side by side: not a move.
    return [g for g in groups.values() if len(g) > 1 and len({tuple(r['versions']) for r in g}) > 1]


def write_catalog(path, pins, rows):
    catalog = {
        '$comment': 'Generated by tools/regenerate-catalog.sh from the NetBrain API docs pinned in '
                    'tools/netbrain-sources.lock. Facts only (methods, paths, page names). Do not edit.',
        'docVersions': [v for v, _, _ in pins],
        'families': {f: v for v, f, _ in pins if f},
        'endpoints': [{'method': r['method'], 'path': r['path'], 'area': r['area'], 'name': r['name'],
                       'families': r['families'], 'versions': r['versions']} for r in rows],
    }
    with open(path, 'w', encoding='utf-8', newline='\n') as fh:
        json.dump(catalog, fh, indent=1, ensure_ascii=False)
        fh.write('\n')


def write_csv(path, order, rows):
    with open(path, 'w', encoding='utf-8', newline='') as fh:
        w = csv.writer(fh, lineterminator='\n')
        w.writerow(['Area', 'Endpoint', 'Method', 'Path', 'Segment', 'Since', 'LastSeen', 'FieldChangesIn',
                    'MissingIn'] + order)
        for r in sorted(rows, key=lambda r: (r['area'].lower(), r['path'].lower(), r['method'])):
            span = order[order.index(r['versions'][0]):order.index(r['versions'][-1]) + 1]
            w.writerow([r['area'], r['name'], r['method'], r['path'], r['segment'], r['versions'][0],
                        r['versions'][-1], '; '.join(r['changes']), ' '.join(v for v in span if v not in r['versions'])]
                       + ['x' if v in r['versions'] else '' for v in order])


def write_report(path, pins, order, data, rows):
    sets = {v: {r['key'] for r in rows if v in r['versions']} for v in order}
    service_pins = [v for v, f, _ in pins if f]
    core = set.intersection(*(sets[v] for v in service_pins))
    modern = set.intersection(*(sets[v] for v in order[order.index('R10.1'):]))
    out = []
    w = out.append
    w('<!-- This Source Code Form is subject to the terms of the Mozilla Public\nLicense, v. 2.0. If a copy of the MPL was not distributed with this\nfile, You can obtain one at https://mozilla.org/MPL/2.0/.\nSPDX-FileCopyrightText: 2026 Community NetBrain contributors\nSPDX-License-Identifier: MPL-2.0 -->\n')
    w('<!-- Generated by tools/regenerate-catalog.sh. Do not edit. -->\n')
    w('# NetBrain REST API: versions\n')
    w('What each NetBrain release\'s REST API offers, read from NetBrain\'s own documentation repositories at the '
      'commits pinned in `tools/netbrain-sources.lock`. Each endpoint page was read for its method, its path (from the '
      'page\'s "API Server URL" line where the heading disagrees) and the field names its tables list. Paths are '
      'compared with path parameters normalized. The full table, one column per version, is '
      '[api-versions.csv](api-versions.csv); the SDK embeds the same facts as `schema/netbrain-api.json`.\n')
    w('## Endpoints per version\n')
    w('| Version | Service family | Endpoints | Added | Removed | /V1 | /V2 | /V3 |')
    w('|---|---|--:|--:|--:|--:|--:|--:|')
    family_of = {v: f for v, f, _ in pins}
    previous = None
    for v in order:
        seg = collections.Counter(data[v][k]['segment'] for k in sets[v])
        added = len(sets[v] - sets[previous]) if previous else ''
        removed = len(sets[previous] - sets[v]) if previous else ''
        w(f'| {v} | {family_of[v] or ""} | {len(sets[v])} | {added} | {removed} | {seg["V1"]} | {seg["V2"]} | {seg["V3"]} |')
        previous = v
    w('')
    w(f'{len(rows)} distinct endpoints appear across all versions. Most "removed" counts are endpoints that moved '
      '(below) or headings NetBrain corrected.\n')
    w('## Service families\n')
    w('| Family | NetBrain releases it serves | Pinned docs | What defines it |')
    w('|---|---|---|---|')
    w('| V8 | 7.1 – 8.03, R10, R10.0a | V8.03 | Tenants and domains created on `/V1` (`/V2` in R10), group devices by path, the 8.x Calculate Path body. |')
    w('| R11 | R10.1 – R11.1b | R11.1b | The one breaking release: tenants and domains on `/V3`; Calculate Path, Shared Device Settings and Trigger Run redesigned; TAF. |')
    w('| R12 | R12 – R12.3a | R12.3a | Additive: OAuth 2.0 client credentials and Token User sign-in, AAM, ADT, Data Center, Network Definition, External Authentication, CM on demand; device fields renamed. |')
    w('| R13 | R13 | R13 | Additive: Plugins, GES Assessment Library, NBDownload. |')
    w('')
    w('## The shared core\n')
    w(f'- **{len(core)}** endpoints are in all four service families: the core service.')
    w(f'- **{len(modern)}** are in every release from R10.1 to R13.')
    w('')
    w('| Service | Adds over the service it builds on | Total |')
    w('|---|--:|--:|')
    w(f'| Core | {len(core)} | {len(core)} |')
    chain = [('V8', 'V8.03', None), ('R11', 'R11.1b', None), ('R12', 'R12.3a', 'R11.1b'), ('R13', 'R13', 'R12.3a')]
    for family, pin, base in chain:
        extra = len(sets[pin] - (sets[base] if base else core))
        w(f'| {family} | {extra} | {len(sets[pin])} |')
    w('')
    w('## Endpoints that moved\n')
    w('The same operation under a new path; the newer family\'s service overrides the core method.\n')
    w('| Operation | Path | Releases |')
    w('|---|---|---|')
    for group in moves(rows):
        for r in sorted(group, key=lambda r: order.index(r['versions'][0])):
            w(f'| {r["name"]} ({r["method"]}) | `{r["path"]}` | {r["versions"][0]} – {r["versions"][-1]} |')
    w('')
    w('## Endpoints whose fields changed\n')
    w('Same path, but the page lists different request or response fields than the release before it (added/removed '
      'counts; small counts are often page edits, large ones redesigns).\n')
    w('| Endpoint | Changed in |')
    w('|---|---|')
    for r in sorted(rows, key=lambda r: (r['area'].lower(), r['path'].lower())):
        if r['changes']:
            w(f'| `{r["method"]} {r["path"]}` | {"; ".join(r["changes"])} |')
    w('')
    w('## Coverage by area\n')
    cols = ['V7.1a1', 'V8.03', 'R10.0a', 'R11.1b', 'R12.3a', 'R13']
    w('| Area | ' + ' | '.join(cols) + ' |')
    w('|---|' + '--:|' * len(cols))
    areas = collections.defaultdict(list)
    for r in rows:
        areas[r['area']].append(r)
    for area in sorted(areas, key=str.lower):
        cells = [str(sum(1 for r in areas[area] if v in r['versions'])) for v in cols]
        w(f'| {area} | ' + ' | '.join(c if c != '0' else '' for c in cells) + ' |')
    w('| **Total** | ' + ' | '.join(f'**{len(sets[v])}**' for v in cols) + ' |')
    w('')
    w('The Data Retrieve API repositories (`NetBrain-Data-Retrieve-API-*`) are not a REST API: they catalogue the Python '
      'helpers inside NetBrain\'s automation runtime, so they are out of scope.')
    with open(path, 'w', encoding='utf-8', newline='\n') as fh:
        fh.write('\n'.join(out) + '\n')


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument('--sources', required=True)
    parser.add_argument('--lock', required=True)
    parser.add_argument('--catalog', required=True)
    parser.add_argument('--report', required=True)
    parser.add_argument('--csv', required=True)
    args = parser.parse_args()
    pins = read_lock(args.lock)
    order, data, rows = build(args.sources, pins)
    write_catalog(args.catalog, pins, rows)
    write_csv(args.csv, order, rows)
    write_report(args.report, pins, order, data, rows)
    print(f'{len(rows)} endpoints; ' + ', '.join(f'{v}={len(data[v])}' for v, f, _ in pins if f))


if __name__ == '__main__':
    main()
