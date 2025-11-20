using System;

namespace Oefening4_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef het bedrag: ");
            double bedrag = double.Parse(Console.ReadLine());

            double btw = bedrag * 0.21;
            double eindbedrag = bedrag + btw;

            Console.WriteLine($"BTW-bedrag: {btw}");
            Console.WriteLine($"Eindbedrag: {eindbedrag}");
        }
    }
}
