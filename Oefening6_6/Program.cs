using System;

namespace Oefening6_6
{
    class Program
    {
        static void Main(string[] args)
        {
            string juisteGetal = "vier"; // vast getal voor deze opzet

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
            juisteGetalNaam = juisteGetal;

            if (invoer == juisteGetal)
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
