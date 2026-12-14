// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Management.Automation;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// Checks a duration parameter when it is bound, as <see cref="ValidateRangeAttribute"/> does a number, which it can't do
/// for a <see cref="TimeSpan"/> (ADR 0009). Put it after <see cref="NetBrainDurationTransformationAttribute"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class NetBrainDurationRangeAttribute : ValidateArgumentsAttribute
{
    /// <summary>Initializes the check.</summary>
    /// <param name="minimumSeconds">The shortest duration, in seconds.</param>
    /// <param name="maximumSeconds">The longest duration, in seconds.</param>
    public NetBrainDurationRangeAttribute(double minimumSeconds, double maximumSeconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minimumSeconds);
        ArgumentOutOfRangeException.ThrowIfLessThan(maximumSeconds, minimumSeconds);
        MinimumSeconds = minimumSeconds;
        MaximumSeconds = maximumSeconds;
    }

    /// <summary>Gets the shortest duration, in seconds.</summary>
    public double MinimumSeconds { get; }

    /// <summary>Gets the longest duration, in seconds.</summary>
    public double MaximumSeconds { get; }

    private TimeSpan Minimum => TimeSpan.FromSeconds(MinimumSeconds);

    private TimeSpan Maximum => TimeSpan.FromSeconds(MaximumSeconds);

    /// <inheritdoc/>
    protected override void Validate(object arguments, EngineIntrinsics engineIntrinsics)
    {
        object? value = arguments is PSObject wrapped ? wrapped.BaseObject : arguments;
        if (value is TimeSpan duration && (duration < Minimum || duration > Maximum))
            throw new ValidationMetadataException(string.Create(CultureInfo.InvariantCulture, $"{duration} is outside {Minimum} to {Maximum}."));
    }
}
