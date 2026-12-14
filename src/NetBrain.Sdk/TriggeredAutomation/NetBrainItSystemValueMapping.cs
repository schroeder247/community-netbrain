// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>How one numbered value of an Integrated IT System field reads in NetBrain.</summary>
/// <param name="Value">The value in the third-party system.</param>
/// <param name="Label">How NetBrain shows it.</param>
public sealed record NetBrainItSystemValueMapping(int Value, string Label);
