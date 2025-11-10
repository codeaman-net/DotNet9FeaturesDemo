using System.Diagnostics;

namespace DotNet9FeaturesDemo;

public static class CollectionTests
{
    public static void Run()
    {
        Console.WriteLine("--- Collections Improvements ---");
        DictionaryPerfTest();
    }

    private static void DictionaryPerfTest()
    {
        Console.WriteLine("[Collections] Dictionary performance test:");

        var dict = new Dictionary<int, int>();
        var sw = Stopwatch.StartNew();

        for (var i = 0; i < 500_000; i++) dict[i] = i;

        sw.Stop();
        Console.WriteLine($"Insert 500k items: {sw.ElapsedMilliseconds} ms");
    }
}