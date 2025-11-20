using System;

namespace Oefening6_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef het nummer van de maand: ");
            int maandNummer = int.Parse(Console.ReadLine());

            int aantalDagen;

            switch (maandNummer)
            {
                case 1:  // januari
                case 3:  // maart
                case 5:  // mei
                case 7:  // juli
                case 8:  // augustus
                case 10: // oktober
                case 12: // december
                    aantalDagen = 31;
                    break;
                case 4:  // april
                case 6:  // juni
                case 9:  // september
                case 11: // november
                    aantalDagen = 30;
                    break;
                case 2:  // februari
                    aantalDagen = 28;
                    break;
                default:
                    aantalDagen = 0;
                    break;
            }

            if (aantalDagen > 0)
            {
                Console.WriteLine($"Deze maand heeft {aantalDagen} dagen.");
            }
            else
            {
                Console.WriteLine("Ongeldig maandnummer.");
            }
        }
    }
}
