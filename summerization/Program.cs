using System;

namespace Summerization
{
    class Program
    {
        static void Main(string[] args)
        {
            // ============================
            // VALUE TYPES
            // ============================

            // Integer Types
            byte b = 255;                // 8-bit unsigned integer (0 to 255)
            sbyte sb = -128;             // 8-bit signed integer (-128 to 127)
            short s = -32768;            // 16-bit signed integer
            ushort us = 65535;           // 16-bit unsigned integer
            int i = 1000;                // 32-bit signed integer (most common)
            uint ui = 4000000000;        // 32-bit unsigned integer
            long l = -9000000000000000000; // 64-bit signed integer
            ulong ul = 18000000000000000000UL; // 64-bit unsigned integer

            // Floating-point Types
            float f = 3.14f;             // 32-bit single precision float
            double d = 3.14159265359;    // 64-bit double precision float
            decimal dec = 3.14159265358979323846m; // 128-bit decimal, high precision (for money, etc.)

            // Boolean Type
            bool isTrue = true;          // true or false

            // Character Type
            char c = 'A';                // 16-bit Unicode character

            // ============================
            // REFERENCE TYPES
            // ============================

            // String Type
            string str = "Hello, C#!";   // Sequence of characters

            // Object Type
            object obj = "I can store any type"; // Base type for all types in .NET

            // ============================
            // SPECIAL TYPES
            // ============================

            // Nullable Type
            int? nullableInt = null;     // Can hold null as well as int values

            // Dynamic Type
            dynamic dyn = 10;            // Type is determined at runtime
            dyn = "Now I am a string";   // Can change to another type at runtime

            // ============================
            // ENUM, STRUCT, and CONST
            // ============================

            // Enum Example
            DayOfWeek today = DayOfWeek.Monday; // Enum represents a set of named constants

            // Struct Example
            Point p1 = new Point(10, 20); // Struct is a value type containing multiple fields

            // Constant Example
            const double PI = 3.14159;    // Constant value, cannot be changed

            // ============================
            // OUTPUT
            // ============================
            Console.WriteLine("=== C# Data Types Demo ===\n");
            Console.WriteLine($"byte: {b}");
            Console.WriteLine($"int: {i}");
            Console.WriteLine($"float: {f}");
            Console.WriteLine($"double: {d}");
            Console.WriteLine($"decimal: {dec}");
            Console.WriteLine($"bool: {isTrue}");
            Console.WriteLine($"char: {c}");
            Console.WriteLine($"string: {str}");
            Console.WriteLine($"object: {obj}");
            Console.WriteLine($"nullable int: {nullableInt}");
            Console.WriteLine($"dynamic: {dyn}");
            Console.WriteLine($"enum (DayOfWeek): {today}");
            Console.WriteLine($"struct (Point): X={p1.X}, Y={p1.Y}");
            Console.WriteLine($"const (PI): {PI}");
        }

        // Example Struct Definition
        public struct Point
        {
             Console
            public int X;
            public int Y;
            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }
        }
    }
}
