// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.Events;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Acknowledges or closes Event Console events, or both (8.0 and later).</para>
/// <para type="description">Names the events by id, or takes them from Get-NBEvent through the pipeline (together, in one call). Give -Acknowledge, -Close or both. When NetBrain changes only some of the events it says which in a warning.</para>
/// </summary>
[Cmdlet(VerbsCommon.Set, "NBEvent", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
[OutputType(typeof(void))]
public sealed class SetNBEventCommand : NetBrainServerCmdlet
{
    private readonly List<string> _ids = [];

    /// <summary><para type="description">The events' ids.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string[] EventId { get; set; } = [];

    /// <summary><para type="description">Acknowledges the events.</para></summary>
    [Parameter]
    public SwitchParameter Acknowledge { get; set; }

    /// <summary><para type="description">Closes the events.</para></summary>
    [Parameter]
    public SwitchParameter Close { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ids.AddRange(EventId);

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        NetBrainEventChange change = (Acknowledge ? NetBrainEventChange.Acknowledge : NetBrainEventChange.None) | (Close ? NetBrainEventChange.Close : NetBrainEventChange.None);
        if (change == NetBrainEventChange.None)
        {
            ThrowTerminatingError(new ErrorRecord(new PSArgumentException("Give -Acknowledge, -Close or both."), "NoEventChange", ErrorCategory.InvalidArgument, null));
        }
        string target = string.Join(", ", _ids);
        if (_ids.Count > 0 && ShouldProcess(target, change.ToString()))
        {
            List<string> ids = [.. _ids];
            _ = TryRun(async ct => Warn(await Service.EventConsole.UpdateAsync(ids, change, ct).ConfigureAwait(false)), target);
        }
        base.EndProcessing();
    }

    internal static void Warn(NetBrainEventChangeResult result)
    {
        if (!result.Complete) NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteWarning(result.Warning ?? "NetBrain changed only some of the events."));
    }
}
