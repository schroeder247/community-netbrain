// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;

namespace Community.NetBrain.Devices;

/// <summary>Represents a device's attributes by NetBrain's attribute name (<c>GET /V1/CMDB/Devices/Attributes</c>).</summary>
/// <param name="Hostname">The device.</param>
/// <param name="Attributes">The attributes; values keep their JSON type.</param>
public sealed record NetBrainDeviceAttributes(string Hostname, IReadOnlyDictionary<string, JsonElement> Attributes);
