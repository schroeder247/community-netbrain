// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.ApiServers;

/// <summary>
/// An AWS account to add to API Server Manager: key-based, with <see cref="AccessKeyId"/> and <see cref="SecretAccessKey"/>,
/// or role-based, with <see cref="RoleName"/> and <see cref="ExternalId"/>. The secret access key is a credential:
/// <see cref="ToString"/> leaves it out.
/// </summary>
public sealed record NetBrainAwsAccountDefinition
{
    /// <summary>Gets the AWS account's id, its endpoint.</summary>
    public required string AccountId { get; init; }

    /// <summary>Gets the API server's name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the front server or group that reaches AWS.</summary>
    public required string FrontServerAndGroupId { get; init; }

    /// <summary>Gets how NetBrain reaches the account.</summary>
    public required NetBrainAwsAccessMethod AccessMethod { get; init; }

    /// <summary>Gets the API server's description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the access key id, for key-based access.</summary>
    public string? AccessKeyId { get; init; }

    /// <summary>Gets the secret access key, for key-based access.</summary>
    public string? SecretAccessKey { get; init; }

    /// <summary>Gets the role to assume, for role-based access.</summary>
    public string? RoleName { get; init; }

    /// <summary>Gets the role's external id, for role-based access.</summary>
    public string? ExternalId { get; init; }

    /// <summary>Gets the role session's name.</summary>
    public string? SessionName { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the secret access key.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("AccountId = ").Append(AccountId).Append(", Name = ").Append(Name).Append(", AccessMethod = ").Append(AccessMethod)
            .Append(", AccessKeyId = ").Append(AccessKeyId).Append(", RoleName = ").Append(RoleName);
        return true;
    }
}
