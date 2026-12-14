// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Net;
using System.Net.Sockets;
using Community.NetBrain.Paths;
using Community.NetBrain.Services;

namespace Community.NetBrain.PowerShell.Commands;

/// <summary>
/// <para type="synopsis">Calculates the path between two addresses.</para>
/// <para type="description">Takes the source's gateway from the pipeline (Resolve-NBGateway), or resolves it and uses the first NetBrain answers, as NetBrain's own examples do. Writes the calculation's task id at once; with -Wait (R10.1 and later), waits for it to finish and writes its task id and overview. -PathType is for NetBrain 7.x and 8.x; -Option, -RoutingScheme and -Group for R10.1 and later.</para>
/// </summary>
[Cmdlet(VerbsLifecycle.Start, "NBPathCalculation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Low)]
[OutputType(typeof(string), typeof(NetBrainPathCalculation))]
public sealed class StartNBPathCalculationCommand : NetBrainServerCmdlet
{
    /// <summary><para type="description">The source address.</para></summary>
    [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
    [Alias("SourceIp")]
    public IPAddress Source { get; set; } = IPAddress.None;

    /// <summary><para type="description">The destination address.</para></summary>
    [Parameter(Mandatory = true, Position = 1, ValueFromPipelineByPropertyName = true)]
    [Alias("DestinationIp")]
    public IPAddress Destination { get; set; } = IPAddress.None;

    /// <summary><para type="description">The source's gateway, from Resolve-NBGateway; resolved for -Source when left out.</para></summary>
    [Parameter(ValueFromPipeline = true)]
    [NetBrainRecordTransformation(typeof(NetBrainPathGateway))]
    public NetBrainPathGateway? Gateway { get; set; }

    /// <summary><para type="description">The source port, for TCP or UDP.</para></summary>
    [Parameter]
    [ValidateRange(0, 65535)]
    public int? SourcePort { get; set; }

    /// <summary><para type="description">The destination port, for TCP or UDP.</para></summary>
    [Parameter]
    [ValidateRange(0, 65535)]
    public int? DestinationPort { get; set; }

    /// <summary><para type="description">The IP protocol, such as Tcp or Udp; IPv4 (4) when left out.</para></summary>
    [Parameter]
    public ProtocolType Protocol { get; set; } = ProtocolType.IPv4;

    /// <summary><para type="description">Reads the devices live rather than the current baseline.</para></summary>
    [Parameter]
    public SwitchParameter Live { get; set; }

    /// <summary><para type="description">Which path NetBrain 7.x and 8.x calculate.</para></summary>
    [Parameter]
    public NetBrainPathType? PathType { get; set; }

    /// <summary><para type="description">The advanced settings, such as @{ L3ActivePath = $true; ContinueWhenDeniedByAcl = $true } (R10.1 and later).</para></summary>
    [Parameter]
    [NetBrainRecordTransformation(typeof(NetBrainPathOptions))]
    public NetBrainPathOptions? Option { get; set; }

    /// <summary><para type="description">The routing scheme (R10.1 and later).</para></summary>
    [Parameter]
    public NetBrainRoutingScheme? RoutingScheme { get; set; }

    /// <summary><para type="description">The group the calculation is for (R10.1 and later).</para></summary>
    [Parameter]
    public string? Group { get; set; }

    /// <summary><para type="description">Waits for the calculation to finish and writes its overview (R10.1 and later).</para></summary>
    [Parameter]
    public SwitchParameter Wait { get; set; }

    /// <summary><para type="description">How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 2 seconds when left out.</para></summary>
    [Parameter]
    [Alias("PollIntervalSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 3600)]
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary><para type="description">How long to wait in all, such as 30m; a bare number is seconds. 10 minutes when left out.</para></summary>
    [Parameter]
    [Alias("TimeoutSec")]
    [NetBrainDurationTransformation]
    [NetBrainDurationRange(1, 86400)]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(600);

    /// <inheritdoc/>
    protected override void ProcessRecord()
    {
        string target = Source + " -> " + Destination;
        if (!ShouldProcess(target, "Calculate path")) return;
        NetBrainR11Service? waiting = null;
        if (Wait && (waiting = Require<NetBrainR11Service>("Start-NBPathCalculation -Wait")) is null) return;
        _ = TryWrite<object>(async ct =>
        {
            NetBrainPathGateway gateway = Gateway ?? await FirstGatewayAsync(ct).ConfigureAwait(false);
            NetBrainPathRequest request = new()
            {
                Source = Source,
                SourceGateway = gateway,
                Destination = Destination,
                SourcePort = SourcePort,
                DestinationPort = DestinationPort,
                Protocol = Protocol,
                Live = Live,
                PathType = PathType,
                Options = Option,
                RoutingScheme = RoutingScheme,
                Group = Group,
            };
            return waiting is null
                ? (object)await Service.Paths.StartAsync(request, ct).ConfigureAwait(false)
                : await waiting.Paths.RunAndWaitAsync(request, PollInterval, Timeout, ct).ConfigureAwait(false);
        }, target);
    }

    private async Task<NetBrainPathGateway> FirstGatewayAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<NetBrainPathGateway> gateways = await Service.Paths.ResolveGatewaysAsync(Source.ToString(), cancellationToken).ConfigureAwait(false);
        if (gateways.Count == 0) throw new NetBrainNotFoundException("NetBrain resolves no gateway for " + Source + "; pipe one from Resolve-NBGateway.");
        NetBrainPathGateway first = gateways[0];
        string name = first.GatewayName ?? first.DeviceName + "." + first.InterfaceName;
        NetBrainPipeline.Current?.Post(cmdlet => cmdlet.WriteVerbose("Using gateway " + name + ", the first of " + gateways.Count + " NetBrain resolved for " + Source + "."));
        return first;
    }
}
