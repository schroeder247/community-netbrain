// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>The log events page lists every event the SDK declares, as it declares it (tools/update-log-events.py).</summary>
public sealed partial class LogEventTests
{
    [Fact]
    public void The_log_events_page_lists_every_event_with_its_level_and_message()
    {
        // Every type of the SDK, so an event declared outside NetBrainLog is not missed either.
        string[] declared = [.. typeof(NetBrainClient).Assembly.GetTypes()
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Select(m => m.GetCustomAttribute<LoggerMessageAttribute>())
            .OfType<LoggerMessageAttribute>()
            .OrderBy(a => a.EventId)
            .Select(a => a.EventId + " " + a.Level + " " + a.Message)];
        string page = File.ReadAllText(Path.Combine(Root(), "docs", "reference", "log-events.md"));
        string[] listed = [.. RowRegex().Matches(page).Select(m => m.Groups["id"].Value + " " + m.Groups["level"].Value + " " + m.Groups["message"].Value.Replace("\\|", "|", StringComparison.Ordinal))];

        Assert.NotEmpty(declared);
        Assert.Equal(declared, listed);
    }

    private static string Root()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "NetBrain.slnx"))) return directory.FullName;
        }
        throw new InvalidOperationException("The repository root (NetBrain.slnx) is not above " + AppContext.BaseDirectory);
    }

    [GeneratedRegex(@"^\| (?<id>\d+) \| (?<level>\w+) \| \w+ \| (?<message>.*) \|$", RegexOptions.Multiline)]
    private static partial Regex RowRegex();
}
