<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Third-party notices

The SDK and module depend on these packages, under their own licences:

| Package | Licence |
|---|---|
| Microsoft.Extensions.DependencyInjection, .Http, .Logging(.Abstractions), .Options | MIT |
| Microsoft.Extensions.Http.Resilience, Polly | MIT, BSD-3-Clause |
| System.Management.Automation (reference only; supplied by PowerShell at run time) | MIT |

NetBrain's REST API documentation is not included. The files under `schema/` and `docs/api-versions.*` hold facts read
from it (methods, paths, page names, field names) at the commits in `tools/netbrain-sources.lock`.
