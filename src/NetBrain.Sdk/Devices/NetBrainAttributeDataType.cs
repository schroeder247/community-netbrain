// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Devices;

/// <summary>Names the data type of a customized device, interface or module attribute (<c>dataType</c>).</summary>
public enum NetBrainAttributeDataType
{
    /// <summary>Text (<c>string</c>).</summary>
    Text = 0,

    /// <summary>A floating-point number (<c>double</c>).</summary>
    Number,

    /// <summary>A whole number (<c>int</c>).</summary>
    WholeNumber,

    /// <summary>True or false (<c>bool</c>).</summary>
    Boolean,

    /// <summary>A list of values of one type (<c>list</c>); name that type with <see cref="NetBrainAttributeDefinition.ItemDataType"/>.</summary>
    List,

    /// <summary>A table (<c>table</c>); name its columns with <see cref="NetBrainAttributeDefinition.Columns"/>.</summary>
    Table,

    /// <summary>A time (<c>time</c>); NetBrain's device attribute pages list it from R10.1 to R12.1 only.</summary>
    Time,

    /// <summary>A MAC address (<c>mac</c>); NetBrain's device attribute pages list it from R10.1 to R12.1 only.</summary>
    MacAddress,
}
