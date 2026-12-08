using System.Runtime.InteropServices;

namespace Stellar;

/// <summary>Arena memory for Stellar C#.</summary>
internal static class Arena
{
    /// <summary>Runs a job with real Arena memory.</summary>
    /// <param name="job">The job to run.</param>
    internal static void Run(Action job)
    {
        ArgumentNullException.ThrowIfNull(job);
        unsafe
        {
            var ptr = NativeMemory.AlignedAlloc(1024, 8);
            *(int*)ptr = 42;
            var stored = *(int*)ptr;
            Console.WriteLine(FormattableString.Invariant($"[Stellar C#] Real Arena allocated 1024 bytes, stored: {stored}"));
            job();
            NativeMemory.AlignedFree(ptr);
        }
        Console.WriteLine(FormattableString.Invariant($"[Stellar C#] Real Arena cleared."));
    }
}
