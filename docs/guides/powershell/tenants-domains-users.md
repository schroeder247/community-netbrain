<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Set up a tenant, its domains and users

Use this to give a new team its own tenant, with a domain, a licence and its people.

## The tenant and its licence

From R10.1, a licence is an amount per module and per network technology. Start from the template, which lists what
the system can give:

```powershell
Get-NBLicenseTemplate
New-NBTenant Lab -Module @{ Foundation = 100; 'Change Management' = 10 } -Description 'Test lab'
```

On 8.x servers (7.1 to R10.0a) a licence is a node count:

```powershell
New-NBTenant Lab -MaximumNodes 1000
```

`Get-NBSystemLicense` shows what is left to give, on either kind of server.

## A domain

```powershell
New-NBDomain Production -Tenant Lab -Module @{ Foundation = 50 }
```

## Users, roles and access

```powershell
New-NBUser alice -Email alice@example.com -FirstName Alice -LastName Smith -Password (Read-Host 'Password' -AsSecureString)
Add-NBTenantUser alice -Tenant Lab
Add-NBDomainUser alice -Domain Production -Tenant Lab -Role Engineer
```

Users from Active Directory or LDAP arrive with `Sync-NBExternalUser` once an external authentication server is
configured (`New-NBExternalAuthentication`, R12.3 and later).

## Device access

A device access policy limits what a user may do on which devices:

```powershell
Set-NBDomain -Tenant Lab -Domain Production
New-NBDeviceAccessPolicy 'Lab read-only' ViewData -SitePath 'My Network/Lab'
Add-NBUserDeviceAccessPolicy alice -Policy 'Lab read-only'
```

## Check

```powershell
Get-NBDomainLicenseUsage -Tenant Lab
Get-NBDeviceAccessPolicy -UserName alice
```
