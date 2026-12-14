// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.NetworkSettings;

/// <summary>Names an SNMPv3 security level, by the number NetBrain takes (<c>authMode</c>).</summary>
public enum NetBrainSnmpV3AuthMode
{
    /// <summary>No security level; not a value NetBrain accepts.</summary>
    None = 0,

    /// <summary>No authentication, no privacy.</summary>
    NoAuthNoPriv = 1,

    /// <summary>Authentication, no privacy.</summary>
    AuthNoPriv = 2,

    /// <summary>Authentication and privacy (encryption).</summary>
    AuthPriv = 3,
}
