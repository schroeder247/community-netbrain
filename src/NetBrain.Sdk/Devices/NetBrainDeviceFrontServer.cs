// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Represents the front server that reaches a device.</summary>
/// <param name="Hostname">The device, as asked.</param>
/// <param name="Alias">The front server's alias.</param>
/// <param name="IpOrHostname">The front server's IP address or hostname.</param>
public sealed record NetBrainDeviceFrontServer(string Hostname, string? Alias, string? IpOrHostname);
