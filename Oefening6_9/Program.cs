using System;

namespace Oefening6_9
{
    enum Maand
    {
        Januari = 1,
        Februari = 2,
        Maart = 3,
        April = 4,
        Mei = 5,
        Juni = 6,
        Juli = 7,
        Augustus = 8,
        September = 9,
        Oktober = 10,
        November = 11,
        December = 12
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef maandnummer: ");
            int maandNummer = int.Parse(Console.ReadLine());

            if (Enum.IsDefined(typeof(Maand), maandNummer))
            {
                Maand maand = (Maand)maandNummer;
                Console.WriteLine($"De maand is: {maand}");
            }
            else
            {
                Console.WriteLine("Dit is geen maandnummer");
            }
        }
    }
}
