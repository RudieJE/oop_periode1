using System;

namespace Oefening5_6
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int juisteNummer = random.Next(1, 5);

            Console.Write("Voer het nummer in: ");
            int gok = int.Parse(Console.ReadLine());

            if (gok == juisteNummer)
            {
                Console.WriteLine("Goed zo, je hebt het juiste getal geraden!");
            }
            else
            {
                Console.WriteLine($"Helaas je hebt niet goed geraden, het nummer was {juisteNummer}.");
            }
        }
    }
}
