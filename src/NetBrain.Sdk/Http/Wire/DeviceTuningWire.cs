// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json.Serialization;
using Community.NetBrain.DeviceTuning;

namespace Community.NetBrain.Http.Wire;

internal sealed record TuneRequest(bool? IsCheckPing, bool? IsCheckSnmp, bool? IsCheckCliLogin, bool? IsCheckCliEnable, IReadOnlyList<string>? Hostnames);

internal sealed class TuneStartEnvelope : NetBrainEnvelope
{
    public string? TaskId { get; set; }
}

internal sealed class TuneResultEnvelope : NetBrainEnvelope
{
    public string? TaskId { get; set; }

    public NetBrainTuneTaskStatus? Status { get; set; }

    public List<TuneDeviceWire>? Devices { get; set; }

    public NetBrainTuneResult ToResult(string taskId, List<TuneDeviceWire> devices) => new()
    {
        TaskId = TaskId ?? taskId,
        Status = Status ?? NetBrainTuneTaskStatus.Invalid,
        Devices = [.. devices.Select(static d => d.ToResult())],
    };
}

internal sealed class TuneDeviceWire
{
    public string? DeviceName { get; set; }

    public string? Log { get; set; }

    /// <summary>An object in every example; the table calls it a list.</summary>
    public TuneStateWire? TuneState { get; set; }

    public NetBrainTuneDeviceResult ToResult() => new()
    {
        DeviceName = DeviceName ?? string.Empty,
        Log = Log,
        Ping = TuneState?.Ping,
        TelnetSsh = TuneState?.TelnetSsh,
        Login = TuneState?.Login,
        Enable = TuneState?.Enable,
        SnmpReadCommunity = TuneState?.SnmpRo,
        ManagementIp = NetBrainValues.Address(TuneState?.MgrIp),
        ManagementInterface = TuneState?.MgrIntf,
        Hostname = TuneState?.Hostname,
        LiveHostname = TuneState?.LiveHostname,
        Vendor = TuneState?.Vendor,
        Model = TuneState?.Model,
        FrontServer = TuneState?.NetworkServer,
    };
}

internal sealed class TuneStateWire
{
    public string? Ping { get; set; }

    [JsonPropertyName("telnetSSH")]
    public string? TelnetSsh { get; set; }

    public string? Login { get; set; }

    public string? Enable { get; set; }

    public string? SnmpRo { get; set; }

    public string? MgrIp { get; set; }

    public string? MgrIntf { get; set; }

    public string? Hostname { get; set; }

    public string? LiveHostname { get; set; }

    public string? Vendor { get; set; }

    public string? Model { get; set; }

    public string? NetworkServer { get; set; }
}
