<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# API reference

The public types of `Community.NetBrain.Sdk`, from each type's and member's doc comments. Start at
[NetBrainClient](xref:Community.NetBrain.NetBrainClient), which builds a client and answers the service of your
server's release family: [NetBrainService](xref:Community.NetBrain.Services.NetBrainService) for every release,
[NetBrainV8Service](xref:Community.NetBrain.Services.NetBrainV8Service) for 7.1 to R10.0a, and
[NetBrainR11Service](xref:Community.NetBrain.Services.NetBrainR11Service),
[NetBrainR12Service](xref:Community.NetBrain.Services.NetBrainR12Service) and
[NetBrainR13Service](xref:Community.NetBrain.Services.NetBrainR13Service) for the modern line. Each service's
properties are its areas, such as `Devices`, `Sites` or `Plugins`.

New to the SDK? The [.NET learning path](../docs/learn/dotnet/index.md) builds up from a first client.
