// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Tenants;

namespace Community.NetBrain.Http.Wire;

internal sealed class TenantsEnvelope : NetBrainEnvelope
{
    public List<NetBrainTenant>? Tenants { get; set; }
}

internal sealed class DomainsEnvelope : NetBrainEnvelope
{
    public List<NetBrainDomain>? Domains { get; set; }
}
