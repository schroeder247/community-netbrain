// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>Which data a TAF Lite run's Network Intents read (<c>dataSource</c>).</summary>
public enum NetBrainTafLiteDataSource
{
    /// <summary>Live data, retrieved from the devices now (NetBrain's default).</summary>
    Live = 0,

    /// <summary>Baseline data.</summary>
    Baseline = 1,
}
