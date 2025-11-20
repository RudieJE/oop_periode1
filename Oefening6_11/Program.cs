using System;

namespace Oefening6_11
{
    enum Vervoermiddel
    {
        Auto,
        Fiets,
        Trein,
        Lopen
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kies je favoriete vervoermiddel (Auto, Fiets, Trein, Lopen): ");
            string invoer = Console.ReadLine();

            try
            {
                Vervoermiddel gekozen = Enum.Parse<Vervoermiddel>(invoer, true);

                switch (gekozen)
                {
                    case Vervoermiddel.Auto:
                        Console.WriteLine("Wist je dat de eerste auto werd uitgevonden in 1886?");
                        break;
                    case Vervoermiddel.Fiets:
                        Console.WriteLine("Fietsen is goed voor je gezondheid en het milieu!");
                        break;
                    case Vervoermiddel.Trein:
                        Console.WriteLine("Treinen kunnen snelheden van meer dan 300 km/u bereiken!");
                        break;
                    case Vervoermiddel.Lopen:
                        Console.WriteLine("Lopen is de meest natuurlijke vorm van vervoer!");
                        break;
                }
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"'{invoer}' is geen geldig vervoermiddel. Kies uit: Auto, Fiets, Trein, Lopen.");
            }
        }
    }
}
