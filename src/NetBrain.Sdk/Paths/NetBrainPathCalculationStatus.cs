// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Paths;

/// <summary>Represents a path calculation's state (<c>result.resultCode</c>, R10 and later).</summary>
public enum NetBrainPathCalculationStatus
{
    /// <summary>The server sent no state this SDK knows.</summary>
    Unknown = -1,

    /// <summary>The calculation is set up but has not started.</summary>
    Initialized = 0,

    /// <summary>The calculation is running.</summary>
    Running = 1,

    /// <summary>The calculation succeeded.</summary>
    Succeeded = 2,

    /// <summary>The calculation failed.</summary>
    Failed = 3,

    /// <summary>The calculation was stopped.</summary>
    Canceled = 4,
}
