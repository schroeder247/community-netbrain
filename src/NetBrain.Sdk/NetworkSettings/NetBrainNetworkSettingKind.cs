// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.NetworkSettings;

/// <summary>Names a kind of network setting: the credentials and access paths discovery and live access use.</summary>
public enum NetBrainNetworkSettingKind
{
    /// <summary>A Telnet/SSH login (NetBrain's <c>telnetInfo</c>).</summary>
    TelnetLogin = 0,

    /// <summary>A privilege (enable) login (<c>privilegeInfo</c>).</summary>
    PrivilegeLogin = 1,

    /// <summary>An SNMP credential: a v1/v2c community string or a v3 user (<c>snmpInfo</c>).</summary>
    Snmp = 2,

    /// <summary>A jump box (<c>jumpBox</c>).</summary>
    JumpBox = 3,

    /// <summary>An SSH private key (<c>privateKey</c>; <c>sshPrivateKey</c> when read).</summary>
    PrivateKey = 4,

    /// <summary>A front server, as Get All Network Settings lists them (R12.3 and later); not added or changed here.</summary>
    FrontServer = 5,
}
