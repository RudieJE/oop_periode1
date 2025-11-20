using System;

namespace Oefening4_6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef het bedrag: ");
            double bedrag = double.Parse(Console.ReadLine());

            double wisselgeld = 20 - bedrag;

            Console.WriteLine($"Wisselgeld van 20 EURO: {wisselgeld}");
        }
    }
}
