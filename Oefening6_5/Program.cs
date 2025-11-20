using System;

namespace Oefening6_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef maandnummer: ");
            int maandNummer = int.Parse(Console.ReadLine());

            string maandNaam;

            switch (maandNummer)
            {
                case 1:
                    maandNaam = "Januari";
                    break;
                case 2:
                    maandNaam = "Februari";
                    break;
                case 3:
                    maandNaam = "Maart";
                    break;
                case 4:
                    maandNaam = "April";
                    break;
                case 5:
                    maandNaam = "Mei";
                    break;
                case 6:
                    maandNaam = "Juni";
                    break;
                case 7:
                    maandNaam = "Juli";
                    break;
                case 8:
                    maandNaam = "Augustus";
                    break;
                case 9:
                    maandNaam = "September";
                    break;
                case 10:
                    maandNaam = "Oktober";
                    break;
                case 11:
                    maandNaam = "November";
                    break;
                case 12:
                    maandNaam = "December";
                    break;
                default:
                    Console.WriteLine("Dit is geen maandnummer");
                    return;
            }

            Console.WriteLine($"De maand is: {maandNaam}");
        }
    }
}
