// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Represents current-baseline data of a device as NetBrain last retrieved it.</summary>
/// <param name="Device">The device, as it was asked for (hostname, or management address when no hostname was given).</param>
/// <param name="Kind">What was read.</param>
/// <param name="Content">The data as text: the configuration, the table or the command's output.</param>
/// <param name="RetrievedAt">When NetBrain retrieved it, or <see langword="null"/> when the server did not say.</param>
public sealed record NetBrainDeviceData(string Device, NetBrainDeviceDataKind Kind, string Content, DateTimeOffset? RetrievedAt);
