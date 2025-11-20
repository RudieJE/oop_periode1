using System;

namespace Oefening5_7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef eerste getal: ");
            int getal1 = int.Parse(Console.ReadLine());

            Console.Write("Geef tweede getal: ");
            int getal2 = int.Parse(Console.ReadLine());

            Console.Write("Geef derde getal: ");
            int getal3 = int.Parse(Console.ReadLine());

            int som = getal1 + getal2 + getal3;
            double gemiddelde = som / 3.0;

            Console.WriteLine($"Som: {som}");
            Console.WriteLine($"Gemiddelde: {gemiddelde:F2}");
        }
    }
}
