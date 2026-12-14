// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.TafLite;

/// <summary>Which parts of a Network Intent's results to answer (<c>output</c>).</summary>
public enum NetBrainIntentOutput
{
    /// <summary>Every part but the raw data: NetBrain's "all" leaves it out, so ask for <see cref="RawData"/> as well.</summary>
    All = 0,

    /// <summary>
    /// The commands' raw data, numbered 1 as the latest-results page and both examples number it; the run-results
    /// page's table numbers it 2 (docs/upstream-defects.md, NB-API-078). Leaving the parts out asks for every value.
    /// </summary>
    RawData = 1,

    /// <summary>The status codes (2; the run-results page's table numbers them 1).</summary>
    StatusCodes = 2,

    /// <summary>The CSV tables.</summary>
    Csv = 3,

    /// <summary>The maps.</summary>
    Maps = 4,
}
