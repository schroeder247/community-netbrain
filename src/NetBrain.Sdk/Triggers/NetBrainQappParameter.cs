// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Triggers;

/// <summary>Represents a Qapp threshold or input variable a triggered Qapp map sets: a name and its value or values.</summary>
/// <param name="Name">The threshold's or variable's name.</param>
public sealed record NetBrainQappParameter(string Name)
{
    /// <summary>Gets the threshold's or variable's name.</summary>
    public string Name { get; init; } = !string.IsNullOrWhiteSpace(Name) ? Name : throw new ArgumentException("Name the parameter.", nameof(Name));

    /// <summary>Gets the value.</summary>
    public string? Value { get; init; }

    /// <summary>Gets several values, for a threshold that takes them.</summary>
    public IReadOnlyList<string>? Values { get; init; }
}
