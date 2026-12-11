// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Discovery;

/// <summary>Names how discovery reaches a device's command line.</summary>
public enum NetBrainCliType
{
    /// <summary>Telnet.</summary>
    Telnet = 0,

    /// <summary>SSH.</summary>
    Ssh = 1,
}
