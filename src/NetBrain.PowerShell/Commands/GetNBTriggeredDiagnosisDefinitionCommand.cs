// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.TriggeredAutomation;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the Triggered Diagnosis definitions that can be triggered by hand, with the parameters each takes (TAF, R10.1 and later).</para>
/// <para type="description">-Kind Map lists definitions that trigger a map; Diagnosis, those that trigger a diagnosis task. Pass a definition's Id to Start-NBTriggeredDiagnosis -DiagnosisId.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBTriggeredDiagnosisDefinition")]
[OutputType(typeof(NetBrainTafDiagnosis))]
public sealed class GetNBTriggeredDiagnosisDefinitionCommand : NetBrainTafCmdlet
{
    /// <summary><para type="description">Map or Diagnosis.</para></summary>
    [Parameter(Mandatory = true, Position = 0)]
    [ValidateSet("Map", "Diagnosis")]
    public NetBrainTafManualKind Kind { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (Taf("Get-NBTriggeredDiagnosisDefinition") is not { } taf) return;
        NetBrainTafManualKind kind = Kind;
        NetBrainTafDomain? domain = Domain;
        _ = TryWriteEach(ct => taf.GetDiagnosesAsync(kind, domain, ct));
    }
}
