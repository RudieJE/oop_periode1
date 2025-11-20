using System;

namespace Oefening3_15
{
    class Program
    {
        static void Main(string[] args)
        {
            double celsius = 100;
            double fahrenheit = (celsius * 9 / 5) + 32;

            Console.WriteLine($"Temperatuur in Celsius: {celsius}");
            Console.WriteLine($"{celsius} graden Celsius is gelijk aan {fahrenheit} graden Fahrenheit");
        }
    }
}
