// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A map a Network Intent drew.</summary>
public sealed record NetBrainIntentMap
{
    /// <summary>Gets the map's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the map's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the map's URL, relative to the server as NetBrain sends it.</summary>
    public Uri? Url { get; init; }

    /// <summary>Gets the map's kind, such as <see cref="NetBrainIntentMapType.IntentMap"/>; <see langword="default"/> when NetBrain sent none.</summary>
    public NetBrainIntentMapType Type { get; init; }
}
