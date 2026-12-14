// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Http;
using Community.NetBrain.Http.Wire;

namespace Community.NetBrain.ApiServers;

/// <summary>
/// Manages API Server Manager: the domain's API servers and their credentials (8.02 and later; listing them R10.0a and
/// later), AWS accounts (R10.0a and later), Azure accounts (R10.1 and later), and the discovered data of a cloud instance
/// (R10 and later). Secrets go only in request bodies, which are never logged.
/// </summary>
public class NetBrainApiServersClient
{
    private const string Aws = "/V1/CMDB/ApiServers/AWSAccounts";
    private const string Azure = "/V1/CMDB/ApiServers/AzureAccounts";

    private readonly NetBrainTransport? _transport;

    /// <summary>Initializes a client for a mock, which overrides the members it uses.</summary>
    protected NetBrainApiServersClient()
    {
    }

    internal NetBrainApiServersClient(NetBrainTransport transport) => _transport = transport;

    private protected NetBrainTransport Transport =>
        _transport ?? throw new InvalidOperationException("This client was made for a mock; override the members the test uses.");

    /// <summary>Lists the API servers configured in the domain (<c>GET /V1/CMDB/APIServers</c>, R10.0a and later).</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The API servers.</returns>
    public virtual Task<IReadOnlyList<NetBrainApiServer>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get("/V1/CMDB/APIServers"), ApiServersJsonContext.Default.ApiServersEnvelope,
            static reply => (IReadOnlyList<NetBrainApiServer>)[.. (reply.ApiServers ?? []).Select(s => { s.Extra?.Remove("password"); return s; })], cancellationToken);

    /// <summary>Changes an API server's user name and password (<c>PUT /V1/CMDB/ApiServers</c>).</summary>
    /// <param name="serverName">The API server's name in the current domain.</param>
    /// <param name="username">The new user name.</param>
    /// <param name="password">The new password.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has them.</returns>
    public virtual Task UpdateCredentialAsync(string serverName, string username, string password, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serverName);
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrEmpty(password);
        return Transport.SendAsync(NetBrainRequest.Put("/V1/CMDB/ApiServers").Body(new ApiServerCredentialRequest(serverName, username, password), ApiServersJsonContext.Default.ApiServerCredentialRequest), cancellationToken);
    }

    /// <summary>Lists AWS accounts (<c>GET /V1/CMDB/ApiServers/AWSAccounts</c>).</summary>
    /// <param name="accountId">Only the account with this AWS account id.</param>
    /// <param name="name">Only the account with this API server name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The accounts, without their secrets.</returns>
    public virtual Task<IReadOnlyList<NetBrainAwsAccount>> GetAwsAccountsAsync(string? accountId = null, string? name = null, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get(Aws).Query("accountId", accountId).Query("name", name), ApiServersJsonContext.Default.AwsAccountsEnvelope,
            static reply => (IReadOnlyList<NetBrainAwsAccount>)(reply.Accounts ?? []), cancellationToken);

    /// <summary>Answers an AWS account by its API server id (<c>GET /V1/CMDB/ApiServers/AWSAccounts/{id}</c>).</summary>
    /// <param name="id">The API server's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The account, without its secret.</returns>
    /// <exception cref="NetBrainNotFoundException">NetBrain answered no account.</exception>
    /// <exception cref="NetBrainApiException">NetBrain refused, for one with 793404 (<see cref="NetBrainApiErrorKind.NotFound"/>) when it has no account with that id.</exception>
    public virtual Task<NetBrainAwsAccount> GetAwsAccountAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return Transport.SendAsync(NetBrainRequest.Get(Aws + "/{id}").Route("id", id), ApiServersJsonContext.Default.AwsAccountEnvelope,
            reply => reply.Account ?? throw new NetBrainNotFoundException("NetBrain answered no AWS account '" + id + "'."), cancellationToken);
    }

    /// <summary>Answers an AWS account by its API server id, or <see langword="null"/> when NetBrain has none with that id.</summary>
    /// <param name="id">The API server's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The account, without its secret, or <see langword="null"/>.</returns>
    public virtual Task<NetBrainAwsAccount?> FindAwsAccountAsync(string id, CancellationToken cancellationToken = default) =>
        NetBrainFind.OrNullAsync(GetAwsAccountAsync(id, cancellationToken));

    /// <summary>Adds an AWS account (<c>POST /V1/CMDB/ApiServers/AWSAccounts</c>).</summary>
    /// <param name="account">The account, key-based or role-based.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The new API server's id.</returns>
    public virtual Task<string> CreateAwsAccountAsync(NetBrainAwsAccountDefinition account, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentException.ThrowIfNullOrWhiteSpace(account.AccountId, nameof(account));
        ArgumentException.ThrowIfNullOrWhiteSpace(account.Name, nameof(account));
        ArgumentException.ThrowIfNullOrWhiteSpace(account.FrontServerAndGroupId, nameof(account));
        if (account.AccessMethod == default) throw new ArgumentException("Name the access method: KeyBased or RoleBased.", nameof(account));
        bool keys = account.AccessMethod == NetBrainAwsAccessMethod.KeyBased, role = account.AccessMethod == NetBrainAwsAccessMethod.RoleBased;
        if (keys && (string.IsNullOrWhiteSpace(account.AccessKeyId) || string.IsNullOrEmpty(account.SecretAccessKey)))
            throw new ArgumentException("Key-based access needs AccessKeyId and SecretAccessKey.", nameof(account));
        if (role && (string.IsNullOrWhiteSpace(account.RoleName) || string.IsNullOrWhiteSpace(account.ExternalId)))
            throw new ArgumentException("Role-based access needs RoleName and ExternalId.", nameof(account));
        // An access method NetBrain's page does not list is sent with whatever the caller gave.
        AwsAccountRequest body = new(account.AccountId, account.Name, account.Description, account.AccessMethod.ToString(),
            role ? null : account.AccessKeyId, role ? null : account.SecretAccessKey, keys ? null : account.RoleName, keys ? null : account.ExternalId, keys ? null : account.SessionName,
            account.FrontServerAndGroupId);
        return Transport.SendAsync(NetBrainRequest.Post(Aws).Body(body, ApiServersJsonContext.Default.AwsAccountRequest), ApiServersJsonContext.Default.CreatedIdEnvelope,
            static reply => reply.Id ?? throw new InvalidDataException("NetBrain added the AWS account but answered no id."), cancellationToken);
    }

    /// <summary>Changes an AWS account's access key id, secret access key, or both (<c>PATCH /V1/CMDB/ApiServers/AWSAccounts</c>).</summary>
    /// <param name="id">The API server's id.</param>
    /// <param name="accessKeyId">The new access key id, if any.</param>
    /// <param name="secretAccessKey">The new secret access key, if any.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has them.</returns>
    public virtual Task UpdateAwsAccountKeysAsync(string id, string? accessKeyId, string? secretAccessKey, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (string.IsNullOrEmpty(accessKeyId) && string.IsNullOrEmpty(secretAccessKey)) throw new ArgumentException("Give an access key id, a secret access key, or both.", nameof(accessKeyId));
        return Transport.SendAsync(new NetBrainRequest(HttpMethod.Patch, Aws).Body(new AwsKeysRequest(id, NullIfEmpty(accessKeyId), NullIfEmpty(secretAccessKey)), ApiServersJsonContext.Default.AwsKeysRequest), cancellationToken);
    }

    /// <summary>Deletes an AWS account (<c>DELETE /V1/CMDB/ApiServers/AWSAccounts/{id}</c>).</summary>
    /// <param name="id">The API server's id.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the account is deleted.</returns>
    public virtual Task DeleteAwsAccountAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return Transport.SendAsync(NetBrainRequest.Delete(Aws + "/{id}").Route("id", id), cancellationToken);
    }

    /// <summary>Lists Azure accounts (<c>GET /V1/CMDB/ApiServers/AzureAccounts</c>, R10.1 and later).</summary>
    /// <param name="accountId">Only the account with this endpoint.</param>
    /// <param name="name">Only the account with this API server name.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The accounts, without their secrets.</returns>
    /// <remarks>The page shows no reply; the accounts are read from <c>accounts</c>, as AWS answers them (docs/upstream-defects.md, NB-API-082).</remarks>
    public virtual Task<IReadOnlyList<NetBrainAzureAccount>> GetAzureAccountsAsync(string? accountId = null, string? name = null, CancellationToken cancellationToken = default) =>
        Transport.SendAsync(NetBrainRequest.Get(Azure).Query("accountId", accountId).Query("name", name), ApiServersJsonContext.Default.AzureAccountsEnvelope,
            static reply => (IReadOnlyList<NetBrainAzureAccount>)(reply.Accounts ?? reply.AzureAccounts ?? []), cancellationToken);

    /// <summary>Changes which virtual networks discovery takes in or leaves out of an Azure account (<c>PATCH /V1/CMDB/ApiServers/AzureAccounts</c>, R10.1 and later).</summary>
    /// <param name="id">The API server's id.</param>
    /// <param name="excludedVirtualNetworks">The virtual networks to leave out, if changed.</param>
    /// <param name="includedVirtualNetworks">The only virtual networks to take in, if changed.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when NetBrain has them.</returns>
    public virtual Task UpdateAzureAccountAsync(string id, string? excludedVirtualNetworks, string? includedVirtualNetworks, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (excludedVirtualNetworks is null && includedVirtualNetworks is null) throw new ArgumentException("Give the virtual networks to leave out, to take in, or both.", nameof(excludedVirtualNetworks));
        return Transport.SendAsync(new NetBrainRequest(HttpMethod.Patch, Azure).Body(new AzureAccountRequest(id, excludedVirtualNetworks, includedVirtualNetworks), ApiServersJsonContext.Default.AzureAccountRequest), cancellationToken);
    }

    /// <summary>Deletes a cloud or controller instance's discovered data from the domain (<c>DELETE /V1/CMDB/TechInstance/{techType}/{instance}</c>, R10 and later).</summary>
    /// <param name="techType">The technology, such as <c>AWS</c> or <c>Azure</c>.</param>
    /// <param name="instance">The instance: an AWS account id, an Azure client id, an APIC or vCenter address.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the data is deleted.</returns>
    public virtual Task DeleteTechInstanceAsync(string techType, string instance, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(techType);
        ArgumentException.ThrowIfNullOrWhiteSpace(instance);
        return Transport.SendAsync(NetBrainRequest.Delete("/V1/CMDB/TechInstance/{techType}/{instance}").Route("techType", techType).Route("instance", instance), cancellationToken);
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;
}
