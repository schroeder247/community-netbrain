<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# NetBrain's own documentation

NetBrain's documentation disagrees with itself in thousands of places: a heading names one path and the example calls
another, a table spells a field one way and the example another, a status code means two things. Each defect the
project found and confirmed is recorded, with the evidence and how the SDK copes, in
[defects in NetBrain's documentation](../upstream-defects.md).

Where pages disagree, the SDK reads both spellings, or sends the call where the examples send it and falls back on
HTTP 404 to where the heading says. At Information level the SDK logs a call moved to another path, so you can see
when a fallback was used.

NetBrain's documentation carries no licence, so none of its text is copied here; facts are cited by release, page
and line.
