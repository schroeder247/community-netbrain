// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Adt;

namespace Community.NetBrain.Http.Wire;

internal sealed record AdtNewTableRequest(string Name, string Location, string? Description, IReadOnlyList<NetBrainAdtTableColumn> Columns);

internal sealed record AdtColumnsRequest(IReadOnlyList<NetBrainAdtTableColumn> Columns);

internal sealed record AdtLockRequest(bool Enable, AdtLockSettings Lock);

internal sealed record AdtLockSettings(int LockMode, string? Password, string? LockAnnotation);

internal sealed record AdtUnlockRequest(string? Password);

/// <summary>The table, under <c>tableInfo</c> as every example answers it (the tables list its fields at the top; docs/upstream-defects.md, NB-API-080).</summary>
internal sealed class AdtTableEnvelope : NetBrainEnvelope
{
    public NetBrainAdtTable? TableInfo { get; set; }
}

internal sealed class AdtCountEnvelope : NetBrainEnvelope
{
    public int? Count { get; set; }

    public string? Result { get; set; }
}
