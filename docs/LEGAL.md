<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# License, trademark, and warranty

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain is a trademark of
NetBrain Technologies, Inc. Provided "as is", without warranty of any kind: use at your own risk.

## License

This project is licensed under the **[Mozilla Public License Version 2.0 (MPL-2.0)](../LICENSE)**.

In plain English:

- You may **use, modify, distribute, and embed** this software in larger commercial or proprietary products, under the
  one condition below.
- If you **modify any of the source files** in this repository and distribute those modified files (in source or
  compiled form), your modified versions of those files must be made available under MPL-2.0. Running the software as a
  service is not distribution and triggers nothing.
- Files you add yourself, or proprietary code you link against MPL-2.0 files, are **not** required to be open source.

Contributions are welcomed under the same license. See [CONTRIBUTING.md](../CONTRIBUTING.md) for the contribution
process, and the [Code of Conduct](../CODE_OF_CONDUCT.md) for community expectations.

**Security:** please report vulnerabilities privately, as [SECURITY.md](../SECURITY.md) describes. Do not open a public
issue for a security problem.

## Trademark notice

This is an independent, community-maintained project. References to "NetBrain" in this project, its package names,
namespaces and source code are made under nominative fair use, only to name the product the software is designed to
work with. All rights to the NetBrain name and logo remain with NetBrain Technologies, Inc. No NetBrain logo appears in
this repository or its packages. The MPL-2.0 license under which this project is distributed grants no rights in any
trademarks; see Section 2.3 of [LICENSE](../LICENSE).

## NetBrain's documentation

The `NetBrainAPI` repositories on GitHub carry no licence, which leaves their content all rights reserved. This
repository does not copy their text, examples or code: `tools/fetch-netbrain-sources.sh` fetches them at pinned commits
into a git-ignored folder, and the generated files keep facts only (methods, paths, page names, field names, status
codes) with descriptions in this project's own words. Before distributing anything beyond that, check NetBrain's terms
and your NetBrain licence agreement. [THIRD-PARTY-NOTICES.md](../THIRD-PARTY-NOTICES.md) lists the packages the SDK and
module depend on.

## Disclaimer of warranty

> [!CAUTION]
> **No warranty.** This software is provided "AS IS", without warranty of any kind, either expressed, implied, or
> statutory. The author **cannot be held liable** for any damage that may occur while using this software.

This is a **community-supported, single-developer project**. There is no service-level agreement, no guaranteed
response time, no obligation to fix bugs, and no liability for any operational impact resulting from the use of this
software. Issues and pull requests are welcomed and reviewed on a best-effort basis.

The author cannot be held liable for any damage that may occur while using this software, including but not limited to:

- Changed, deleted or corrupted NetBrain data: devices, attributes, configurations, device groups, sites, maps, ADTs,
  applications and paths, Network Definitions, tenants, domains, users and roles.
- Changed discovery or device-access settings (Telnet/SSH logins, SNMP credentials, jump boxes, front servers), and
  devices NetBrain can no longer reach as a result.
- Discovery, benchmark, topology or plugin runs started unintentionally, and the load they put on network devices.
- Locked-out user accounts, revoked sessions, or unintended permission and licence changes.
- Exposure of passwords, tokens, client secrets or SNMP communities handled by the SDK or your scripts that use it.
- Any downstream consequence (failed change windows, incident response failure, financial loss) resulting from defects
  in this software.

**You are responsible for:**

- Testing all destructive or write operations (`Remove-*`, `Set-*`, `New-*`, bulk updates, site transactions, CSV
  imports) in a non-production environment first.
- Validating the SDK's behavior against your specific NetBrain release, configuration and integrations before relying
  on it in production.
- Securing the credentials, tokens and secrets handled by the SDK or by code that uses it.
- Backing up NetBrain before running large-scale or experimental operations.

### Legal terms (MPL-2.0 §6 and §7)

The following text is reproduced **verbatim** from Sections 6 and 7 of the [Mozilla Public License Version 2.0](../LICENSE), the license under which this software is distributed:

> **6. Disclaimer of warranty**
>
> Covered Software is provided under this License on an "as is" basis, without warranty of any kind, either expressed, implied, or statutory, including, without limitation, warranties that the Covered Software is free of defects, merchantable, fit for a particular purpose or non-infringing. The entire risk as to the quality and performance of the Covered Software is with You. Should any Covered Software prove defective in any respect, You (not any Contributor) assume the cost of any necessary servicing, repair, or correction. This disclaimer of warranty constitutes an essential part of this License. No use of any Covered Software is authorized under this License except under this disclaimer.
>
> **7. Limitation of Liability**
>
> Under no circumstances and under no legal theory, whether tort (including negligence), contract, or otherwise, shall any Contributor, or anyone who distributes Covered Software as permitted above, be liable to You for any direct, indirect, special, incidental, or consequential damages of any character including, without limitation, damages for lost profits, loss of goodwill, work stoppage, computer failure or malfunction, or any and all other commercial damages or losses, even if such party shall have been informed of the possibility of such damages. This limitation of liability shall not apply to liability for death or personal injury resulting from such party's negligence to the extent applicable law prohibits such limitation. Some jurisdictions do not allow the exclusion or limitation of incidental or consequential damages, so this exclusion and limitation may not apply to You.

The [LICENSE](../LICENSE) file is the legally authoritative source for these terms; the plain-English summaries above are provided for convenience only.
