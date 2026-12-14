// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DataCenter;

/// <summary>A data center's state.</summary>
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
