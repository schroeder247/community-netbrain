// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Text.RegularExpressions;
using Xunit;

namespace Community.NetBrain.Tests;

/// <summary>The README's C# is the compiled region of samples/NetBrain.Samples/Readme.cs, as it is.</summary>
public sealed partial class ReadmeTests
{
    [Fact]
    public void The_README_s_CSharp_is_the_compiled_sample_line_for_line()
    {
        string root = Root();
        string readme = CSharpRegex().Match(File.ReadAllText(Path.Combine(root, "README.md"))).Groups["code"].Value;
        string sample = RegionRegex().Match(File.ReadAllText(Path.Combine(root, "samples", "NetBrain.Samples", "Readme.cs"))).Groups["code"].Value;

        Assert.NotEmpty(readme);
        Assert.Equal(Lines(sample), Lines(readme));
    }

    private static string[] Lines(string code)
    {
        string[] lines = code.Replace("\r", string.Empty, StringComparison.Ordinal).Split('\n');
        int indent = lines.Where(l => l.Trim().Length > 0).Min(l => l.Length - l.TrimStart().Length);
        return [.. lines.Select(l => l.Trim().Length == 0 ? string.Empty : l[indent..].TrimEnd()).SkipWhile(l => l.Length == 0).Reverse().SkipWhile(l => l.Length == 0).Reverse()];
    }

    private static string Root()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "NetBrain.slnx"))) return directory.FullName;
        }
        throw new InvalidOperationException("The repository root (NetBrain.slnx) is not above " + AppContext.BaseDirectory);
    }

    [GeneratedRegex(@"^```csharp[ \t]*\n(?<code>.*?)^```", RegexOptions.Multiline | RegexOptions.Singleline)]
    private static partial Regex CSharpRegex();

    [GeneratedRegex(@"#region readme[ \t]*\n(?<code>.*?)^[ \t]*#endregion", RegexOptions.Multiline | RegexOptions.Singleline)]
    private static partial Regex RegionRegex();
}
