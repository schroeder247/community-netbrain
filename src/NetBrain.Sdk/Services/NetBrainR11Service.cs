// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;

namespace Community.NetBrain.Services;

/// <summary>
/// The service for R10.1 to R11.1b, the base of the modern line: every later family's service derives from it. R10.1 is
/// NetBrain's one breaking release (tenants and domains on <c>/V3</c>; Calculate Path, Shared Device Settings and
/// Trigger Run redesigned; TAF added).
/// </summary>
public class NetBrainR11Service : NetBrainService
{
    /// <summary>Initializes a service for a mock, which overrides the members it uses.</summary>
    protected NetBrainR11Service()
    {
    }

    internal NetBrainR11Service(NetBrainTransport transport)
        : this(transport, NetBrainServiceVersion.R11)
    {
    }

    private protected NetBrainR11Service(NetBrainTransport transport, NetBrainServiceVersion version)
        : base(transport, version)
    {
    }
}
