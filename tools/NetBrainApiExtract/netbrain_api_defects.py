# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.
# SPDX-FileCopyrightText: 2026 Community NetBrain contributors
# SPDX-License-Identifier: MPL-2.0
"""Builds the upstream defects report from the pinned NetBrain API docs and the reviewed findings.

Reads every page of every pinned release as data: nothing in it is executed, and JSON samples only go through
json.loads. Mechanical checks compare each page with itself (heading against "API Server URL" line, examples against
the documented path, tables against JSON samples), with the rest of its release (links, duplicates) and with the
other releases (path spelling, gaps). Their findings are grouped across releases and merged with the reviewed
findings in schema/upstream-defects.json, which hold what a machine cannot see (behaviour, semantics, prose that
contradicts the examples). Writes a Markdown report and a CSV with one row per occurrence.

Output is deterministic: no timestamps, everything sorted, and each mechanical defect's ID hashes its check, its
endpoint (or page) and its detail, so IDs survive regeneration. The report names paths, field names, page names and
status codes only; it never copies NetBrain's prose, and never the tokens, passwords or hosts of their examples.
Standard library only; run it through tools/regenerate-catalog.sh, which fetches the pinned docs first.
"""
import argparse
import collections
import csv
import hashlib
import json
import os
import re
import subprocess
import sys
import urllib.parse

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from netbrain_api_extract import (HEAD, display_path, endpoint_key, read_lock, read_version,  # noqa: E402
                                  short_name, table_fields)

DOCS = 'REST APIs Documentation'
SEVERITY_ORDER = {'high': 0, 'medium': 1, 'low': 2}
TOP = 60

CHECKS = collections.OrderedDict([
    ('HEADING-URL', 'The method line and the "API Server URL" line of one page name different paths (compared '
                    'case-insensitively, path parameters normalized).'),
    ('PATH-TYPO', 'A path segment that is very likely misspelled. "heading only" is a documentation slip; a misspelling '
                  'that the URL line or the examples repeat is most likely the path the server really serves.'),
    ('URL-MALFORMED', 'A documented or example URL that cannot be used as written: doubled slashes, a missing leading '
                      'slash, a missing `/ServicesAPI` or `/API` segment, stray characters or trailing punctuation.'),
    ('METHOD-LINE', 'An endpoint page without a method line, with several method lines for one URL, or with a method '
                    'line in a non-standard form.'),
    ('EXAMPLE-URL', 'A Python or cURL example calls a path or method that the page does not document and that no other '
                    'page of the release documents either (calls to other documented endpoints, such as sign-in, '
                    'are not counted).'),
    ('EXAMPLE-JSON', 'A JSON sample that is not valid JSON, or a JSON sample in a code fence labelled `python`.'),
    ('FIELD-NAME', 'A table field name that cannot be a JSON member or query parameter as written, or that is very '
                   'likely a misspelling of a name other pages use.'),
    ('TABLE-VS-EXAMPLE', 'The response table and the first valid JSON response sample of a page disagree: a key the '
                         'sample returns that the table does not list, or a table field the sample omits (top level and '
                         'one level down; case differences are reported as such).'),
    ('TYPE-VOCAB', 'A table type that is free text, misspelled or not a type at all. Capitalization variants (`String`, '
                   '`Integer`) are counted in the vocabulary below but not flagged per page.'),
    ('REQUIRED-MARKER', 'Required/optional marking that contradicts itself: a field marked required (`*`) whose own '
                        'description says it is optional or has a default, a marker in front of the name, or a `^` '
                        'marker used without a legend or with a meaning other than the usual "optional".'),
    ('SECTION-NAMES', 'A section heading that differs from the usual wording for its section (misspellings, other '
                      'words, full-width punctuation). Level and trailing colons are ignored.'),
    ('DOC-DATE', 'A page "Version" date written in a different format from most pages of the same release, or not '
                 'a date at all.'),
    ('ERROR-CODES', 'A NetBrain status code used in an example that the page\'s own response-code table does not '
                    'list, or an endpoint page that documents no error response at all.'),
    ('AUTH-LABEL', 'The authentication table says "Bearer Authentication" while the page sends the token in a custom '
                   '`token` header, not in `Authorization: Bearer`.'),
    ('LINKS', 'A link to a file or anchor that does not exist in the release\'s repository, a link into another '
              'release\'s repository or branch, or a page that the README index does not list.'),
    ('DUPLICATES', 'Several pages of one release document the same method and path.'),
    ('GAPS', 'An endpoint (or a whole area folder) documented in releases before and after, but missing in between.'),
    ('PROSE-TYPO', 'A confirmed misspelling from a short explicit list (no general spell check is run).'),
    ('EXAMPLE-SECRETS', 'An example that carries a sample token, a literal password or a real-looking host. The '
                        'values are never copied here; only their kind is named.'),
])

# Misspelled path segments confirmed in the docs, with the intended word.
KNOWN_PATH_TYPOS = {'decive': 'device', 'externalauthtication': 'ExternalAuthentication'}
# Segment pairs the edit-distance heuristic would pair up but that are different words.
PATH_NOT_TYPOS = {frozenset(p) for p in [
    ('fsc', 'fs'), ('lite', 'list'), ('tasks', 'task'), ('status', 'stats'), ('result', 'results'), ('run', 'runs'),
    ('state', 'status'), ('datas', 'data'), ('maps', 'map'), ('sites', 'site'), ('paths', 'path'),
    ('install', 'uninstall'), ('logs', 'log'), ('roles', 'role'), ('users', 'user'), ('tables', 'table'),
    ('manually', 'manual'),
]}
# Prose misspellings confirmed in the docs: misspelling -> intended word.
PROSE_TYPOS = collections.OrderedDict([
    ('spftware', 'software'), ('Swtich', 'Switch'), ('LADP', 'LDAP'), ('mgmIP', 'mgmtIP'),
    ('autntication', 'authentication'), ('occured', 'occurred'), ('specifed', 'specified'), ('Exmaple', 'Example'),
    ('Exampes', 'Examples'), ('paramter', 'parameter'), ('obeject', 'object'), ('Embeded', 'Embedded'),
    ('overalyed', 'overlaid'), ('upgrate', 'upgrade'), ('seperated', 'separated'), ('telenet', 'telnet'),
    ('Sucessful', 'Successful'),
])
TYPE_BASE = (r'(string|str|integer|int|long|float|double|number|bool|boolean|object|array|list|date|time|datetime|'
             r'dict|json|guid|byte|bytes)')
TYPE_OK = [re.compile(p) for p in (
    r'^%s$' % TYPE_BASE, r'^%ss$' % TYPE_BASE, r'^%s\[\]$' % TYPE_BASE, r'^%s (list|array)$' % TYPE_BASE,
    r'^(list|array) of (%s|[a-z]+ object)s?$' % TYPE_BASE, r'^nested list$')]
SECTION_ROLES = [
    ('codes', r'^(response|status|error|return)codes?$'),
    ('detail', r'^detailinformation$'),
    ('body', r'^request ?body'),
    ('query', r'^query'),
    ('path', r'^pathparam'),
    ('params', r'^(body)?param'),
    ('headers', r'^headers?$'),
    ('response', r'^responses?$'),
    ('fullexample', r'^fullex'),
    ('curl', r'curl'),
    ('errors', r'^errorex'),
]
SECRET_KINDS = ('sample token', 'Postman token', 'literal password', 'private IP address', 'host name')


# ----------------------------------------------------------------------------------------------------------- parsing

class Page:
    """One Markdown page of one release, split into what the checks need. Line numbers are 1-based."""

    def __init__(self, version, base, rel):
        self.version, self.rel = version, rel
        self.area = rel.split('/')[0] if '/' in rel else '(top level)'
        self.name = short_name(os.path.basename(rel))
        self.text = open(os.path.join(base, rel), encoding='utf-8', errors='replace').read()
        self.lines = self.text.splitlines()
        self.code = []           # per line: inside a code fence (fence lines included)
        self.fences = []         # {start, end, label, body: [(line, text)], role, after_response}
        self.sections = []       # (line, level, title)
        self.heads = []          # (line, method, raw path, stripped line)
        self.urls = []           # (line, raw text from ServicesAPI on, wrapped)
        self.tables = []         # {start, section, role, sub, header, rows: [(line, cells)]}
        self._parse()
        # The catalog's rule (the URL line wins over a single heading), but with URL lines that wrap onto the next
        # line read whole and stray spaces in the path closed up: the catalog misreads both.
        if len(self.heads) == 1 and self.urls and 'ServicesAPI' in self.urls[0][1]:
            pairs = [(self.heads[0][1], doc_path(self.urls[0][1]))]
        else:
            pairs = [(h[1], doc_path(h[2])) for h in self.heads]
        self.endpoints = sorted(set(pairs))
        keys = sorted({endpoint_key(m, p) for m, p in pairs})
        self.subject = keys[0] if len(keys) == 1 else 'page ' + (self.area + '/' + self.name).lower()
        self.endpoint = '; '.join(m + ' ' + p for m, p in self.endpoints)
        self.is_endpoint = bool(self.heads or self.urls)

    def _parse(self):
        in_code, fence, section, role, sub, table, response_seen = False, None, '', 'other', '', None, False
        for i, line in enumerate(self.lines, 1):
            s = line.strip()
            if s.startswith('```'):
                if not in_code:
                    fence = {'start': i, 'end': None, 'label': s[3:].strip().lower(), 'body': [], 'role': role,
                             'after_response': response_seen}
                else:
                    fence['end'] = i
                    self.fences.append(fence)
                in_code = not in_code
                self.code.append(True)
                table = None
                continue
            self.code.append(in_code)
            if in_code:
                fence['body'].append((i, line))
                continue
            if s.startswith('|'):
                if table is None:
                    table = {'start': i, 'section': section, 'role': role, 'sub': sub, 'header': None, 'rows': []}
                    self.tables.append(table)
                cells = [c.strip() for c in s.strip().strip('|').split('|')]
                if table['header'] is None:
                    table['header'] = [clean(c).replace('*', '').strip().lower() for c in cells]
                elif not re.match(r'^\|[\s:|-]+\|?$', s) and '<img' not in s:
                    table['rows'].append((i, cells))
                continue
            table = None
            m = HEAD.match(s)
            if m:
                self.heads.append((i, m.group(1), m.group(2).strip(), s))
                continue
            m = re.match(r'^(#{1,6})\s*(.*?)\s*$', s)
            if m:
                section = m.group(2)
                role = section_role(section)
                if role == 'response':
                    response_seen = True
                sub = ''
                self.sections.append((i, len(m.group(1)), section))
                continue
            m = re.match(r'^>?\s*\*\*([^*]+)\*\*\s*$', s)
            if m:
                sub = m.group(1).strip()
            m = re.search(r'API Server URL\**\s*:?\**\s*(.*)$', s, re.I)
            if m:
                raw, wrapped = m.group(1), False
                if 'ServicesAPI' not in raw:
                    for nxt in self.lines[i:i + 2]:
                        if not nxt.strip():
                            break
                        raw += nxt.strip().lstrip('>').strip()
                        wrapped = True
                        if 'ServicesAPI' in raw:
                            break
                at = raw.find('ServicesAPI')
                self.urls.append((i, raw[at:] if at >= 0 else raw, wrapped))
        if in_code and fence:
            fence['end'] = len(self.lines)
            self.fences.append(fence)

    def field_rows(self, roles=None):
        """Yields (line, raw name cell, clean name, type, description, table) for name/type/description tables."""
        for t in self.tables:
            h = t['header'] or []
            if 'type' not in h or not any(x in h for x in ('name', 'parameter', 'parameters', 'field')):
                continue
            if 'in' in h or 'authentication' in t['section'].lower() or 'header' in t['sub'].lower():
                continue
            if roles is not None and t['role'] not in roles:
                continue
            ni = next(h.index(x) for x in ('name', 'parameter', 'parameters', 'field') if x in h)
            ti = h.index('type')
            di = h.index('description') if 'description' in h else None
            for line, cells in t['rows']:
                if len(cells) <= max(ni, ti):
                    continue
                raw = cells[ni]
                name = field_name(raw)
                if not name or re.fullmatch(r'[#.*\-\s]+', name) or \
                        [clean(c).replace('*', '').strip().lower() for c in cells] == h:
                    continue
                desc = cells[di] if di is not None and di < len(cells) else ''
                yield line, raw, name, clean(cells[ti]), desc, t


def doc_path(raw):
    """display_path, after closing up stray spaces around slashes (`/V1/CMDB /ChangeAnalysis/...`)."""
    return display_path(re.sub(r'(?<=[\w}])[ \t]+(?=/)|(?<=/)[ \t]+(?=[\w{])', '', raw.strip()))


def clean(cell):
    return re.sub(r'<[^>]+>|[`\\]', '', cell).replace('&nbsp;', ' ').strip()


def field_name(raw):
    return re.sub(r'[*^]', '', clean(raw)).strip()


def section_role(title):
    t = re.sub(r'[*\\:：\s]', '', title.lower())
    t = re.sub(r'\(.*$', '', t) or t
    for role, pattern in SECTION_ROLES:
        if re.search(pattern, t):
            return role
    if 'response' in t or 'output' in t:
        return 'response'
    return 'other'


def heading_role(title):
    """The section a heading names, by the usual patterns only; numbered example headings are not sections."""
    if re.search(r'example\s*\d', title, re.I):
        return None
    t = re.sub(r'[*\\:：\s]', '', title.lower())
    t = re.sub(r'\(.*$', '', t) or t
    return next((role for role, pattern in SECTION_ROLES if re.search(pattern, t)), None)


def norm_heading(title):
    return re.sub(r'[*\\:：\s]+', '', title.lower())


def release_files(root):
    """Every path in the release's commit (git's index covers what the sparse checkout left out)."""
    if os.path.isdir(os.path.join(root, '.git')):
        out = subprocess.run(['git', '-C', root, '-c', 'core.quotepath=off', 'ls-files', '-z'],
                             stdout=subprocess.PIPE, check=True).stdout.decode('utf-8', 'replace')
        files = {f for f in out.split('\0') if f}
        if files:
            return files
    files = set()
    for directory, _, names in os.walk(root):
        if '.git' in directory.split(os.sep):
            continue
        for n in names:
            files.add(os.path.relpath(os.path.join(directory, n), root).replace(os.sep, '/'))
    return files


def read_pages(sources, order):
    pages = {}
    for v in order:
        base = os.path.join(sources, v, DOCS)
        found = []
        for directory, _, files in sorted(os.walk(base)):
            for f in sorted(files):
                if f.endswith('.md'):
                    rel = os.path.relpath(os.path.join(directory, f), base).replace(os.sep, '/')
                    found.append(Page(v, base, rel))
        pages[v] = sorted(found, key=lambda p: p.rel)
    return pages


# ----------------------------------------------------------------------------------------------------------- helpers

def distance(a, b, limit=2):
    """Optimal string alignment distance (a transposition counts as one edit), or limit + 1 when larger."""
    if abs(len(a) - len(b)) > limit:
        return limit + 1
    prev2, prev = None, list(range(len(b) + 1))
    for i in range(1, len(a) + 1):
        cur = [i] + [0] * len(b)
        for j in range(1, len(b) + 1):
            cur[j] = min(prev[j] + 1, cur[j - 1] + 1, prev[j - 1] + (a[i - 1] != b[j - 1]))
            if prev2 and i > 1 and j > 1 and a[i - 1] == b[j - 2] and a[i - 2] == b[j - 1]:
                cur[j] = min(cur[j], prev2[j - 2] + 1)
        if min(cur) > limit:
            return limit + 1
        prev2, prev = prev, cur
    return prev[-1]


def plural_pair(a, b):
    a, b = a.lower(), b.lower()
    return any(x + suffix == y for x, y in ((a, b), (b, a)) for suffix in ('s', 'es')) or \
        any(x.endswith('y') and x[:-1] + 'ies' == y for x, y in ((a, b), (b, a)))


def segments(path):
    """Path segments of a display path; parameters (and unresolved example expressions) become None."""
    out = []
    for s in path.strip('/').split('/'):
        if not s:
            continue
        out.append(None if re.search(r'[{}<>]|%s', s) else s.lower())
    return out


def matches(template, example):
    return len(template) == len(example) and all(a is None or b is None or a == b for a, b in zip(template, example))


def example_path(fragment):
    """Turns the URL expression of one example line into a path, with non-literal parts as {}."""
    s = fragment
    s = re.sub(r'["\']\s*\+\s*[^"\'+]+?\s*\+\s*["\']', '{}', s)    # "a/" + str(x) + "/b"
    s = re.sub(r'["\']\s*\+\s*[^"\'+]+$', '{}', s)                  # "a/" + x
    s = re.sub(r'%[sd]', '{}', s)
    s = re.split(r'["\'\s]', s)[0]
    return s


def raw_example_path(s):
    at = s.find('ServicesAPI')
    if at < 0:
        m = re.search(r'/API/V\d', s)
        if not m:
            return None
        at = m.start()
    return example_path(s[at:])


def normalize_example(raw):
    p = re.sub(r'^.*?ServicesAPI', '', raw)
    p = re.sub(r'^/+API(?=/)', '', '/' + p.lstrip('/'))
    p = re.sub(r'(%0[AD9])+', '', p.split('?')[0].split('#')[0], flags=re.I)
    p = re.sub(r'/+', '/', p).rstrip('/').rstrip('.')
    # Sample IDs (GUIDs, long hex) are example values, not path: never copy them.
    return '/'.join('{id}' if re.fullmatch(r'[0-9A-Fa-f-]{16,}', x) else x for x in p.split('/'))


def version_ranges(versions, order):
    idx = sorted(order.index(v) for v in set(versions))
    if len(idx) == len(order):
        return 'all'
    runs, start, prev = [], None, None
    for i in idx:
        if start is None:
            start = prev = i
        elif i == prev + 1:
            prev = i
        else:
            runs.append((start, prev))
            start = prev = i
    if start is not None:
        runs.append((start, prev))
    return ', '.join(order[a] if a == b else order[a] + '–' + order[b] for a, b in runs)


def md(text):
    return str(text).replace('|', '\\|').replace('\n', ' ')


def short(text, n=80):
    text = re.sub(r'\s+', ' ', str(text)).strip()
    return text if len(text) <= n else text[:n - 1] + '…'


# ------------------------------------------------------------------------------------------------------------ checks

class Findings:
    def __init__(self):
        self.items = []

    def add(self, page, check, severity, line, detail, subject=None, version=None, area=None, rel=None,
            endpoint=None):
        self.items.append({
            'check': check, 'severity': severity, 'version': version or page.version,
            'area': area if area is not None else page.area, 'page': rel if rel is not None else page.rel,
            'line': line, 'endpoint': endpoint if endpoint is not None else page.endpoint,
            'subject': subject or page.subject, 'detail': detail})


def check_heading_url(p, f):
    if not p.heads or not p.urls:
        return
    if len(p.heads) == 1:
        pairs = [(p.heads[0], p.urls[0])]
    elif len(p.heads) == len(p.urls):
        pairs = list(zip(p.heads, p.urls))
    else:
        return
    for (line, method, raw, _), (_, url, _) in pairs:
        hp, up = doc_path(raw), doc_path(url)
        if endpoint_key(method, hp) != endpoint_key(method, up):
            f.add(p, 'HEADING-URL', 'medium', line, 'heading `%s %s`, URL line `%s`' % (method, hp, up))


def path_typos(pages):
    """Answers {segment lower: intended} for rare path segments one or two edits away from a common one."""
    users = collections.defaultdict(set)
    spelled = {}
    for v in pages:
        for p in pages[v]:
            paths = [doc_path(h[2]) for h in p.heads] + [doc_path(u[1]) for u in p.urls]
            for path in paths:
                for s in path.strip('/').split('/'):
                    if s and not re.search(r'[{}<>]', s) and re.fullmatch(r'[A-Za-z][A-Za-z-]+', s):
                        users[s.lower()].add(p.subject)
                        spelled.setdefault(s.lower(), s)
    typos = dict(KNOWN_PATH_TYPOS)
    common = [s for s in users if len(users[s]) >= 3]
    for s in users:
        if len(users[s]) > 2 or len(s) < 5 or s in typos:
            continue
        for c in common:
            if c == s or frozenset((s, c)) in PATH_NOT_TYPOS or plural_pair(s, c):
                continue
            if len(users[c]) < 3 * len(users[s]):
                continue
            limit = 2 if len(s) >= 8 else 1
            if distance(s, c, limit) <= limit:
                typos[s] = spelled[c]
                break
    return typos


def check_path_typo(p, f, typos):
    found = collections.OrderedDict()
    for line, method, raw, _ in p.heads:
        for s in doc_path(raw).strip('/').split('/'):
            if s.lower() in typos:
                found.setdefault(s, {'line': line, 'where': set()})['where'].add('heading')
    for line, raw, _ in p.urls:
        for s in doc_path(raw).strip('/').split('/'):
            if s.lower() in typos:
                found.setdefault(s, {'line': line, 'where': set()})['where'].add('URL line')
    for s, info in found.items():
        pattern = re.compile(r'/' + re.escape(s) + r'(?=[/"\'?\s{]|$)', re.I)
        if any(pattern.search(t) for fence in p.fences for _, t in fence['body']):
            info['where'].add('examples')
        where = [w for w in ('heading', 'URL line', 'examples') if w in info['where']]
        if where == ['heading']:
            text, severity = 'heading only (documentation slip)', 'low'
        else:
            text, severity = ' and '.join(where) + ' (likely the served path)', 'high'
        f.add(p, 'PATH-TYPO', severity, info['line'], '`%s` (for `%s`) in %s' % (s, typos[s.lower()], text))


def url_problems(raw, kind):
    """Problems of one raw path. kind: heading, URL line or example."""
    problems = []
    body = re.sub(r'^https?://[^/]*', '', raw.strip())
    path = re.split(r'(?<!\{)\?', body)[0]
    if re.search(r'//', path):
        problems.append('doubled slash')
    if kind == 'heading':
        if re.match(r'^/?API/V\d', body):
            problems.append('`API/V…` without `/ServicesAPI`')
        elif re.match(r'^/?ServicesAPI', body):
            problems.append('heading carries the `/ServicesAPI` prefix')
        elif not body.startswith('/'):
            problems.append('no leading slash')
    elif kind == 'URL line':
        if re.match(r'^ServicesAPI/+V\d', body):
            problems.append('no `/API` segment after `/ServicesAPI`')
        elif not body.startswith('ServicesAPI'):
            problems.append('no `/ServicesAPI/API` root')
    trimmed = re.sub(r'(\s|<br\s*/?>)+$', '', path)
    if re.search(r'<br\s*/?>\s*$', path):
        problems.append('trailing HTML tag')
    if re.search(r'\s', re.sub(r'\{[^{}]*\}', '{}', trimmed)):
        problems.append('space inside the path')
    if re.search(r'%0[AD9]', trimmed, re.I):
        problems.append('URL-encoded line break or tab')
    if '\\' in trimmed:
        problems.append('stray backslash')
    if re.search(r'[.,;:]$', trimmed):
        problems.append('trailing punctuation')
    if re.search(r'/\{\?', trimmed):
        problems.append('query template `{?…}` written as a path segment')
    if trimmed.count('{') != trimmed.count('}'):
        problems.append('unbalanced braces')
    if re.search(r'[^\x00-\x7f]', trimmed):
        problems.append('non-ASCII character')
    if re.search(r'`|"|\'', trimmed):
        problems.append('stray quote or backtick')
    shown = path if kind == 'example' else body
    return problems, re.sub(r'(\s|<br\s*/?>)+$', '', shown)


def check_url_malformed(p, f, calls):
    seen = set()
    for line, method, raw, _ in p.heads:
        problems, shown = url_problems(raw, 'heading')
        for problem in problems:
            f.add(p, 'URL-MALFORMED', 'low', line, 'heading: %s (`%s`)' % (problem, short(shown, 90)))
    for line, raw, _ in p.urls:
        problems, shown = url_problems(raw, 'URL line')
        for problem in problems:
            severity = 'medium' if problem in ('doubled slash', 'no `/API` segment after `/ServicesAPI`',
                                               'no `/ServicesAPI/API` root', 'space inside the path') else 'low'
            f.add(p, 'URL-MALFORMED', severity, line, 'URL line: %s (`%s`)' % (problem, short(shown, 90)))
    for c in calls:
        problems, shown = url_problems(c['raw'], 'example')
        for problem in problems:
            if problem in ('doubled slash', 'space inside the path', 'URL-encoded line break or tab') \
                    and (problem, shown) not in seen:
                seen.add((problem, shown))
                f.add(p, 'URL-MALFORMED', 'medium', c['line'], 'example: %s (`%s`)' % (problem, short(shown, 90)))


def head_form(line):
    if re.match(r'^##\s+\*\*\*(GET|POST|PUT|DELETE|PATCH)\*\*\*\s', line):
        return None
    if not line.startswith('#'):
        return 'bare method line without heading markup'
    if '*' not in line:
        return 'method line without the usual emphasis'
    return 'method line in a non-standard form'


def example_calls(p):
    """Answers [{line, method, raw, path, kind}] for the API calls the page's code samples make."""
    calls = []
    for fence in p.fences:
        body = fence['body']
        text = '\n'.join(t for _, t in body)
        if re.search(r'(^|\n)\s*curl\b', text):
            m = re.search(r'(?:-X|--request)\s*[\'"]?([A-Za-z]+)', text)
            method = m.group(1).upper() if m else ('POST' if re.search(r'\s(-d|--data\S*)\s', text) else 'GET')
            for line, t in body:
                u = re.search(r'https?://\S+', t)
                if u and ('ServicesAPI' in u.group(0) or re.search(r'/API/V\d', u.group(0))):
                    raw = re.split(r'[\'"\s]', u.group(0))[0]
                    calls.append({'line': line, 'method': method, 'raw': raw, 'kind': 'cURL'})
                    break
            continue
        assigned = {}
        latest = None
        for line, t in body:
            if t.lstrip().startswith('#'):
                continue
            m = re.match(r'^\s*([A-Za-z_][\w.\[\]"\']*)\s*=\s*(.*)$', t)
            if m and ('ServicesAPI' in m.group(2) or re.search(r'/API/V\d', m.group(2))):
                raw = raw_example_path(m.group(2))
                if raw:
                    assigned[m.group(1)] = (line, raw)
                    latest = (line, raw)
            for c in re.finditer(r'\b(?:requests|session|sess|s)\.(get|post|put|delete|patch)\(\s*([^,)]*)', t):
                method, arg = c.group(1).upper(), c.group(2).strip()
                target = None
                if 'ServicesAPI' in arg or re.search(r'/API/V\d', arg):
                    target = (line, raw_example_path(arg))
                elif arg in assigned:
                    target = assigned[arg]
                elif re.fullmatch(r'[A-Za-z_]\w*', arg or '') and latest and len(assigned) == 1:
                    target = latest
                if target and target[1]:
                    calls.append({'line': target[0], 'method': method, 'raw': target[1], 'kind': 'Python'})
    for c in calls:
        c['path'] = normalize_example(c['raw'])
        c['segments'] = segments(c['path'])
    return calls


def check_method_line(p, f, calls):
    if not p.heads:
        if not p.urls:
            return      # a guide or a sample-code page, not an endpoint page
        methods = sorted({c['method'] for c in calls if not c['path'].lower().startswith('/v1/session')})
        line = p.urls[0][0]
        if methods:
            f.add(p, 'METHOD-LINE', 'medium', line, 'no method line; the method is only in the examples (%s)'
                  % ', '.join(methods))
        else:
            f.add(p, 'METHOD-LINE', 'high', line, 'no method line and no example shows the method')
        return
    if len(p.urls) == 1 and len(p.heads) > 1:
        forms = sorted({h[1] + ' ' + doc_path(h[2]) for h in p.heads})
        if len(forms) > 1:
            f.add(p, 'METHOD-LINE', 'medium', p.heads[1][0], 'several method lines (%s) for one URL line'
                  % '; '.join('`%s`' % x for x in forms))
    for line, method, raw, s in p.heads:
        form = head_form(s)
        if form:
            f.add(p, 'METHOD-LINE', 'low', line, form)


def release_templates(pages):
    out = []
    for p in pages:
        for line, method, raw, _ in p.heads:
            out.append((method, segments(doc_path(raw)), p.rel))
        for line, raw, _ in p.urls:
            for method in sorted({h[1] for h in p.heads}) or ['*']:
                out.append((method, segments(doc_path(raw)), p.rel))
        for method, path in p.endpoints:
            out.append((method, segments(path), p.rel))
    return out


def check_example_url(p, f, calls, templates):
    own = [(m, s) for m, s, rel in templates if rel == p.rel]
    others = [(m, s) for m, s, rel in templates if rel != p.rel]
    if not own:
        return
    reported = set()
    for c in calls:
        same_path = [m for m, s in own if matches(s, c['segments'])]
        if same_path:
            if c['method'] not in same_path and '*' not in same_path:
                detail = '%s example uses %s; the page documents %s' % (c['kind'], c['method'],
                                                                         '/'.join(sorted(set(same_path))))
                if detail not in reported:
                    reported.add(detail)
                    f.add(p, 'EXAMPLE-URL', 'high', c['line'], detail)
            continue
        if any(matches(s, c['segments']) and m in ('*', c['method']) for m, s in others):
            continue
        detail = '%s example calls `%s %s`; documented: %s' % (
            c['kind'], c['method'], short(c['path'], 90), '; '.join('`%s %s`' % e for e in p.endpoints) or 'none')
        if detail not in reported:
            reported.add(detail)
            f.add(p, 'EXAMPLE-URL', 'medium', c['line'], detail)


def json_problems(body):
    text = body.strip()
    try:
        json.loads(text)
        return []
    except ValueError as e:
        error = e
    problems = []
    try:
        _, end = json.JSONDecoder().raw_decode(text)
        if text[end:].strip():
            return ['several JSON values in one block']
    except ValueError:
        pass
    rest = re.sub(r'"(?:\\.|[^"\\\n])*"', '""', text)
    if re.search(r"'[^'\n]*'\s*:", rest) or re.search(r":\s*'[^'\n]*'", rest):
        problems.append('single-quoted strings (Python literal)')
    if re.search(r'\b(True|False|None)\b', rest):
        problems.append('Python `True`/`False`/`None`')
    if re.search(r'(^|\s)(//|#)', rest):
        problems.append('comments')
    if '...' in rest or '…' in rest:
        problems.append('`...` placeholder')
    if re.search(r',\s*[}\]]', rest):
        problems.append('trailing comma')
    if re.search(r'[{,]\s*[A-Za-z_]\w*\s*:', rest):
        problems.append('unquoted keys')
    if re.search(r'[“”‘’]', rest):
        problems.append('typographic quotes')
    if not problems:
        problems.append('not valid JSON (%s)' % error.msg.lower())
    return problems


def json_fences(p):
    for fence in p.fences:
        text = '\n'.join(t for _, t in fence['body']).strip()
        if text[:1] in ('{', '['):
            yield fence, text


def check_example_json(p, f):
    labelled = False
    for fence, text in json_fences(p):
        if fence['label'] == 'python' and not labelled:
            labelled = True
            f.add(p, 'EXAMPLE-JSON', 'low', fence['start'], 'JSON sample in a code fence labelled `python`')
        problems = json_problems(text)
        if problems:
            f.add(p, 'EXAMPLE-JSON', 'low', fence['start'], 'invalid JSON sample: ' + ', '.join(problems))


def field_typos(pages):
    users = collections.defaultdict(set)
    for v in pages:
        for p in pages[v]:
            for _, _, name, _, _, _ in p.field_rows():
                leaf = name.split('.')[-1]
                if re.fullmatch(r'[A-Za-z][A-Za-z0-9_]*', leaf):
                    users[leaf].add(p.subject)
    by_lower = collections.defaultdict(set)
    for n, u in users.items():
        by_lower[n.lower()] |= u
    common = [n for n in by_lower if len(by_lower[n]) >= 4]
    typos = {}
    for n in sorted(by_lower):
        count = len(by_lower[n])
        if count > 2 or len(n) < 7:
            continue
        for c in common:
            if c == n or plural_pair(n, c) or len(by_lower[c]) < 3 * count:
                continue
            if re.search(r'\d', n + c) or re.sub(r'[_-]', '', c) == re.sub(r'[_-]', '', n):
                continue
            if distance(n, c, 1) <= 1:
                typos[n] = c
                break
    return typos


def check_field_name(p, f, typos):
    samples = '\n'.join(t for fence in p.fences for _, t in fence['body'])
    for line, raw, name, _, _, t in p.field_rows():
        problems = []
        if ',' in name:
            problems.append('comma in the name')
        if re.search(r'\s', name):
            problems.append('space in the name')
        if any(name.count(a) != name.count(b) for a, b in ('[]', '()', '{}')):
            problems.append('unbalanced brackets')
        if '..' in name:
            problems.append('doubled dot')
        elif name.startswith('.') or name.endswith('.'):
            problems.append('stray dot')
        if re.search(r'[^\x00-\x7f]', name):
            problems.append('non-ASCII character')
        leaf = name.split('.')[-1]
        # A name the page's own samples also use is the API's spelling, however odd.
        if leaf.lower() in typos and not problems and not re.search(r'["\']%s["\']' % re.escape(leaf), samples):
            problems.append('likely misspelling of `%s`' % typos[leaf.lower()])
        for problem in problems:
            f.add(p, 'FIELD-NAME', 'medium', line, '`%s`: %s' % (short(name, 60), problem))


def response_fields(p):
    names = collections.OrderedDict()
    for line, raw, name, _, _, _ in p.field_rows(roles=('response',)):
        n = re.sub(r'\[\d*\]', '', name)
        if re.fullmatch(r'[A-Za-z_$@][\w$@-]*(\.[A-Za-z_$@][\w$@-]*)*', n) and not n.isdigit():
            names.setdefault(n, line)
    return names


def check_table_vs_example(p, f):
    table = response_fields(p)
    catalog = {n for n in table_fields(p.text)[1] if not n.isdigit()}
    if not table or not catalog:
        return
    sample = None
    for fence, text in json_fences(p):
        if not fence['after_response'] or fence['role'] in ('body', 'query', 'path', 'params', 'errors', 'curl'):
            continue
        try:
            value = json.loads(text)
        except ValueError:
            continue
        if isinstance(value, list) and value and isinstance(value[0], dict):
            value = value[0]
        if isinstance(value, dict) and value:
            sample = (fence, value)
            break
    if not sample:
        return
    fence, value = sample
    top = collections.OrderedDict((n.split('.')[0], line) for n, line in table.items())
    subs = collections.defaultdict(collections.OrderedDict)
    for n, line in table.items():
        parts = n.split('.')
        if len(parts) >= 2:
            subs[parts[0]].setdefault(parts[1], line)

    def compare(documented, keys, prefix, line_of):
        lower_doc = {d.lower(): d for d in documented}
        lower_keys = {k.lower(): k for k in keys}
        for k in keys:
            if k in documented:
                continue
            if k.lower() in lower_doc:
                f.add(p, 'TABLE-VS-EXAMPLE', 'medium', line_of(lower_doc[k.lower()]),
                      'case differs: table `%s%s`, sample `%s%s`' % (prefix, lower_doc[k.lower()], prefix, k))
            else:
                f.add(p, 'TABLE-VS-EXAMPLE', 'medium', fence['start'], 'sample key `%s%s` not in the table'
                      % (prefix, k))
        for d in documented:
            if d not in keys and d.lower() not in lower_keys:
                f.add(p, 'TABLE-VS-EXAMPLE', 'low', line_of(d), 'table field `%s%s` missing from the sample'
                      % (prefix, d))

    compare(list(top), list(value), '', lambda d: top.get(d, fence['start']))
    for parent, children in subs.items():
        inner = value.get(parent)
        if isinstance(inner, list) and inner and isinstance(inner[0], dict):
            inner = inner[0]
        if isinstance(inner, dict) and inner:
            compare(list(children), list(inner), parent + '.', lambda d, c=children: c.get(d, fence['start']))


def type_ok(t):
    n = re.sub(r'\s+', ' ', t.lower()).strip()
    return any(rx.match(n) for rx in TYPE_OK)


def check_type_vocab(p, f, vocab):
    for line, raw, name, t, _, _ in p.field_rows():
        vocab[t] += 1
        if type_ok(t):
            continue
        if not t:
            f.add(p, 'TYPE-VOCAB', 'low', line, 'no type given')
        elif re.search(r'\bor\b|/', t, re.I):
            f.add(p, 'TYPE-VOCAB', 'low', line, 'union written as free text: `%s`' % short(t, 50))
        else:
            f.add(p, 'TYPE-VOCAB', 'low', line, 'non-standard type `%s`' % short(t, 50))


def check_required_marker(p, f):
    legend_optional = re.search(r'\^\s*(-|indicates|means|=)\s*(indicates\s+)?optional', p.text, re.I)
    legend_either = re.search(r'\^\s*(is\s+)?required if', p.text, re.I)
    caret_line = None
    for line, raw, name, t, desc, table in p.field_rows():
        if table['role'] in ('response', 'codes'):
            continue
        cell = clean(raw)
        required, optional = '*' in cell, '^' in cell
        if optional and caret_line is None:
            caret_line = line
        if re.match(r'^\s*[*^]', cell):
            f.add(p, 'REQUIRED-MARKER', 'low', line, '`%s`: marker in front of the name' % short(name, 50))
        if required and optional:
            f.add(p, 'REQUIRED-MARKER', 'medium', line, '`%s`: marked both required and optional' % short(name, 50))
        if required:
            first = re.split(r'<br\s*/?>', desc, maxsplit=1)[0]
            first = re.sub(r'<[^>]+>', '', first)
            if re.search(r'\boptional\b', first, re.I) and not re.search(r'\b(required|mandatory)\b', first,
                                                                         re.I):
                f.add(p, 'REQUIRED-MARKER', 'medium', line, '`%s`: marked required, described as optional'
                      % short(name, 50))
            elif re.search(r'\bdefault\b', first, re.I) and not re.search(r'\b(required|mandatory)\b', first,
                                                                          re.I):
                f.add(p, 'REQUIRED-MARKER', 'medium', line, '`%s`: marked required, but has a default'
                      % short(name, 50))
    if caret_line is not None:
        if legend_either:
            f.add(p, 'REQUIRED-MARKER', 'low', caret_line,
                  '`^` means "one of these is required" here, "optional" on other pages')
        elif not legend_optional:
            f.add(p, 'REQUIRED-MARKER', 'low', caret_line, '`^` marker used without a legend')


def check_section_names(p, f, canonical, variants):
    for line, level, title in p.sections:
        role = heading_role(title)
        if role is None:
            continue
        n = norm_heading(re.sub(r'\(.*$', '', title)) or norm_heading(title)
        variants[role][title.strip()] += 1
        if '：' in title:
            f.add(p, 'SECTION-NAMES', 'low', line, 'heading `%s` uses a full-width colon' % short(title, 60))
        usual, usual_title = canonical[role]
        if n != usual:
            f.add(p, 'SECTION-NAMES', 'low', line, 'heading `%s` (usual: `%s`)' % (short(title, 60), usual_title))


def date_format(value):
    m = re.match(r'^(\d{1,4})[/.-](\d{1,2})[/.-](\d{1,4})', value)
    if not m:
        return 'other'
    a, b, c = (int(x) for x in m.groups())
    if len(m.group(1)) == 4:
        return 'YYYY/MM/DD'
    if a > 12 and b <= 12:
        return 'DD/MM/YYYY'
    if b > 12 and a <= 12:
        return 'MM/DD/YYYY'
    return 'ambiguous'


def page_date(p):
    for i, line in enumerate(p.lines, 1):
        if p.code[i - 1]:
            continue
        m = re.search(r'\*\*\s*Version\s*:?\s*\*\*\s*:?\s*(.*)$', line) or \
            re.match(r'^\s*>\s*Version\s*:\s*(.*)$', line)
        if m:
            return i, m.group(1).strip()
    return None, None


def check_doc_dates(pages, f, date_stats):
    for v, plist in pages.items():
        counts = collections.Counter()
        dated = []
        for p in plist:
            line, value = page_date(p)
            if line is None:
                continue
            fmt = date_format(value)
            counts[fmt] += 1
            dated.append((p, line, value, fmt))
        date_stats[v] = counts
        major = 'DD/MM/YYYY' if counts['DD/MM/YYYY'] > counts['MM/DD/YYYY'] else 'MM/DD/YYYY'
        minor = 'MM/DD/YYYY' if major == 'DD/MM/YYYY' else 'DD/MM/YYYY'
        for p, line, value, fmt in dated:
            if fmt == minor and counts[major]:
                f.add(p, 'DOC-DATE', 'low', line, '%s date in a release that mostly writes %s' % (minor, major))
            elif fmt == 'YYYY/MM/DD':
                f.add(p, 'DOC-DATE', 'low', line, 'YYYY/MM/DD date; the other pages use DD/MM or MM/DD')
            elif fmt == 'other':
                f.add(p, 'DOC-DATE', 'low', line, 'Version line holds no date')


def check_error_codes(p, f):
    if not p.is_endpoint:
        return
    documented = set()
    for t in p.tables:
        h = t['header'] or []
        code_table = t['role'] == 'codes' or any('code' in x for x in h)
        for line, cells in t['rows']:
            first = clean(cells[0]) if cells else ''
            if re.fullmatch(r'\d{3,6}', first) and (code_table or first.startswith('79')):
                documented.add(first)
    used = collections.OrderedDict()
    for fence in p.fences:
        for line, text in fence['body']:
            for code in re.findall(r'\b(79\d{4})\b', text):
                used.setdefault(code, line)
    for i, text in enumerate(p.lines, 1):
        if not p.code[i - 1] and re.match(r'^(    |\t)', text):
            for code in re.findall(r'\b(79\d{4})\b', text):
                used.setdefault(code, i)
    if documented:
        for code, line in used.items():
            if code not in documented:
                f.add(p, 'ERROR-CODES', 'medium', line, 'example status `%s` missing from the page\'s code table'
                      % code)
        return
    has_errors = any(section_role(t) in ('errors', 'codes') for _, _, t in p.sections)
    codes = set(re.findall(r'\b(79\d{4})\b', p.text)) - {'790200'}
    if not has_errors and not codes:
        f.add(p, 'ERROR-CODES', 'low', (p.heads[0][0] if p.heads else p.urls[0][0]),
              'no error response documented (no code table, no error example)')


def check_auth_label(p, f):
    bearer = None
    for t in p.tables:
        if 'in' in (t['header'] or []) or 'authentication' in t['section'].lower():
            for line, cells in t['rows']:
                if any('bearer' in c.lower() for c in cells):
                    bearer = line
                    break
        if bearer:
            break
    if not bearer:
        return
    token_header = any(field_name(cells[0]).lower() == 'token' for t in p.tables for _, cells in t['rows'] if cells) \
        or re.search(r'''["']token["']\s*\]?\s*[:=]|-H\s*["']token:''', p.text, re.I)
    if token_header and not re.search(r'Authorization["\']?\s*[:=]\s*["\']?Bearer', p.text, re.I):
        f.add(p, 'AUTH-LABEL', 'low', bearer, '"Bearer Authentication" label; the token goes in a `token` header')


LINK = re.compile(r'\[([^\]]*)\]\(\s*(<[^>]+>|[^()\s]+(?:\([^()\s]*\)[^()\s]*)*)\s*(?:"[^"]*")?\)')
GITHUB = re.compile(r'^https?://github\.com/NetBrainAPI/NetBrain-REST-API-([^/]+)/(blob|tree|raw)/([^/]+)/?(.*)$', re.I)


def slug(title):
    t = re.sub(r'<[^>]+>', '', title).strip().lower()
    t = re.sub(r'[^\w\- ]', '', t)
    return t.replace(' ', '-')


def link_targets(lines, code):
    for i, line in enumerate(lines, 1):
        if code and code[i - 1]:
            continue
        for m in LINK.finditer(line):
            yield i, m.group(2).strip('<>')


def check_links(version, readme_lines, pages, files_of, dirs_of, f, order):
    """README index entries, links inside pages, and pages the README does not list."""
    files, dirs = files_of[version], dirs_of[version]
    readme_page = PseudoPage(version, 'README.md')
    listed = set()
    readme_links = list(link_targets(readme_lines, None))
    branches = collections.Counter()
    for _, url in readme_links:
        m = GITHUB.match(url)
        if m and m.group(1).lower() == version.lower():
            branches[m.group(3)] += 1
    usual_branch = sorted(branches.items(), key=lambda x: (-x[1], x[0]))[0][0] if branches else None

    def github(page, line, url):
        m = GITHUB.match(url)
        if not m:
            return
        repo, kind, branch, path = m.group(1), m.group(2), m.group(3), urllib.parse.unquote(m.group(4))
        path = path.split('#')[0].split('?')[0].rstrip('/')
        if repo.lower() != version.lower():
            page_add(page, 'low', line, 'links into another release\'s repository (`%s`)' % repo)
        elif usual_branch and branch != usual_branch:
            page_add(page, 'low', line, 'links to branch `%s`; the README index uses `%s`' % (branch, usual_branch))
        target = next((v for v in order if v.lower() == repo.lower()), None)
        if target is None:
            return
        if page is readme_page and path.startswith(DOCS + '/'):
            listed.add(path[len(DOCS) + 1:])
        exists = path in files_of[target] if kind != 'tree' else (path in dirs_of[target] or path == '')
        if not exists:
            where = '' if target == version else ' (in the linked `%s` repository)' % target
            page_add(page, 'medium', line, 'link target missing%s: `%s`' % (where, short(path, 110)))

    def page_add(page, severity, line, detail):
        f.add(page, 'LINKS', severity, line, detail)

    for line, url in readme_links:
        github(readme_page, line, url)
    for p in pages:
        for line, url in link_targets(p.lines, p.code):
            if url.startswith('#'):
                anchors = {slug(t) for _, _, t in p.sections} | {slug(h[3].lstrip('#').strip()) for h in p.heads} \
                    | {a.lower() for a in re.findall(r'<a\s+(?:name|id)\s*=\s*"?([^">\s]+)', p.text)}
                if urllib.parse.unquote(url[1:]).lower() not in anchors:
                    page_add(p, 'low', line, 'anchor `%s` not found on the page' % short(url, 80))
            elif re.match(r'^https?://', url):
                github(p, line, url)
            elif not re.match(r'^(mailto|ftp):', url):
                path = urllib.parse.unquote(url.split('#')[0].split('?')[0])
                full = os.path.normpath(os.path.join(DOCS, os.path.dirname(p.rel), path)).replace(os.sep, '/')
                if path and full not in files and full not in dirs:
                    page_add(p, 'medium', line, 'relative link target missing: `%s`' % short(path, 110))
    for p in pages:
        if p.rel not in listed:
            f.add(p, 'LINKS', 'low', 1, 'page not listed in the README index')


class PseudoPage:
    """Stands in for a page when a finding concerns the README or a missing page."""

    def __init__(self, version, rel, area='(repository)', endpoint='', subject=None):
        self.version, self.rel, self.area, self.endpoint = version, rel, area, endpoint
        self.subject = subject or 'page ' + rel.lower()


def check_duplicates(pages, f):
    for v, plist in pages.items():
        by_key = collections.defaultdict(list)
        for p in plist:
            for method, path in p.endpoints:
                by_key[endpoint_key(method, path)].append(p)
        for key in sorted(by_key):
            group = sorted({p.rel: p for p in by_key[key]}.values(), key=lambda p: p.rel)
            if len(group) > 1:
                method, path = next(e for e in group[0].endpoints if endpoint_key(*e) == key)
                for p in group:
                    f.add(p, 'DUPLICATES', 'medium', p.heads[0][0] if p.heads else 1,
                          'several pages of one release document it', subject=key, endpoint=method + ' ' + path)


def check_gaps(sources, order, pages, f):
    catalog = {v: read_version(os.path.join(sources, v)) for v in order}
    for key in sorted({k for v in order for k in catalog[v]}):
        present = [i for i, v in enumerate(order) if key in catalog[v]]
        for i in range(present[0] + 1, present[-1]):
            if order[i] in catalog and key not in catalog[order[i]]:
                before = max(j for j in present if j < i)
                after = min(j for j in present if j > i)
                e = catalog[order[before]][key]
                f.add(None, 'GAPS', 'medium', 0, 'missing between %s and %s' % (order[before], order[after]),
                      subject=key, version=order[i], area=e['area'], rel='(no page)',
                      endpoint=e['method'] + ' ' + e['path'])
    areas = {v: {p.area for p in pages[v]} for v in order}
    for area in sorted({a for v in order for a in areas[v]}):
        present = [i for i, v in enumerate(order) if area in areas[v]]
        for i in range(present[0] + 1, present[-1]):
            if area not in areas[order[i]]:
                before = order[max(j for j in present if j < i)]
                keys = {k for k, e in catalog[before].items() if e['area'] == area}
                if keys and keys <= set(catalog[order[i]]):
                    severity, detail = 'low', 'area folder `%s` absent; its endpoints are filed elsewhere' % area
                else:
                    severity, detail = 'medium', 'whole area folder `%s` missing' % area
                f.add(None, 'GAPS', severity, 0, detail, subject='area ' + area, version=order[i], area=area,
                      rel='(no folder)', endpoint='')


def check_prose_typos(p, f):
    words = [(w, re.compile(r'(?<![A-Za-z])' + re.escape(w) + r'(?:e?s)?(?![a-z])')) for w in PROSE_TYPOS]
    for w, rx in words:
        if rx.search(os.path.basename(p.rel)):
            f.add(p, 'PROSE-TYPO', 'low', 0, '`%s` (for `%s`) in the page name' % (w, PROSE_TYPOS[w]))
    for i, line in enumerate(p.lines, 1):
        if p.code[i - 1]:
            continue
        for w, rx in words:
            if rx.search(line):
                f.add(p, 'PROSE-TYPO', 'low', i, '`%s` (for `%s`)' % (w, PROSE_TYPOS[w]))


PRIVATE_IP = re.compile(r'^(10\.\d+\.\d+\.\d+|192\.168\.\d+\.\d+|172\.(1[6-9]|2\d|3[01])\.\d+\.\d+)(:\d+)?$')


def secret_kinds(text):
    kinds = []
    if re.search(r'''(?i)(token["']?\s*\]?\s*[:=]\s*|token:\s*)["']?[0-9a-f]{8}-[0-9a-f]{4}-''', text):
        kinds.append('sample token')
    if re.search(r'(?i)postman-token', text):
        kinds.append('Postman token')
    for m in re.finditer(r'''(?i)["']?(password|passwd|pwd|client_secret)["']?\s*[:=]\s*["']([^"'\n]*)["']''', text):
        value = m.group(2).strip()
        if value and not re.fullmatch(r'(?i)[<{\[*x.\s]+.*|.*(your|password|xxx|\*\*\*).*', value):
            kinds.append('literal password')
            break
    for m in re.finditer(r'https?://([^/\s"\'\\]+)', text):
        host = m.group(1)
        if PRIVATE_IP.match(host):
            kinds.append('private IP address')
        elif re.search(r'[a-z]', host, re.I) and '.' in host and \
                not re.search(r'(?i)example\.|localhost|ip.?address|your|<|\{|netbrain.?web|^github\.com$|'
                              r'readthedocs|^www\.netbraintech\.com$', host):
            kinds.append('host name')
    return sorted(set(kinds), key=SECRET_KINDS.index)


def check_secrets(p, f, totals):
    seen = set()
    for fence in p.fences:
        for line, text in fence['body']:
            for kind in secret_kinds(text):
                totals[kind] += 1
                if kind not in seen:
                    seen.add(kind)
                    f.add(p, 'EXAMPLE-SECRETS', 'medium' if kind == 'literal password' else 'low', line,
                          'example carries a %s' % kind)


# ------------------------------------------------------------------------------------------------------- the report

def group(items, order):
    groups = collections.OrderedDict()
    for o in items:
        key = (o['check'], o['subject'], o['detail'])
        groups.setdefault(key, []).append(o)
    ids = {}
    out = []
    for (check, subject, detail), occ in groups.items():
        digest = hashlib.sha1(('%s|%s|%s' % (check, subject, detail)).encode('utf-8')).hexdigest()
        n = 6
        while (check + '-' + digest[:n]) in ids and ids[check + '-' + digest[:n]] != (check, subject, detail):
            n += 1
        gid = check + '-' + digest[:n]
        ids[gid] = (check, subject, detail)
        occ.sort(key=lambda o: (order.index(o['version']), o['page'], o['line']))
        latest = occ[-1]
        out.append({'id': gid, 'check': check, 'subject': subject, 'detail': detail,
                    'pages': sorted({short_name(os.path.basename(o['page'])) for o in occ}),
                    'severity': min((o['severity'] for o in occ), key=SEVERITY_ORDER.get),
                    'versions': sorted({o['version'] for o in occ}, key=order.index),
                    'endpoint': latest['endpoint'], 'page': latest['page'], 'area': latest['area'],
                    'occurrences': occ})
    out.sort(key=lambda g: (list(CHECKS).index(g['check']), g['id']))
    return out


def read_known(path, order, sources):
    data = json.load(open(path, encoding='utf-8'))
    entries = data['defects'] if isinstance(data, dict) else data
    required = ('id', 'category', 'severity', 'versions', 'endpoint', 'summary', 'evidence', 'impact', 'sdkHandling')
    seen = set()
    problems = []
    for e in entries:
        for k in required:
            if k not in e:
                problems.append('%s: missing %s' % (e.get('id', '?'), k))
        if e.get('id') in seen:
            problems.append('%s: duplicate id' % e['id'])
        seen.add(e.get('id'))
        if e.get('severity') not in SEVERITY_ORDER:
            problems.append('%s: severity %r' % (e.get('id'), e.get('severity')))
        versions = e.get('versions')
        if versions != 'all' and (not isinstance(versions, list) or any(v not in order for v in versions)):
            problems.append('%s: versions %r' % (e.get('id'), versions))
        for ev in e.get('evidence', []):
            if ev.startswith('repository metadata'):
                continue
            m = re.match(r'^([^/]+)/(.+):(\d+)$', ev)
            if not m or m.group(1) not in order:
                problems.append('%s: evidence %r' % (e.get('id'), ev))
                continue
            file = os.path.join(sources, m.group(1), DOCS if m.group(2) != 'README.md' else '', m.group(2))
            if not os.path.isfile(file):
                problems.append('%s: no file for %r' % (e.get('id'), ev))
                continue
            count = sum(1 for _ in open(file, encoding='utf-8', errors='replace'))
            if not 1 <= int(m.group(3)) <= count:
                problems.append('%s: line out of range in %r' % (e.get('id'), ev))
    if problems:
        raise SystemExit('schema/upstream-defects.json: ' + '; '.join(problems))
    return sorted(entries, key=lambda e: e['id'])


def known_versions(e, order):
    return list(order) if e['versions'] == 'all' else sorted(e['versions'], key=order.index)


def write_csv(path, groups, known, order):
    rows = []
    for g in groups:
        merged = collections.OrderedDict()
        for o in g['occurrences']:
            merged.setdefault((o['area'], o['page'], o['line'], o['endpoint']), []).append(o['version'])
        for (area, page, line, endpoint), versions in merged.items():
            rows.append([g['id'], g['check'], g['severity'], ' '.join(sorted(set(versions), key=order.index)), area,
                         page, line, endpoint, g['detail']])
    for e in known:
        for ev in e['evidence']:
            m = re.match(r'^([^/]+)/(.+):(\d+)$', ev)
            if m:
                page = m.group(2)
                area = page.split('/')[0] if '/' in page else '(top level)'
                rows.append([e['id'], 'REVIEWED:' + e['category'], e['severity'], m.group(1), area, page,
                             int(m.group(3)), e['endpoint'], e['summary']])
            else:
                rows.append([e['id'], 'REVIEWED:' + e['category'], e['severity'],
                             ' '.join(known_versions(e, order)), '(repository)', ev, 0, e['endpoint'], e['summary']])
    with open(path, 'w', encoding='utf-8', newline='') as fh:
        w = csv.writer(fh, lineterminator='\n')
        w.writerow(['ID', 'Check', 'Severity', 'Versions', 'Area', 'Page', 'Line', 'Endpoint', 'Detail'])
        for r in rows:
            w.writerow(r)


def severity_mix(severities):
    c = collections.Counter(severities)
    return ', '.join('%s %d' % (s, c[s]) for s in ('high', 'medium', 'low') if c[s])


def write_report(path, order, pins, groups, known, stats):
    out = []
    w = out.append
    by_check = collections.OrderedDict((c, [g for g in groups if g['check'] == c]) for c in CHECKS)
    w('<!-- This Source Code Form is subject to the terms of the Mozilla Public\nLicense, v. 2.0. If a copy of the MPL was not distributed with this\nfile, You can obtain one at https://mozilla.org/MPL/2.0/.\nSPDX-FileCopyrightText: 2026 Community NetBrain contributors\nSPDX-License-Identifier: MPL-2.0 -->\n')
    w('<!-- Generated by tools/regenerate-catalog.sh. Do not edit. -->\n')
    w('# NetBrain REST API: upstream defects\n')
    w('What is wrong with NetBrain\'s REST API and its documentation, as far as the documentation shows it. We read '
      'the documentation repositories of all %d releases (%s to %s) at the commits pinned in '
      '`tools/netbrain-sources.lock`, every endpoint page of every release. Two sources feed this report: mechanical '
      'checks that `tools/NetBrainApiExtract/netbrain_api_defects.py` runs over every page (each finding grouped '
      'across releases, with a stable ID), and reviewed findings that a person confirmed against the pages, kept in '
      '`schema/upstream-defects.json` (behaviour, semantics, and prose that contradicts the examples). NetBrain\'s '
      'text is not reproduced: the report names paths, field names, page names and status codes, and describes '
      'everything else in our own words. Sample tokens, passwords and hosts from their examples are counted, never '
      'copied. Every occurrence, with page and line, is in [upstream-defects.csv](upstream-defects.csv).\n'
      % (len(order), order[0], order[-1]))
    w('## Summary\n')
    w('| Category | Defects | Occurrences | Releases affected | Severity mix |')
    w('|---|--:|--:|--:|---|')
    categories = collections.OrderedDict()
    for e in known:
        categories.setdefault('Reviewed: ' + e['category'], []).append(e)
    for name, entries in categories.items():
        releases = {v for e in entries for v in known_versions(e, order)}
        w('| %s | %d | %d | %d | %s |' % (md(name), len(entries), sum(len(e['evidence']) for e in entries),
                                         len(releases), severity_mix(e['severity'] for e in entries)))
    total_defects, total_occ = len(known), sum(len(e['evidence']) for e in known)
    for check, gs in by_check.items():
        occ = sum(len(g['occurrences']) for g in gs)
        releases = {v for g in gs for v in g['versions']}
        total_defects += len(gs)
        total_occ += occ
        w('| %s | %d | %d | %d | %s |' % (check, len(gs), occ, len(releases),
                                         severity_mix(g['severity'] for g in gs)))
    w('| **Total** | **%d** | **%d** | | |' % (total_defects, total_occ))
    w('')
    w('An occurrence is one page of one release (for reviewed findings: one piece of evidence). A defect is the same '
      'finding on the same endpoint, counted once however many releases repeat it.\n')

    w('## Reviewed findings\n')
    w('Confirmed by reading the pages; each piece of evidence is `<release>/<page path>:<line>`, the page path '
      'relative to the release\'s `REST APIs Documentation` folder. The file is `schema/upstream-defects.json`; '
      'regeneration checks that every cited line exists.\n')
    for e in known:
        w('### %s: %s\n' % (e['id'], md(e['endpoint'])))
        w('- **Severity:** %s. **Category:** %s.' % (e['severity'], md(e['category'])))
        w('- **Releases:** %s' % version_ranges(known_versions(e, order), order))
        w('- **Summary:** %s' % md(e['summary']))
        w('- **Impact:** %s' % md(e['impact']))
        w('- **SDK handling:** %s' % md(e['sdkHandling']))
        w('- **Evidence:** ' + ', '.join('`%s`' % md(x) for x in e['evidence']))
        w('')

    w('## Mechanical findings\n')
    w('One subsection per check. Within a check, defects are sorted by how many releases they span; where a check '
      'has more than %d, the %d most widespread are shown and the rest are in the CSV.\n' % (TOP, TOP))
    for check, gs in by_check.items():
        occ = sum(len(g['occurrences']) for g in gs)
        w('### %s\n' % check)
        w('%s %d defects, %d occurrences.\n' % (CHECKS[check], len(gs), occ))
        if check == 'TYPE-VOCAB':
            w('Type names used in field tables, all releases together (one count per table row per release):\n')
            w('| Type | Rows | Flagged |')
            w('|---|--:|---|')
            for t, n in sorted(stats['vocab'].items(), key=lambda x: (-x[1], x[0])):
                w('| %s | %d | %s |' % ('`%s`' % md(short(t, 50)) if t else '(empty)', n, '' if type_ok(t) else 'yes'))
            w('')
        if check == 'SECTION-NAMES':
            w('Heading wordings per section (all releases together); the first one is the usual wording:\n')
            w('| Section | Wordings | Uses |')
            w('|---|---|--:|')
            for role in sorted(stats['variants']):
                for title, n in sorted(stats['variants'][role].items(), key=lambda x: (-x[1], x[0])):
                    w('| %s | `%s` | %d |' % (role, md(short(title, 70)), n))
            w('')
        if check == 'DOC-DATE':
            w('"Version" date formats per release (ambiguous: both numbers are 12 or less):\n')
            w('| Release | MM/DD/YYYY | DD/MM/YYYY | ambiguous | YYYY/MM/DD | other |')
            w('|---|--:|--:|--:|--:|--:|')
            for v in order:
                c = stats['dates'][v]
                w('| %s | %d | %d | %d | %d | %d |' % (v, c['MM/DD/YYYY'], c['DD/MM/YYYY'], c['ambiguous'],
                                                      c['YYYY/MM/DD'], c['other']))
            w('')
        if check == 'ERROR-CODES':
            w('Endpoint pages with a response-code table, per release (the HTTP column maps each body code to an '
              'HTTP status):\n')
            w('| Release | Endpoint pages | With a code table | With an HTTP column |')
            w('|---|--:|--:|--:|')
            for v in order:
                w('| %s | %d | %d | %d |' % ((v,) + stats['codes'][v]))
            w('')
        if check == 'EXAMPLE-SECRETS':
            w('Lines in code samples, all releases together: ' + ', '.join(
                '%s %d' % (k, stats['secrets'][k]) for k in SECRET_KINDS) + '.\n')
        if not gs:
            continue
        ranked = sorted(gs, key=lambda g: (-len(g['versions']), -len(g['occurrences']),
                                           SEVERITY_ORDER[g['severity']], g['id']))
        shown = ranked[:TOP]
        w('| ID | Severity | Endpoint or page | Releases | Detail |')
        w('|---|---|---|---|---|')
        for g in shown:
            where = '`%s`' % g['endpoint'] if g['endpoint'] else md(g['page'])
            if g['endpoint'] and g['page'] not in ('(no page)', '(no folder)'):
                where += '<br>' + md(g['page'])
            detail = g['detail']
            if check == 'DUPLICATES':
                detail += ': ' + '; '.join(g['pages'])
            w('| %s | %s | %s | %s | %s |' % (g['id'], g['severity'], where,
                                             version_ranges(g['versions'], order), md(detail)))
        if len(gs) > TOP:
            w('\n%d more in [upstream-defects.csv](upstream-defects.csv).' % (len(gs) - TOP))
        w('')
    with open(path, 'w', encoding='utf-8', newline='\n') as fh:
        fh.write('\n'.join(out).rstrip('\n') + '\n')


# --------------------------------------------------------------------------------------------------------------- run

def run(sources, pins):
    order = [v for v, _, _ in pins]
    pages = read_pages(sources, order)
    files_of = {v: release_files(os.path.join(sources, v)) for v in order}
    dirs_of = {v: {'/'.join(x.split('/')[:k]) for x in files_of[v] for k in range(1, x.count('/') + 1)}
               for v in order}
    f = Findings()
    stats = {'vocab': collections.Counter(), 'variants': collections.defaultdict(collections.Counter),
             'dates': {}, 'secrets': collections.Counter(), 'codes': {}}

    typos = path_typos(pages)
    names = field_typos(pages)
    heading_counts = collections.defaultdict(collections.Counter)
    raw_titles = collections.defaultdict(collections.Counter)
    for v in order:
        for p in pages[v]:
            for _, _, title in p.sections:
                role = heading_role(title)
                if role is not None:
                    n = norm_heading(re.sub(r'\(.*$', '', title)) or norm_heading(title)
                    heading_counts[role][n] += 1
                    raw_titles[(role, n)][title.strip()] += 1
    canonical = {}      # role -> (normalized usual wording, its most common spelling)
    for role, counts in heading_counts.items():
        usual = sorted(counts.items(), key=lambda x: (-x[1], x[0]))[0][0]
        canonical[role] = (usual, sorted(raw_titles[(role, usual)].items(), key=lambda x: (-x[1], x[0]))[0][0])

    for v in order:
        templates = release_templates(pages[v])
        for p in pages[v]:
            calls = example_calls(p)
            check_heading_url(p, f)
            check_path_typo(p, f, typos)
            check_url_malformed(p, f, calls)
            check_method_line(p, f, calls)
            check_example_url(p, f, calls, templates)
            check_example_json(p, f)
            check_field_name(p, f, names)
            check_table_vs_example(p, f)
            check_type_vocab(p, f, stats['vocab'])
            check_required_marker(p, f)
            check_section_names(p, f, canonical, stats['variants'])
            check_error_codes(p, f)
            check_auth_label(p, f)
            check_prose_typos(p, f)
            check_secrets(p, f, stats['secrets'])
        readme = os.path.join(sources, v, 'README.md')
        readme_lines = open(readme, encoding='utf-8', errors='replace').read().splitlines() \
            if os.path.isfile(readme) else []
        check_links(v, readme_lines, pages[v], files_of, dirs_of, f, order)
        for i, line in enumerate(readme_lines, 1):
            for w in PROSE_TYPOS:
                if re.search(r'(?<![A-Za-z])' + re.escape(w) + r'(?:e?s)?(?![a-z])', line):
                    f.add(PseudoPage(v, 'README.md'), 'PROSE-TYPO', 'low', i, '`%s` (for `%s`)' % (w, PROSE_TYPOS[w]))
    for v in order:
        endpoint_pages = [p for p in pages[v] if p.is_endpoint]
        with_codes = [p for p in endpoint_pages if any(heading_role(t) == 'codes' for _, _, t in p.sections)]
        with_http = [p for p in with_codes if any('http' in (t['header'] or []) for t in p.tables)]
        stats['codes'][v] = (len(endpoint_pages), len(with_codes), len(with_http))
    check_doc_dates(pages, f, stats['dates'])
    check_duplicates(pages, f)
    check_gaps(sources, order, pages, f)
    for o in f.items:
        if o['page'] is None:
            o['page'] = ''
    return order, group(f.items, order), stats


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument('--sources', required=True)
    parser.add_argument('--lock', required=True)
    parser.add_argument('--known', required=True)
    parser.add_argument('--report', required=True)
    parser.add_argument('--csv', required=True)
    args = parser.parse_args()
    pins = read_lock(args.lock)
    order, groups, stats = run(args.sources, pins)
    known = read_known(args.known, order, args.sources)
    write_csv(args.csv, groups, known, order)
    write_report(args.report, order, pins, groups, known, stats)
    counts = collections.Counter(g['check'] for g in groups)
    print('%d reviewed, %d mechanical defects (%d occurrences); ' % (
        len(known), len(groups), sum(len(g['occurrences']) for g in groups))
        + ', '.join('%s=%d' % (c, counts[c]) for c in CHECKS))


if __name__ == '__main__':
    main()
