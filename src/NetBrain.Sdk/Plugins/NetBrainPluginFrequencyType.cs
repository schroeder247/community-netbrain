// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Plugins;

/// <summary>How often a scheduled plugin task runs (<c>type</c>).</summary>
public enum NetBrainPluginFrequencyType
{
    /// <summary>Once (<c>runOnce</c>).</summary>
    Once = 0,

    /// <summary>Every few hours (<c>byHour</c>).</summary>
    Hourly = 2,

    /// <summary>Every few days (<c>byDay</c>).</summary>
    Daily = 3,

    /// <summary>On days of the week, every few weeks (<c>byWeek</c>).</summary>
    Weekly = 4,

    /// <summary>On a day of some months (<c>byMonth</c>).</summary>
    Monthly = 5,
}
