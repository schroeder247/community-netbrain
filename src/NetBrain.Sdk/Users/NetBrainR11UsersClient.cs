// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.Users;

/// <summary>
/// The user calls of R11 and later: the core's, with the sync of AD and LDAP accounts that R11.1a added.
/// </summary>
public class NetBrainR11UsersClient : NetBrainUsersClient
{
    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainR11UsersClient()
    {
    }

    internal NetBrainR11UsersClient(NetBrainTransport transport)
        : base(transport)
    {
    }

    /// <summary>Brings NetBrain's accounts in line with the users of its AD and LDAP authentication servers.</summary>
    /// <param name="serverTypes">
    /// Which kinds of server: <see cref="NetBrainAuthenticationType.ActiveDirectory"/>,
    /// <see cref="NetBrainAuthenticationType.Ldap"/> or both; both when <see langword="null"/> or empty.
    /// </param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The call's completion.</returns>
    /// <remarks>
    /// NetBrain's page heads this call <c>POST /V1/CMDB/Users</c>, which is Add User; its URL line and examples use
    /// <c>/V1/CMDB/Users/SyncExternalUsers</c>, which this follows (docs/upstream-defects.md, NB-API-018). The user
    /// needs the user management privilege.
    /// </remarks>
    public virtual Task SyncExternalUsersAsync(IReadOnlyList<NetBrainAuthenticationType>? serverTypes = null, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<NetBrainAuthenticationType> types = serverTypes is { Count: > 0 } ? serverTypes : [NetBrainAuthenticationType.ActiveDirectory, NetBrainAuthenticationType.Ldap];
        NetBrainRequest request = NetBrainRequest.Post("/V1/CMDB/Users/SyncExternalUsers")
            .Body(new SyncExternalUsersRequest(types), UsersJsonContext.Default.SyncExternalUsersRequest);
        return Transport.SendAsync(request, cancellationToken);
    }
}
