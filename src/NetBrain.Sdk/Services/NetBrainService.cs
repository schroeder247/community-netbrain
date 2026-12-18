// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using System.Text.Json.Nodes;
using Community.NetBrain.ApiServers;
using Community.NetBrain.AuditLogs;
using Community.NetBrain.Benchmark;
using Community.NetBrain.Catalog;
using Community.NetBrain.ChangeAnalysis;
using Community.NetBrain.ChangeManagement;
using Community.NetBrain.DeviceGroups;
using Community.NetBrain.Devices;
using Community.NetBrain.DeviceSettings;
using Community.NetBrain.DeviceTuning;
using Community.NetBrain.Discovery;
using Community.NetBrain.Events;
using Community.NetBrain.Files;
using Community.NetBrain.Http;
using Community.NetBrain.Interfaces;
using Community.NetBrain.Maps;
using Community.NetBrain.Modules;
using Community.NetBrain.NetworkSettings;
using Community.NetBrain.Paths;
using Community.NetBrain.Sites;
using Community.NetBrain.Tenants;
using Community.NetBrain.Topology;
using Community.NetBrain.Triggers;
using Community.NetBrain.Users;

namespace Community.NetBrain.Services;

/// <summary>
/// The core service: the calls every NetBrain release family shares, one client per documentation area. Each family's
/// service derives from it (<see cref="NetBrainV8Service"/>; <see cref="NetBrainR11Service"/>, then
/// <see cref="NetBrainR12Service"/>, then <see cref="NetBrainR13Service"/>) and adds or overrides only what its release
/// changed. Every documented endpoint, typed here or not, is reachable through <see cref="SendAsync"/>.
/// </summary>
public class NetBrainService
{
    private readonly NetBrainTransport? _transport;
    private readonly NetBrainDevicesClient _devices;
    private readonly NetBrainDeviceGroupsClient _deviceGroups;
    private readonly NetBrainDiscoveryClient _discovery;
    private readonly NetBrainSitesClient _sites;
    private readonly NetBrainTenantsClient _tenants;
    private readonly NetBrainTopologyClient _topology;
    private readonly NetBrainInterfacesClient _interfaces;
    private readonly NetBrainModulesClient _modules;
    private readonly NetBrainBenchmarkClient _benchmark;
    private readonly NetBrainPathsClient _paths;
    private readonly NetBrainMapsClient _maps;
    private readonly NetBrainTriggersClient _triggers;
    private readonly NetBrainUsersClient _users;
    private readonly NetBrainRolesClient _roles;
    private readonly NetBrainDeviceAccessPoliciesClient _deviceAccessPolicies;
    private readonly NetBrainSharedDeviceSettingsClient _sharedDeviceSettings;
    private readonly NetBrainNetworkSettingsClient _networkSettings;
    private readonly NetBrainDeviceTuningClient _deviceTuning;
    private readonly NetBrainChangeManagementClient _changeManagement;
    private readonly NetBrainEventConsoleClient _eventConsole;
    private readonly NetBrainTriggeredEventsClient _triggeredEvents;
    private readonly NetBrainFilesClient _files;
    private readonly NetBrainChangeAnalysisClient _changeAnalysis;
    private readonly NetBrainAuditLogsClient _auditLogs;
    private readonly NetBrainApiServersClient _apiServers;

    /// <summary>Initializes a service for a mock, which overrides the members it uses.</summary>
    protected NetBrainService()
    {
        _devices = null!;
        _deviceGroups = null!;
        _discovery = null!;
        _sites = null!;
        _tenants = null!;
        _topology = null!;
        _interfaces = null!;
        _modules = null!;
        _benchmark = null!;
        _paths = null!;
        _maps = null!;
        _triggers = null!;
        _users = null!;
        _roles = null!;
        _deviceAccessPolicies = null!;
        _sharedDeviceSettings = null!;
        _networkSettings = null!;
        _deviceTuning = null!;
        _changeManagement = null!;
        _eventConsole = null!;
        _triggeredEvents = null!;
        _files = null!;
        _changeAnalysis = null!;
        _auditLogs = null!;
        _apiServers = null!;
    }

    private protected NetBrainService(NetBrainTransport transport, NetBrainServiceVersion version)
    {
        _transport = transport;
        Version = version;
        _devices = new NetBrainDevicesClient(transport);
        _deviceGroups = new NetBrainDeviceGroupsClient(transport);
        _discovery = new NetBrainDiscoveryClient(transport);
        _sites = new NetBrainSitesClient(transport);
        _tenants = new NetBrainTenantsClient(transport);
        _topology = new NetBrainTopologyClient(transport, pagesOneIpTable: version >= NetBrainServiceVersion.R11);
        _interfaces = new NetBrainInterfacesClient(transport);
        _modules = new NetBrainModulesClient(transport);
        _benchmark = new NetBrainBenchmarkClient(transport);
        _paths = new NetBrainPathsClient(transport);
        _maps = new NetBrainMapsClient(transport);
        _triggers = new NetBrainTriggersClient(transport);
        _users = new NetBrainUsersClient(transport);
        _roles = new NetBrainRolesClient(transport);
        _deviceAccessPolicies = new NetBrainDeviceAccessPoliciesClient(transport);
        _sharedDeviceSettings = new NetBrainSharedDeviceSettingsClient(transport);
        _networkSettings = new NetBrainNetworkSettingsClient(transport);
        _deviceTuning = new NetBrainDeviceTuningClient(transport);
        _changeManagement = version >= NetBrainServiceVersion.R12 ? new NetBrainR12ChangeManagementClient(transport) : new NetBrainChangeManagementClient(transport);
        _eventConsole = new NetBrainEventConsoleClient(transport);
        _triggeredEvents = new NetBrainTriggeredEventsClient(transport);
        _files = new NetBrainFilesClient(transport);
        _changeAnalysis = new NetBrainChangeAnalysisClient(transport);
        _auditLogs = new NetBrainAuditLogsClient(transport);
        _apiServers = new NetBrainApiServersClient(transport);
    }

    /// <summary>Gets the release family this service talks to.</summary>
    public virtual NetBrainServiceVersion Version { get; }

    /// <summary>
    /// Gets the NetBrain documentation release the server reported, such as <c>R12.1</c>, which every call is checked
    /// against before it is sent; <see langword="null"/> when the family was pinned or the server did not say.
    /// </summary>
    public virtual string? Release => Transport.ServerVersion?.Release;

    /// <summary>Gets the device inventory calls.</summary>
    public virtual NetBrainDevicesClient Devices => _devices;

    /// <summary>Gets the device group calls.</summary>
    public virtual NetBrainDeviceGroupsClient DeviceGroups => _deviceGroups;

    /// <summary>Gets the discovery task calls.</summary>
    public virtual NetBrainDiscoveryClient Discovery => _discovery;

    /// <summary>Gets the site calls: the site tree, site devices, and the site transactions changes are made in.</summary>
    public virtual NetBrainSitesClient Sites => _sites;

    /// <summary>Gets the tenant and domain calls: reading, creating, changing and deleting them, and who can reach them.</summary>
    public virtual NetBrainTenantsClient Tenants => _tenants;

    /// <summary>Gets the topology calls.</summary>
    public virtual NetBrainTopologyClient Topology => _topology;

    /// <summary>Gets the calls on devices' interfaces and their attributes.</summary>
    public virtual NetBrainInterfacesClient Interfaces => _interfaces;

    /// <summary>Gets the calls on devices' modules and their attributes.</summary>
    public virtual NetBrainModulesClient Modules => _modules;

    /// <summary>Gets the benchmark task calls.</summary>
    public virtual NetBrainBenchmarkClient Benchmark => _benchmark;

    /// <summary>Gets the path calculation calls.</summary>
    public virtual NetBrainPathsClient Paths => _paths;

    /// <summary>Gets the map export and delete calls.</summary>
    public virtual NetBrainMapsClient Maps => _maps;

    /// <summary>Gets the triggered diagnosis call.</summary>
    public virtual NetBrainTriggersClient Triggers => _triggers;

    /// <summary>Gets the user account and usage report calls.</summary>
    public virtual NetBrainUsersClient Users => _users;

    /// <summary>Gets the role calls.</summary>
    public virtual NetBrainRolesClient Roles => _roles;

    /// <summary>Gets the device access policy calls.</summary>
    public virtual NetBrainDeviceAccessPoliciesClient DeviceAccessPolicies => _deviceAccessPolicies;

    /// <summary>Gets the calls on the settings NetBrain reaches devices with: front server, locks, CLI, SNMP and API servers.</summary>
    public virtual NetBrainSharedDeviceSettingsClient SharedDeviceSettings => _sharedDeviceSettings;

    /// <summary>Gets the calls that add, change and delete network settings: logins, SNMP credentials, jump boxes and SSH keys.</summary>
    public virtual NetBrainNetworkSettingsClient NetworkSettings => _networkSettings;

    /// <summary>Gets the calls that tune devices' access: have NetBrain try reaching them, and answer how each went.</summary>
    public virtual NetBrainDeviceTuningClient DeviceTuning => _deviceTuning;

    /// <summary>Gets the Change Management calls: tickets bound and approved, and scheduled tasks.</summary>
    public virtual NetBrainChangeManagementClient ChangeManagement => _changeManagement;

    /// <summary>Gets the Event Console calls: events read, acknowledged, closed and deleted.</summary>
    public virtual NetBrainEventConsoleClient EventConsole => _eventConsole;

    /// <summary>Gets the Event Driven Trigger calls (8.02 and later): third-party tickets sent as events, and how NetBrain handled them.</summary>
    public virtual NetBrainTriggeredEventsClient TriggeredEvents => _triggeredEvents;

    /// <summary>Gets the File Download calls: NetBrain's file tree listed, and files and folders downloaded.</summary>
    public virtual NetBrainFilesClient Files => _files;

    /// <summary>Gets the Change Analysis Report calls (8.03 and later): reports of what changed on devices, exported as files.</summary>
    public virtual NetBrainChangeAnalysisClient ChangeAnalysis => _changeAnalysis;

    /// <summary>Gets the audit log calls (8.03 and later).</summary>
    public virtual NetBrainAuditLogsClient AuditLogs => _auditLogs;

    /// <summary>Gets the API Server Management calls: API servers and their credentials, AWS and Azure accounts, cloud instances' data.</summary>
    public virtual NetBrainApiServersClient ApiServers => _apiServers;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This service was made for a mock; override the members the test uses.");

    /// <summary>Answers the release the server reports.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The version.</returns>
    public virtual Task<NetBrainProductVersion> GetProductVersionAsync(CancellationToken cancellationToken = default) =>
        ProductVersionAsync(Transport, cancellationToken);

    /// <summary>
    /// Sends any NetBrain call and answers its reply's JSON, after NetBrain's status code is checked: the way to every
    /// endpoint this SDK does not type yet. The call is checked against the endpoint catalog first, and refused when this
    /// family's documentation does not have it, or (like every typed call) when the server's release is older than the
    /// first that documents it.
    /// </summary>
    /// <param name="method">The HTTP method.</param>
    /// <param name="path">
    /// The path under <c>/ServicesAPI/API</c>, with its values, such as <c>/V1/CMDB/Sites/Devices</c>. A path copied from
    /// NetBrain's documentation with <c>/ServicesAPI/API</c> in front is read the same.
    /// </param>
    /// <param name="query">Query parameters; a name may repeat.</param>
    /// <param name="body">The JSON body, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The reply's JSON.</returns>
    /// <exception cref="NetBrainApiException">Its <see cref="NetBrainApiException.Kind"/> is <see cref="NetBrainApiErrorKind.NotSupported"/>: NetBrain documents the endpoint for other release families only.</exception>
    /// <exception cref="NetBrainApiException">
    /// The server's release is older than the first that documents the endpoint (<see cref="NetBrainApiErrorKind.NotSupported"/>); nothing was sent.
    /// </exception>
    public virtual Task<JsonElement> SendAsync(HttpMethod method, string path, IEnumerable<KeyValuePair<string, string>>? query = null, JsonNode? body = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        // NetBrain's pages write each URL from /ServicesAPI/API: sent as it is, that would be asked for twice over.
        const string ApiRoot = "/ServicesAPI/API/";
        path = path.TrimStart();
        if (!path.StartsWith('/')) path = "/" + path;
        if (path.StartsWith(ApiRoot, StringComparison.OrdinalIgnoreCase)) path = path[(ApiRoot.Length - 1)..];
        NetBrainEndpoint? endpoint = NetBrainEndpointCatalog.Default.Find(method, path);
        if (endpoint is null) NetBrainLog.Uncatalogued(Transport.Logger, method.Method, path);
        else if (!endpoint.IsAvailableIn(Version))
            throw new NetBrainApiException(NetBrainApiErrorKind.NotSupported, "NetBrain documents " + endpoint.Method + " " + endpoint.Path + " ('" + endpoint.Name + "') for "
                + (endpoint.ServiceVersions.Count == 0 ? "no pinned release family" : string.Join(", ", endpoint.ServiceVersions)) + ", not " + Version + ".");
        int question = path.IndexOf('?', StringComparison.Ordinal);
        NetBrainRequest request = new(method, question >= 0 ? path[..question] : path);
        if (question >= 0)
        {
            foreach (string pair in path[(question + 1)..].Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                int equals = pair.IndexOf('=', StringComparison.Ordinal);
                request.Query(Uri.UnescapeDataString(equals < 0 ? pair : pair[..equals]), equals < 0 ? string.Empty : Uri.UnescapeDataString(pair[(equals + 1)..]));
            }
        }
        foreach (KeyValuePair<string, string> parameter in query ?? []) request.Query(parameter.Key, parameter.Value);
        if (body is not null) request.Json(body.ToJsonString());
        return Transport.SendRawAsync(request, cancellationToken);
    }

    /// <summary>Creates the service for a release family.</summary>
    internal static NetBrainService Create(NetBrainTransport transport, NetBrainServiceVersion version) => version switch
    {
        NetBrainServiceVersion.V8 => new NetBrainV8Service(transport),
        NetBrainServiceVersion.R11 => new NetBrainR11Service(transport),
        NetBrainServiceVersion.R12 => new NetBrainR12Service(transport),
        NetBrainServiceVersion.R13 => new NetBrainR13Service(transport),
        _ => throw new ArgumentOutOfRangeException(nameof(version), version, "Not a NetBrain release family this SDK has a service for."),
    };

    /// <summary>Asks the server for its release (<c>GET /V1/System/ProductVersion</c>, documented by every family).</summary>
    internal static Task<NetBrainProductVersion> ProductVersionAsync(NetBrainTransport transport, CancellationToken cancellationToken) =>
        transport.SendAsync(NetBrainRequest.Get("/V1/System/ProductVersion"), NetBrainJsonContext.Default.ProductVersionEnvelope,
            static reply => new NetBrainProductVersion
            {
                ProductVersion = reply.ProductVersion ?? string.Empty,
                SoftwareVersion = reply.SoftwareVersion,
                Date = reply.Date,
                GitVersion = reply.GitVersion,
                Extra = reply.Rest,
            }, cancellationToken);
}
