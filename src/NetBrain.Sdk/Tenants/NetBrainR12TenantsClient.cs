// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Tenants;

/// <summary>The tenant and domain calls from R12: R10.1's, with the licence usage of domains.</summary>
public class NetBrainR12TenantsClient : NetBrainR11TenantsClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR12TenantsClient()
    {
    }

    internal NetBrainR12TenantsClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>
    /// Answers what domains use of their licences: nodes per module and network technology, and seats
    /// (<c>GET /V1/CMDB/Domains/LicenseUsageSummary</c>).
    /// </summary>
    /// <param name="tenantId">Only this tenant's domains, when given.</param>
    /// <param name="domainId">Only this domain, when given.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Each domain's usage.</returns>
    /// <remarks>
    /// The ids are sent as query parameters, as the page's table and Python example send them; its cURL example sends
    /// them as a body on GET. A reply with status code 0, as the example gives one, is read as success
    /// (docs/upstream-defects.md, NB-API-065).
    /// </remarks>
    public virtual async Task<IReadOnlyList<NetBrainDomainLicenseUsage>> GetDomainLicenseUsageAsync(string? tenantId = null, string? domainId = null, CancellationToken cancellationToken = default)
    {
        NetBrainRequest request = NetBrainRequest.Get("/V1/CMDB/Domains/LicenseUsageSummary").Query("tenantId", tenantId).Query("domainId", domainId);
        DomainLicenseUsageEnvelope reply = await Transport.SendLenientAsync(request, TenantsJsonContext.Default.DomainLicenseUsageEnvelope, cancellationToken).ConfigureAwait(false);
        return reply.Data ?? [];
    }
}
