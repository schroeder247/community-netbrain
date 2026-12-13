// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A column of a TAF Lite ADT view.</summary>
/// <param name="Name">The column's display name.</param>
/// <param name="Type">The column's data type, such as <c>String</c>, <c>Device List</c> or <c>Map</c>.</param>
public sealed record NetBrainAdtColumn(string? Name, string? Type);
