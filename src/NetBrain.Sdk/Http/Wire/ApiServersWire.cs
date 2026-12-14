// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;
using System.Text.Json.Serialization;
using Community.NetBrain.ApiServers;

namespace Community.NetBrain.Http.Wire;

/// <summary>Update API Server Credential's body; its password is left out of <see cref="ToString"/>.</summary>
internal sealed record ApiServerCredentialRequest(string ServerName, string Username, string Password)
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("ServerName = ").Append(ServerName).Append(", Username = ").Append(Username);
        return true;
    }
}

/// <summary>Add AWS Account's body, its fields capitalized as the table and examples write them; the secret is left out of <see cref="ToString"/>.</summary>
internal sealed record AwsAccountRequest(
    string AccountId,
    string Name,
    [property: JsonPropertyName("desc")] string? Description,
    [property: JsonPropertyName("AccessMethod")] string AccessMethod,
    [property: JsonPropertyName("AWS_SERVER_PUBLIC_KEY")] string? AccessKeyId,
    [property: JsonPropertyName("AWS_SERVER_SECRET_KEY")] string? SecretAccessKey,
    [property: JsonPropertyName("RoleName")] string? RoleName,
    [property: JsonPropertyName("ExternalId")] string? ExternalId,
    [property: JsonPropertyName("SessionName")] string? SessionName,
    string FrontServerAndGroupId)
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("AccountId = ").Append(AccountId).Append(", Name = ").Append(Name).Append(", AccessMethod = ").Append(AccessMethod);
        return true;
    }
}

/// <summary>Patch AWS Account's body; the secret is left out of <see cref="ToString"/>.</summary>
internal sealed record AwsKeysRequest(
    string Id,
    [property: JsonPropertyName("AWS_SERVER_PUBLIC_KEY")] string? AccessKeyId,
    [property: JsonPropertyName("AWS_SERVER_SECRET_KEY")] string? SecretAccessKey)
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Id = ").Append(Id);
        return true;
    }
}

internal sealed record AzureAccountRequest(
    string Id,
    [property: JsonPropertyName("EXCLUDED_VIRTUAL_NETWORKS")] string? ExcludedVirtualNetworks,
    [property: JsonPropertyName("INCLUDED_VIRTUAL_NETWORKS")] string? IncludedVirtualNetworks);

internal sealed class ApiServersEnvelope : NetBrainEnvelope
{
    public List<NetBrainApiServer>? ApiServers { get; set; }
}

internal sealed class AwsAccountsEnvelope : NetBrainEnvelope
{
    public List<NetBrainAwsAccount>? Accounts { get; set; }
}

internal sealed class AwsAccountEnvelope : NetBrainEnvelope
{
    public NetBrainAwsAccount? Account { get; set; }
}

internal sealed class AzureAccountsEnvelope : NetBrainEnvelope
{
    public List<NetBrainAzureAccount>? Accounts { get; set; }

    public List<NetBrainAzureAccount>? AzureAccounts { get; set; }
}

internal sealed class CreatedIdEnvelope : NetBrainEnvelope
{
    public string? Id { get; set; }
}
