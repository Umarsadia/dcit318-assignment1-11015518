using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose an application:");
        Console.WriteLine("1. Grade Calculator");
        Console.WriteLine("2. Ticket Price Calculator");
        Console.WriteLine("3. Triangle Type Identifier");
        Console.Write("Enter your choice: ");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                GradeCalculator.Run();
                break;
            case 2:
                TicketPriceCalculator.Run();
                break;
            case 3:
                TriangleTypeIdentifier.Run();
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
}
