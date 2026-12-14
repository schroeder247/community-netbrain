// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the NetBrain release a server reports.</para>
/// <para type="description">Its ServiceVersion is the release family the module's service for that server follows.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBProductVersion")]
[OutputType(typeof(NetBrainProductVersion))]
public sealed class GetNBProductVersionCommand : NetBrainServerCmdlet
{
    /// <inheritdoc/>
    protected override void ProcessRecord() => _ = TryWrite(ct => Service.GetProductVersionAsync(ct), Server);
}
