// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Http.Wire;

internal sealed class CatalogWire
{
    public List<string>? DocVersions { get; set; }

    public Dictionary<string, string>? Families { get; set; }

    public List<CatalogEndpointWire>? Endpoints { get; set; }
}

internal sealed class CatalogEndpointWire
{
    public string Method { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public string Area { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public List<string>? Families { get; set; }

    public List<string>? Versions { get; set; }
}
