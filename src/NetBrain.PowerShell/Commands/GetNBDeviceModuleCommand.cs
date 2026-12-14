// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Runtime.CompilerServices;
using Community.NetBrain.Modules;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets a device's modules with their attributes.</para>
/// <para type="description">Every module unless -Name names one (NetBrain answers a module's attributes one module per call); -Attribute reads one attribute; -NameOnly writes the module names alone.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBDeviceModule", DefaultParameterSetName = "Attributes")]
[OutputType(typeof(NetBrainDeviceModule), typeof(string))]
public sealed class GetNBDeviceModuleCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The device.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    public string Hostname { get; set; } = string.Empty;

    /// <summary><para type="description">One module, by its full name.</para></summary>
    [Parameter(Position = 1, ParameterSetName = "Attributes")]
    [Alias("ModuleName")]
    public string? Name { get; set; }

    /// <summary><para type="description">One attribute, such as sn or a customized attribute.</para></summary>
    [Parameter(ParameterSetName = "Attributes")]
    [Alias("AttributeName")]
    public string? Attribute { get; set; }

    /// <summary><para type="description">Writes the module names alone.</para></summary>
    [Parameter(Mandatory = true, ParameterSetName = "Names")]
    public SwitchParameter NameOnly { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (NameOnly)
            _ = TryWriteEach(ct => Service.Modules.GetNamesAsync(Hostname, ct), target: Hostname);
        else if (!string.IsNullOrWhiteSpace(Name))
            _ = TryWrite(ct => Service.Modules.GetAttributesAsync(Hostname, Name, Attribute, ct), Hostname);
        else
            _ = TryStream(ModulesAsync, Hostname);
    }

    private async IAsyncEnumerable<NetBrainDeviceModule> ModulesAsync([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        foreach (string module in await Service.Modules.GetNamesAsync(Hostname, cancellationToken).ConfigureAwait(false))
            yield return await Service.Modules.GetAttributesAsync(Hostname, module, Attribute, cancellationToken).ConfigureAwait(false);
    }
}
