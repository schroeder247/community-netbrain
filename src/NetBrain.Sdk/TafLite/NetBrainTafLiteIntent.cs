// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A Network Intent a TAF Lite task ran.</summary>
public sealed record NetBrainTafLiteIntent
{
    /// <summary>Gets the intent's id.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the intent's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets its result's id, once the task is finished, for <see cref="NetBrainTafLiteClient.GetIntentResultsAsync"/>.</summary>
    public string? ResultId { get; init; }

    /// <summary>Gets whether its result raised at least one alert.</summary>
    public bool? HasAlert { get; init; }
}
