using System;

namespace Oefening3_16
{
    class Program
    {
        static void Main(string[] args)
        {
            int minuten = 3456789;

            int minutenPerUur = 60;
            int urenPerDag = 24;
            int dagenPerJaar = 365;

            int minutenPerDag = minutenPerUur * urenPerDag;
            int minutenPerJaar = minutenPerDag * dagenPerJaar;

            int jaren = minuten / minutenPerJaar;
            int restMinuten = minuten % minutenPerJaar;
            int dagen = restMinuten / minutenPerDag;

            Console.WriteLine($"Het aantal minuten: {minuten}");
            Console.WriteLine($"{minuten} minuten is ongeveer {jaren} jaar en {dagen} dagen");
        }
    }
}
