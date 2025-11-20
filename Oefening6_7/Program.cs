using System;

namespace Oefening6_7
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int juisteGetalNummer = random.Next(1, 7); // willekeurig getal tussen 1 en 6

            Console.Write("Geef een getal onder de zes in woorden: ");
            string invoer = Console.ReadLine().ToLower();

            int invoerNummer;
            string juisteGetalNaam;

            // Converteer invoer naar nummer
            switch (invoer)
            {
                case "een":
                    invoerNummer = 1;
                    break;
                case "twee":
                    invoerNummer = 2;
                    break;
                case "drie":
                    invoerNummer = 3;
                    break;
                case "vier":
                    invoerNummer = 4;
                    break;
                case "vijf":
                    invoerNummer = 5;
                    break;
                case "zes":
                    invoerNummer = 6;
                    break;
                default:
                    Console.WriteLine("Geef een getal tussen een en zes in woorden");
                    return;
            }

            // Converteer het juiste getal naar naam voor output
            switch (juisteGetalNummer)
            {
                case 1:
                    juisteGetalNaam = "een";
                    break;
                case 2:
                    juisteGetalNaam = "twee";
                    break;
                case 3:
                    juisteGetalNaam = "drie";
                    break;
                case 4:
                    juisteGetalNaam = "vier";
                    break;
                case 5:
                    juisteGetalNaam = "vijf";
                    break;
                case 6:
                    juisteGetalNaam = "zes";
                    break;
                default:
                    juisteGetalNaam = "onbekend";
                    break;
            }

            if (invoerNummer == juisteGetalNummer)
            {
                Console.WriteLine("Gefeliciteerd u heef gewonnen!");
            }
            else
            {
                Console.WriteLine($"Jammer het juiste getal was {juisteGetalNaam}.");
            }
        }
    }
}
