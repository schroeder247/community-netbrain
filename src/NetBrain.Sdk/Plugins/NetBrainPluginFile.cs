// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>A plugin's source file: a Python script or a companion file.</summary>
/// <param name="Name">The file's name, such as <c>main.py</c>.</param>
/// <param name="Content">The file's text; NetBrain stores it as it is, without checking it.</param>
public sealed record NetBrainPluginFile(string Name, string Content);
