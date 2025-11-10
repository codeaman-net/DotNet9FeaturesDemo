using System.Diagnostics;

namespace DotNet9FeaturesDemo;

public static class RuntimeTests
{
    public static void Run()
    {
        Console.WriteLine("--- Runtime Performance Tests ---");
        JitTest();
        SpanMemoryTest();
    }

    private static void JitTest()
    {
        Console.WriteLine("[Runtime] JIT performance test:");
        var sw = Stopwatch.StartNew();

        long sum = 0;
        for (var i = 0; i < 5_000_000; i++)
            sum += i;

        sw.Stop();
        Console.WriteLine($"Sum: {sum}, Time: {sw.ElapsedMilliseconds} ms");
    }

    private static void SpanMemoryTest()
    {
        Console.WriteLine("[Runtime] Span/Memory test:");

        Span<int> numbers = [1, 2, 3, 4, 5];
        var sum = 0;
        foreach (var t in numbers)
            sum += t;

        Console.WriteLine($"Sum via Span: {sum}");
    }
}