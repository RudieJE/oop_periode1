using System;

namespace Oefening4_9
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef het aantal minuten: ");
            int minuten = int.Parse(Console.ReadLine());

            int minutenPerUur = 60;
            int urenPerDag = 24;
            int dagenPerJaar = 365;

            int minutenPerDag = minutenPerUur * urenPerDag;
            int minutenPerJaar = minutenPerDag * dagenPerJaar;

            int jaren = minuten / minutenPerJaar;
            int restMinuten = minuten % minutenPerJaar;
            int dagen = restMinuten / minutenPerDag;

            Console.WriteLine($"{minuten} minuten is ongeveer {jaren} jaar en {dagen} dagen");
        }
    }
}
