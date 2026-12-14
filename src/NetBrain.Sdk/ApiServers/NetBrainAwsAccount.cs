// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.ApiServers;

/// <summary>Represents an AWS account in API Server Manager; NetBrain never answers its secret access key.</summary>
public sealed record NetBrainAwsAccount
{
    /// <summary>Gets the API server's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the AWS account's id, its endpoint.</summary>
    public string? AccountId { get; init; }

    /// <summary>Gets the API server's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the API server's description (<c>desc</c>).</summary>
    [JsonPropertyName("desc")]
    public string? Description { get; init; }

    /// <summary>Gets how NetBrain reaches the account; <see langword="default"/>, with empty text, when NetBrain sent none.</summary>
    [JsonPropertyName("AccessMethod")]
    public NetBrainAwsAccessMethod AccessMethod { get; init; }

    /// <summary>Gets the access key id, for key-based access (<c>AWS_SERVER_PUBLIC_KEY</c>).</summary>
    [JsonPropertyName("AWS_SERVER_PUBLIC_KEY")]
    public string? AccessKeyId { get; init; }

    /// <summary>Gets the role, for role-based access.</summary>
    [JsonPropertyName("RoleName")]
    public string? RoleName { get; init; }

    /// <summary>Gets the role's external id.</summary>
    [JsonPropertyName("ExternalId")]
    public string? ExternalId { get; init; }

    /// <summary>Gets the role session's name.</summary>
    [JsonPropertyName("SessionName")]
    public string? SessionName { get; init; }

    /// <summary>Gets the front server or group that reaches AWS.</summary>
    public string? FrontServerAndGroupId { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
