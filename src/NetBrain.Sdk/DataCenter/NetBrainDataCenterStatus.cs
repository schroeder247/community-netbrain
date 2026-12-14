// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DataCenter;

/// <summary>A data center's state; a number NetBrain adds later reads as its value.</summary>
/// <remarks>NetBrain lists the numbers -2 to 3 (R12.3a/Data Center Operation/Get Data Center Status.md:59).</remarks>
public enum NetBrainDataCenterStatus
{
    /// <summary>NetBrain could not tell.</summary>
    Error = -2,

    /// <summary>The deployment has no data center pair.</summary>
    Unsupported = -1,

    /// <summary>Inactive: the backup.</summary>
    Inactive = 0,

    /// <summary>Active.</summary>
    Active = 1,

    /// <summary>Being deactivated.</summary>
    Deactivating = 2,

    /// <summary>Being activated.</summary>
    Activating = 3,
}
