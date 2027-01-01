// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           0
// Human-reviewed:   0/1
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Native.OpenGLES;

/// <summary>
/// Marks a span whose length the driver may not learn. How many bytes it reads or writes depends on the
/// sizes, the format and the settings of the context, so the caller has to work that out beforehand.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=8F2865
// Hairs-Human:        PENDING
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class UncheckedLengthAttribute : Attribute;
