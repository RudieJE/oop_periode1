using System;

namespace Oefening5_10
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int juisteGetal = random.Next(1, 6);

            Console.Write("Raad het getal: ");
            int gok = int.Parse(Console.ReadLine());

            if (gok == juisteGetal)
            {
                Console.WriteLine("Goed zo, je hebt het juiste getal geraden!");
            }
            else
            {
                Console.WriteLine($"Helaas, het juiste getal was {juisteGetal}");
            }
        }
    }
}
