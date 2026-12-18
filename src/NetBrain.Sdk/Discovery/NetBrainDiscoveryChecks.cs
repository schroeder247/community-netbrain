// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Discovery;

/// <summary>The checks discovery makes of a device that can fail, as flags (<see cref="NetBrainDiscoveryResult.Failures"/>).</summary>
[Flags]
public enum NetBrainDiscoveryChecks
{
    /// <summary>No check.</summary>
    None = 0,

    /// <summary>The device answered ping (<c>ping</c>).</summary>
    Ping = 1,

    /// <summary>NetBrain retrieved the device's configuration (<c>config</c>).</summary>
    Configuration = 2,

    /// <summary>NetBrain reached the device over Telnet or SSH (<c>telnetSSH</c>).</summary>
    CliAccess = 4,
}
