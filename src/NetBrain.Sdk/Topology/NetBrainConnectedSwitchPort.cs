// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Topology;

/// <summary>Represents the switch port an end system connects to.</summary>
/// <param name="EndSystem">The end system's IP address, as asked.</param>
/// <param name="Hostname">The switch.</param>
/// <param name="Interface">The switch port.</param>
public sealed record NetBrainConnectedSwitchPort(string EndSystem, string Hostname, string Interface);
