<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Support several NetBrain releases

Use this when one application talks to servers on different releases, such as an 8.x server not yet upgraded beside
R12 ones.

## Branch on the family

[!code-csharp[](../../../samples/NetBrain.Samples/FirstClient.cs#family)]

`GetServiceAsync` answers the service type of the server's family; a `switch` on it reaches each family's areas
without casts that can fail:

[!code-csharp[](../../../samples/NetBrain.Samples/Guides.cs#branch)]

Calls in `NetBrainService` itself work on every release: the client sends each family its own form of the call.

## Ask the catalog

[!code-csharp[](../../../samples/NetBrain.Samples/Guides.cs#catalog)]

`NetBrainClient.Catalog` is the list of every endpoint NetBrain documents, with the families that document it, and
`For` answers the same kind of list for one family. The
[endpoints by release](../../api-versions.md) page is the same data as a table.
