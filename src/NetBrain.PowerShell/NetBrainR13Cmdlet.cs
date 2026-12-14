// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell;

/// <summary>The base of commands that need the R13 service.</summary>
public abstract class NetBrainR13Cmdlet : NetBrainServerCmdlet
{
    private protected NetBrainR13Cmdlet()
    {
    }

    /// <summary>Answers the R13 service, or writes that the server's release is older.</summary>
    private protected NetBrainR13Service? R13(string what) => Require<NetBrainR13Service>(what);
}
