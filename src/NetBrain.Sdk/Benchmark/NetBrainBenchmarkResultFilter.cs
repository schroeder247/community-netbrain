// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>Names which devices of a benchmark run's result to list (<c>filterBy</c>).</summary>
public enum NetBrainBenchmarkResultFilter
{
    /// <summary>Every device.</summary>
    AllDevices = 0,

    /// <summary>The devices whose data retrieval failed.</summary>
    RetrievalFailed = 1,

    /// <summary>The devices whose configuration retrieval failed.</summary>
    ConfigurationRetrievalFailed = 2,

    /// <summary>The devices whose hostname changed.</summary>
    HostnameChanged = 3,
}
