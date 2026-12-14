// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>Which Triggered Diagnosis definitions to list for triggering by hand (<c>type</c>).</summary>
public enum NetBrainTafManualKind
{
    /// <summary>No kind; not accepted.</summary>
    None = 0,

    /// <summary>Definitions that trigger a map.</summary>
    Map = 1,

    /// <summary>Definitions that trigger a diagnosis task.</summary>
    Diagnosis = 2,
}
