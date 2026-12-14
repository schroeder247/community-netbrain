// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.AssessmentLibrary;
using Community.NetBrain.Benchmark;
using Community.NetBrain.DownloadLibraries;
using Community.NetBrain.Http;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.Services;

/// <summary>
/// The service for R13: R12's, with what R13 added: private plugins and their schedules, the Golden Assessment Library,
/// NetBrain Download libraries, and benchmark tasks that retrieve built-in live data and run Analysis Plugins.
/// </summary>
public class NetBrainR13Service : NetBrainR12Service
{
    private readonly NetBrainR13BenchmarkClient _benchmark;
    private readonly NetBrainDownloadLibrariesClient _downloadLibraries;
    private readonly NetBrainAssessmentLibraryClient _assessmentLibrary;
    private readonly NetBrainPluginsClient _plugins;

    /// <summary>Initializes a service for a mock, which overrides the members it uses.</summary>
    protected NetBrainR13Service()
    {
        _benchmark = null!;
        _downloadLibraries = null!;
        _assessmentLibrary = null!;
        _plugins = null!;
    }

    internal NetBrainR13Service(NetBrainTransport transport)
        : base(transport, NetBrainServiceVersion.R13)
    {
        _benchmark = new NetBrainR13BenchmarkClient(transport);
        _downloadLibraries = new NetBrainDownloadLibrariesClient(transport);
        _assessmentLibrary = new NetBrainAssessmentLibraryClient(transport);
        _plugins = new NetBrainPluginsClient(transport);
    }

    /// <summary>Gets the benchmark task calls, with the built-in live data and Analysis Plugins a task takes in R13.</summary>
    public override NetBrainR13BenchmarkClient Benchmark => _benchmark;

    /// <summary>Gets the NetBrain Download calls (R13.0.1 and later): libraries installed into and uninstalled from the domain.</summary>
    public virtual NetBrainDownloadLibrariesClient DownloadLibraries => _downloadLibraries;

    /// <summary>Gets the GES Assessment Library calls (R13.0.1 and later): assets analyzed, generated and uninstalled.</summary>
    public virtual NetBrainAssessmentLibraryClient AssessmentLibrary => _assessmentLibrary;

    /// <summary>Gets the Plugin calls: private plugins, their runs and scheduled tasks.</summary>
    public virtual NetBrainPluginsClient Plugins => _plugins;
}
