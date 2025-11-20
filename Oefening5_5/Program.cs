using System;

namespace Oefening5_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef eerste getal: ");
            int getal1 = int.Parse(Console.ReadLine());

            Console.Write("Geef tweede getal: ");
            int getal2 = int.Parse(Console.ReadLine());

            int grootste;

            if (getal1 > getal2)
            {
                grootste = getal1;
            }
            else
            {
                grootste = getal2;
            }

            Console.WriteLine($"Grootste getal: {grootste}");
        }
    }
}
