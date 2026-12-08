namespace Stellar;

/// <summary>Stellar C# demo program.</summary>
internal sealed class Program
{
    private static void Main()
    {
        Console.WriteLine(FormattableString.Invariant($"Stellar C# v1.0.0 - CLR + LLVM, Real"));
        Manual.Run(() => Console.WriteLine(FormattableString.Invariant($"Hello from Manual")));
        Arena.Run(() => Console.WriteLine(FormattableString.Invariant($"Hello from Arena")));
        GC.Run(() => Console.WriteLine(FormattableString.Invariant($"Hello from GC")));
    }
}
