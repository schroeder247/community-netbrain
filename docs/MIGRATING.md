<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Migrating from the NetBrain.Api module

| Before | Now | Note |
|---|---|---|
| `New-NBSession -Host h -Credential c -Default` | `Connect-NBServer h -Credential c` (alias `New-NBSession`) | `-Host`, `-Port`, `-Scheme`, `-Name` and `-Default` still bind |
| `-CertValidation $false` | `-SkipCertificateCheck` | the old spelling is still accepted, and now honoured |
| `New-NBSessionContext` | `Connect-NBServer` | a connection holds what a context did |
| `Set-NBSessionDomain -Domain $d` | `$d \| Set-NBDomain` (alias `Set-NBSessionDomain`) | or `-Tenant name -Domain name` |
| `Get-NBTenant`, `Get-NBDomain -Tenant $t` | the same | `-Name` now filters (wildcards) |
| `Get-NBDevice`, `Get-NBDeviceAttribute`, `Get-NBDeviceConfiguration` | the same | devices stream; `-Filter @{...}`; the configuration is an object with `Configuration` |
| `Get-NBDeviceConnectedSwitchPort` | the same | |
| `Get-NBProductVersion` | the same | adds `ServiceVersion` |
| `-Session $s` | `-Connection $s` (alias `-Session`) | or a connection's name |
| `$DefaultNBSession` | `Get-NBConnection -Current` | |

The earlier module signed in and out around every command. Connections now keep one session and sign it out on
`Disconnect-NBServer`, `Remove-Module` and PowerShell's exit; `Connect-NBServer -SessionPerCommand` keeps the earlier
behaviour for unattended jobs (ADR 0005).
