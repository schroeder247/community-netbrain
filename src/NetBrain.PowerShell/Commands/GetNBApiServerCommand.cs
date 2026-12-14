// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.ApiServers;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the API servers configured in the domain: the third-party services NetBrain reads devices from, such as ServiceNow, AWS or Azure (R10.0a and later).</para>
/// <para type="description">Lists every API server of the current domain with its type, endpoint, user name and front server; its password is never read or written. Set-NBApiServerCredential changes an API server's sign-in, and the AWS and Azure commands manage those accounts.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBApiServer")]
[OutputType(typeof(NetBrainApiServer))]
public sealed class GetNBApiServerCommand : NetBrainServerCmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        NetBrainApiServersClient servers = Service.ApiServers;
        _ = TryWriteEach(ct => servers.GetAllAsync(ct));
    }
}
