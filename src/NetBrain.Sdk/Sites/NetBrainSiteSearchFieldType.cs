// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Sites;

/// <summary>Says how NetBrain reads a dynamic search condition's expression (<c>fieldType</c>).</summary>
public enum NetBrainSiteSearchFieldType
{
    /// <summary>As text (NetBrain's String, 0).</summary>
    Text = 0,

    /// <summary>As a number (NetBrain's Double, 1).</summary>
    Number = 1,

    /// <summary>As <c>True</c> or <c>False</c> (NetBrain's Boolean, 2).</summary>
    TrueOrFalse = 2,
}
