// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DataCenter;

/// <summary>A tenant a Front Server or Front Server Controller serves.</summary>
/// <param name="Id">The tenant's id.</param>
/// <param name="Name">The tenant's name.</param>
public sealed record NetBrainFscTenant(string? Id, string? Name);
