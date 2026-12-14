// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.NetworkSettings;

/// <summary>Names how a Telnet/SSH login authenticates, by the number NetBrain takes (<c>cliMode</c>).</summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1027:Mark enums with FlagsAttribute", Justification = "NetBrain numbers the two modes 0 and 2; they are not flags.")]
public enum NetBrainCliLoginMode
{
    /// <summary>A Telnet or SSH password.</summary>
    Password = 0,

    /// <summary>An SSH public key.</summary>
    PublicKey = 2,
}
