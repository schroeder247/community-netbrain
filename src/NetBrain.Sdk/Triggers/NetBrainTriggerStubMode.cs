// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Triggers;

/// <summary>Represents when a triggered diagnosis runs (<c>basic_setting.stub_setting.mode</c>).</summary>
public enum NetBrainTriggerStubMode
{
    /// <summary>Now.</summary>
    RealTime = 0,

    /// <summary>When a user opens it.</summary>
    OnDemand = 1,
}
