// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Tenants;

/// <summary>
/// Names a role a user is given in a domain, by the number NetBrain's Assign Users to Domain call takes. NetBrain reads
/// a user's domain roles back by name instead (<c>domainAdmin</c>, <c>engineer</c>); its page numbers only these, and any
/// other number can be cast to this type.
/// </summary>
public enum NetBrainDomainRole
{
    /// <summary>No role; not a value NetBrain accepts.</summary>
    None = 0,

    /// <summary>Domain administrator.</summary>
    DomainAdmin = 2,

    /// <summary>Domain user.</summary>
    DomainUser = 5,

    /// <summary>Power user.</summary>
    PowerUser = 6,

    /// <summary>Engineer.</summary>
    Engineer = 7,

    /// <summary>Guest.</summary>
    Guest = 8,

    /// <summary>Creates network changes.</summary>
    NetworkChangeCreator = 9,

    /// <summary>Executes network changes.</summary>
    NetworkChangeExecutor = 10,
}
