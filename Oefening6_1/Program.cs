using System;

namespace Oefening6_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef het dagnummer: ");
            int dagNummer = int.Parse(Console.ReadLine());

            string dagNaam;

            switch (dagNummer)
            {
                case 1:
                    dagNaam = "maandag";
                    break;
                case 2:
                    dagNaam = "dinsdag";
                    break;
                case 3:
                    dagNaam = "woensdag";
                    break;
                case 4:
                    dagNaam = "donderdag";
                    break;
                case 5:
                    dagNaam = "vrijdag";
                    break;
                case 6:
                    dagNaam = "zaterdag";
                    break;
                case 7:
                    dagNaam = "zondag";
                    break;
                default:
                    dagNaam = "ongeldig nummer";
                    break;
            }

            Console.WriteLine($"De dag is dan: {dagNaam}");
        }
    }
}
