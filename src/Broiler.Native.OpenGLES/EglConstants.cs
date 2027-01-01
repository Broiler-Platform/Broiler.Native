// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   1
// Annotated:        1/1
// Exempt:           65
// Human-reviewed:   0/1
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       1
//
// GENERATED - DO NOT EDIT MANUALLY

namespace Broiler.Native.OpenGLES;

/// <summary>The numbers of EGL that contexts, fences and shared pictures need, with their names from C.</summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=2; Fingerprint=64805E
// Hairs-Human:        PENDING
public static class EglConstants
{
    // Lists of attributes. The end is added by the methods that take one.
    public const int EGL_NONE = 0x3038;

    // Texts of a display
    public const int EGL_VENDOR = 0x3053;
    public const int EGL_VERSION = 0x3054;
    public const int EGL_EXTENSIONS = 0x3055;
    public const int EGL_CLIENT_APIS = 0x308D;

    // Platforms
    public const int EGL_PLATFORM_DEVICE_EXT = 0x313F;
    public const int EGL_PLATFORM_ANDROID_KHR = 0x3141;
    public const int EGL_PLATFORM_X11_KHR = 0x31D5;
    public const int EGL_PLATFORM_GBM_KHR = 0x31D7;
    public const int EGL_PLATFORM_WAYLAND_KHR = 0x31D8;
    public const int EGL_PLATFORM_SURFACELESS_MESA = 0x31DD;

    // Kinds of contexts
    public const int EGL_OPENGL_ES_API = 0x30A0;
    public const int EGL_OPENGL_API = 0x30A2;

    // Configurations
    public const int EGL_ALPHA_SIZE = 0x3021;
    public const int EGL_BLUE_SIZE = 0x3022;
    public const int EGL_GREEN_SIZE = 0x3023;
    public const int EGL_RED_SIZE = 0x3024;
    public const int EGL_DEPTH_SIZE = 0x3025;
    public const int EGL_STENCIL_SIZE = 0x3026;
    public const int EGL_CONFIG_ID = 0x3028;
    public const int EGL_SURFACE_TYPE = 0x3033;
    public const int EGL_RENDERABLE_TYPE = 0x3040;
    public const int EGL_PBUFFER_BIT = 0x0001;
    public const int EGL_WINDOW_BIT = 0x0004;
    public const int EGL_OPENGL_BIT = 0x0008;
    public const int EGL_OPENGL_ES3_BIT = 0x0040;

    // Surfaces
    public const int EGL_HEIGHT = 0x3056;
    public const int EGL_WIDTH = 0x3057;
    public const int EGL_DRAW = 0x3059;
    public const int EGL_READ = 0x305A;

    // Contexts, from EGL 1.5 or EGL_KHR_create_context
    public const int EGL_CONTEXT_MAJOR_VERSION = 0x3098;
    public const int EGL_CONTEXT_MINOR_VERSION = 0x30FB;
    public const int EGL_CONTEXT_OPENGL_PROFILE_MASK = 0x30FD;
    public const int EGL_CONTEXT_OPENGL_CORE_PROFILE_BIT = 0x0001;

    // Contexts, from EGL 1.5
    public const int EGL_CONTEXT_OPENGL_DEBUG = 0x31B0;
    public const int EGL_CONTEXT_OPENGL_ROBUST_ACCESS = 0x31B2;
    public const int EGL_CONTEXT_OPENGL_RESET_NOTIFICATION_STRATEGY = 0x31BD;
    public const int EGL_NO_RESET_NOTIFICATION = 0x31BE;
    public const int EGL_LOSE_CONTEXT_ON_RESET = 0x31BF;

    // OpenGL ES contexts, from EGL_EXT_create_context_robustness. The values are those above.
    public const int EGL_CONTEXT_OPENGL_ROBUST_ACCESS_EXT = 0x30BF;
    public const int EGL_CONTEXT_OPENGL_RESET_NOTIFICATION_STRATEGY_EXT = 0x3138;

    // Fences
    public const int EGL_SYNC_FENCE = 0x30F9;
    public const int EGL_SYNC_FLUSH_COMMANDS_BIT = 0x0001;
    public const int EGL_TIMEOUT_EXPIRED = 0x30F5;
    public const int EGL_CONDITION_SATISFIED = 0x30F6;
    public const ulong EGL_FOREVER = 0xFFFFFFFFFFFFFFFF;

    // Shared pictures
    public const int EGL_GL_TEXTURE_2D = 0x30B1;
    public const int EGL_GL_RENDERBUFFER = 0x30B9;
    public const int EGL_GL_TEXTURE_LEVEL = 0x30BC;
    public const int EGL_IMAGE_PRESERVED = 0x30D2;

    // Errors
    public const int EGL_SUCCESS = 0x3000;
    public const int EGL_NOT_INITIALIZED = 0x3001;
    public const int EGL_BAD_ACCESS = 0x3002;
    public const int EGL_BAD_ALLOC = 0x3003;
    public const int EGL_BAD_ATTRIBUTE = 0x3004;
    public const int EGL_BAD_CONFIG = 0x3005;
    public const int EGL_BAD_CONTEXT = 0x3006;
    public const int EGL_BAD_CURRENT_SURFACE = 0x3007;
    public const int EGL_BAD_DISPLAY = 0x3008;
    public const int EGL_BAD_MATCH = 0x3009;
    public const int EGL_BAD_NATIVE_PIXMAP = 0x300A;
    public const int EGL_BAD_NATIVE_WINDOW = 0x300B;
    public const int EGL_BAD_PARAMETER = 0x300C;
    public const int EGL_BAD_SURFACE = 0x300D;
    public const int EGL_CONTEXT_LOST = 0x300E;
}
