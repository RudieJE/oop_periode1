using System;

namespace Oefening6_10
{
    enum Seizoen
    {
        Winter,
        Lente,
        Zomer,
        Herfst
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kies je favoriete seizoen (Winter, Lente, Zomer, Herfst): ");
            string invoer = Console.ReadLine();

            try
            {
                Seizoen gekozenSeizoen = Enum.Parse<Seizoen>(invoer, true);

                if (gekozenSeizoen == Seizoen.Winter)
                {
                    Console.WriteLine("Winter is koud en gezellig!");
                }
                else if (gekozenSeizoen == Seizoen.Lente)
                {
                    Console.WriteLine("Lente brengt bloemen en nieuw leven!");
                }
                else if (gekozenSeizoen == Seizoen.Zomer)
                {
                    Console.WriteLine("Zomer is warm en perfect voor vakantie!");
                }
                else if (gekozenSeizoen == Seizoen.Herfst)
                {
                    Console.WriteLine("Herfst heeft prachtige kleuren!");
                }
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Ongeldige keuze. Kies uit: Winter, Lente, Zomer, Herfst.");
            }
        }
    }
}
