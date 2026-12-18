// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Aam;

/// <summary>How far NetBrain has got setting a path's golden path automatically (<c>autoSetGolden</c>, R12.1 and later).</summary>
public sealed record NetBrainAamAutoSetGolden
{
    /// <summary>Gets whether it has finished.</summary>
    public bool? Finished { get; init; }

    /// <summary>Gets how many times the path has been calculated for it (<c>calcCount</c>).</summary>
    [System.Text.Json.Serialization.JsonPropertyName("calcCount")]
    public int? CalculationCount { get; init; }

    /// <summary>Gets how many of those calculations found the path unchanged.</summary>
    public int? NotChangedCount { get; init; }
}
