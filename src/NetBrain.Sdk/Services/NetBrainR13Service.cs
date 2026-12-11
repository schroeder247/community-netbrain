// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;

namespace Community.NetBrain.Services;

/// <summary>
/// The service for R13: R12's, with what R13 added (plugins, the GES assessment library and NetBrain Download, through
/// <see cref="NetBrainService.SendAsync"/> until they are typed).
/// </summary>
public class NetBrainR13Service : NetBrainR12Service
{
    /// <summary>Initializes a service for a mock, which overrides the members it uses.</summary>
    protected NetBrainR13Service()
    {
    }

    internal NetBrainR13Service(NetBrainTransport transport)
        : base(transport, NetBrainServiceVersion.R13)
    {
    }
}
