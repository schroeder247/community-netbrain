// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Benchmark;

/// <summary>Represents an Analysis Plugin a benchmark task runs (R13).</summary>
/// <param name="Path">
/// The plugin's path exactly as Get Plugin answers it, such as <c>My Plugins/interface_capacity?domainId=…</c>: no leading
/// <c>/</c>, with the <c>?domainId=</c> suffix.
/// </param>
public sealed record NetBrainBenchmarkPlugin(string Path)
{
    /// <summary>Gets the text passed to the plugin's <c>run(input)</c>, for plugins that take input.</summary>
    public string? Input { get; init; }

    /// <summary>Gets whether the plugin runs; <see langword="true"/> unless set (NetBrain itself takes a missing value as off).</summary>
    public bool Enabled { get; init; } = true;
}
