using System;

namespace Oefening6_12
{
    enum DagVanDeWeek
    {
        Maandag,
        Dinsdag,
        Woensdag,
        Donderdag,
        Vrijdag,
        Zaterdag,
        Zondag
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kies een dag van de week (Maandag, Dinsdag, ..., Zondag): ");
            string invoer = Console.ReadLine();

            try
            {
                DagVanDeWeek dag = Enum.Parse<DagVanDeWeek>(invoer, true);

                switch (dag)
                {
                    case DagVanDeWeek.Maandag:
                    case DagVanDeWeek.Dinsdag:
                    case DagVanDeWeek.Woensdag:
                    case DagVanDeWeek.Donderdag:
                    case DagVanDeWeek.Vrijdag:
                        Console.WriteLine("Dit is een werkdag. Tijd om te werken!");
                        break;
                    case DagVanDeWeek.Zaterdag:
                    case DagVanDeWeek.Zondag:
                        Console.WriteLine("Dit is een weekenddag. Geniet van je vrije tijd!");
                        break;
                }
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Ongeldige dag. Kies een dag van de week.");
            }
        }
    }
}
