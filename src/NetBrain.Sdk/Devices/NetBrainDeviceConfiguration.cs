// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Represents a device's configuration as NetBrain last retrieved it.</summary>
/// <param name="Hostname">The device.</param>
/// <param name="Configuration">The full configuration text.</param>
/// <param name="RetrievedAt">When NetBrain last updated it, where the server says.</param>
public sealed record NetBrainDeviceConfiguration(string Hostname, string Configuration, DateTimeOffset? RetrievedAt);
