// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Triggers;

/// <summary>Represents which data a triggered path map runs on (<c>dataSource.type</c>).</summary>
public enum NetBrainTriggerDataSourceType
{
    /// <summary>No data source; not a value NetBrain accepts.</summary>
    None = 0,

    /// <summary>Live data.</summary>
    Live = 1,

    /// <summary>The current baseline.</summary>
    Baseline = 2,

    /// <summary>Data from a time range.</summary>
    Range = 3,

    /// <summary>Data from around a point in time.</summary>
    Around = 4,
}
