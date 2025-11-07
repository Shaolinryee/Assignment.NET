using System;
using ConsoleApp1.class2;

class Program
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== C# Task Menu ===");
            Console.WriteLine("1. Task 1: String Interpolation");
            Console.WriteLine("2. Task 2: Constants and Circle");
            Console.WriteLine("3. Task 3: Data Types and Type Conversion");
            Console.WriteLine("4. Task 4: Arrays and Array Methods");
            Console.WriteLine("5. Task 5: DateTime Operations");
            Console.WriteLine("6. Task 6: Generic Collections (List & Dictionary)");
            Console.WriteLine("0. Exit");
            Console.Write("\nEnter your choice: ");

            string choice = Console.ReadLine() ?? "";
            Console.Clear();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("\n--- Task 1 Output ---\n");
                    task1 t1 = new();
                    t1.DisplayInfo();
                    break;

                case "2":
                    Console.WriteLine("\n--- Task 2 Output ---\n");
                    Circle circle = new();
                    Console.Write("Enter the radius of the circle: ");
                    if (double.TryParse(Console.ReadLine(), out double radius))
                    {
                        Console.WriteLine($"Area = {circle.CalculateArea(radius)}");
                        Console.WriteLine($"Perimeter = {circle.CalculatePerimeter(radius)}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid radius!");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n--- Task 3 Output ---\n");
                    task3 t3 = new();
                    t3.DataTypes();
                    break;

                case "4":
                    Console.WriteLine("\n--- Task 4 Output ---\n");
                    task4 t4 = new();
                    t4.ArrayOperations();
                    break;

                case "5":
                    Console.WriteLine("\n--- Task 5 Output ---\n");
                    task5 t5 = new();
                    t5.DateTimeExample();
                    break;

                case "6":
                    Console.WriteLine("\n--- Task 6 Output ---\n");
                    task6 t6 = new();
                    t6.GenericCollectionExample();
                    break;

                case "0":
                    Console.WriteLine("Exiting...");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        }
    }
}
