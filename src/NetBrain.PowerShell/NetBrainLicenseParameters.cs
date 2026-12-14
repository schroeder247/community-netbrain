// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.Tenants;

namespace Community.NetBrain.PowerShell;

/// <summary>Turns the -Module and -NetworkTechnology hashtables (name = amount) into a licence.</summary>
internal static class NetBrainLicenseParameters
{
    /// <summary>
    /// Answers <paramref name="current"/> with the amounts the hashtables name set, and the modules or technologies it
    /// lacks added; <paramref name="current"/> itself when neither hashtable is given.
    /// </summary>
    public static NetBrainLicenseInfo? Merge(NetBrainLicenseInfo? current, IDictionary? modules, IDictionary? networkTechnologies)
    {
        if (modules is null && networkTechnologies is null) return current;
        List<NetBrainLicenseItem> moduleItems = [.. current?.Modules ?? []];
        Apply(moduleItems, modules);
        List<NetBrainLicenseItem>? techItems = current?.NetworkTechs is { } techs ? [.. techs] : null;
        if (networkTechnologies is not null) Apply(techItems ??= [], networkTechnologies);
        return new NetBrainLicenseInfo { Modules = moduleItems, NetworkTechs = techItems };
    }

    private static void Apply(List<NetBrainLicenseItem> items, IDictionary? amounts)
    {
        if (amounts is null) return;
        foreach (DictionaryEntry entry in amounts)
        {
            string name = LanguagePrimitives.ConvertTo<string>(entry.Key);
            int amount = LanguagePrimitives.ConvertTo<int>(entry.Value);
            int index = items.FindIndex(i => string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase));
            if (index >= 0) items[index] = items[index] with { Amount = amount };
            else items.Add(new NetBrainLicenseItem { Name = name, Amount = amount });
        }
    }
}
