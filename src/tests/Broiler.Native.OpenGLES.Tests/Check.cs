using System;
using System.Linq;

namespace Broiler.Native.OpenGLES.Tests;

internal static class Check
{
    public static void That(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    public static void Same<T>(T expected, T actual, string what) =>
        That(Equals(expected, actual), $"{what} is {actual}, not {expected}.");

    // One for each type, because the compiler takes a list of small numbers for a list of ints otherwise.
    public static void Same(byte[] expected, byte[] actual, string what) => SameList(expected, actual, what);

    public static void Same(int[] expected, int[] actual, string what) => SameList(expected, actual, what);

    public static void Same(uint[] expected, uint[] actual, string what) => SameList(expected, actual, what);

    public static void Same(float[] expected, float[] actual, string what) => SameList(expected, actual, what);

    public static void Same(string[] expected, string[] actual, string what) => SameList(expected, actual, what);

    /// <summary>The action has to fail in this way, and the message has to contain all the parts.</summary>
    public static void Fails<TException>(Action action, params string[] parts)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException exception)
        {
            foreach (string part in parts)
                That(exception.Message.Contains(part, StringComparison.Ordinal), $"The message does not say \"{part}\": {exception.Message}");
            return;
        }

        throw new InvalidOperationException($"There was no {typeof(TException).Name}.");
    }

    private static void SameList<T>(T[] expected, T[] actual, string what) =>
        That(expected.SequenceEqual(actual), $"{what} is [{string.Join(", ", actual)}], not [{string.Join(", ", expected)}].");
}
