using System;

namespace Oefening_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef een woord: ");
            string woord = Console.ReadLine();

            string achterstevoren = "";

            for (int i = woord.Length - 1; i >= 0; i--)
            {
                achterstevoren += woord[i];
            }

            Console.WriteLine($"Achterstevoren: {achterstevoren}");
        }
    }
}
