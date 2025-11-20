using System;

namespace Oefening4_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef Getal 1: ");
            int getal1 = int.Parse(Console.ReadLine());

            Console.Write("Geef Getal 2: ");
            int getal2 = int.Parse(Console.ReadLine());

            int som = getal1 + getal2;

            Console.WriteLine($"Optelsom van deze getallen: {som}");
        }
    }
}
