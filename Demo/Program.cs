using System.Diagnostics;
using Stellar;

namespace Demo;

internal sealed class Program
{
    private const int Size = 1024;
    private const int Iterations = 10000;

    private static void Main()
    {
        Console.WriteLine(FormattableString.Invariant($"Stellar C# v1.0.0 - CLR + LLVM, Real"));
        Console.WriteLine(FormattableString.Invariant($"Benchmark: {Size} bytes, {Iterations}x, Maximum Potential"));
        Console.WriteLine();

        BenchmarkManual();
        BenchmarkArena();
        BenchmarkGC();
    }

    // Mute Library logs - only show Benchmarks
    private static void RunQuiet(Action action)
    {
        var original = Console.Out;
        Console.SetOut(TextWriter.Null);
        try { action(); }
        finally { Console.SetOut(original); }
    }

    private static void BenchmarkManual()
    {
        RunQuiet(() => Manual.Run(() => { var b = new byte[Size]; b[0] = 1; }));

        int stored = 0;
        byte firstByte = 0;

        var sw = Stopwatch.StartNew();
        RunQuiet(() => Manual.Run(() =>
        {
            for (int i = 0; i < Iterations; i++)
            {
                var buf = new byte[Size];
                buf[0] = (byte)(i % 256);
                buf[Size - 1] = (byte)(i % 256);
                if (i == 0) firstByte = buf[0];
                if (buf[0] == buf[Size - 1]) stored++;
            }
        }));
        sw.Stop();

        double opsPerSec = Iterations / sw.Elapsed.TotalSeconds;
        Console.WriteLine(FormattableString.Invariant($"Manual {sw.ElapsedMilliseconds}ms, stored {stored}, first byte {firstByte}, {opsPerSec:F0} ops/sec - for Lockers, control"));
    }

    private static void BenchmarkArena()
    {
        RunQuiet(() => Arena.Run(() => { var b = new byte[Size]; b[0] = 1; }));

        int stored = 0;
        byte firstByte = 0;

        var sw = Stopwatch.StartNew();
        RunQuiet(() => Arena.Run(() =>
        {
            for (int i = 0; i < Iterations; i++)
            {
                var buf = new byte[Size];
                buf[0] = (byte)(i % 256);
                buf[Size - 1] = (byte)(i % 256);
                if (i == 0) firstByte = buf[0];
                if (buf[0] == buf[Size - 1]) stored++;
            }
        }));
        sw.Stop();

        double opsPerSec = Iterations / sw.Elapsed.TotalSeconds;
        Console.WriteLine(FormattableString.Invariant($"Arena {sw.ElapsedMilliseconds}ms, stored {stored}, first byte {firstByte}, {opsPerSec:F0} ops/sec - for Counting, speed"));
    }

    private static void BenchmarkGC()
    {
        RunQuiet(() => global::Stellar.GC.Run(() => { var b = new byte[Size]; b[0] = 1; }));

        int stored = 0;
        byte firstByte = 0;

        var sw = Stopwatch.StartNew();
        RunQuiet(() => global::Stellar.GC.Run(() =>
        {
            for (int i = 0; i < Iterations; i++)
            {
                var buf = new byte[Size];
                buf[0] = (byte)(i % 256);
                buf[Size - 1] = (byte)(i % 256);
                if (i == 0) firstByte = buf[0];
                if (buf[0] == buf[Size - 1]) stored++;
            }
        }));
        sw.Stop();

        double opsPerSec = Iterations / sw.Elapsed.TotalSeconds;
        Console.WriteLine(FormattableString.Invariant($"GC {sw.ElapsedMilliseconds}ms, stored {stored}, first byte {firstByte}, {opsPerSec:F0} ops/sec - for UI, ease"));
    }
}
