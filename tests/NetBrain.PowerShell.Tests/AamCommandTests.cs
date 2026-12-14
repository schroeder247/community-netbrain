// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using Community.NetBrain.Aam;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class AamCommandTests
{
    [Fact]
    public async Task An_application_is_created_with_named_and_weighted_devices_and_piped_to_Add_NBAamPath()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V3/AAM/Application", "\"id\":\"ddc7\",\"name\":\"App01\"");
        server.Answer("POST", "/V3/AAM/Application/Path", "\"paths\":[{\"id\":\"1d23\",\"name\":\"web\",\"applicationId\":\"ddc7\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SmaPowerShell create = Command("New-NBAamApplication", connection);
        create.AddParameter("Name", "App01").AddParameter("Device", new object[] { "BJ*POP", new Hashtable { ["DeviceName"] = "BJ-R1", ["Weight"] = 20 } }).AddParameter("Confirm", false);
        using SmaPowerShell add = Command("Add-NBAamPath", connection);
        add.AddParameter("Name", "web").AddParameter("Source", "10.0.0.1").AddParameter("Destination", "BJ-R3").AddParameter("DestinationPort", "443")
            .AddParameter("Protocol", "TCP").AddParameter("Option", new Hashtable { ["EnablePathFixup"] = false }).AddParameter("Confirm", false);

        PSObject[] app = await InvokeAsync(create);
        PSObject[] path = await InvokeAsync(add, [.. app.Select(a => a.BaseObject)]);

        Assert.False(add.HadErrors, string.Join("; ", add.Streams.Error));
        Assert.Equal("{\"name\":\"App01\",\"relatedDevices\":[{\"deviceName\":\"BJ*POP\"},{\"deviceName\":\"BJ-R1\",\"weight\":20}],\"overwrite\":false}", server.Body("POST", "/V3/AAM/Application"));
        Assert.Equal("{\"applicationId\":\"ddc7\",\"paths\":[{\"name\":\"web\",\"source\":\"10.0.0.1\",\"dest\":\"BJ-R3\",\"destPort\":\"443\",\"protocolKeyWord\":\"TCP\",\"advancedOption\":{\"enablePathFixup\":false}}],\"overwrite\":false}",
            server.Body("POST", "/V3/AAM/Application/Path"));
        Assert.Equal("1d23", ((NetBrainAamPath)Assert.Single(path).BaseObject).Id);
    }

    [Fact]
    public async Task Csv_rows_are_imported_in_one_batch_grouped_by_application_and_an_incomplete_row_is_an_error()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V3/AAM/Batch/Add", "\"data\":[{\"aamName\":\"A\",\"name\":\"p1\"},{\"aamName\":\"A\",\"name\":\"p2\"},{\"aamName\":\"B\",\"name\":\"p1\"}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R12);
        using SmaPowerShell import = Command("Import-NBAamPath", await ConnectAsync(client));
        import.AddParameter("Confirm", false);
        PSObject Row(string application, string name, string? group = null)
        {
            PSObject row = new();
            row.Properties.Add(new PSNoteProperty("Application", application));
            row.Properties.Add(new PSNoteProperty("Name", name));
            row.Properties.Add(new PSNoteProperty("Source", "10.0.0.1"));
            row.Properties.Add(new PSNoteProperty("Destination", "10.0.0.2"));
            row.Properties.Add(new PSNoteProperty("Group", group ?? string.Empty));
            return row;
        }
        PSObject broken = new();
        broken.Properties.Add(new PSNoteProperty("Application", "A"));

        PSObject[] added = await InvokeAsync(import, Row("A", "p1"), Row("A", "p2", "239.1.1.1"), Row("B", "p1"), broken);

        Assert.Equal(3, added.Length);
        Assert.Equal("IncompletePath", Assert.Single(import.Streams.Error).FullyQualifiedErrorId.Split(',')[0]);
        Assert.Equal("{\"applicationPaths\":[{\"name\":\"A\",\"paths\":[{\"name\":\"p1\",\"source\":\"10.0.0.1\",\"dest\":\"10.0.0.2\"},{\"name\":\"p2\",\"source\":\"10.0.0.1\",\"dest\":\"10.0.0.2\",\"routingScheme\":1,\"group\":\"239.1.1.1\"}]},"
            + "{\"name\":\"B\",\"paths\":[{\"name\":\"p1\",\"source\":\"10.0.0.1\",\"dest\":\"10.0.0.2\"}]}],\"overwrite\":false}", server.Body("POST", "/V3/AAM/Batch/Add"));
    }

    [Fact]
    public async Task An_application_s_paths_are_deleted_by_name_the_report_narrowed_and_R11_refused()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V3/AAM/Batch/Delete", "\"data\":[{\"application\":\"A\",\"paths\":[\"p1\"]}]");
        server.Answer("POST", "/V3/AAM/Report", "\"data\":[{\"applicationName\":\"A\",\"pathName\":\"p2\",\"lastVerifiedResult\":1}]");
        await using NetBrainClient r13 = Client(server, NetBrainServiceVersion.R13);
        await using NetBrainClient r11 = Client(server, NetBrainServiceVersion.R11);
        NetBrainConnection connection = await ConnectAsync(r13);
        using SmaPowerShell remove = Command("Remove-NBAamPath", connection);
        remove.AddParameter("Application", "A").AddParameter("PathName", new[] { "p1" }).AddParameter("Confirm", false);
        using SmaPowerShell report = Command("Get-NBAamReport", connection);
        report.AddParameter("Application", new[] { "A" }).AddParameter("PathName", new[] { "p2" });
        using SmaPowerShell old = Command("Get-NBAamReport", await ConnectAsync(r11));

        PSObject[] deleted = await InvokeAsync(remove);
        PSObject[] rows = await InvokeAsync(report);
        await InvokeAsync(old);

        Assert.Equal("[{\"application\":\"A\",\"paths\":[\"p1\"]}]", server.Body("POST", "/V3/AAM/Batch/Delete"));
        Assert.Equal(["p1"], ((NetBrainAamPathSelection)Assert.Single(deleted).BaseObject).Paths);
        Assert.Equal("[{\"application\":\"A\",\"paths\":[\"p2\"]}]", server.Body("POST", "/V3/AAM/Report"));
        Assert.Equal("p2", ((NetBrainAamReportEntry)Assert.Single(rows).BaseObject).PathName);
        Assert.IsType<NetBrainVersionException>(Assert.Single(old.Streams.Error).Exception);
    }
}
