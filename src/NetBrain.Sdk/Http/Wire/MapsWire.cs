// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
namespace Community.NetBrain.Http.Wire;

internal sealed class MapExportEnvelope : NetBrainEnvelope
{
    /// <summary>The map file, base64 in the reply; the serializer decodes it.</summary>
    public byte[]? FileData { get; set; }
}
