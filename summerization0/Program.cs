using System;

namespace DataTypesDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== C# DATA TYPES DEMO ==========\n");
            Console.ResetColor();

            // ============================
            // VALUE TYPES
            // ============================
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(">> VALUE TYPES");
            Console.ResetColor();

            byte b = 255;                  // 8-bit unsigned integer
            int i = 1000;                  // 32-bit signed integer
            long l = -9000000000000000000; // 64-bit signed integer
            float f = 3.14f;               // 32-bit floating point
            double d = 3.14159265359;      // 64-bit floating point
            decimal dec = 3.14159265358979323846m; // High-precision decimal
            bool isTrue = true;             // Boolean
            char c = 'A';                   // Character

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"byte: {b} | int: {i} | long: {l}");
            Console.WriteLine($"float: {f} | double: {d} | decimal: {dec}");
            Console.WriteLine($"bool: {isTrue} | char: {c}\n");
            Console.ResetColor();

            // ============================
            // REFERENCE TYPES
            // ============================
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(">> REFERENCE TYPES");
            Console.ResetColor();

            string str = "Hello, C#!";
            object obj = "I can store any type";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"string: {str}");
            Console.WriteLine($"object: {obj}\n");
            Console.ResetColor();

            // ============================
            // SPECIAL TYPES
            // ============================
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(">> SPECIAL TYPES");
            Console.ResetColor();

            int? nullableInt = null;
            dynamic dyn = 42;
            dyn = "Now I am a string";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"nullable int: {nullableInt}");
            Console.WriteLine($"dynamic: {dyn}\n");
            Console.ResetColor();

            // ============================
            // ENUM, STRUCT, CONST
            // ============================
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(">> ENUM, STRUCT, CONST");
            Console.ResetColor();

            DayOfWeek today = DayOfWeek.Monday;
            Point p1 = new Point(10, 20);
            const double PI = 3.14159;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"enum (DayOfWeek): {today}");
            Console.WriteLine($"struct (Point): X={p1.X}, Y={p1.Y}");
            Console.WriteLine($"const (PI): {PI}\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=========== END OF DEMO ===========");
            Console.ResetColor();
        }

        // Struct Example
        public struct Point
        {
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
