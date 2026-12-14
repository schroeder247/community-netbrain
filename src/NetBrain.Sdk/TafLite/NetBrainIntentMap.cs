// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A map a Network Intent drew.</summary>
/// <param name="Id">The map's id.</param>
/// <param name="Name">The map's name.</param>
/// <param name="Url">The map's URL, relative to the server as NetBrain sends it.</param>
/// <param name="Type">The map's kind, such as <c>Intent Map</c> or <c>External Map</c>.</param>
public sealed record NetBrainIntentMap(string? Id, string? Name, Uri? Url, string? Type);
