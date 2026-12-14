// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>Names which devices a benchmark task covers (<c>deviceScope.scopeType</c>).</summary>
public enum NetBrainBenchmarkScopeType
{
    /// <summary>Every device of the domain (<c>all</c>).</summary>
    AllDevices = 0,

    /// <summary>The devices of the named device groups (<c>deviceGroup</c>).</summary>
    DeviceGroups,

    /// <summary>The devices of the named sites (<c>site</c>).</summary>
    Sites,
}
