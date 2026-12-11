// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http;

/// <summary>
/// The envelope every NetBrain reply carries: <c>statusCode</c> (790200 is success) and <c>statusDescription</c>,
/// beside the reply's own fields. A refusal usually arrives as HTTP 200 with another code, so the transport reads this
/// before anything else. Each reply shape derives from it, and one generic unwrap turns any envelope into its result.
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
