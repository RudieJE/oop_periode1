using System;

namespace Oefening_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("De rekenquiz start..");

            Random random = new Random();
            int getal = random.Next(1, 11);
            int juisteAntwoord = 3 * getal;

            bool correct = false;

            while (!correct)
            {
                Console.Write($"Wat is de uitkomst van 3x{getal}? ");
                int antwoord = int.Parse(Console.ReadLine());

                if (antwoord == juisteAntwoord)
                {
                    Console.WriteLine("Goed");
                    correct = true;
                }
                else
                {
                    Console.WriteLine("Fout");
                }
            }

            Console.WriteLine("Einde quiz.");
        }
    }
}
