// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceTuning;

/// <summary>Represents a tune task's state and the results NetBrain has so far, device by device.</summary>
public sealed record NetBrainTuneResult
{
    /// <summary>Gets the task's id.</summary>
    public string TaskId { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets the task's state.</summary>
    public NetBrainTuneTaskStatus Status { get; init; }

    /// <summary>Gets the devices' results.</summary>
    public IReadOnlyList<NetBrainTuneDeviceResult> Devices { get; init => field = value ?? []; } = [];
}
