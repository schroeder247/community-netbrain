// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.DataCenter;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the Front Servers, whether each is registered and connected, and its tenant (R12.3 and later).</para>
/// <para type="description">NetBrain starts a Worker Server to check the connections, so this may take a while.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBFrontServer")]
[OutputType(typeof(NetBrainFrontServer))]
public sealed class GetNBFrontServerCommand : NetBrainR12Cmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R12("Get-NBFrontServer") is not { } r12) return;
        _ = TryWriteEach(ct => r12.DataCenter.GetFrontServersAsync(ct));
    }
}
