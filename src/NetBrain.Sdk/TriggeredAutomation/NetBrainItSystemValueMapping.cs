// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>How one numbered value of an Integrated IT System field reads in NetBrain.</summary>
public sealed record NetBrainItSystemValueMapping
{
    /// <summary>Gets the value in the third-party system.</summary>
    public required int Value { get; init; }

    /// <summary>Gets how NetBrain shows it.</summary>
    public required string Label { get; init; }
}
