using System;

namespace Oefening6_13
{
    enum Fruitsap
    {
        Appelsap,
        Sinaasappelsap,
        Druivensap
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kies je favoriete fruitsap (Appelsap, Sinaasappelsap, Druivensap): ");
            string invoer = Console.ReadLine();

            try
            {
                Fruitsap sap = Enum.Parse<Fruitsap>(invoer, true);
                int huidigUur = DateTime.Now.Hour;

                switch (sap)
                {
                    case Fruitsap.Appelsap:
                        if (huidigUur < 12)
                        {
                            Console.WriteLine("Geniet van je Appelsap bij het ontbijt!");
                        }
                        else
                        {
                            Console.WriteLine("Appelsap is heerlijk op elk moment van de dag.");
                        }
                        break;

                    case Fruitsap.Sinaasappelsap:
                        if (huidigUur < 12)
                        {
                            Console.WriteLine("Sinaasappelsap is perfect bij je ochtendmaaltijd!");
                        }
                        else
                        {
                            Console.WriteLine("Een verfrissend glas Sinaasappelsap in de middag.");
                        }
                        break;

                    case Fruitsap.Druivensap:
                        if (huidigUur < 18)
                        {
                            Console.WriteLine("Druivensap is een voedzame keuze voor de rest van de dag!");
                        }
                        else
                        {
                            Console.WriteLine("Een ideaal drankje voor de avondviering.");
                        }
                        break;
                }
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Ongeldige keuze. Kies uit: Appelsap, Sinaasappelsap, Druivensap.");
            }
        }
    }
}
