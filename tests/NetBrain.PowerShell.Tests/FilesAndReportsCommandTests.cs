// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using Community.NetBrain.AuditLogs;
using Community.NetBrain.Files;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class FilesAndReportsCommandTests
{
    [Fact]
    public async Task Files_listed_by_path_are_piped_to_Save_NBFile_into_a_folder_under_a_name_made_from_their_id()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CMDB/Files/BinaryFiles/GetAllFilesByFolderPath", "\"items\":[{\"id\":\"a562\",\"name\":\"Public/test/deviceinfo\",\"type\":999}]");
        server.Reply("GET", "/V1/CMDB/Files/BinaryFiles/download/a562", "file-bytes");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        string folder = Directory.CreateTempSubdirectory("nb-files-").FullName;
        try
        {
            using SmaPowerShell list = Command("Get-NBFile", connection);
            list.AddParameter("FolderPath", "Public/test");
            using SmaPowerShell save = Command("Save-NBFile", connection);
            save.AddParameter("Path", folder).AddParameter("Confirm", false);

            PSObject[] files = await InvokeAsync(list);
            PSObject[] saved = await InvokeAsync(save, [.. files.Select(f => f.BaseObject)]);

            Assert.Equal(NetBrainFileType.WindowsFile, ((NetBrainFileItem)Assert.Single(files).BaseObject).Type);
            FileInfo file = (FileInfo)Assert.Single(saved).BaseObject;
            Assert.Equal(Path.Combine(folder, "a562.bin"), file.FullName);
            Assert.Equal("file-bytes", await File.ReadAllTextAsync(file.FullName, Ct));
            Assert.Equal(["a562.bin"], Directory.GetFiles(folder).Select(Path.GetFileName));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task A_Change_Analysis_report_is_exported_waited_for_and_written_to_its_file()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V1/CMDB/ChangeAnalysis/Export/Tasks", "\"taskID\":\"ca-1\"");
        server.Answer("GET", "/V1/CMDB/ChangeAnalysis/Export/Tasks/ca-1/Status", "\"fileTotal\":1,\"fileProcessed\":1");
        server.Reply("GET", "/V1/CMDB/ChangeAnalysis/Export/Tasks/ca-1/Download", "report-bytes");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.V8);
        string folder = Directory.CreateTempSubdirectory("nb-ca-").FullName;
        try
        {
            string target = Path.Combine(folder, "changes.zip");
            using SmaPowerShell export = Command("Export-NBChangeAnalysisReport", await ConnectAsync(client));
            export.AddParameter("Start", new DateTime(2020, 6, 1, 4, 0, 0, DateTimeKind.Utc)).AddParameter("End", new DateTime(2020, 6, 2, 4, 0, 0, DateTimeKind.Utc))
                .AddParameter("DataType", new[] { "config/config" }).AddParameter("Path", target).AddParameter("Confirm", false);

            PSObject[] file = await InvokeAsync(export);

            Assert.False(export.HadErrors, string.Join("; ", export.Streams.Error));
            Assert.Equal(target, ((FileInfo)Assert.Single(file).BaseObject).FullName);
            Assert.Equal("report-bytes", await File.ReadAllTextAsync(target, Ct));
            Assert.Contains("\"startDate\":\"2020-06-01T04:00:00.000Z\"", server.Body("POST", "/V1/CMDB/ChangeAnalysis/Export/Tasks"), StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task Audit_logs_are_streamed_and_device_search_needs_R12()
    {
        using ModuleServer server = new();
        server.Answer("GET", "/V1/CMDB/AuditLogs", "\"auditLogs\":[{\"time\":\"2025-08-28T14:19:57.476Z\",\"userName\":\"aa.bb\",\"module\":\"Login\",\"message\":\"Log in\",\"status\":0}]");
        server.Answer("GET", "/V3/CMDB/Search", "\"searchResult\":{\"devices\":[{\"deviceName\":\"BJ-R3\"}]}");
        await using NetBrainClient r12 = Client(server, NetBrainServiceVersion.R12);
        await using NetBrainClient r11 = Client(server, NetBrainServiceVersion.R11);
        NetBrainConnection connection = await ConnectAsync(r12);
        using SmaPowerShell logs = Command("Get-NBAuditLog", connection);
        logs.AddParameter("Start", new DateTime(2025, 8, 28, 14, 0, 0, DateTimeKind.Utc)).AddParameter("End", new DateTime(2025, 8, 28, 16, 0, 0, DateTimeKind.Utc)).AddParameter("Module", new[] { "Login" });
        using SmaPowerShell find = Command("Find-NBDevice", connection);
        find.AddParameter("Keyword", "bj").AddParameter("First", 1UL);
        using SmaPowerShell old = Command("Find-NBDevice", await ConnectAsync(r11));
        old.AddParameter("Keyword", "bj");

        PSObject[] entries = await InvokeAsync(logs);
        PSObject[] names = await InvokeAsync(find);
        await InvokeAsync(old);

        Assert.Equal(("aa.bb", "Login"), (((NetBrainAuditLog)Assert.Single(entries).BaseObject).UserName, ((NetBrainAuditLog)entries[0].BaseObject).Module));
        Assert.Contains("From=2025-08-28T14%3A00%3A00.000Z", Assert.Single(server.Calls("GET", "/V1/CMDB/AuditLogs")).Query, StringComparison.Ordinal);
        Assert.Equal("BJ-R3", Assert.Single(names).BaseObject);
        Assert.IsType<NetBrainVersionException>(Assert.Single(old.Streams.Error).Exception);
        Assert.Contains("limit=100", Assert.Single(server.Calls("GET", "/V3/CMDB/Search")).Query, StringComparison.Ordinal);
    }
}
