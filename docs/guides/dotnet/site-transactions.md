<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Change sites in a transaction

NetBrain changes sites only inside a site transaction, one per session, which ends if it is not kept alive for 30
seconds. The SDK opens it, keeps it alive and always ends it.

[!code-csharp[](../../../samples/NetBrain.Samples/Guides.cs#transaction)]

- `BeginTransactionAsync` opens the transaction; a second one on the same client throws `InvalidOperationException`.
- Every site change of the client in between (`CreateLeafAsync`, `AddDevicesAsync`, properties on R11 and later)
  belongs to it; a change with no open transaction throws `InvalidOperationException`.
- `CommitAsync(rebuildSite: true)` commits and has NetBrain rebuild the sites, which a dynamic search needs to fill
  its site.
- Disposing the transaction without a commit rolls it back.

The PowerShell site commands do the same, one transaction per command.
