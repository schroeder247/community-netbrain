// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.DeviceSettings;

/// <summary>Names how NetBrain reaches a device's CLI, by the number Update CLI Settings takes.</summary>
public enum NetBrainCliMode
{
    /// <summary>Directly.</summary>
    DirectAccess = 0,

    /// <summary>Through another device (a jump box).</summary>
    ViaOtherDevice = 1,
}
