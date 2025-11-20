using System;
using System.Numerics;

namespace FractionPercentageConverter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Fraction & Percentage Converter ===");

            Console.Write("Enter a number: ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out double number))
            {
                bool exit = false;

                while (!exit)
                {
                    Console.WriteLine("\nChoose an operation:");
                    Console.WriteLine("1. Convert to Fraction");
                    Console.WriteLine("2. Convert to Percentage");
                    Console.WriteLine("3. Convert to Different Data Types");
                    Console.WriteLine("4. Exit");
                    Console.Write("Enter choice: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine($"Fraction: {ConvertToFraction(number)}");
                            break;

                        case "2":
                            Console.WriteLine($"Percentage: {ConvertToPercentage(number)}%");
                            break;

                        case "3":
                            ConvertToDataTypes(number);
                            break;

                        case "4":
                            exit = true;
                            Console.WriteLine("Exiting program...");
                            break;

                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }

        // Converts a decimal number to a fraction (approximation)
        static string ConvertToFraction(double value)
        {
            const double tolerance = 1.0E-6;
            double numerator = 1;
            double denominator = 1;
            double fraction = numerator / denominator;

            while (Math.Abs(fraction - value) > tolerance)
            {
                if (fraction < value)
                    numerator++;
                else
                {
                    denominator++;
                    numerator = Math.Round(value * denominator);
                }
                fraction = numerator / denominator;

                if (denominator > 10000) // Prevent infinite loop
                    break;
            }

            BigInteger num = new BigInteger(numerator);
            BigInteger den = new BigInteger(denominator);

            // Simplify fraction
            BigInteger gcd = BigInteger.GreatestCommonDivisor(num, den);
            num /= gcd;
            den /= gcd;

            return $"{num}/{den}";
        }

        // Converts to percentage
        static string ConvertToPercentage(double value)
        {
            return (value * 100).ToString("0.##");
        }

        // Converts the number to different data types
        static void ConvertToDataTypes(double number)
        {
            Console.WriteLine("\nType Conversions:");
            Console.WriteLine($"int: {(int)number}");
            Console.WriteLine($"long: {(long)number}");
            Console.WriteLine($"float: {(float)number}");
            Console.WriteLine($"double: {number}");
            Console.WriteLine($"decimal: {(decimal)number}");
            Console.WriteLine($"string: \"{number}\"");
        }
    }
}
