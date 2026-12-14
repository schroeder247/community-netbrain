// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>A category of an Integrated IT System data model.</summary>
public sealed record NetBrainItSystemCategory
{
    /// <summary>Gets the category's name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the category's fields.</summary>
    public IReadOnlyList<NetBrainItSystemField> Fields { get; init => field = value ?? []; } = [];
}
