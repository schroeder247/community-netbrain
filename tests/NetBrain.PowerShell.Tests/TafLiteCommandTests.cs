// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Security;
using Community.NetBrain.TafLite;
using Xunit;
using static Community.NetBrain.PowerShell.Tests.ModuleHarness;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

public sealed class TafLiteCommandTests
{
    private static SecureString Key(string text)
    {
        SecureString key = new();
        foreach (char c in text) key.AppendChar(c);
        key.MakeReadOnly();
        return key;
    }

    [Fact]
    public async Task A_run_takes_its_pass_key_as_a_secure_string_and_its_intents_are_piped_to_their_results()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V3/TAF/Lite/run", "\"taskId\":\"ef97\"");
        server.Answer("POST", "/V3/TAF/Lite/result", "\"taskId\":\"ef97\",\"status\":2,\"intents\":[{\"id\":\"ni-1\",\"name\":\"NI2\",\"resultId\":\"r-1\",\"hasAlert\":false}]");
        server.Reply("POST", "/V3/TAF/Lite/result/datas", "[{\"niId\":\"ni-1\",\"niResultId\":\"r-1\",\"statusCodes\":[\"ok\"],\"statusCode\":790200}]");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        using SecureString key = Key("TAFLite!1234567890");
        using SmaPowerShell start = Command("Start-NBTafLiteTask", connection);
        start.AddParameter("Endpoint", "T100007").AddParameter("PassKey", key).AddParameter("IntentColumn", new[] { "NI2" })
            .AddParameter("RowFilter", new Hashtable { ["Column1"] = "v1" }).AddParameter("Wait").AddParameter("Confirm", false);
        using SmaPowerShell results = Command("Get-NBIntentResult", connection);
        results.AddParameter("Endpoint", "T100007");

        PSObject[] status = await InvokeAsync(start);
        PSObject[] read = await InvokeAsync(results, [.. ((NetBrainTafLiteStatus)Assert.Single(status).BaseObject).Intents]);

        Assert.False(start.HadErrors, string.Join("; ", start.Streams.Error));
        Assert.Equal("{\"endpoint\":\"T100007\",\"passKey\":\"TAFLite!1234567890\",\"filterDevices\":[],\"intentColumns\":[\"NI2\"],\"option\":{\"rowFilter\":{\"Column1\":\"v1\"}}}", server.Body("POST", "/V3/TAF/Lite/run"));
        NetBrainIntentResult result = (NetBrainIntentResult)Assert.Single(read).BaseObject;
        Assert.Equal(("r-1", "ok"), (result.ResultId, result.StatusCodes.Single()));
        Assert.Equal("{\"endpoint\":\"T100007\",\"niResultId\":\"r-1\",\"output\":[0,1,2,3,4]}", server.Body("POST", "/V3/TAF/Lite/result/datas"));
    }

    [Fact]
    public async Task ADT_rows_come_out_as_objects_named_by_column_and_R11_is_refused()
    {
        using ModuleServer server = new();
        server.Answer("POST", "/V3/TAF/Lite/adt/data", "\"adtName\":\"Paths\",\"columns\":[{\"name\":\"Path\",\"type\":\"Path\"},{\"name\":\"Devices\",\"type\":\"Device List\"}],"
            + "\"rows\":[[{\"id\":\"p-1\",\"name\":\"SJC - BOS\",\"Path\":\"SJC - BOS\"},{\"value\":[\"R1\",\"R2\"],\"Devices\":[\"R1\",\"R2\"]}]]");
        await using NetBrainClient r12 = Client(server, NetBrainServiceVersion.R12);
        await using NetBrainClient r11 = Client(server, NetBrainServiceVersion.R11);
        using SecureString key = Key("Aaaa$$");
        using SmaPowerShell read = Command("Get-NBAdtData", await ConnectAsync(r12));
        read.AddParameter("Endpoint", "T123").AddParameter("PassKey", key).AddParameter("PageSize", 10);
        using SmaPowerShell old = Command("Get-NBAdtData", await ConnectAsync(r11));
        old.AddParameter("Endpoint", "T123").AddParameter("PassKey", key);
        using SmaPowerShell one = Command("Get-NBAdtData", await ConnectAsync(r12));
        one.AddParameter("Endpoint", "T123").AddParameter("PassKey", key).AddParameter("PageNumber", 3);

        PSObject[] rows = await InvokeAsync(read);
        await InvokeAsync(old);
        PSObject[] third = await InvokeAsync(one);

        PSObject row = Assert.Single(rows);
        Assert.Equal("SJC - BOS", row.Properties["Path"].Value);
        Assert.Equal(["R1", "R2"], ((object[])row.Properties["Devices"].Value).Cast<string>());
        IReadOnlyList<ModuleCall> calls = server.Calls("POST", "/V3/TAF/Lite/adt/data");
        Assert.Contains("\"pageSize\":10,\"pageNumber\":1", calls[0].Body, StringComparison.Ordinal);
        Assert.Contains("\"pageNumber\":3", calls[1].Body, StringComparison.Ordinal);
        Assert.Equal((2, "SJC - BOS"), (calls.Count, Assert.Single(third).Properties["Path"].Value));
        Assert.IsType<NetBrainVersionException>(Assert.Single(old.Streams.Error).Exception);
    }

    [Fact]
    public async Task A_download_is_saved_from_a_piped_result_and_a_refused_one_leaves_no_file()
    {
        using ModuleServer server = new();
        server.Reply("GET", "/V3/download", "PK-zip-bytes");
        await using NetBrainClient client = Client(server, NetBrainServiceVersion.R13);
        NetBrainConnection connection = await ConnectAsync(client);
        string folder = Directory.CreateTempSubdirectory("nb-download-").FullName;
        try
        {
            string target = Path.Combine(folder, "result.zip");
            using SmaPowerShell save = Command("Save-NBDownload", connection);
            save.AddParameter("Path", target).AddParameter("Confirm", false);

            PSObject[] file = await InvokeAsync(save, new NetBrainIntentResult { DownloadTicketId = "ZTA2==" });

            Assert.Equal(target, ((FileInfo)Assert.Single(file).BaseObject).FullName);
            Assert.Equal("PK-zip-bytes", await File.ReadAllTextAsync(target, Ct));
            Assert.Contains("dl_ticket=ZTA2", Assert.Single(server.Calls("GET", "/V3/download")).Query, StringComparison.Ordinal);

            server.Reply("GET", "/V3/download", "{\"statusCode\":791001,\"statusDescription\":\"The ticket has expired.\"}");
            string refused = Path.Combine(folder, "refused.zip");
            using SmaPowerShell again = Command("Save-NBDownload", connection);
            again.AddParameter("DownloadTicketId", "old").AddParameter("Path", refused).AddParameter("Confirm", false);

            await InvokeAsync(again);

            Assert.Single(again.Streams.Error);
            Assert.Equal(["result.zip"], Directory.GetFiles(folder).Select(Path.GetFileName));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
