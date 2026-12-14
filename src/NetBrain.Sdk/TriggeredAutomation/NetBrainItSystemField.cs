// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>A field of an Integrated IT System data model category.</summary>
public sealed record NetBrainItSystemField
{
    /// <summary>Gets the field's name in the third-party system.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the field's name in NetBrain.</summary>
    public required string Label { get; init; }

    /// <summary>Gets how the field's numbered values read in NetBrain, if they need translating.</summary>
    public IReadOnlyList<NetBrainItSystemValueMapping> Mappings { get; init => field = value ?? []; } = [];
}
