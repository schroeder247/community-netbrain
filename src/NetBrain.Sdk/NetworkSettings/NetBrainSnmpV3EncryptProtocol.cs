// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.NetworkSettings;

/// <summary>Names an SNMPv3 privacy (encryption) protocol, by the number NetBrain takes (<c>encryptPro</c>).</summary>
public enum NetBrainSnmpV3EncryptProtocol
{
    /// <summary>No protocol; not a value NetBrain accepts.</summary>
    None = 0,

    /// <summary>DES.</summary>
    Des = 1,

    /// <summary>AES (128).</summary>
    Aes = 2,

    /// <summary>AES-192.</summary>
    Aes192 = 3,

    /// <summary>AES-256.</summary>
    Aes256 = 4,
}
