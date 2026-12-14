// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.NetworkDefinitions;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the Network Definitions: the device type and driver NetBrain gives the devices in each address range (R12.3 and later).</para>
/// <para type="description">Writes every definition with its address range, device type and driver, reading NetBrain's pages to the end.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBNetworkDefinition")]
[OutputType(typeof(NetBrainNetworkDefinition))]
public sealed class GetNBNetworkDefinitionCommand : NetBrainR12Cmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R12("Get-NBNetworkDefinition") is not { } r12) return;
        _ = TryStream(ct => r12.NetworkDefinitions.EnumerateAsync(ct));
    }
}
