using System;

namespace Oefening8_5
{
    class Program
    {
        static void Main(string[] args)
        {
            string tekst = "The quick brown fox jumps over the lazy dog";

            char karakter = tekst[12];

            Console.WriteLine($"Op positie 12 staat een: {karakter}");
        }
    }
}
