// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.ChangeManagement;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Creates a Change Management task: the devices, the change and rollback scripts, and the runbook template (R12.3 and later).</para>
/// <para type="description">Fills one Define Change node, the runbook's first unless -NodeName names another; scripts are given whole (-Configlet, -Rollback) or by template name. -Variable sets single template variables by name, such as @{ _TargetDevices = 'US-R1'; vlans = '10','20' }. Writes the new runbook's id and URL, for Start-NBChangeTask.</para>
/// </summary>
[Cmdlet(VerbsCommon.New, "NBChangeTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(NetBrainChangeTaskCreated))]
public sealed class NewNBChangeTaskCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The task's name.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Name { get; set; } = string.Empty;

    /// <summary><para type="description">The devices the node changes.</para></summary>
    [Parameter(Mandatory = true)]
    public string[] Device { get; set; } = [];

    /// <summary><para type="description">The change script.</para></summary>
    [Parameter]
    public string? Configlet { get; set; }

    /// <summary><para type="description">The change script's template name, used when -Configlet is not given.</para></summary>
    [Parameter]
    public string? ConfigletTemplate { get; set; }

    /// <summary><para type="description">The rollback script.</para></summary>
    [Parameter]
    public string? Rollback { get; set; }

    /// <summary><para type="description">The rollback script's template name, used when -Rollback is not given.</para></summary>
    [Parameter]
    public string? RollbackTemplate { get; set; }

    /// <summary><para type="description">The Define Change node to fill; the runbook's first when left out.</para></summary>
    [Parameter]
    public string? NodeName { get; set; }

    /// <summary><para type="description">The runbook template, by id or path.</para></summary>
    [Parameter]
    public string? RunbookTemplate { get; set; }

    /// <summary><para type="description">The map's path, existing or to create.</para></summary>
    [Parameter]
    public string? MapPath { get; set; }

    /// <summary><para type="description">Creates an incident for the task.</para></summary>
    [Parameter]
    public SwitchParameter CreateIncident { get; set; }

    /// <summary><para type="description">Single template variables by name, each with one value or several.</para></summary>
    [Parameter]
    public IDictionary? Variable { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (!ShouldProcess(Name, "Create Change Management task on " + string.Join(", ", Device))) return;
        if (Require<NetBrainR12Service>("New-NBChangeTask") is not { } r12) return;
        List<NetBrainTemplateVariable>? variables = Variable is null ? null : [];
        foreach (DictionaryEntry entry in Variable ?? new Hashtable())
        {
            string[] values = LanguagePrimitives.ConvertTo<string[]>(entry.Value);
            variables!.Add(new NetBrainTemplateVariable { Name = LanguagePrimitives.ConvertTo<string>(entry.Key), Values = values });
        }
        NetBrainChangeTaskDefinition task = new()
        {
            Name = Name,
            RunbookTemplate = RunbookTemplate,
            MapPath = MapPath,
            CreateIncident = MyInvocation.BoundParameters.ContainsKey(nameof(CreateIncident)) ? CreateIncident.IsPresent : null,
            ChangeNodes = [new() { Devices = Device, NodeName = NodeName, Configlet = Configlet, ConfigletTemplate = ConfigletTemplate, Rollback = Rollback, RollbackTemplate = RollbackTemplate }],
            SingleVariables = variables,
        };
        _ = TryWrite(ct => r12.ChangeManagement.CreateTaskAsync(task, ct), Name);
    }
}
