// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>What a device answered a command a Network Intent ran.</summary>
/// <param name="DeviceName">The device (<c>deviceName</c>, or <c>device</c> as one example writes it).</param>
/// <param name="Command">The command.</param>
/// <param name="RawData">The device's answer.</param>
public sealed record NetBrainIntentRawData(string? DeviceName, string? Command, string? RawData);
