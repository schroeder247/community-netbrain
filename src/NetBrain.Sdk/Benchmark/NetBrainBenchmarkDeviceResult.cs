// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Serialization;
using Community.NetBrain.Http;

namespace Community.NetBrain.Benchmark;

/// <summary>
/// Represents how a benchmark run went for one device (<c>POST /V1/CMDB/Benchmark/Result/DeviceInfo</c>, R10.0a and later).
/// Each outcome is as NetBrain writes it, such as <c>Succeed</c>, <c>Failed</c> or <c>N/A</c>.
/// </summary>
/// <remarks>
/// The run's log and time spent are in NetBrain's sample but not its table (docs/upstream-defects.md); the sample's
/// <c>operateInfo</c> and <c>deviceSubType</c> are kept in <see cref="AdditionalProperties"/>.
/// </remarks>
public sealed record NetBrainBenchmarkDeviceResult
{
    /// <summary>Gets the device id.</summary>
    public string? DeviceId { get; init; }

    /// <summary>Gets the device's hostname.</summary>
    public string DeviceName { get; init => field = value ?? string.Empty; } = string.Empty;

    /// <summary>Gets how retrieving the configuration went (<c>config</c>).</summary>
    [JsonPropertyName("config")]
    public string? Configuration { get; init; }

    /// <summary>Gets how retrieving the CLI configuration went (<c>cliConfig</c>).</summary>
    [JsonPropertyName("cliConfig")]
    public string? CliConfiguration { get; init; }

    /// <summary>Gets how retrieving the route table went.</summary>
    public string? RouteTable { get; init; }

    /// <summary>Gets how retrieving the ARP table went.</summary>
    public string? ArpTable { get; init; }

    /// <summary>Gets how retrieving the MAC table went.</summary>
    public string? MacTable { get; init; }

    /// <summary>Gets how retrieving the CDP table went.</summary>
    public string? CdpTable { get; init; }

    /// <summary>Gets how retrieving the STP table went.</summary>
    public string? StpTable { get; init; }

    /// <summary>Gets how retrieving the BGP neighbor table went (<c>bgpNbrTable</c>).</summary>
    [JsonPropertyName("bgpNbrTable")]
    public string? BgpNeighborTable { get; init; }

    /// <summary>Gets how retrieving the device information went.</summary>
    public string? DeviceInfo { get; init; }

    /// <summary>Gets how retrieving the interface information went.</summary>
    public string? InterfaceInfo { get; init; }

    /// <summary>Gets how retrieving each NCT table went (<c>nctTable</c>).</summary>
    [JsonPropertyName("nctTable")]
    public IReadOnlyList<NetBrainBenchmarkTableResult> NctTables { get; init => field = value ?? []; } = [];

    /// <summary>Gets the run's log for the device.</summary>
    public string? Log { get; init; }

    /// <summary>Gets how long the device took (<c>spendSecond</c>, a number of seconds), or <see langword="null"/> when the server sent none.</summary>
    [JsonPropertyName("spendSecond")]
    [JsonConverter(typeof(DurationConverter))]
    public TimeSpan? Spent { get; init; }

    /// <summary>Gets the fields the server sent that this type does not name, as it sent them.</summary>
    [JsonIgnore]
    public IReadOnlyDictionary<string, JsonElement> AdditionalProperties =>
        Extra is null ? System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>.Empty : new System.Collections.ObjectModel.ReadOnlyDictionary<string, JsonElement>(Extra);

    [JsonExtensionData]
    [JsonInclude]
    internal IDictionary<string, JsonElement>? Extra { get; set; }
}
