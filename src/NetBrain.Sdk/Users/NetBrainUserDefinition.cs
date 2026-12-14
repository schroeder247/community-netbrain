// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.Users;

/// <summary>
/// Represents a user account to create or change. NetBrain requires the name, email address, first and last name on
/// both calls. When an account is changed, what is left <see langword="null"/> stays as it is: NetBrain never clears a
/// field (to clear one, the account is deleted and created again). The password is a secret: it is sent, never printed
/// (<see cref="ToString"/> leaves it out).
/// </summary>
public sealed record NetBrainUserDefinition
{
    /// <summary>Gets the user name, which names the account.</summary>
    public required string UserName { get; init; }

    /// <summary>Gets the email address.</summary>
    public required string Email { get; init; }

    /// <summary>Gets the first name.</summary>
    public required string FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public required string LastName { get; init; }

    /// <summary>Gets the password; a secret. NetBrain requires it for a new local account (6 to 128 characters by default).</summary>
    public string? Password { get; init; }

    /// <summary>Gets the authentication server of an external account, or the one that tells two same-named accounts apart.</summary>
    public string? AuthenticationServer { get; init; }

    /// <summary>Gets the account's identity on its external authentication server; used when an external account is created.</summary>
    public string? ExternalUserIdentity { get; init; }

    /// <summary>Gets the phone number.</summary>
    public string? PhoneNumber { get; init; }

    /// <summary>Gets the department.</summary>
    public string? Department { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets whether the user may change their own password; <see langword="false"/> for a new account when <see langword="null"/>.</summary>
    public bool? AllowChangePassword { get; init; }

    /// <summary>Gets when the account expires; it never does when <see langword="null"/> on a new account.</summary>
    /// <remarks>
    /// NetBrain's pages type the field as text and give no form (R12/User Management/Add User API.md:38); it is sent in
    /// UTC as <c>2026-12-31T23:00:00Z</c>, the form the usage report pages take and Get Users answers its times in.
    /// </remarks>
    public DateTimeOffset? DeactivatedTime { get; init; }

    /// <summary>Gets whether the user has the system administrator role; <see langword="false"/> for a new account when <see langword="null"/>.</summary>
    public bool? IsSystemAdmin { get; init; }

    /// <summary>Gets the tenants the user can reach; required unless the user is a system administrator.</summary>
    public IReadOnlyList<NetBrainUserTenantAccess>? Tenants { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the password.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("UserName = ").Append(UserName).Append(", Email = ").Append(Email)
            .Append(", FirstName = ").Append(FirstName).Append(", LastName = ").Append(LastName);
        if (AuthenticationServer is not null) builder.Append(", AuthenticationServer = ").Append(AuthenticationServer);
        if (IsSystemAdmin is { } admin) builder.Append(", IsSystemAdmin = ").Append(admin);
        if (Tenants is not null) builder.Append(", Tenants = ").Append(string.Join(", ", Tenants.Select(t => t.TenantName)));
        return true;
    }
}
