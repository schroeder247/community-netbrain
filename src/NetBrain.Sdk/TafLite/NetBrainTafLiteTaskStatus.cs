// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>A TAF Lite task's state.</summary>
public enum NetBrainTafLiteTaskStatus
{
    /// <summary>Waiting to run.</summary>
    Pending = 0,

    /// <summary>Running.</summary>
    Running = 1,

    /// <summary>Finished: the intents carry their result ids.</summary>
    Finished = 2,
}
