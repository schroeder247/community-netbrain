// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using System.Net;
using System.Text;
using Community.NetBrain.DeviceSettings;

namespace Community.NetBrain.NetworkSettings;

/// <summary>
/// Represents a jump box to add or change: how a front server reaches it, and how to log in through it. The passwords
/// are sent, never printed.
/// </summary>
public sealed record NetBrainJumpBox
{
    /// <summary>Gets the jump box's alias, which names it.</summary>
    public required string Alias { get; init; }

    /// <summary>Gets the jump box's IP address.</summary>
    public IPAddress? IpAddress { get; init; }

    /// <summary>Gets the protocol from the front server to the jump box.</summary>
    public NetBrainCliAccessMode? Mode { get; init; }

    /// <summary>Gets the port.</summary>
    public int? Port { get; init; }

    /// <summary>Gets the user name (SSH).</summary>
    public string? UserName { get; init; }

    /// <summary>Gets the password (SSH with a password); a secret.</summary>
    public string? Password { get; init; }

    /// <summary>Gets the SSH public key's name (SSH with a public key).</summary>
    public string? KeyName { get; init; }

    /// <summary>Gets the login prompt.</summary>
    public string? LoginPrompt { get; init; }

    /// <summary>Gets the prompt that asks for the password (the prompt's text).</summary>
    public string? PasswordPrompt { get; init; }

    /// <summary>Gets the command prompt, such as <c>&gt;</c>.</summary>
    public string? CommandPrompt { get; init; }

    /// <summary>Gets the prompt that asks to save the SSH key.</summary>
    public string? YesNoPrompt { get; init; }

    /// <summary>Gets the command that reaches a device by Telnet, such as <c>telnet $(IP) $(PORT)</c>.</summary>
    public string? TelnetCommand { get; init; }

    /// <summary>Gets the command that reaches a device by SSH, such as <c>ssh -l $(USERNAME) -p $(PORT) $(IP)</c>.</summary>
    public string? SshCommand { get; init; }

    /// <summary>Gets a special login command (NetBrain's <c>cmd2</c>).</summary>
    public string? SpecialCommand { get; init; }

    /// <summary>Gets the special command's password prompt (the prompt's text).</summary>
    public string? SpecialCommandPasswordPrompt { get; init; }

    /// <summary>Gets the special command's password; a secret.</summary>
    public string? SpecialCommandPassword { get; init; }

    /// <summary>Gets the special command's mode prompt.</summary>
    public string? SpecialCommandModePrompt { get; init; }

    /// <summary>Gets the command that leaves the jump box.</summary>
    public string? QuitCommand { get; init; }

    // The compiler's ToString calls this in place of its own, which would print the passwords.
    [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "The record's generated ToString calls it.")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Alias = ").Append(Alias).Append(", IpAddress = ").Append(IpAddress).Append(", Mode = ").Append(Mode)
            .Append(", Port = ").Append(Port).Append(", UserName = ").Append(UserName);
        return true;
    }
}
