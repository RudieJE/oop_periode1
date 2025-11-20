using System;

namespace Oefening_6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("De rekenquiz start..");

            Random random = new Random();
            int getal1 = random.Next(1, 11);
            int getal2 = random.Next(1, 11);
            int operatie = random.Next(0, 2); // 0 voor +, 1 voor x

            int juisteAntwoord;
            char operatieSymbool;

            if (operatie == 0)
            {
                juisteAntwoord = getal1 + getal2;
                operatieSymbool = '+';
            }
            else
            {
                juisteAntwoord = getal1 * getal2;
                operatieSymbool = 'x';
            }

            bool correct = false;

            while (!correct)
            {
                Console.Write($"Wat is de uitkomst van {getal1}{operatieSymbool}{getal2}? ");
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
