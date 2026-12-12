// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.ChangeManagement;

/// <summary>Represents a runbook node's state in a Change Management execution, as NetBrain numbers it.</summary>
public enum NetBrainChangeNodeStatus
{
    /// <summary>Ready.</summary>
    Ready = 0,

    /// <summary>Running.</summary>
    Running = 1,

    /// <summary>Approved.</summary>
    Approved = 2,

    /// <summary>Completed.</summary>
    Completed = 3,

    /// <summary>Locked.</summary>
    Locked = 4,

    /// <summary>Executed.</summary>
    Executed = 5,
}
