<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Community NetBrain

An unofficial .NET SDK and PowerShell module for the NetBrain REST API, from NetBrain 7.1 to R13. One client works
with every release: it asks the server which release it runs and uses that release's form of each call.

## Where to start

| You are | You use | Start here |
|---|---|---|
| A NetBrain administrator who scripts in PowerShell | The `Community.NetBrain` module: 208 commands, help with examples for each | [Learn PowerShell with NetBrain](docs/learn/powershell/index.md) |
| A developer who writes C# against NetBrain | The `Community.NetBrain.Sdk` library for .NET 10 and .NET 11 | [Learn the .NET SDK](docs/learn/dotnet/index.md) |

Both paths start from nothing and end with unattended work: a scheduled script, or a service in your own
application. Each lesson ends with exercises and questions to check yourself.

## Find what you need

- **To do one task**, such as updating devices from a CSV file or testing your own code: the how-to guides for
  [PowerShell](docs/guides/powershell/index.md) and [.NET](docs/guides/dotnet/index.md).
- **To look something up**: the [cmdlet reference](docs/reference/Community.NetBrain/Community.NetBrain.md) (the same
  pages `Get-Help` shows) and the [API reference](api/index.md).
- **To understand why it works the way it does**: [How it works](docs/concepts/index.md) explains release families,
  sessions, the endpoint catalog and NetBrain's own documentation defects.
- **To see what each NetBrain release documents**: [endpoints by release](docs/api-versions.md) and the
  [defects in NetBrain's documentation](docs/upstream-defects.md), with how this project works around each.

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. It is provided as is,
without warranty of any kind: see [licence, trademarks and warranty](docs/LEGAL.md).
