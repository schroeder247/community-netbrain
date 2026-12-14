// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.AssessmentLibrary;
using Community.NetBrain.DownloadLibraries;

namespace Community.NetBrain.Http.Wire;

internal sealed class DownloadLibrariesEnvelope : NetBrainEnvelope
{
    public List<NetBrainDownloadLibrary>? Libraries { get; set; }
}

internal sealed class DownloadTasksEnvelope : NetBrainEnvelope
{
    public List<NetBrainDownloadTask>? Tasks { get; set; }
}

internal sealed record DownloadTasksRequest(IReadOnlyList<string>? TaskIds);

internal sealed class DownloadStartedEnvelope : NetBrainEnvelope
{
    public List<string>? TaskIds { get; set; }

    public List<string>? IgnoredTaskIds { get; set; }
}

internal sealed class DownloadActivityEnvelope : NetBrainEnvelope
{
    public int? Activity { get; set; }
}

internal sealed class AssessmentAssetsEnvelope : NetBrainEnvelope
{
    public List<NetBrainAssessmentAsset>? Assets { get; set; }
}

internal sealed record AssessmentTaskRequest(
    IReadOnlyList<string>? LibraryVersions,
    IReadOnlyList<string>? AfIds,
    IReadOnlyList<string>? LocalVersions,
    bool? RequireRelevantDevice,
    bool? VerifyGoldenConfig,
    bool? RunMemberIntent,
    bool? ImportAIInsight,
    bool? OverwriteLocalModified);

internal sealed class AssessmentStartedEnvelope : NetBrainEnvelope
{
    public string? TaskId { get; set; }
}

internal sealed class AssessmentTaskEnvelope : NetBrainEnvelope
{
    public string? TaskId { get; set; }

    public string? Status { get; set; }
}
