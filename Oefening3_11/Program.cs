using System;

namespace Oefening3_11
{
    class Program
    {
        static void Main(string[] args)
        {
            double pi = 3.1415927;
            double straal = 3;
            double hoogte = 5;

            double volume = straal * straal * pi * hoogte / 4;

            Console.WriteLine($"Straal: {straal}");
            Console.WriteLine($"Hoogte: {hoogte}");
            Console.WriteLine($"Volume: {volume}");
        }
    }
}
