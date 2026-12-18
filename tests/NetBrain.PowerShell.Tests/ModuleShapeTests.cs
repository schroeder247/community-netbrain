// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Collections.ObjectModel;
using System.Management.Automation;
using System.Reflection;
using System.Security;
using Xunit;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class ModuleShapeTests
{
    private static readonly string s_folder = Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!;
    private static readonly Type[] s_cmdlets = [.. typeof(NetBrainCmdlet).Assembly.GetTypes().Where(t => t.GetCustomAttribute<CmdletAttribute>() is not null)];

    private static string NameOf(Type cmdlet)
    {
        CmdletAttribute attribute = cmdlet.GetCustomAttribute<CmdletAttribute>()!;
        return attribute.VerbName + "-" + attribute.NounName;
    }

    private static Hashtable Manifest()
    {
        using SmaPowerShell shell = ModuleHarness.Shell();
        return (Hashtable)shell.AddCommand("Import-PowerShellDataFile").AddParameter("Path", Path.Combine(s_folder, "Community.NetBrain.psd1")).Invoke()[0].BaseObject;
    }

    [Fact]
    public void The_manifest_exports_exactly_the_module_s_cmdlets_and_aliases()
    {
        Hashtable manifest = Manifest();

        Assert.Equal(s_cmdlets.Select(NameOf).Order(StringComparer.Ordinal), ((object[])manifest["CmdletsToExport"]!).Cast<string>().Order(StringComparer.Ordinal));
        Assert.Equal(s_cmdlets.SelectMany(t => t.GetCustomAttribute<AliasAttribute>()?.AliasNames ?? []).Order(StringComparer.Ordinal),
            ((object[])manifest["AliasesToExport"]!).Cast<string>().Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Every_cmdlet_declares_its_output_and_every_change_supports_WhatIf()
    {
        string[] changing = [VerbsCommon.New, VerbsCommon.Set, VerbsCommon.Remove, VerbsCommon.Add, VerbsLifecycle.Start, VerbsLifecycle.Invoke];
        Assert.All(s_cmdlets, cmdlet =>
        {
            Assert.NotNull(cmdlet.GetCustomAttribute<OutputTypeAttribute>());
            CmdletAttribute attribute = cmdlet.GetCustomAttribute<CmdletAttribute>()!;
            if (changing.Contains(attribute.VerbName)) Assert.True(attribute.SupportsShouldProcess, NameOf(cmdlet) + " changes the server without -WhatIf.");
            if (attribute.VerbName == VerbsCommon.Remove && attribute.NounName is "NBDevice" or "NBDeviceGroup" or "NBDiscoveryTask")
                Assert.Equal(ConfirmImpact.High, attribute.ConfirmImpact);
        });
    }

    [Fact]
    public void No_secret_is_taken_as_plain_text()
    {
        string[] secretish = ["Password", "Secret", "Token", "Community"];
        Assert.All(s_cmdlets.SelectMany(t => t.GetProperties()).Where(p => p.GetCustomAttribute<ParameterAttribute>() is not null && secretish.Any(s => p.Name.Contains(s, StringComparison.OrdinalIgnoreCase))),
            parameter => Assert.True(parameter.PropertyType == typeof(SecureString) || parameter.PropertyType == typeof(PSCredential), parameter.DeclaringType!.Name + "." + parameter.Name));
    }

    [Fact]
    public void The_module_imports_into_a_runspace_and_lists_the_catalog()
    {
        using SmaPowerShell shell = ModuleHarness.Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(s_folder, "Community.NetBrain.psd1")).AddStatement()
            .AddCommand("Get-NBApiEndpoint").AddParameter("ServiceVersion", NetBrainServiceVersion.R13);

        int count = shell.Invoke().Count;

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal(245, count);
    }

    [Fact]
    public void A_server_that_cannot_be_reached_is_one_error_record_and_no_connection()
    {
        using SmaPowerShell shell = ModuleHarness.Shell();
        PSCredential credential = new("demo", new NetworkCredentialSecret("x").Value);
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(s_folder, "Community.NetBrain.psd1")).AddStatement()
            .AddCommand("Connect-NBServer").AddParameter("Server", "127.0.0.1").AddParameter("Port", 9).AddParameter("Credential", credential)
            .AddParameter("ServiceVersion", NetBrainServiceVersion.R13).AddStatement()
            .AddCommand("Get-NBConnection");

        Collection<PSObject> output = shell.Invoke();

        Assert.Empty(output);
        Assert.Equal("NetBrainUnreachable,Community.NetBrain.PowerShell.Commands.ConnectNBServerCommand", Assert.Single(shell.Streams.Error).FullyQualifiedErrorId);
    }

    private sealed class NetworkCredentialSecret(string text)
    {
        public SecureString Value { get; } = new System.Net.NetworkCredential(string.Empty, text).SecurePassword;
    }

    [Theory]
    [InlineData("netbrain.test", null, 0, "https://netbrain.test/")]
    [InlineData("netbrain.test", "Http", 0, "http://netbrain.test/")]
    [InlineData("https://netbrain.test", "Http", 0, "http://netbrain.test/")]
    [InlineData("http://netbrain.test", "Https", 0, "https://netbrain.test/")]
    [InlineData("https://netbrain.test:8443", "Http", 0, "http://netbrain.test:8443/")]
    [InlineData("netbrain.test", "Http", 8080, "http://netbrain.test:8080/")]
    public void A_scheme_given_apart_from_the_address_takes_its_own_default_port(string server, string? scheme, int port, string expected) =>
        Assert.Equal(expected, Commands.ConnectNBServerCommand.Endpoint(server, scheme, port).ToString());

    [Fact]
    public void A_login_that_would_travel_unencrypted_is_one_terminating_error_not_a_crash()
    {
        using SmaPowerShell shell = ModuleHarness.Shell();
        PSCredential credential = new("demo", new NetworkCredentialSecret("x").Value);
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(s_folder, "Community.NetBrain.psd1")).AddStatement()
            .AddCommand("Connect-NBServer").AddParameter("Server", "http://netbrain.test").AddParameter("Credential", credential);

        shell.Invoke();

        ErrorRecord refused = Assert.Single(shell.Streams.Error);
        Assert.Equal("ConnectionRefused", refused.FullyQualifiedErrorId.Split(',')[0]);
        Assert.Contains("unencrypted", refused.Exception.Message, StringComparison.Ordinal);
    }
}
