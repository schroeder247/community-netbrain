// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http.Wire;

internal sealed record LoginRequest(
    [property: JsonPropertyName("username")] string UserName,
    [property: JsonPropertyName("password")] string Password,
    [property: JsonPropertyName("authentication_id")] string? AuthenticationId);

internal sealed class LoginEnvelope : NetBrainEnvelope
{
    public string? Token { get; set; }
}

internal sealed record CurrentDomainRequest(string TenantId, string? DomainId);

internal sealed class OAuthTokenReply
{
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }

    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; }

    [JsonPropertyName("expires_in")]
    public int? ExpiresIn { get; set; }
}

internal sealed class ProductVersionEnvelope : NetBrainEnvelope
{
    public string? ProductVersion { get; set; }

    public string? SoftwareVersion { get; set; }

    /// <summary>Written as git writes a date, <c>Mon Oct 14 15:34:19 2019 +0800</c>, in every release's example.</summary>
    [JsonConverter(typeof(MomentConverter))]
    public DateTimeOffset? Date { get; set; }

    public string? GitVersion { get; set; }
}
