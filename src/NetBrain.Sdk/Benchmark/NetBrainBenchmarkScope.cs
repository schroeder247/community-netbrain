// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Sites;

namespace Community.NetBrain.Benchmark;

/// <summary>
/// Represents the devices a benchmark task covers; build one with <see cref="AllDevices"/>, <see cref="DeviceGroups"/> or
/// <see cref="Sites"/>.
/// </summary>
public sealed record NetBrainBenchmarkScope
{
    private NetBrainBenchmarkScope(NetBrainBenchmarkScopeType type, IReadOnlyList<string> paths)
    {
        Type = type;
        Paths = paths;
    }

    /// <summary>Gets what <see cref="Paths"/> name.</summary>
    public NetBrainBenchmarkScopeType Type { get; }

    /// <summary>Gets the device groups' or sites' full paths; empty for every device.</summary>
    public IReadOnlyList<string> Paths { get; }

    /// <summary>Gets the scope of every device of the domain.</summary>
    public static NetBrainBenchmarkScope AllDevices { get; } = new(NetBrainBenchmarkScopeType.AllDevices, []);

    /// <summary>Creates the scope of the devices of some device groups.</summary>
    /// <param name="paths">
    /// The groups' full paths, starting <c>Public/</c>, <c>Private/</c> or <c>System/</c> (where Get Device Group names them
    /// <c>Shared Device Groups/</c>, <c>My Device Groups/</c> and <c>System Device Groups/</c>), such as <c>Public/Core</c>.
    /// </param>
    /// <returns>The scope.</returns>
    public static NetBrainBenchmarkScope DeviceGroups(params string[] paths) => new(NetBrainBenchmarkScopeType.DeviceGroups, Check(paths));

    /// <summary>Creates the scope of the devices of some sites.</summary>
    /// <param name="paths">The sites' full paths, such as <c>My Network/US/Boston</c>.</param>
    /// <returns>The scope.</returns>
    public static NetBrainBenchmarkScope Sites(params NetBrainSitePath[] paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        if (paths.Any(static p => p.IsEmpty)) throw new ArgumentException("The empty path names no site.", nameof(paths));
        return new(NetBrainBenchmarkScopeType.Sites, Check([.. paths.Select(static p => p.ToString())]));
    }

    private static IReadOnlyList<string> Check(string[] paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        if (paths.Length == 0 || paths.Any(string.IsNullOrWhiteSpace)) throw new ArgumentException("Name at least one path, none of them empty.", nameof(paths));
        return [.. paths];
    }
}
