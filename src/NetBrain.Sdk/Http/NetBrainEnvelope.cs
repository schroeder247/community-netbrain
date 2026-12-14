// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http;

/// <summary>
/// The envelope every NetBrain reply carries: <c>statusCode</c> (790200 is success) and <c>statusDescription</c>,
/// beside the reply's own fields. NetBrain does not document how this code relates to the HTTP status: pages show
/// refusals answered with HTTP 200, and R13's code tables pair codes with 400 to 500 (docs/upstream-defects.md, NB-API-001).
/// The transport reads it on every reply, success or HTTP error. Each reply shape derives from it, and one generic unwrap
/// turns any envelope into its result.
/// </summary>
internal class NetBrainEnvelope
{
    /// <summary>The status code NetBrain uses for success.</summary>
    public const int Success = 790200;

    public int StatusCode { get; set; }

    public string? StatusDescription { get; set; }

    /// <summary>The reply's fields this shape does not name; kept, so nothing the server sends is lost.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }
}
