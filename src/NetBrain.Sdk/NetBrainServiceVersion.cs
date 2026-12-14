// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain;

/// <summary>
/// Names a NetBrain release family: the releases that share one REST API surface, and so one service in this SDK.
/// </summary>
/// <remarks>
/// The families are ordered, and each one from <see cref="R11"/> on documents every endpoint the one before it does
/// (docs/api-versions.md). <see cref="V8"/> is the line before NetBrain's one breaking release, R10.1.
/// </remarks>
public enum NetBrainServiceVersion
{
    /// <summary>NetBrain 7.1 to 8.03, R10 and R10.0a; documented as of V8.03.</summary>
    V8 = 0,

    /// <summary>R10.1 to R11.1b; documented as of R11.1b. Tenants and domains moved to <c>/V3</c> here.</summary>
    R11 = 1,

    /// <summary>R12 to R12.3a; documented as of R12.3a. Adds OAuth 2.0 and Token User sign-in, AAM and ADT.</summary>
    R12 = 2,

    /// <summary>R13; documented as of R13. Adds plugins, the GES assessment library and NetBrain Download.</summary>
    R13 = 3,
}
