// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Maps;

/// <summary>Represents the file format a map is exported in (<c>format</c>).</summary>
public enum NetBrainMapFormat
{
    /// <summary>NetBrain's own map file (<c>xmap</c>), the server's default.</summary>
    Xmap,

    /// <summary>A Microsoft Visio drawing (<c>visio</c>).</summary>
    Visio,
}
