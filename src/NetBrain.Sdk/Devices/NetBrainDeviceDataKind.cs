// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Names which of a device's current-baseline data to read (<c>dataType</c> of Get Device Data).</summary>
public enum NetBrainDeviceDataKind
{
    /// <summary>The configuration file.</summary>
    Configuration = 0,

    /// <summary>A data table, named by <see cref="NetBrainDeviceDataQuery.TableName"/>.</summary>
    DataTable = 1,

    /// <summary>The output of one CLI command, named by <see cref="NetBrainDeviceDataQuery.Command"/>.</summary>
    CommandOutput = 2,
}
