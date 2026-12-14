// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Community.NetBrain.Http.Wire;

/// <summary>Get All Modules as its sample answers (<c>modules</c>) and as its table spells it (<c>moudules</c>).</summary>
internal sealed class ModulesEnvelope : NetBrainEnvelope
{
    public List<string>? Modules { get; set; }

    [JsonPropertyName("moudules")]
    public List<string>? Misspelled { get; set; }
}

/// <summary>
/// Get Module Attributes as its sample answers one attribute (<c>attributeName</c>, <c>moduleAttributeValue</c>), and
/// all of them as the interface call does (<c>attributes</c>); either is read.
/// </summary>
internal sealed class ModuleAttributesEnvelope : NetBrainEnvelope
{
    public string? Hostname { get; set; }

    public string? AttributeName { get; set; }

    public JsonElement? ModuleAttributeValue { get; set; }

    public Dictionary<string, JsonElement>? Attributes { get; set; }
}

internal sealed record SetModuleAttributeRequest(string Hostname, string ModuleName, string AttributeName, string AttributeValue);

internal sealed record DeleteModuleAttributeRequest(string AttributeName);
