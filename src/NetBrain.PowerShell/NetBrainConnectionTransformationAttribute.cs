// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Management.Automation.Runspaces;

namespace Community.NetBrain.PowerShell;

/// <summary>Lets <c>-Connection</c> take a connection's name as well as the connection.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class NetBrainConnectionTransformationAttribute : ArgumentTransformationAttribute
{
    /// <inheritdoc/>
    public override object? Transform(EngineIntrinsics engineIntrinsics, object? inputData) =>
        (inputData is PSObject wrapped ? wrapped.BaseObject : inputData) switch
        {
            string name => NetBrainContext.Of(Runspace.DefaultRunspace).Find(name)
                ?? throw new ArgumentTransformationMetadataException("No connection is named '" + name + "'; Get-NBConnection lists them."),
            var other => other,
        };
}
