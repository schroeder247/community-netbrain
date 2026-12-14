// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Triggers;

/// <summary>Represents a map a Qapp draws (mode 7, <c>map_qapp_para</c>).</summary>
public sealed record NetBrainTriggerQappMap : NetBrainTriggerMap
{
    /// <summary>Gets the device the Qapp starts from.</summary>
    public required string Device { get; init => field = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Name the device.", nameof(Device)); }

    /// <inheritdoc/>
    public override NetBrainTriggerMapMode Mode => NetBrainTriggerMapMode.Qapp;

    /// <summary>Gets the Qapp's thresholds to set (<c>thresholdParamters</c>, as NetBrain spells it).</summary>
    public IReadOnlyList<NetBrainQappParameter>? Thresholds { get; init; }

    /// <summary>Gets the Qapp's input variables to set.</summary>
    public IReadOnlyList<NetBrainQappParameter>? InputVariables { get; init; }

    /// <summary>Gets whether the Qapp reads live data (<see langword="true"/>) or the current baseline (<see langword="false"/>).</summary>
    public bool? Live { get; init; }

    /// <summary>Gets how many times the Qapp runs: once for 1, that many times for more; NetBrain's default when <see langword="null"/>.</summary>
    public int? Repeat { get; init; }

    /// <summary>Gets the time between runs when <see cref="Repeat"/> is more than 1 (sent in hours, minutes or seconds).</summary>
    public TimeSpan? RepeatInterval { get; init; }

    internal override TriggerMapWire ToWire()
    {
        if (Repeat is < 1) throw new ArgumentOutOfRangeException(nameof(Repeat), Repeat, "A Qapp runs at least once.");
        if (RepeatInterval is { } every && every <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(RepeatInterval), every, "The interval must be positive.");
        if (Thresholds?.Any(static p => string.IsNullOrWhiteSpace(p?.Name)) == true || InputVariables?.Any(static p => string.IsNullOrWhiteSpace(p?.Name)) == true)
            throw new ArgumentException("Name every Qapp parameter.", nameof(Thresholds));
        TriggerFrequencyWire? frequency = Repeat switch
        {
            null => null,
            1 => new(1, null, null),
            int times => new(2, times, RepeatInterval is { } interval ? TriggerDurationWire.From(interval, withDays: false) : null),
        };
        return new()
        {
            MapCreateMode = (int)Mode,
            QappPara = new(TriggerRunRequest.Named(Device, nameof(Device)), Thresholds, InputVariables, Live is { } live ? new TriggerDataSourceWire(live ? 1 : 2, null, null, null) : null, frequency),
        };
    }
}
