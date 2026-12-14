// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text;

namespace Community.NetBrain.DeviceTuning;

/// <summary>
/// Represents how tuning one device went: each check's outcome as NetBrain words it (such as <c>Succeeded</c>), what it
/// found, and its log. The SNMP read community string NetBrain answers is never printed.
/// </summary>
public sealed record NetBrainTuneDeviceResult
{
    /// <summary>Gets the device's name.</summary>
    public string DeviceName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the ping's outcome.</summary>
    public string? Ping { get; init; }

    /// <summary>Gets the Telnet/SSH connection's outcome.</summary>
    public string? TelnetSsh { get; init; }

    /// <summary>Gets the login's outcome.</summary>
    public string? Login { get; init; }

    /// <summary>Gets the privileged (enable) mode's outcome.</summary>
    public string? Enable { get; init; }

    /// <summary>Gets the SNMP read community string that worked; a secret.</summary>
    public string? SnmpReadCommunity { get; init; }

    /// <summary>Gets the management IP address, or <see langword="null"/> when the server sent none or not an address.</summary>
    public IPAddress? ManagementIp { get; init; }

    /// <summary>Gets the management interface.</summary>
    public string? ManagementInterface { get; init; }

    /// <summary>Gets the hostname NetBrain has.</summary>
    public string? Hostname { get; init; }

    /// <summary>Gets what the live hostname check found, such as <c>Unchanged</c>.</summary>
    public string? LiveHostname { get; init; }

    /// <summary>Gets the vendor.</summary>
    public string? Vendor { get; init; }

    /// <summary>Gets the model.</summary>
    public string? Model { get; init; }

    /// <summary>Gets the front server that tuned the device (NetBrain's <c>networkServer</c>).</summary>
    public string? FrontServer { get; init; }

    /// <summary>Gets the tune log, as NetBrain writes it.</summary>
    public string? Log { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the community string and the whole log.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("DeviceName = ").Append(DeviceName).Append(", Ping = ").Append(Ping).Append(", TelnetSsh = ").Append(TelnetSsh)
            .Append(", Login = ").Append(Login).Append(", Enable = ").Append(Enable).Append(", ManagementIp = ").Append(ManagementIp);
        return true;
    }
}
