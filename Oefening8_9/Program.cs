using System;

namespace Oefening8_9
{
    class Program
    {
        static void Main(string[] args)
        {
            string tekst = "The quick brown fox jumps over the lazy dog";

            Console.WriteLine($"Voor verandering: {tekst}");

            string nieuweTekst = tekst.Replace('o', '*');

            Console.WriteLine($"Na verandering: {nieuweTekst}");
        }
    }
}
