namespace Stellar;
/// <summary>GC memory for Stellar C#.</summary>
public static class GC
{
    /// <summary>Runs a job with real GC memory.</summary>
    /// <param name="job">The job to run.</param>
    public static void Run(Action job)
    {
        ArgumentNullException.ThrowIfNull(job);
        var data = new byte[1024];
        data[0] = 7;
        var first = data[0];
        Console.WriteLine(FormattableString.Invariant($"[Stellar C#] Real GC allocated 1024 bytes, first byte: {first}"));
        job();
        data = null!;
        global::System.GC.Collect();
        Console.WriteLine(FormattableString.Invariant($"[Stellar C#] Real GC freed, GC handled it."));
    }
}
