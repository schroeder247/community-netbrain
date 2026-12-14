// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Aam;

/// <summary>How an application path is routed (<c>routingScheme</c>).</summary>
public enum NetBrainAamRoutingScheme
{
    /// <summary>Unicast.</summary>
    Unicast = 0,

    /// <summary>Multicast, to a group.</summary>
    Multicast = 1,
}
