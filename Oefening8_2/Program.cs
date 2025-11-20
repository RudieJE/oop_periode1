using System;

namespace Oefening8_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef een woord: ");
            string woord = Console.ReadLine();

            int aantalKarakters = woord.Length;

            Console.WriteLine($"Dit woord bevat {aantalKarakters} karakters");
        }
    }
}
