using System;

class TriangleTypeIdentifier
{
    public static void Run()
    {
        Console.Write("Enter side 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter side 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Enter side 3: ");
        int c = int.Parse(Console.ReadLine());

        if (a == b && b == c) Console.WriteLine("Equilateral");
        else if (a == b || b == c || a == c) Console.WriteLine("Isosceles");
        else Console.WriteLine("Scalene");
    }
}