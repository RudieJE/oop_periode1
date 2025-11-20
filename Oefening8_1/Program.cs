using System;

namespace Oefening8_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef een woord: ");
            string woord = Console.ReadLine();

            string hoofdletters = woord.ToUpper();

            Console.WriteLine($"Woord in hoofdletters: {hoofdletters}");
        }
    }
}
