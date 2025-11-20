using System;

namespace Oefening4_5
{
    class Program
    {
        static void Main(string[] args)
        {
            double pi = 3.1415927;

            Console.Write("Geef de straal: ");
            double straal = double.Parse(Console.ReadLine());

            Console.Write("Geef de hoogte: ");
            double hoogte = double.Parse(Console.ReadLine());

            double volume = straal * straal * pi * hoogte;

            Console.WriteLine($"Het volume is: {volume}");
        }
    }
}
