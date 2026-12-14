// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;

// A cmdlet's parameters are properties PowerShell binds: arrays and hashtables are how a parameter takes several values
// or a set of pairs (Get-NBDevice -Hostname a,b; -Filter @{ vendor = 'Cisco' }).
[assembly: SuppressMessage("Performance", "CA1819:Properties should not return arrays", Scope = "namespaceanddescendants",
    Target = "~N:Community.NetBrain.PowerShell.Commands", Justification = "PowerShell binds array parameters.")]
[assembly: SuppressMessage("Usage", "CA2227:Collection properties should be read only", Scope = "namespaceanddescendants",
    Target = "~N:Community.NetBrain.PowerShell.Commands", Justification = "PowerShell binds hashtable parameters through their setters.")]
[assembly: SuppressMessage("Usage", "CA2227:Collection properties should be read only", Scope = "member",
    Target = "~P:Community.NetBrain.PowerShell.NetBrainNetworkSettingCmdlet.Prompt", Justification = "PowerShell binds hashtable parameters through their setters.")]
