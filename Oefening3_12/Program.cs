using System;

namespace Oefening3_12
{
    class Program
    {
        static void Main(string[] args)
        {
            double briefjeVan = 20;
            double bedrag = 15.95;
            double wisselgeld = briefjeVan - bedrag;

            Console.WriteLine($"Briefje van: {briefjeVan}");
            Console.WriteLine($"Bedrag: {bedrag}");
            Console.WriteLine($"Wisselgeld: {wisselgeld}");
        }
    }
}
