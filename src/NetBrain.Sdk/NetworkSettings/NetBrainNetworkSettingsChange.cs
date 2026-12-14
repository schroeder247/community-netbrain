// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.NetworkSettings;

/// <summary>
/// Represents network settings to add or change in one call, at most one of each kind, each named by its alias:
/// NetBrain takes them together. What is <see langword="null"/> is not sent.
/// </summary>
public sealed record NetBrainNetworkSettingsChange
{
    /// <summary>Gets a Telnet/SSH login.</summary>
    public NetBrainTelnetLogin? TelnetLogin { get; init; }

    /// <summary>Gets a privilege (enable) login.</summary>
    public NetBrainPrivilegeLogin? PrivilegeLogin { get; init; }

    /// <summary>Gets an SNMP credential.</summary>
    public NetBrainSnmpCredential? Snmp { get; init; }

    /// <summary>Gets a jump box.</summary>
    public NetBrainJumpBox? JumpBox { get; init; }

    /// <summary>Gets an SSH private key.</summary>
    public NetBrainSshPrivateKey? PrivateKey { get; init; }
}
