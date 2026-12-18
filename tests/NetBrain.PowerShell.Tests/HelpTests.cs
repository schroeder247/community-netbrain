// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Management.Automation;
using System.Management.Automation.Language;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;
using SmaPowerShell = System.Management.Automation.PowerShell;

namespace Community.NetBrain.PowerShell.Tests;

/// <summary>
/// The cmdlet help: a reference page for every cmdlet with real examples, and the MAML Get-Help reads written from
/// those pages and the doc comments (tools/update-help.ps1; docs/adr/0007-cmdlet-help.md).
/// </summary>
public sealed partial class HelpTests
{
    private static readonly string s_folder = Path.GetDirectoryName(typeof(NetBrainCmdlet).Assembly.Location)!;
    private static readonly XNamespace s_maml = "http://schemas.microsoft.com/maml/2004/10";
    private static readonly XNamespace s_command = "http://schemas.microsoft.com/maml/dev/command/2004/10";
    private static readonly Lazy<IReadOnlyList<CmdletInfo>> s_cmdlets = new(LoadCmdlets);

    private static string Pages
    {
        get
        {
            for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            {
                if (File.Exists(Path.Combine(directory.FullName, "NetBrain.slnx")))
                {
                    return Path.Combine(directory.FullName, "docs", "reference", "Community.NetBrain");
                }
            }
            throw new InvalidOperationException("The repository root (NetBrain.slnx) is not above " + AppContext.BaseDirectory);
        }
    }

    private static IReadOnlyList<CmdletInfo> LoadCmdlets()
    {
        using SmaPowerShell shell = ModuleHarness.Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(s_folder, "Community.NetBrain.psd1")).AddParameter("PassThru").Invoke();
        shell.Commands.Clear();
        return [.. shell.AddCommand("Get-Command").AddParameter("Module", "Community.NetBrain").AddParameter("CommandType", CommandTypes.Cmdlet)
            .Invoke().Select(o => (CmdletInfo)o.BaseObject).OrderBy(c => c.Name, StringComparer.Ordinal)];
    }

    private static string Page(string name) => File.ReadAllText(Path.Combine(Pages, name + ".md"));

    private static string Section(string page, string heading)
    {
        Match match = Regex.Match(page, "^## " + Regex.Escape(heading) + @"\s*\n(.*?)(?=^## |\z)", RegexOptions.Multiline | RegexOptions.Singleline);
        return match.Success ? match.Groups[1].Value : string.Empty;
    }

    private static IEnumerable<(string Title, string Code)> Examples(string page) =>
        Regex.Matches(Section(page, "EXAMPLES"), @"^### (?<title>.+?)\s*\n(?<body>.*?)(?=^### |\z)", RegexOptions.Multiline | RegexOptions.Singleline)
            .Select(m => (m.Groups["title"].Value, string.Join('\n', FenceRegex().Matches(m.Groups["body"].Value).Select(f => f.Groups["code"].Value))));

    private static IEnumerable<(string Title, string Body)> ExampleTexts(string page) =>
        Regex.Matches(Section(page, "EXAMPLES"), @"^### (?<title>.+?)\s*\n(?<body>.*?)(?=^### |\z)", RegexOptions.Multiline | RegexOptions.Singleline)
            .Select(m => (Normalize(m.Groups["title"].Value), Normalize(m.Groups["body"].Value)));

    private static XDocument Maml() => XDocument.Load(Path.Combine(s_folder, "en-US", "Community.NetBrain.PowerShell.dll-Help.xml"));

    private static string Normalize(string text) => WhitespaceRegex().Replace(text.Replace("`", string.Empty, StringComparison.Ordinal), " ").Trim();

    [Fact]
    public void Every_cmdlet_has_a_reference_page_and_the_module_page_lists_it()
    {
        string module = Page("Community.NetBrain");

        Assert.Empty(s_cmdlets.Value.Where(c => !File.Exists(Path.Combine(Pages, c.Name + ".md"))).Select(c => c.Name));
        Assert.Empty(s_cmdlets.Value.Where(c => !module.Contains("[" + c.Name + "](" + c.Name + ".md)", StringComparison.Ordinal)).Select(c => c.Name));
        Assert.DoesNotContain(Directory.GetFiles(Pages, "*.md").Select(Path.GetFileNameWithoutExtension),
            n => n != "Community.NetBrain" && s_cmdlets.Value.All(c => c.Name != n));
    }

    [Fact]
    public void No_page_has_a_placeholder_and_every_page_has_an_example_with_code()
    {
        string[] pages = [.. Directory.GetFiles(Pages, "*.md"), Path.Combine(Pages, "..", "about_Community.NetBrain.md")];

        Assert.Empty(pages.Where(p => File.ReadAllText(p).Contains("{{", StringComparison.Ordinal)).Select(Path.GetFileName));
        Assert.Empty(s_cmdlets.Value.Where(c => !Examples(Page(c.Name)).Any() || Examples(Page(c.Name)).Any(e => e.Code.Length == 0)).Select(c => c.Name));
    }

    [Fact]
    public void Every_example_calls_its_command_and_names_only_real_parameters_and_positions()
    {
        Dictionary<string, CmdletInfo> byName = s_cmdlets.Value.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
        List<string> problems = [];
        foreach (CmdletInfo cmdlet in s_cmdlets.Value)
        {
            foreach ((string title, string code) in Examples(Page(cmdlet.Name)))
            {
                ScriptBlockAst ast = Parser.ParseInput(code, out _, out ParseError[] errors);
                if (errors.Length > 0)
                {
                    problems.Add(cmdlet.Name + " / " + title + ": " + errors[0].Message);
                    continue;
                }
                bool calls = false;
                foreach (CommandAst call in ast.FindAll(a => a is CommandAst, true).Cast<CommandAst>())
                {
                    string? name = call.GetCommandName();
                    if (name is null || !NounRegex().IsMatch(name)) continue;
                    calls |= string.Equals(name, cmdlet.Name, StringComparison.OrdinalIgnoreCase);
                    if (!byName.TryGetValue(name, out CmdletInfo? used))
                    {
                        problems.Add(cmdlet.Name + " / " + title + ": no command " + name);
                        continue;
                    }
                    problems.AddRange(CheckCall(used, call).Select(p => cmdlet.Name + " / " + title + ": " + p));
                }
                if (!calls) problems.Add(cmdlet.Name + " / " + title + ": does not call " + cmdlet.Name);
            }
        }

        Assert.Empty(problems);
    }

    [Fact]
    public void Every_PowerShell_sample_in_the_documentation_names_only_real_commands_parameters_and_positions()
    {
        string root = Path.GetFullPath(Path.Combine(Pages, "..", "..", ".."));
        string[] pages =
        [
            .. Directory.GetFiles(Path.Combine(root, "docs", "start"), "*.md"),
            .. Directory.GetFiles(Path.Combine(root, "wiki"), "*.md"),
            .. Directory.GetFiles(Path.Combine(root, "docs", "learn", "powershell"), "*.md"),
            .. Directory.GetFiles(Path.Combine(root, "docs", "guides", "powershell"), "*.md"),
            .. Directory.GetFiles(Path.Combine(root, "docs", "advanced", "powershell"), "*.md"),
            .. Directory.GetFiles(Path.Combine(root, "docs", "concepts"), "*.md"),
            Path.Combine(root, "docs", "reference", "about_Community.NetBrain.md"),
            Path.Combine(root, "README.md"),
        ];
        Dictionary<string, CmdletInfo> byName = s_cmdlets.Value.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);
        List<string> problems = [];
        int samples = 0;
        foreach (string page in pages)
        {
            foreach (Match fence in FenceRegex().Matches(File.ReadAllText(page)).Where(f => f.Groups["lang"].Value == "powershell"))
            {
                samples++;
                ScriptBlockAst ast = Parser.ParseInput(fence.Groups["code"].Value, out _, out ParseError[] errors);
                string where = Path.GetRelativePath(root, page);
                if (errors.Length > 0)
                {
                    problems.Add(where + ": " + errors[0].Message);
                    continue;
                }
                foreach (CommandAst call in ast.FindAll(a => a is CommandAst, true).Cast<CommandAst>())
                {
                    string? name = call.GetCommandName();
                    if (name is null || !NounRegex().IsMatch(name)) continue;
                    if (byName.TryGetValue(name, out CmdletInfo? used)) problems.AddRange(CheckCall(used, call).Select(p => where + ": " + p));
                    else problems.Add(where + ": no command " + name);
                }
            }
        }

        Assert.True(samples > 20, "only " + samples + " PowerShell samples found");
        Assert.Empty(problems);
    }

    private static IEnumerable<string> CheckCall(CmdletInfo cmdlet, CommandAst call)
    {
        Dictionary<string, ParameterMetadata> names = new(StringComparer.OrdinalIgnoreCase);
        foreach (ParameterMetadata parameter in cmdlet.Parameters.Values)
        {
            names[parameter.Name] = parameter;
            foreach (string alias in parameter.Aliases) names[alias] = parameter;
        }
        int positional = 0;
        for (int i = 1; i < call.CommandElements.Count; i++)
        {
            if (call.CommandElements[i] is CommandParameterAst named)
            {
                ParameterMetadata[] hits = names.TryGetValue(named.ParameterName, out ParameterMetadata? exact)
                    ? [exact]
                    : [.. names.Where(n => n.Key.StartsWith(named.ParameterName, StringComparison.OrdinalIgnoreCase)).Select(n => n.Value).Distinct()];
                if (hits.Length != 1)
                {
                    yield return cmdlet.Name + " has no single parameter -" + named.ParameterName;
                }
                else if (named.Argument is null && hits[0].ParameterType != typeof(SwitchParameter))
                {
                    i++;
                }
            }
            else
            {
                positional++;
            }
        }
        int most = cmdlet.ParameterSets.Max(s => s.Parameters.Count(p => p.Position >= 0));
        if (positional > most) yield return cmdlet.Name + " gets " + positional + " positional values and takes at most " + most;
    }

    [Fact]
    public void The_shipped_help_documents_every_cmdlet_and_parameter_with_the_synopsis_its_doc_comments_give()
    {
        Dictionary<string, XElement> commands = Maml().Descendants(s_command + "command")
            .ToDictionary(c => c.Element(s_command + "details")!.Element(s_command + "name")!.Value, StringComparer.Ordinal);
        Dictionary<string, string> synopses = XDocument.Load(Path.Combine(s_folder, "Community.NetBrain.PowerShell.xml")).Descendants("member")
            .Where(m => m.Attribute("name")!.Value.StartsWith("T:", StringComparison.Ordinal))
            .Select(m => (Name: m.Attribute("name")!.Value[2..], Para: m.Descendants("para").FirstOrDefault(p => (string?)p.Attribute("type") == "synopsis")))
            .Where(m => m.Para is not null)
            .ToDictionary(m => m.Name, m => Normalize(m.Para!.Value), StringComparer.Ordinal);
        List<string> problems = [];
        foreach (CmdletInfo cmdlet in s_cmdlets.Value)
        {
            if (!commands.TryGetValue(cmdlet.Name, out XElement? command))
            {
                problems.Add(cmdlet.Name + ": not in the MAML");
                continue;
            }
            string synopsis = Normalize(command.Element(s_command + "details")!.Element(s_maml + "description")?.Value ?? string.Empty);
            if (synopsis != synopses.GetValueOrDefault(cmdlet.ImplementingType.FullName!)) problems.Add(cmdlet.Name + ": the synopsis differs from its doc comment");
            Dictionary<string, string> documented = (command.Element(s_command + "parameters")?.Elements(s_command + "parameter") ?? [])
                .ToDictionary(p => p.Element(s_maml + "name")!.Value, p => Normalize(p.Element(s_maml + "description")?.Value ?? string.Empty), StringComparer.Ordinal);
            IEnumerable<string> declared = cmdlet.Parameters.Keys.Where(n => !Cmdlet.CommonParameters.Contains(n) && !Cmdlet.OptionalCommonParameters.Contains(n) || n is "WhatIf" or "Confirm");
            problems.AddRange(declared.Where(n => !documented.TryGetValue(n, out string? text) || text.Length == 0).Select(n => cmdlet.Name + " -" + n + ": undocumented"));
            problems.AddRange(documented.Keys.Where(n => !cmdlet.Parameters.ContainsKey(n)).Select(n => cmdlet.Name + " -" + n + ": documented, but no parameter"));
        }

        Assert.Empty(problems);
    }

    [Fact]
    public void The_shipped_help_has_the_examples_the_reference_pages_have()
    {
        // Each example's title and its whole text (description, code and remarks), as Get-Help shows them.
        Dictionary<string, (string Title, string Body)[]> shipped = Maml().Descendants(s_command + "command").ToDictionary(
            c => c.Element(s_command + "details")!.Element(s_command + "name")!.Value,
            c => c.Descendants(s_command + "example").Select(e => (
                Normalize(e.Element(s_maml + "title")!.Value.Trim('-', ' ')),
                Normalize(string.Join(' ', e.Descendants().Where(x => !x.HasElements && x.Name != s_maml + "title").Select(x => x.Value)).Replace('\u0080', ' ')))).ToArray(),
            StringComparer.Ordinal);

        Assert.Empty(s_cmdlets.Value.Where(c => !ExampleTexts(Page(c.Name)).SequenceEqual(shipped.GetValueOrDefault(c.Name) ?? []))
            .Select(c => c.Name + ": run tools/update-help.ps1"));
    }

    [Fact]
    public void Get_Help_reads_the_shipped_synopsis_examples_and_about_topic()
    {
        using SmaPowerShell shell = ModuleHarness.Shell();
        shell.AddCommand("Import-Module").AddParameter("Name", Path.Combine(s_folder, "Community.NetBrain.psd1")).Invoke();
        shell.Commands.Clear();
        shell.AddCommand("Get-Help").AddParameter("Name", "Get-NBDevice").AddParameter("Full");
        PSObject help = Assert.Single(shell.Invoke());
        shell.Commands.Clear();
        shell.AddCommand("Get-Help").AddParameter("Name", "about_Community.NetBrain");
        string about = string.Concat(shell.Invoke().Select(o => o.ToString()));

        Assert.False(shell.HadErrors, string.Join("; ", shell.Streams.Error));
        Assert.Equal("Gets devices from NetBrain's inventory, filtered by NetBrain.", ((string)help.Properties["Synopsis"].Value).Trim());
        Assert.NotEmpty(((PSObject)help.Properties["examples"].Value).Properties["example"].Value is object[] examples ? examples : [help.Properties["examples"].Value]);
        Assert.Contains("Connect-NBServer", about, StringComparison.Ordinal);
    }

    // A fence opens and closes at the start of a line; matched from there, a closing fence never pairs with the next opener.
    [GeneratedRegex(@"^```(?<lang>[\w-]*)[^\n]*\n(?<code>.*?)^```[ \t]*$", RegexOptions.Multiline | RegexOptions.Singleline)]
    private static partial Regex FenceRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    [GeneratedRegex(@"^\w+-NB\w+$")]
    private static partial Regex NounRegex();
}
