// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;

namespace Community.NetBrain.Http.Wire;

internal sealed class TopologyBuildEnvelope : NetBrainEnvelope
{
    public string? TaskId { get; set; }
}

internal sealed class TopologyBuildStatusEnvelope : NetBrainEnvelope
{
    /// <summary>The state: the page's sample writes <c>finished</c>, its table the codes 1 (running) and 2 (finished).</summary>
    public JsonElement? Status { get; set; }
}
