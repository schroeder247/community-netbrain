// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Deletes Event Console events (8.0 and later).</para>
/// <para type="description">Names the events by id, or takes them from Get-NBEvent through the pipeline (together, in one call). When NetBrain deletes only some of the events it says which in a warning.</para>
/// </summary>
[Cmdlet(VerbsCommon.Remove, "NBEvent", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
[OutputType(typeof(void))]
public sealed class RemoveNBEventCommand : NetBrainServerCmdlet
{
    private readonly List<string> _ids = [];

    /// <summary><para type="description">The events' ids.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
    public string[] EventId { get; set; } = [];

    /// <inheritdoc/>
    protected override void ProcessRecord() => _ids.AddRange(EventId);

    /// <inheritdoc/>
    protected override void EndProcessing()
    {
        string target = string.Join(", ", _ids);
        if (_ids.Count > 0 && ShouldProcess(target, "Delete events"))
        {
            List<string> ids = [.. _ids];
            _ = TryRun(async ct => SetNBEventCommand.Warn(await Service.EventConsole.DeleteAsync(ids, ct).ConfigureAwait(false)), target);
        }
        base.EndProcessing();
    }
}
