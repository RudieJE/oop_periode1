using System;

namespace Oefening8_10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef tekst 1 op: ");
            string tekst1 = Console.ReadLine();

            Console.Write("Geef tekst 2 op: ");
            string tekst2 = Console.ReadLine();

            bool zelfdeLength = tekst1.Length == tekst2.Length;
            bool zelfdeEersteLetter = tekst1[0] == tekst2[0];

            if (zelfdeLength && zelfdeEersteLetter)
            {
                Console.WriteLine("De teksten hebben dezelfde lengte en de eerste letter is gelijk");
            }
            else if (zelfdeLength && !zelfdeEersteLetter)
            {
                Console.WriteLine("De teksten hebben dezelfde lengte en de eerste letter is niet gelijk");
            }
            else if (!zelfdeLength && zelfdeEersteLetter)
            {
                Console.WriteLine("De teksten hebben niet dezelfde lengte en de eerste letter is gelijk");
            }
            else
            {
                Console.WriteLine("De teksten hebben niet dezelfde lengte en de eerste letter is niet gelijk");
            }
        }
    }
}
