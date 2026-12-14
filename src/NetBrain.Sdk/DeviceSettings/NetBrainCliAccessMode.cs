// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceSettings;

/// <summary>Names the protocol of a device's CLI, by the number Update CLI Settings takes.</summary>
public enum NetBrainCliAccessMode
{
    /// <summary>Telnet.</summary>
    Telnet = 0,

    /// <summary>SSH with a password.</summary>
    Ssh = 1,

    /// <summary>SSH with a public key.</summary>
    SshPublicKey = 2,
}
