// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Discovery;

/// <summary>Names how often a scheduled discovery task runs.</summary>
public enum NetBrainDiscoveryFrequency
{
    /// <summary>Once.</summary>
    Once = 0,

    /// <summary>Every <c>n</c> hours.</summary>
    Hourly,

    /// <summary>Every <c>n</c> days.</summary>
    Daily,

    /// <summary>On given weekdays every <c>n</c> weeks.</summary>
    Weekly,

    /// <summary>On a day of given months.</summary>
    Monthly,
}
