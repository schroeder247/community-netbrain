// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A Network Intent a TAF Lite task ran.</summary>
/// <param name="Id">The intent's id.</param>
/// <param name="Name">The intent's name.</param>
/// <param name="ResultId">Its result's id, once the task is finished, for <see cref="NetBrainTafLiteClient.GetIntentResultsAsync"/>.</param>
/// <param name="HasAlert">Whether its result raised at least one alert.</param>
public sealed record NetBrainTafLiteIntent(string? Id, string? Name, string? ResultId, bool? HasAlert);
