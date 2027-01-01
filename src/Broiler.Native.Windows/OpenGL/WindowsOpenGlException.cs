// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Native.Windows.OpenGL;

/// <summary>There is no usable OpenGL driver, or it refused to do something. The message says what is missing.</summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=502252
// Hairs-Human:        PENDING
public sealed class WindowsOpenGlException : InvalidOperationException
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=839C2D
    // Hairs-Human:        PENDING
    public WindowsOpenGlException(string message) : base(message) { }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=2DF926
    // Hairs-Human:        PENDING
    public WindowsOpenGlException(string message, Exception innerException) : base(message, innerException) { }
}
