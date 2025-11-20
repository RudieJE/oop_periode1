using System;

namespace Oefening6_8
{
    enum Dag
    {
        Maandag = 1,
        Dinsdag = 2,
        Woensdag = 3,
        Donderdag = 4,
        Vrijdag = 5,
        Zaterdag = 6,
        Zondag = 7
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef het dagnummer: ");
            int dagNummer = int.Parse(Console.ReadLine());

            if (Enum.IsDefined(typeof(Dag), dagNummer))
            {
                Dag dag = (Dag)dagNummer;
                Console.WriteLine($"De dag is dan: {dag.ToString().ToLower()}");
            }
            else
            {
                Console.WriteLine("De dag is dan: ongeldig nummer");
            }
        }
    }
}
