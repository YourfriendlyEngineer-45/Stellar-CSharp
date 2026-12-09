using System.Diagnostics;
using Stellar;
long Run(int n, Action a) { for (int i = 0; i < 10; i++) a(); var s = Stopwatch.StartNew(); for (int i = 0; i < n; i++) a(); s.Stop(); return s.ElapsedMilliseconds; }
var m = Run(100, () => Manual.Run(() => { var b = new byte[1024 * 1024]; b[0] = 99; }));
var a = Run(1000000, () => Arena.Run(() => { var b = new byte[1024]; b[0] = 99; }));
var g = Run(1000, () => Stellar.GC.Run(() => { var b = new byte[1024 * 1024]; b[0] = 99; }));
Console.WriteLine(FormattableString.Invariant($"PASSED {m} {a} {g}"));
