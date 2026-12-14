// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TriggeredAutomation;

/// <summary>The kind of a Network Intent's status code message.</summary>
public enum NetBrainTafMessageType
{
    /// <summary>Unknown (Get Trigger Result V2 only).</summary>
    Unknown = 0,

    /// <summary>Success.</summary>
    Success = 1,

    /// <summary>Error: an alert.</summary>
    Error = 2,
}
