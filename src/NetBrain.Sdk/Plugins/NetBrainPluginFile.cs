// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>A plugin's source file: a Python script or a companion file.</summary>
public sealed record NetBrainPluginFile
{
    /// <summary>Gets the file's name, such as <c>main.py</c>.</summary>
    public string Name { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the file's text; NetBrain stores it as it is, without checking it.</summary>
    public string Content { get; init => field = value ?? string.Empty; } = string.Empty;
}
