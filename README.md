# Stellar.Library - C# v1.0.0

One library. CLR + LLVM. GC + Manual + Arena. Real.

```csharp
Manual.Run(() => Console.WriteLine("Hello"));
Arena.Run(() => Console.WriteLine("Hello"));
GC.Run(() => Console.WriteLine("Hello"));

## Real output

```text
[Stellar C#] Real Manual allocated 1024 bytes, stored: 99
[Stellar C#] Real Manual freed manually.
[Stellar C#] Real Arena allocated 1024 bytes, stored: 42
[Stellar C#] Real Arena cleared.
[Stellar C#] Real GC freed, GC handled it.

## Install

```bash
dotnet add package Stellar.Library --version 1.0.0
