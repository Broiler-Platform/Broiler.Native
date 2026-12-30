using System;
using Broiler.Native.OpenGLES;
using Broiler.Native.OpenGLES.Tests;
using Broiler.Native.Windows.OpenGL;
using static Broiler.Native.OpenGLES.EglConstants;
using static Broiler.Native.OpenGLES.GlesConstants;

// Without a driver, the tests that need one are left out and say so. With this variable they fail
// instead, so that a build machine cannot lose its driver without anybody noticing.
bool isDriverRequired = Environment.GetEnvironmentVariable("BROILER_REQUIRE_OPENGL") == "1";
int failures = 0;
int passed = 0;

foreach ((string name, Action run) in LoadingTests.All)
    Run(name, run);

if (OperatingSystem.IsWindows())
    TestWindows();
else
    TestEgl();

Console.WriteLine($"{passed} passed, {failures} failed");
return failures == 0 ? 0 : 1;

void TestEgl()
{
    EglDisplay display;
    if (!GlesLibrary.TryOpenSystem(out GlesLibrary? library, out string diagnostic))
    {
        NotTested(diagnostic);
        return;
    }

    try
    {
        display = library.Egl.OpenPlatformDisplay(EGL_PLATFORM_SURFACELESS_MESA);
    }
    catch (GlesException exception)
    {
        NotTested(exception.Message);
        return;
    }

    foreach ((string name, Action run) in new EglTests(library, display).All)
        Run($"EGL {display.Version}: {name}", run);
    foreach (bool isDesktop in new[] { false, true })
    {
        TestCommands(isDesktop ? "desktop OpenGL" : "OpenGL ES", run =>
        {
            using var context = new TestContext(library, display, isDesktop);
            run(context.Gl);
        });
    }
}

void TestWindows()
{
    WglDisplay? display = null;
    string reason = "The display did not open.";
    Run("WGL: libraries on the search path are not taken for the driver", () =>
    {
        try
        {
            display = WglTests.OpenBetweenDecoys();
        }
        catch (WindowsOpenGlException exception)
        {
            // This is what a PC without a graphics driver has to say, and most build machines are one.
            reason = exception.Message;
            Check.That(reason.Contains("missing or too old", StringComparison.Ordinal), reason);
        }
    });
    if (display is null)
    {
        NotTested(reason);
        return;
    }

    using (display)
    {
        foreach ((string name, Action<WglDisplay> run) in WglTests.All)
            Run($"WGL: {name}", () => run(display));
        TestCommands("desktop OpenGL", run => WglTests.With(display, run));
    }
}

// Each test gets a context of its own, so that none sees what another left behind.
void TestCommands(string kind, Action<Action<GlesFunctions>> withContext)
{
    foreach ((string name, Action<CommandTests> run) in CommandTests.All)
        Run($"{kind}: {name}", () => withContext(gl => run(new CommandTests(gl))));
    withContext(gl => Console.WriteLine($"  {kind} {gl.Version} from {gl.GetString(GL_RENDERER)}"));
}

void Run(string name, Action run)
{
    try
    {
        run();
        passed++;
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception exception)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {name}: {exception}");
    }
}

void NotTested(string reason)
{
    Console.WriteLine($"  the driver was not tested: {reason}");
    if (isDriverRequired)
        failures++;
}
