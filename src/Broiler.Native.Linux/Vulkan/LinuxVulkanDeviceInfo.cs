// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   2
// Annotated:        2/2
// Exempt:           0
// Human-reviewed:   2/2
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       0
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Native.Linux.Vulkan;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=10; CL=1; Fingerprint=844002
// Hairs-Human:        MaiRat; Fingerprint=844002
public sealed record LinuxVulkanDeviceInfo(string Name, string DeviceType, string ApiVersion, string DriverVersion, uint VendorId, uint DeviceId)
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=10; CL=1; Fingerprint=7DD4B0
    // Hairs-Human:        MaiRat; Fingerprint=7DD4B0
    public string ToDiagnosticString() =>
        $"Vulkan device={Name}; type={DeviceType}; api={ApiVersion}; driver={DriverVersion}; vendor=0x{VendorId:X4}; device=0x{DeviceId:X4}.";
}
