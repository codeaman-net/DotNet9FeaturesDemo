using System.Diagnostics;

namespace DotNet9FeaturesDemo;

public static class AsyncTests
{
    public static void Run()
    {
        Console.WriteLine("--- Async Performance ---");
        AsyncPerf().Wait();
    }

    private static async Task AsyncPerf()
    {
        Console.WriteLine("[Async] Await performance test:");

        var sw = Stopwatch.StartNew();

        for (var i = 0; i < 10000; i++)
            await Task.Yield();

        sw.Stop();
        Console.WriteLine($"10k awaits: {sw.ElapsedMilliseconds} ms");
    }
}