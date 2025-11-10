// See https://aka.ms/new-console-template for more information

using DotNet9FeaturesDemo;

Console.WriteLine("=== .NET 9 Playground ===");
Console.WriteLine("1) C# 13 Features");
Console.WriteLine("2) Runtime Performance");
Console.WriteLine("3) Collections Improvements");
Console.WriteLine("4) Async Performance");

Console.Write("Select: ");
var input = Console.ReadLine();

switch (input)
{
    case "1": CSharp13Tests.Run(); break;
    case "2": RuntimeTests.Run(); break;
    case "3": CollectionTests.Run(); break;
    case "4": AsyncTests.Run(); break;
    default: Console.WriteLine("Unknown selection."); break;
}