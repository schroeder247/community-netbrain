// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Globalization;
using System.Management.Automation;
using System.Text.RegularExpressions;

namespace Community.NetBrain.PowerShell;

/// <summary>
/// Lets a duration parameter take a <see cref="TimeSpan"/>, text such as <c>90s</c>, <c>30m</c>, <c>1h 30m</c> or
/// <c>00:30:00</c>, or a bare number in the parameter's unit, which its help names (ADR 0009). Without it PowerShell reads
/// a number as ticks: <c>-Timeout 300</c> would be 30 microseconds.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed partial class NetBrainDurationTransformationAttribute : ArgumentTransformationAttribute
{
    /// <summary>Initializes the attribute for a parameter whose bare numbers are seconds.</summary>
    public NetBrainDurationTransformationAttribute()
        : this(1)
    {
    }

    /// <summary>Initializes the attribute for a parameter whose bare numbers are in another unit.</summary>
    /// <param name="secondsPerUnit">How many seconds one unit is: 60 for minutes, 3600 for hours.</param>
    public NetBrainDurationTransformationAttribute(int secondsPerUnit)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(secondsPerUnit, 1);
        SecondsPerUnit = secondsPerUnit;
    }

    /// <summary>Gets how many seconds a bare number's unit is.</summary>
    public int SecondsPerUnit { get; }

    /// <inheritdoc/>
    public override object? Transform(EngineIntrinsics engineIntrinsics, object? inputData)
    {
        object? value = inputData is PSObject wrapped ? wrapped.BaseObject : inputData;
        return value switch
        {
            null => null,
            TimeSpan span => span,
            byte or short or int or long or float or double or decimal => Units(Convert.ToDouble(value, CultureInfo.InvariantCulture)),
            string text => Parse(text),
            _ => value,
        };
    }

    private TimeSpan Units(double count) => count >= 0
        ? TimeSpan.FromSeconds(count * SecondsPerUnit)
        : throw new ArgumentTransformationMetadataException("A duration can't be negative.");

    private TimeSpan Parse(string text)
    {
        string trimmed = text.Trim();
        if (double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out double count)) return Units(count);
        if (UnitsPattern().Match(trimmed) is { Success: true } match && match.Length > 0 && match.Groups.Cast<Group>().Skip(1).Any(g => g.Success))
        {
            static double Part(Group group) => group.Success ? double.Parse(group.Value, CultureInfo.InvariantCulture) : 0;
            return TimeSpan.FromDays(Part(match.Groups[1])) + TimeSpan.FromHours(Part(match.Groups[2]))
                + TimeSpan.FromMinutes(Part(match.Groups[3])) + TimeSpan.FromSeconds(Part(match.Groups[4]));
        }
        if (TimeSpan.TryParse(trimmed, CultureInfo.InvariantCulture, out TimeSpan span) && span >= TimeSpan.Zero) return span;
        throw new ArgumentTransformationMetadataException(
            "'" + text + "' is not a duration: write 90s, 30m, 1h 30m, 00:30:00, or a number in the parameter's unit.");
    }

    [GeneratedRegex(@"^(?:(\d+(?:\.\d+)?)\s*d)?\s*(?:(\d+(?:\.\d+)?)\s*h)?\s*(?:(\d+(?:\.\d+)?)\s*m(?:in)?)?\s*(?:(\d+(?:\.\d+)?)\s*s)?$", RegexOptions.IgnoreCase)]
    private static partial Regex UnitsPattern();
}
