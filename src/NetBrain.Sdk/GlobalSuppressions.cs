// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Diagnostics.CodeAnalysis;

// Every async member takes an optional CancellationToken last, on every overload (docs/adr/0004-conventions.md), so the
// overloads of one name each have an optional parameter (RS0026), and a shorter one has it beside a longer one (RS0027).
[assembly: SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Scope = "module",
    Justification = "ADR 0004: every async member takes an optional CancellationToken last, on every overload.")]
[assembly: SuppressMessage("ApiDesign", "RS0027:API with optional parameter(s) should have the most parameters amongst its public overloads", Scope = "module",
    Justification = "ADR 0004: every async member takes an optional CancellationToken last, on every overload.")]
// The wire shapes are created only by the JSON source generator, which the analyzer does not see.
[assembly: SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Scope = "namespaceanddescendants",
    Target = "~N:Community.NetBrain.Http.Wire", Justification = "Created by the System.Text.Json source generator when a reply is read.")]
