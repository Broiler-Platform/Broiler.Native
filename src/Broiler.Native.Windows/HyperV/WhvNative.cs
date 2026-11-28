// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   20
// Annotated:        20/20
// Exempt:           2
// Human-reviewed:   0/20
// IP risk:          Low
// Security risk:    Critical
// Criteria:         19/19
// Resource impact:  5/10 max
// Unverified:       20
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Runtime.InteropServices;

namespace Broiler.Native.Windows.HyperV;

/// <summary>
/// Windows Hypervisor Platform (WinHvPlatform.dll and WinHvEmulation.dll) bindings.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=62F3B8
// Hairs-Human:        PENDING
public static unsafe partial class WhvNative
{
    public const string PlatformLibrary = "WinHvPlatform.dll";
    public const string EmulationLibrary = "WinHvEmulation.dll";

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=7DA27E
    // Hairs-Falsified-If: differs from WHvGetCapability in WinHvPlatform.h, or capabilityBufferSizeInBytes exceeds the allocated capabilityBuffer
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvGetCapability")]
    public static partial int WHvGetCapability(
        WhvCapabilityCode capabilityCode,
        void* capabilityBuffer,
        uint capabilityBufferSizeInBytes,
        uint* writtenSizeInBytes);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=10; CL=1; Fingerprint=80DBF5
    // Hairs-Falsified-If: differs from WHvCreatePartition in WinHvPlatform.h, or created partition handle is leaked without WHvDeletePartition
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvCreatePartition")]
    public static partial int WHvCreatePartition(nint* partition);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=550215
    // Hairs-Falsified-If: differs from WHvSetupPartition in WinHvPlatform.h
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvSetupPartition")]
    public static partial int WHvSetupPartition(nint partition);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=E3BBB9
    // Hairs-Falsified-If: differs from WHvDeletePartition in WinHvPlatform.h
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvDeletePartition")]
    public static partial int WHvDeletePartition(nint partition);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=11321B
    // Hairs-Falsified-If: differs from WHvSetPartitionProperty in WinHvPlatform.h, or propertyBufferSizeInBytes exceeds the allocated propertyBuffer
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvSetPartitionProperty")]
    public static partial int WHvSetPartitionProperty(
        nint partition,
        WhvPartitionPropertyCode propertyCode,
        void* propertyBuffer,
        uint propertyBufferSizeInBytes);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=B66C6B
    // Hairs-Falsified-If: differs from WHvGetPartitionProperty in WinHvPlatform.h, or propertyBufferSizeInBytes exceeds the allocated propertyBuffer
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvGetPartitionProperty")]
    public static partial int WHvGetPartitionProperty(
        nint partition,
        WhvPartitionPropertyCode propertyCode,
        void* propertyBuffer,
        uint propertyBufferSizeInBytes,
        uint* writtenSizeInBytes);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; CS=10; CL=1; Fingerprint=63E0FA
    // Hairs-Falsified-If: differs from WHvMapGpaRange in WinHvPlatform.h, or maps host memory beyond the pinned/allocated sourceAddress range into the guest
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvMapGpaRange")]
    public static partial int WHvMapGpaRange(
        nint partition,
        void* sourceAddress,
        ulong guestAddress,
        ulong sizeInBytes,
        WhvMapGpaRangeFlags flags);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=360A7A
    // Hairs-Falsified-If: differs from WHvUnmapGpaRange in WinHvPlatform.h
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvUnmapGpaRange")]
    public static partial int WHvUnmapGpaRange(nint partition, ulong guestAddress, ulong sizeInBytes);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=4DF121
    // Hairs-Falsified-If: differs from WHvTranslateGva in WinHvPlatform.h, or translationResult/gpa pointers are invalid
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvTranslateGva")]
    public static partial int WHvTranslateGva(
        nint partition,
        uint vpIndex,
        ulong gva,
        WhvTranslateGvaFlags translateFlags,
        WhvTranslateGvaResultCode* translationResult,
        ulong* gpa);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=10; CL=1; Fingerprint=CA2131
    // Hairs-Falsified-If: differs from WHvCreateVirtualProcessor in WinHvPlatform.h, or virtual processor is leaked without WHvDeleteVirtualProcessor
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvCreateVirtualProcessor")]
    public static partial int WHvCreateVirtualProcessor(nint partition, uint vpIndex, uint flags);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=3DCB7C
    // Hairs-Falsified-If: differs from WHvDeleteVirtualProcessor in WinHvPlatform.h
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvDeleteVirtualProcessor")]
    public static partial int WHvDeleteVirtualProcessor(nint partition, uint vpIndex);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=10; CL=1; Fingerprint=6D102F
    // Hairs-Falsified-If: differs from WHvRunVirtualProcessor in WinHvPlatform.h, or exitContextSizeInBytes exceeds the allocated exitContext buffer
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvRunVirtualProcessor")]
    public static partial int WHvRunVirtualProcessor(
        nint partition,
        uint vpIndex,
        void* exitContext,
        uint exitContextSizeInBytes);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=D3B342
    // Hairs-Falsified-If: differs from WHvCancelRunVirtualProcessor in WinHvPlatform.h
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvCancelRunVirtualProcessor")]
    public static partial int WHvCancelRunVirtualProcessor(nint partition, uint vpIndex, uint flags);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=4054EB
    // Hairs-Falsified-If: differs from WHvGetVirtualProcessorRegisters in WinHvPlatform.h, or registerCount exceeds registerNames/registerValues buffer capacity
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvGetVirtualProcessorRegisters")]
    public static partial int WHvGetVirtualProcessorRegisters(
        nint partition,
        uint vpIndex,
        WhvRegisterName* registerNames,
        uint registerCount,
        WhvRegisterValue* registerValues);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=485C14
    // Hairs-Falsified-If: differs from WHvSetVirtualProcessorRegisters in WinHvPlatform.h, or registerCount exceeds registerNames/registerValues buffer capacity
    // Hairs-Human:        PENDING
    [LibraryImport(PlatformLibrary, EntryPoint = "WHvSetVirtualProcessorRegisters")]
    public static partial int WHvSetVirtualProcessorRegisters(
        nint partition,
        uint vpIndex,
        WhvRegisterName* registerNames,
        uint registerCount,
        WhvRegisterValue* registerValues);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=10; CL=1; Fingerprint=EB7F8D
    // Hairs-Falsified-If: differs from WHvEmulatorCreateEmulator in WinHvEmulation.h, or emulator handle is leaked without WHvEmulatorDestroyEmulator
    // Hairs-Human:        PENDING
    [LibraryImport(EmulationLibrary, EntryPoint = "WHvEmulatorCreateEmulator")]
    public static partial int WHvEmulatorCreateEmulator(WhvEmulatorCallbacks* callbacks, nint* emulator);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=9FA408
    // Hairs-Falsified-If: differs from WHvEmulatorDestroyEmulator in WinHvEmulation.h
    // Hairs-Human:        PENDING
    [LibraryImport(EmulationLibrary, EntryPoint = "WHvEmulatorDestroyEmulator")]
    public static partial int WHvEmulatorDestroyEmulator(nint emulator);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=53485B
    // Hairs-Falsified-If: differs from WHvEmulatorTryIoEmulation in WinHvEmulation.h, or context/struct pointers are invalid
    // Hairs-Human:        PENDING
    [LibraryImport(EmulationLibrary, EntryPoint = "WHvEmulatorTryIoEmulation")]
    public static partial int WHvEmulatorTryIoEmulation(
        nint emulator,
        void* context,
        WhvVpExitContext* vpContext,
        WhvIoPortAccessContext* ioInstructionContext,
        WhvEmulatorStatus* emulatorReturnStatus);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=65828D
    // Hairs-Falsified-If: differs from WHvEmulatorTryMmioEmulation in WinHvEmulation.h, or context/struct pointers are invalid
    // Hairs-Human:        PENDING
    [LibraryImport(EmulationLibrary, EntryPoint = "WHvEmulatorTryMmioEmulation")]
    public static partial int WHvEmulatorTryMmioEmulation(
        nint emulator,
        void* context,
        WhvVpExitContext* vpContext,
        WhvMemoryAccessContext* mmioInstructionContext,
        WhvEmulatorStatus* emulatorReturnStatus);
}
