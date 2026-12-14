// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;

namespace Community.NetBrain.Http.Wire;

internal sealed class InterfacesEnvelope : NetBrainEnvelope
{
    public List<string>? Interfaces { get; set; }
}

/// <summary>
/// Get Interface Attributes as its sample answers (<c>attributes</c>, by interface name), and as its table describes it
/// (<c>attributeName</c> and <c>interfaceAttributeValue</c>); either is read.
/// </summary>
internal sealed class InterfaceAttributesEnvelope : NetBrainEnvelope
{
    public string? Hostname { get; set; }

    public Dictionary<string, JsonElement>? Attributes { get; set; }

    public string? AttributeName { get; set; }

    public JsonElement? InterfaceAttributeValue { get; set; }
}

internal sealed record SetInterfaceAttributeRequest(string Hostname, string InterfaceName, string AttributeName, string AttributeValue);
