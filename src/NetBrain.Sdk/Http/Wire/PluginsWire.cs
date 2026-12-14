// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Plugins;

namespace Community.NetBrain.Http.Wire;

internal sealed record PluginRequest(string? ParentId, string? ParentPath, PluginInfoWire PluginInfo);

internal sealed class PluginInfoWire
{
    public string? Id { get; set; }

    public string? Name { get; set; }

    public string? Path { get; set; }

    public PluginDescriptionWire? Description { get; set; }

    public PluginInputWire? Input { get; set; }

    public List<NetBrainPluginFile>? Files { get; set; }

    public string? Author { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Rest { get; set; }

    public NetBrainPlugin ToPlugin() => new()
    {
        Id = Id,
        Name = Name,
        Path = Path,
        Description = Description?.Content,
        InputEnabled = Input?.Enabled,
        InputSample = Input?.Sample,
        Files = Files ?? [],
        Author = Author,
        Extra = Rest,
    };
}

internal sealed class PluginDescriptionWire
{
    public string? Content { get; set; }
}

internal sealed class PluginInputWire
{
    public bool? Enabled { get; set; }

    public string? Sample { get; set; }
}

internal sealed class PluginEnvelope : NetBrainEnvelope
{
    public PluginInfoWire? Plugin { get; set; }
}

internal sealed record PluginRunRequest(string Path, string? Input, string? ExecId);

internal sealed class PluginRunEnvelope : NetBrainEnvelope
{
    public string? ExecutionId { get; set; }

    public int? Status { get; set; }
}

internal sealed class PluginLogEnvelope : NetBrainEnvelope
{
    public List<NetBrainPluginLogEntry>? Logs { get; set; }
}

internal sealed class SchedulePluginEnvelope : NetBrainEnvelope
{
    public NetBrainSchedulePluginTask? SchedulePlugin { get; set; }
}
