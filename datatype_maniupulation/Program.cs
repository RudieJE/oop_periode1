using System;
using System.Numerics;  // For BigInteger

namespace DataTypeInitializationDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Data Type Initialization and Manipulation Demo ===\n");

            // ==== PRIMITIVE DATA TYPES ====
            bool flag = true;
            byte smallByte = 255;
            sbyte smallSigned = -128;
            short smallInt = -32768;
            ushort smallUInt = 65535;
            int integer = 42;
            uint unsignedInt = 420u;
            long bigInt = 1234567890123L;
            ulong bigUnsignedInt = 1234567890123UL;
            float smallFloat = 3.14f;
            double largeFloat = 3.14159265359;
            decimal preciseDecimal = 3.1415926535897932384626m;
            char letter = 'A';
            string text = "Hello, C# World!";
            object anything = "I can hold any type";
            dynamic dynamicValue = 100; // dynamic can change type at runtime
            BigInteger hugeNumber = BigInteger.Parse("999999999999999999999999999999");

            // ==== NON-PRIMITIVE / BUILT-IN TYPES ====
            DateTime now = DateTime.Now;
            TimeSpan duration = new TimeSpan(1, 2, 30); // 1 hour 2 minutes 30 seconds
            Guid uniqueId = Guid.NewGuid();

            // ==== USER INPUT AND STORAGE ====
            Console.Write("\nEnter a numeric value: ");
            string input = Console.ReadLine();
            double userValue = 0;

            if (double.TryParse(input, out userValue))
            {
                Console.WriteLine($"\nYou entered: {userValue}");

                // Perform operations and store in multiple data types
                int asInt = (int)userValue;
                float asFloat = (float)userValue;
                decimal asDecimal = (decimal)userValue;
                string asString = userValue.ToString();
                BigInteger asBigInt = new BigInteger(userValue);

                // ==== SYSTEM CALLS USING THESE VALUES ====
                Console.WriteLine("\n=== System Calls and Type Conversions ===");
                Console.WriteLine($"As Int: {asInt}");
                Console.WriteLine($"As Float: {asFloat}");
                Console.WriteLine($"As Decimal: {asDecimal}");
                Console.WriteLine($"As String: \"{asString}\"");
                Console.WriteLine($"As BigInteger: {asBigInt}");

                Console.WriteLine($"Converted to Fraction: {ConvertToFraction(userValue)}");
                Console.WriteLine($"As Percentage: {ConvertToPercentage(userValue)}%");
            }
            else
            {
                Console.WriteLine("Invalid number input.");
            }

            // ==== PRINT ALL DATA TYPES ====
            Console.WriteLine("\n=== Initialized Data Types ===");
            Console.WriteLine($"bool: {flag}");
            Console.WriteLine($"byte: {smallByte}");
            Console.WriteLine($"sbyte: {smallSigned}");
            Console.WriteLine($"short: {smallInt}");
            Console.WriteLine($"ushort: {smallUInt}");
            Console.WriteLine($"int: {integer}");
            Console.WriteLine($"uint: {unsignedInt}");
            Console.WriteLine($"long: {bigInt}");
            Console.WriteLine($"ulong: {bigUnsignedInt}");
            Console.WriteLine($"float: {smallFloat}");
            Console.WriteLine($"double: {largeFloat}");
            Console.WriteLine($"decimal: {preciseDecimal}");
            Console.WriteLine($"char: {letter}");
            Console.WriteLine($"string: {text}");
            Console.WriteLine($"object: {anything}");
            Console.WriteLine($"dynamic: {dynamicValue}");
            Console.WriteLine($"BigInteger: {hugeNumber}");
            Console.WriteLine($"DateTime: {now}");
            Console.WriteLine($"TimeSpan: {duration}");
            Console.WriteLine($"Guid: {uniqueId}");
        }

        // Converts a decimal to an approximate fraction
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
                if (denominator > 10000)
                    break;
            }

            BigInteger num = new BigInteger(numerator);
            BigInteger den = new BigInteger(denominator);
            BigInteger gcd = BigInteger.GreatestCommonDivisor(num, den);
            num /= gcd;
            den /= gcd;

            return $"{num}/{den}";
        }

        // Converts a number to a percentage
        static string ConvertToPercentage(double value)
        {
            return (value * 100).ToString("0.##");
        }
    }
}
