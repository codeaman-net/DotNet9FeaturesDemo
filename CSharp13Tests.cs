namespace DotNet9FeaturesDemo;

public static class CSharp13Tests
{
    public static void Run()
    {
        Console.WriteLine("--- C# 13 Tests ---");

        ParamsListDemo();
        LockAnyDemo();
        InterpolatedFieldDemo();
    }

    private static void ParamsListDemo()
    {
        Console.WriteLine("[C#13] Params with Collection Literals:");
        PrintAll([1, 2, 3, 4]);
    }

    private static void PrintAll(params int[] values)
    {
        foreach (var v in values)
            Console.Write(v + " ");

        Console.WriteLine();
    }

    static readonly Lock _any = new();
    private static void LockAnyDemo()
    {
        Console.WriteLine("[C#13] lock(any) demo:");
        lock (_any)
        {
            Console.WriteLine("Locked on 'any' successfully.");
        }
    }

    static readonly string _logFile = $"log_{DateTime.Now:yyyyMMdd}.txt";
    private static void InterpolatedFieldDemo()
    {
        Console.WriteLine($"[C#13] Interpolated Field: {_logFile}");
    }
}