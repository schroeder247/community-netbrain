// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>Which parts of a Network Intent's results to answer (<c>output</c>).</summary>
public enum NetBrainIntentOutput
{
    /// <summary>Every part.</summary>
    All = 0,

    /// <summary>The commands' raw data.</summary>
    RawData = 1,

    /// <summary>The status codes.</summary>
    StatusCodes = 2,

    /// <summary>The CSV tables.</summary>
    Csv = 3,

    /// <summary>The maps.</summary>
    Maps = 4,
}
