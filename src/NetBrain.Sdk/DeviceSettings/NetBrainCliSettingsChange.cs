// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text;

namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Represents a change to a device's CLI settings (<c>PUT /V1/CMDB/SharedDeviceSettings/CLISetting</c>): what is
/// <see langword="null"/> is not sent, and NetBrain's examples send only what changes. The passwords are secrets: sent,
/// never printed (<see cref="ToString"/> leaves them out).
/// </summary>
public sealed record NetBrainCliSettingsChange
{
    /// <summary>Gets how NetBrain reaches the CLI.</summary>
    public NetBrainCliMode? Mode { get; init; }

    /// <summary>Gets the protocol.</summary>
    public NetBrainCliAccessMode? AccessMode { get; init; }

    /// <summary>Gets the port.</summary>
    public int? Port { get; init; }

    /// <summary>Gets the CLI user name.</summary>
    public string? Username { get; init; }

    /// <summary>Gets the CLI password; a secret.</summary>
    public string? Password { get; init; }

    /// <summary>Gets the privileged (enable) user name.</summary>
    public string? PrivilegeUsername { get; init; }

    /// <summary>Gets the privileged (enable) password; a secret.</summary>
    public string? PrivilegePassword { get; init; }

    /// <summary>Gets the jump box the CLI is reached through.</summary>
    public string? TelnetProxyId { get; init; }

    /// <summary>Gets the jump box Smart CLI uses.</summary>
    public string? SmartCliTelnetProxyId { get; init; }

    /// <summary>Gets the prompt of a user without privilege.</summary>
    public string? NonPrivilegePrompt { get; init; }

    /// <summary>Gets the privileged prompt.</summary>
    public string? PrivilegePrompt { get; init; }

    /// <summary>Gets the login prompt that asks for the user name.</summary>
    public string? LoginPromptUsername { get; init; }

    /// <summary>Gets the login prompt that asks for the password (the prompt's text).</summary>
    public string? LoginPromptPassword { get; init; }

    /// <summary>Gets the prompt that asks for the privileged user name.</summary>
    public string? PrivilegeLoginPrompt { get; init; }

    /// <summary>Gets the prompt that asks for the privileged password (the prompt's text).</summary>
    public string? PrivilegePasswordPrompt { get; init; }

    /// <summary>Gets the CLI's forced time-out, in NetBrain's unit (its example sends 600).</summary>
    public int? ForceTimeout { get; init; }

    /// <summary>Gets whether the SSH key's fingerprint is checked.</summary>
    public bool? CheckSshFingerprint { get; init; }

    /// <summary>Gets the SSH key's fingerprint.</summary>
    public string? SshFingerprintKey { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the passwords.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Mode = ").Append(Mode).Append(", AccessMode = ").Append(AccessMode).Append(", Port = ").Append(Port)
            .Append(", Username = ").Append(Username).Append(", PrivilegeUsername = ").Append(PrivilegeUsername);
        return true;
    }
}
