using System;

namespace Oefening3_10
{
    class Program
    {
        static void Main(string[] args)
        {
            double bedrag = 44.5;
            double btwBedrag = bedrag * 0.21;
            double eindbedrag = bedrag + btwBedrag;

            Console.WriteLine($"Bedrag: {bedrag}");
            Console.WriteLine($"BTW bedrag: {btwBedrag}");
            Console.WriteLine($"Eindbedrag: {eindbedrag}");
        }
    }
}
