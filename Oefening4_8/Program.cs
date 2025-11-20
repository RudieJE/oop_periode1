using System;

namespace Oefening4_8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef de temperatuur in Celsius: ");
            double celsius = double.Parse(Console.ReadLine());

            double fahrenheit = (celsius * 9 / 5) + 32;

            Console.WriteLine($"{celsius} graden Celsius is gelijk aan {fahrenheit} graden Fahrenheit");
        }
    }
}
