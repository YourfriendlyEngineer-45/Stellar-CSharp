using System.Runtime.InteropServices;

namespace Stellar;

/// <summary>Manual memory for Stellar C#.</summary>
internal static class Manual
{
    /// <summary>Runs a job with real Manual memory.</summary>
    /// <param name="job">The job to run.</param>
    internal static void Run(Action job)
    {
        ArgumentNullException.ThrowIfNull(job);
        unsafe
        {
            var ptr = NativeMemory.Alloc(1024);
            *(int*)ptr = 99;
            var stored = *(int*)ptr;
            Console.WriteLine(FormattableString.Invariant($"[Stellar C#] Real Manual allocated 1024 bytes, stored: {stored}"));
            job();
            NativeMemory.Free(ptr);
        }
        Console.WriteLine(FormattableString.Invariant($"[Stellar C#] Real Manual freed manually."));
    }
}
