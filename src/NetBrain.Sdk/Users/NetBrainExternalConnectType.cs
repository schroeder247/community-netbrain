// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Users;

/// <summary>Names how NetBrain connects to an external authentication server (<c>connectType</c>).</summary>
public enum NetBrainExternalConnectType
{
    /// <summary>A plain connection.</summary>
    Regular = 0,

    /// <summary>A connection over SSL.</summary>
    Ssl = 1,
}
