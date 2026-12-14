// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>Represents the seats (signed-in users) in use now, in the domain and in the whole system.</summary>
public sealed record NetBrainSeatCount
{
    /// <summary>Gets the seats the domain uses.</summary>
    public int DomainUsedSeats { get; init; }

    /// <summary>Gets the seats the system uses.</summary>
    public int SystemUsedSeats { get; init; }
}
