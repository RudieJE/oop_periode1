using System;

namespace Oefening8_6
{
    class Program
    {
        static void Main(string[] args)
        {
            string tekst = "test   ";

            Console.WriteLine($"Inhoud String: |{tekst}|");

            string bewerkteTekst = tekst.Trim();

            Console.WriteLine($"Inhoud String na bewerking: |{bewerkteTekst}|");
        }
    }
}
