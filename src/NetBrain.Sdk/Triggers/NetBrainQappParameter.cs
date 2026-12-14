// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Triggers;

/// <summary>Represents a Qapp threshold or input variable a triggered Qapp map sets: a name and its value or values.</summary>
public sealed record NetBrainQappParameter
{
    /// <summary>Gets the threshold's or variable's name.</summary>
    public required string Name { get; init => field = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Name the parameter.", nameof(Name)); }

    /// <summary>Gets the value.</summary>
    public string? Value { get; init; }

    /// <summary>Gets several values, for a threshold that takes them.</summary>
    public IReadOnlyList<string>? Values { get; init; }
}
