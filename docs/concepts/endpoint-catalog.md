<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# The endpoint catalog

The project reads NetBrain's REST documentation of every release, pinned by commit, into a catalog of each endpoint
and the families that document it. The catalog ships inside the SDK, so it is the same data offline as on the
[endpoints by release](../api-versions.md) page.

It does two jobs:

- **It checks calls.** `SendAsync` in C# and `Invoke-NBApi` in PowerShell check a call against the catalog for the
  server's family before sending it, so a call your release does not document is refused here, with a clear message,
  rather than by an obscure error from the server.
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
