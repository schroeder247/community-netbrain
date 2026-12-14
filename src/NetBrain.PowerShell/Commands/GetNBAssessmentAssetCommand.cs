// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AssessmentLibrary;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Gets the Golden Assessment Library's assets: assessment features (AF) with their rules (AR), versions, status and relevant devices (R13.0.1 and later).</para>
/// <para type="description">-LibraryVersion and -AfId narrow them; an asset must match both when both are given.</para>
/// </summary>
[Cmdlet(VerbsCommon.Get, "NBAssessmentAsset")]
[OutputType(typeof(NetBrainAssessmentAsset))]
public sealed class GetNBAssessmentAssetCommand : NetBrainR13Cmdlet
{
    /// <summary><para type="description">Library versions, such as 2.0, matched exactly.</para></summary>
    [Parameter]
    public string[]? LibraryVersion { get; set; }

    /// <summary><para type="description">Assessment features' ids.</para></summary>
    [Parameter]
    public string[]? AfId { get; set; }

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        if (R13("Get-NBAssessmentAsset") is not { } r13) return;
        NetBrainAssessmentSelection selection = new() { LibraryVersions = LibraryVersion ?? [], AfIds = AfId ?? [] };
        _ = TryWriteEach(ct => r13.AssessmentLibrary.GetAssetsAsync(selection, ct));
    }
}
