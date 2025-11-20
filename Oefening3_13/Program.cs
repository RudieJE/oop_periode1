using System;

namespace Oefening3_13
{
    class Program
    {
        static void Main(string[] args)
        {
            double lengte = 15;
            double breedte = 8;
            double hoogte = 3;

            double inhoud = lengte * breedte * hoogte;

            Console.WriteLine($"Lengte: {lengte}");
            Console.WriteLine($"Breedte: {breedte}");
            Console.WriteLine($"Hoogte: {hoogte}");
            Console.WriteLine($"De inhoud van dit lokaal is {inhoud} m3");
        }
    }
}
