// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Aam;

/// <summary>How an application path is routed (<c>routingScheme</c>).</summary>
public enum NetBrainAamRoutingScheme
{
    /// <summary>Unicast.</summary>
    Unicast = 0,

    /// <summary>Multicast, to a group.</summary>
    Multicast = 1,
}
