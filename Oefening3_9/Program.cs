using System;

namespace Oefening3_9
{
    class Program
    {
        static void Main(string[] args)
        {
            int geboortejaar = 1966;
            int huidigJaar = DateTime.Now.Year;
            int leeftijd = huidigJaar - geboortejaar;

            Console.WriteLine($"Geboortejaar: {geboortejaar}");
            Console.WriteLine($"Leeftijd: {leeftijd} jaar");
        }
    }
}
