<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# The endpoint catalog

The project reads NetBrain's REST documentation of every release, pinned by commit, into a catalog of each endpoint
and the families that document it. The catalog ships inside the SDK, so it is the same data offline as on the
[endpoints by release](../api-versions.md) page.

It does two jobs, and [SDK coverage by release](../sdk-coverage.md) shows which documented calls the SDK and module
cover:

- **It checks calls.** Every call, typed or sent with `SendAsync` in C# and `Invoke-NBApi` in PowerShell, is checked
  against the exact release your server reports before it is sent, so a call that release does not document is
  refused here (kind `NotSupported`, naming the release that added it) rather than by an obscure error from the
  server. In C#, `WithReleaseCheck(false)` turns the check off for a server running ahead of its documentation.
- **It answers questions.** Which release first documents a call; what one release adds over another.

## In C#

`NetBrainClient.Catalog` is a `NetBrainEndpointCatalog`: `Find` an endpoint by method and path, list `For` a
family, or query `Endpoints` with LINQ.

- Guide: [Support several NetBrain releases](../guides/dotnet/several-releases.md)
- Advanced: [Write for several releases](../advanced/dotnet/release-families.md)

## In PowerShell

```powershell
Get-NBApiEndpoint -Area 'Devices Management'
```

- Lesson: [5. Automate](../learn/powershell/05-automate.md)
- Advanced: [Scripts for several releases](../advanced/powershell/several-releases.md)

The reasoning is in [ADR 0003](../adr/0003-upstream-pinning.md).
