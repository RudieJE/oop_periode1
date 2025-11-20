using System;

namespace TimeCalculationApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Time-Based Calculation Console App ===\n");

            // Ask the user for a base value
            Console.Write("Enter a number to use as the base value: ");
            if (!double.TryParse(Console.ReadLine(), out double baseValue))
            {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
                return;
            }

            // Ask the user to select a time unit
            Console.WriteLine("Select a time unit for calculation:");
            Console.WriteLine("1. Seconds");
            Console.WriteLine("2. Minutes");
            Console.WriteLine("3. Hours");
            Console.WriteLine("4. Days");
            Console.Write("Your choice: ");
            string choice = Console.ReadLine();

            // Get the current system time quantity as the secondary factor
            double timeFactor = 0;
            switch (choice)
            {
                case "1":
                    timeFactor = DateTime.Now.Second; // 0-59
                    Console.WriteLine($"Using current seconds: {timeFactor}");
                    break;
                case "2":
                    timeFactor = DateTime.Now.Minute; // 0-59
                    Console.WriteLine($"Using current minutes: {timeFactor}");
                    break;
                case "3":
                    timeFactor = DateTime.Now.Hour; // 0-23
                    Console.WriteLine($"Using current hour: {timeFactor}");
                    break;
                case "4":
                    timeFactor = DateTime.Now.Day; // 1-31
                    Console.WriteLine($"Using current day of the month: {timeFactor}");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    return;
            }

            // Perform a calculation using the base value and the time factor
            double sum = baseValue + timeFactor;
            double product = baseValue * timeFactor;
            double difference = baseValue - timeFactor;
            double quotient = timeFactor != 0 ? baseValue / timeFactor : double.NaN;

            // Display results
            Console.WriteLine("\n=== Calculation Results ===");
            Console.WriteLine($"Base Value + Time Factor = {sum}");
            Console.WriteLine($"Base Value * Time Factor = {product}");
            Console.WriteLine($"Base Value - Time Factor = {difference}");
            Console.WriteLine($"Base Value / Time Factor = {quotient}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
