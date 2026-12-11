// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Collections;
using System.Management.Automation;
using System.Management.Automation.Language;
using System.Management.Automation.Runspaces;

namespace Community.NetBrain.PowerShell;

/// <summary>Lets <c>-Connection</c> take a connection's name as well as the connection.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class NetBrainConnectionTransformationAttribute : ArgumentTransformationAttribute
{
    /// <inheritdoc/>
    public override object? Transform(EngineIntrinsics engineIntrinsics, object? inputData) =>
        (inputData is PSObject wrapped ? wrapped.BaseObject : inputData) switch
        {
            string name => NetBrainContext.Of(Runspace.DefaultRunspace).Find(name)
                ?? throw new ArgumentTransformationMetadataException("No connection is named '" + name + "'; Get-NBConnection lists them."),
            var other => other,
        };
}

/// <summary>Completes <c>-Connection</c> with the names of this session's connections.</summary>
public sealed class NetBrainConnectionCompleter : IArgumentCompleter
{
    /// <inheritdoc/>
    public IEnumerable<CompletionResult> CompleteArgument(string commandName, string parameterName, string wordToComplete, CommandAst commandAst, IDictionary fakeBoundParameters) =>
        NetBrainContext.Of(Runspace.DefaultRunspace).Connections
            .Where(c => c.Name.StartsWith(wordToComplete ?? string.Empty, StringComparison.OrdinalIgnoreCase))
            .Select(c => new CompletionResult(c.Name, c.Name, CompletionResultType.ParameterValue, c.ToString()));
}
