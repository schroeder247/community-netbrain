<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# License, trademark, and warranty

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain, Qapp and Smart CLI are trademarks or registered trademarks of NetBrain Technologies, Inc. Provided "as is", without warranty of any kind: use at your own risk.

## License

This project is licensed under the **[Mozilla Public License Version 2.0 (MPL-2.0)](../LICENSE)**. Every source file
carries the license's notice (its Exhibit A) and SPDX tags; files that cannot hold a comment are covered by
`REUSE.toml`, and `reuse lint` checks that every file is accounted for.

In plain English, and not as a substitute for the license's text:

- You may **use, modify, distribute and embed** this software, in commercial and proprietary products too.
- If you **distribute modified versions of this project's files**, in source or compiled form, those files stay under
  MPL-2.0 and their source must be available. Running the software as a service is not distribution.
- Files of your own, and code that only calls this SDK or the module, are not required to be open source.

Contributions are accepted under the same license; see [CONTRIBUTING.md](../CONTRIBUTING.md). Report a vulnerability
privately, as [SECURITY.md](../SECURITY.md) explains, never in a public issue.

## Third-party components

The NuGet package redistributes no third-party code. The PowerShell module folder carries the assemblies of the .NET
libraries and Polly it depends on, under the MIT and BSD-3-Clause licenses;
[THIRD-PARTY-NOTICES.md](../THIRD-PARTY-NOTICES.md) lists each with its copyright and reproduces the license texts
and the notices those packages carry. The package and the module folder each include that file and the LICENSE.

## NetBrain's documentation

NetBrain's REST API documentation lives in the `NetBrainAPI` repositories on GitHub, which carry no license: their
content is all rights reserved. This repository does not copy their text, examples or code.
`tools/fetch-netbrain-sources.sh` fetches them at the commits `tools/netbrain-sources.lock` pins into a git-ignored
folder, and the generated files keep facts only (methods, paths, page names, field names, status codes); every
description in the SDK, the help and the docs is in this project's own words, citing the page it rests on as
`<release>/<page>:<line>`. Before you distribute anything beyond that, check NetBrain's terms and your NetBrain
license agreement.

## Trademark notice

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain, Qapp and Smart CLI are trademarks or registered trademarks of NetBrain Technologies, Inc.

This is an independent, community-maintained project. "NetBrain" appears in its name, package and module names,
namespaces and command nouns only to identify the product the software works with, which is nominative use; all rights
in the NetBrain name and logos remain with their owner. The project uses no NetBrain logo. The MPL-2.0 grants no rights
in any trademark (section 2.3 of the [LICENSE](../LICENSE)). Other product names are the trademarks of their owners and
are used only to identify them.

## Disclaimer of warranty

> [!CAUTION]
> **No warranty. Use at your own risk.** This software is provided "as is", without warranty of any kind, either
> expressed, implied or statutory. Its contributors cannot be held liable for any damage that may occur while using it.

This is a **community-supported project**. There is no service-level agreement, no guaranteed response time, no
obligation to fix a bug, and no liability for any operational impact of using it. Issues and pull requests are
reviewed on a best-effort basis. The risk includes, without limitation:

- sites, devices, device groups, paths, maps, tenants, domains, users or roles created, changed or deleted by a call
  or a command, including by a filter that matched more than intended;
- discovery, benchmark, Change Management, Triggered Automation and plugin tasks started, scheduled or stopped, and
  what those tasks then do to your network devices;
- NetBrain licenses, data center states and front server assignments changed by a call or a command;
- exposure of a password, API key, client secret or session token handled by the SDK, the module or a script that uses
  them;
- any consequence downstream of a defect, such as a missed incident, an outage or a financial loss.

**You are responsible for:**

- trying every change (`New-*`, `Set-*`, `Remove-*`, `Start-*`, `Invoke-*`, and the SDK's writes) against a lab or a
  non-production domain first, with `-WhatIf` where the command offers it;
- checking the behaviour against your own NetBrain release and configuration before relying on it in production;
- keeping credentials, API keys and tokens secret, and the NetBrain account the SDK or module signs in with at the least
  privilege it needs;
- reviewing a change before you apply it to production, and keeping NetBrain's backups current.

### Legal terms (MPL-2.0 §6 and §7)

Reproduced **verbatim** from Sections 6 and 7 of the [Mozilla Public License Version 2.0](../LICENSE), the license this
software is distributed under:

> **6. Disclaimer of Warranty**
>
> Covered Software is provided under this License on an "as is" basis, without warranty of any kind, either expressed,
> implied, or statutory, including, without limitation, warranties that the Covered Software is free of defects,
> merchantable, fit for a particular purpose or non-infringing. The entire risk as to the quality and performance of
> the Covered Software is with You. Should any Covered Software prove defective in any respect, You (not any
> Contributor) assume the cost of any necessary servicing, repair, or correction. This disclaimer of warranty
> constitutes an essential part of this License. No use of any Covered Software is authorized under this License
> except under this disclaimer.
>
> **7. Limitation of Liability**
>
> Under no circumstances and under no legal theory, whether tort (including negligence), contract, or otherwise, shall
> any Contributor, or anyone who distributes Covered Software as permitted above, be liable to You for any direct,
> indirect, special, incidental, or consequential damages of any character including, without limitation, damages for
> lost profits, loss of goodwill, work stoppage, computer failure or malfunction, or any and all other commercial
> damages or losses, even if such party shall have been informed of the possibility of such damages. This limitation
> of liability shall not apply to liability for death or personal injury resulting from such party's negligence to the
> extent applicable law prohibits such limitation. Some jurisdictions do not allow the exclusion or limitation of
> incidental or consequential damages, so this exclusion and limitation may not apply to You.

The [LICENSE](../LICENSE) is the legally authoritative text; the summaries on this page are for convenience only and
are not legal advice.
