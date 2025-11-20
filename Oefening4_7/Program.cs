using System;

namespace Oefening4_7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef de lengte: ");
            double lengte = double.Parse(Console.ReadLine());

            Console.Write("Geef de breedte: ");
            double breedte = double.Parse(Console.ReadLine());

            Console.Write("Geef de hoogte: ");
            double hoogte = double.Parse(Console.ReadLine());

            double inhoud = lengte * breedte * hoogte;

            Console.WriteLine($"De inhoud van dit lokaal is {inhoud} m3");
        }
    }
}
