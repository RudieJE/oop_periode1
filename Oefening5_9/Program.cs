using System;

namespace Oefening5_9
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

            int kleinste = getal1;

            if (getal2 < kleinste)
            {
                kleinste = getal2;
            }

            if (getal3 < kleinste)
            {
                kleinste = getal3;
            }

            Console.WriteLine($"Kleinste getal: {kleinste}");
        }
    }
}
