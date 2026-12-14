// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceSettings;

/// <summary>
/// Represents a device's CLI settings as NetBrain reads them back: the mode and protocol as NetBrain words them (such
/// as <c>Direct Access</c> and <c>SSH</c>), user names but no passwords. Change them with
/// <see cref="NetBrainCliSettingsChange"/>.
/// </summary>
public sealed record NetBrainCliSettings
{
    /// <summary>Gets how NetBrain reaches the CLI, as NetBrain words it.</summary>
    public string? Mode { get; init; }

    /// <summary>Gets the protocol, as NetBrain words it.</summary>
    public string? AccessMode { get; init; }

    /// <summary>Gets the port.</summary>
    public int? Port { get; init; }

    /// <summary>Gets the CLI user name.</summary>
    public string? Username { get; init; }

    /// <summary>Gets the privileged (enable) user name.</summary>
    public string? PrivilegeUsername { get; init; }

    /// <summary>Gets the jump box the CLI is reached through (NetBrain's <c>Telnet_Proxy_Id</c>).</summary>
    public string? TelnetProxyId { get; init; }

    /// <summary>Gets the jump box Smart CLI uses (NetBrain's <c>Telnet_Proxy_Id_For_Smart_CLI</c>).</summary>
    public string? SmartCliTelnetProxyId { get; init; }

    /// <summary>Gets the prompt of a user without privilege.</summary>
    public string? NonPrivilegePrompt { get; init; }

    /// <summary>Gets the privileged prompt.</summary>
    public string? PrivilegePrompt { get; init; }

    /// <summary>Gets the login prompt that asks for the user name.</summary>
    public string? LoginPromptUsername { get; init; }

    /// <summary>Gets the login prompt that asks for the password (the prompt's text, not a password).</summary>
    public string? LoginPromptPassword { get; init; }

    /// <summary>Gets the prompt that asks for the privileged user name.</summary>
    public string? PrivilegeLoginPrompt { get; init; }

    /// <summary>Gets the prompt that asks for the privileged password (the prompt's text, not a password).</summary>
    public string? PrivilegePasswordPrompt { get; init; }

    /// <summary>Gets the CLI's forced time-out, as NetBrain gives it (its example answers 600).</summary>
    public int? ForceTimeout { get; init; }

    /// <summary>Gets whether the SSH key's fingerprint is checked.</summary>
    public bool? CheckSshFingerprint { get; init; }

    /// <summary>Gets the SSH key's fingerprint.</summary>
    public string? SshFingerprintKey { get; init; }
}
